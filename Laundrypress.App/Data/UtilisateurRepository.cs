using Dapper;
using Laundrypress.App.Models;

namespace Laundrypress.App.Data;

/// <summary>
/// Accès aux données de la table utilisateur via Dapper et PostgreSQL.
/// Tout le SQL est paramétré et les enums sont stockés sous forme de texte.
/// </summary>
public class UtilisateurRepository : IUtilisateurRepository
{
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

        using var connexion = _fabrique.Creer();
        return connexion.QuerySingleOrDefault<Utilisateur>(sql, new { login = propre });
    }

    public void MettreAJourMotDePasse(int utilisateurId, string nouveauHash, bool doitChanger)
    {
        const string sql = @"
            UPDATE utilisateur
            SET mot_de_passe_hash = @nouveauHash,
                doit_changer_mot_de_passe = @doitChanger
            WHERE id = @utilisateurId;";

        using var connexion = _fabrique.Creer();
        connexion.Execute(sql, new { utilisateurId, nouveauHash, doitChanger });
    }

    public int Ajouter(Utilisateur utilisateur)
    {
        ArgumentNullException.ThrowIfNull(utilisateur);

        const string sql = @"
            INSERT INTO utilisateur (nom, login, mot_de_passe_hash, role, actif, doit_changer_mot_de_passe)
            VALUES (@Nom, @Login, @MotDePasseHash, @RoleTexte, @Actif, @DoitChangerMotDePasse)
            RETURNING id;";

        using var connexion = _fabrique.Creer();
        return connexion.ExecuteScalar<int>(sql, new
        {
            utilisateur.Nom,
            Login = utilisateur.Login.Trim(),
            utilisateur.MotDePasseHash,
            RoleTexte = utilisateur.Role.ToString(),
            utilisateur.Actif,
            utilisateur.DoitChangerMotDePasse
        });
    }
}
