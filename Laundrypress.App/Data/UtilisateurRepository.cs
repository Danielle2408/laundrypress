using Dapper;
using Laundrypress.App.Models;
using Npgsql;

namespace Laundrypress.App.Data;

/// <summary>
/// Accès aux données de la table utilisateur via Dapper et PostgreSQL.
/// Tout le SQL est paramétré et les enums sont stockés sous forme de texte.
/// </summary>
public class UtilisateurRepository : IUtilisateurRepository
{
    private sealed class EtatCompte
    {
        public string Role { get; set; } = string.Empty;
        public bool Actif { get; set; }
    }
    private readonly DbConnectionFactory _fabrique;

    public UtilisateurRepository(DbConnectionFactory fabrique)
    {
        _fabrique = fabrique ?? throw new ArgumentNullException(nameof(fabrique));
    }

    public Utilisateur? ObtenirParLogin(string login)
    {
        var propre = login?.Trim();
        if (string.IsNullOrEmpty(propre))
            return null;

        const string sql = @"
            SELECT id,
                   nom,
                   login,
                   mot_de_passe_hash,
                   role,
                   actif,
                   doit_changer_mot_de_passe,
                   cree_le
            FROM utilisateur
            WHERE LOWER(login) = LOWER(@login)
            LIMIT 1;";

        using var connexion = _fabrique.CreerOuverte();
        return connexion.QuerySingleOrDefault<Utilisateur>(sql, new { login = propre });
    }

    public void MettreAJourMotDePasse(int utilisateurId, string nouveauHash, bool doitChanger)
    {
        const string sql = @"
            UPDATE utilisateur
            SET mot_de_passe_hash = @nouveauHash,
                doit_changer_mot_de_passe = @doitChanger
            WHERE id = @utilisateurId;";

        using var connexion = _fabrique.CreerOuverte();
        connexion.Execute(sql, new { utilisateurId, nouveauHash, doitChanger });
    }

    public int Ajouter(Utilisateur utilisateur)
    {
        ArgumentNullException.ThrowIfNull(utilisateur);

        const string sql = @"
            INSERT INTO utilisateur (nom, login, mot_de_passe_hash, role, actif, doit_changer_mot_de_passe)
            VALUES (@Nom, @Login, @MotDePasseHash, @RoleTexte, @Actif, @DoitChangerMotDePasse)
            RETURNING id;";

        using var connexion = _fabrique.CreerOuverte();
        using var tx = connexion.BeginTransaction();
        try
        {
            var id = connexion.ExecuteScalar<int>(sql, new
            {
                utilisateur.Nom,
                Login = utilisateur.Login.Trim(),
                utilisateur.MotDePasseHash,
                RoleTexte = utilisateur.Role.ToString(),
                utilisateur.Actif,
                utilisateur.DoitChangerMotDePasse
            }, tx);
            tx.Commit();
            return id;
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            tx.Rollback();
            throw new LoginDejaPrisException(utilisateur.Login, ex);
        }
    }

    public IReadOnlyList<UtilisateurListeItem> ObtenirTous()
    {
        const string sql = "SELECT id, nom, login, role, actif, doit_changer_mot_de_passe AS \"DoitChangerMotDePasse\", cree_le AS \"CreeLe\" FROM utilisateur ORDER BY actif DESC, nom, id;";
        using var connexion = _fabrique.CreerOuverte();
        return connexion.Query<UtilisateurListeItem>(sql).ToList();
    }

    public Utilisateur? ObtenirParId(int id)
    {
        const string sql = "SELECT id, nom, login, '' AS mot_de_passe_hash, role, actif, doit_changer_mot_de_passe, cree_le FROM utilisateur WHERE id=@id;";
        using var connexion = _fabrique.CreerOuverte();
        return connexion.QuerySingleOrDefault<Utilisateur>(sql, new { id });
    }

    public int CompterAdminsActifs()
    {
        using var connexion = _fabrique.CreerOuverte();
        return connexion.ExecuteScalar<int>("SELECT COUNT(*) FROM utilisateur WHERE actif AND role='Admin';");
    }

    public bool LoginExiste(string login, int? saufId = null)
    {
        using var connexion = _fabrique.CreerOuverte();
        return connexion.ExecuteScalar<bool>("SELECT EXISTS(SELECT 1 FROM utilisateur WHERE LOWER(login)=LOWER(CAST(@login AS text)) AND (CAST(@saufId AS integer) IS NULL OR id<>CAST(@saufId AS integer)));", new { login = login.Trim(), saufId });
    }

    public ResultatChangementAdmin Modifier(UtilisateurListeItem utilisateur, int utilisateurCourantId)
    {
        using var connexion = _fabrique.CreerOuverte();
        using var tx = connexion.BeginTransaction();
        connexion.Execute("SELECT pg_advisory_xact_lock(771204, 1);", transaction: tx);
        var ancien = connexion.QuerySingleOrDefault<EtatCompte>("SELECT role AS \"Role\", actif AS \"Actif\" FROM utilisateur WHERE id=@id FOR UPDATE;", new { utilisateur.Id }, tx);
        if (ancien is null) { tx.Commit(); return ResultatChangementAdmin.NonTrouve; }
        if ((utilisateur.Role != RoleUtilisateur.Admin || !utilisateur.Actif) && ancien.Role == nameof(RoleUtilisateur.Admin) && ancien.Actif && connexion.ExecuteScalar<int>("SELECT COUNT(*) FROM utilisateur WHERE role='Admin' AND actif;", transaction: tx) <= 1)
        { tx.Commit(); return ResultatChangementAdmin.DernierAdmin; }
        try
        {
            connexion.Execute("UPDATE utilisateur SET nom=@Nom, login=@Login, role=@Role, actif=@Actif WHERE id=@Id;", new { utilisateur.Nom, Login=utilisateur.Login.Trim(), Role=utilisateur.Role.ToString(), utilisateur.Actif, utilisateur.Id }, tx);
            tx.Commit(); return ResultatChangementAdmin.Ok;
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation) { tx.Rollback(); throw new LoginDejaPrisException(utilisateur.Login, ex); }
    }

    public ResultatChangementAdmin ChangerEtat(int id, bool actif, int utilisateurCourantId)
    {
        using var connexion = _fabrique.CreerOuverte();
        using var tx = connexion.BeginTransaction();
        connexion.Execute("SELECT pg_advisory_xact_lock(771204, 1);", transaction: tx);
        var cible = connexion.QuerySingleOrDefault<EtatCompte>("SELECT role AS \"Role\", actif AS \"Actif\" FROM utilisateur WHERE id=@id FOR UPDATE;", new { id }, tx);
        if (cible is null) { tx.Commit(); return ResultatChangementAdmin.NonTrouve; }
        if (!actif && cible.Role == nameof(RoleUtilisateur.Admin) && cible.Actif && connexion.ExecuteScalar<int>("SELECT COUNT(*) FROM utilisateur WHERE role='Admin' AND actif;", transaction: tx) <= 1)
        { tx.Commit(); return ResultatChangementAdmin.DernierAdmin; }
        connexion.Execute("UPDATE utilisateur SET actif=@actif WHERE id=@id;", new { id, actif }, tx);
        tx.Commit(); return ResultatChangementAdmin.Ok;
    }

    public void ReinitialiserMotDePasse(int id, string hash) => MettreAJourMotDePasse(id, hash, true);
}
