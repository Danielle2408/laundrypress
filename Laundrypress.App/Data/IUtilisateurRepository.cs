using Laundrypress.App.Models;

namespace Laundrypress.App.Data;

/// <summary>
/// Contrat d'accès aux données des utilisateurs (permet les tests unitaires sans base réelle).
/// </summary>
public interface IUtilisateurRepository
{
    IReadOnlyList<UtilisateurListeItem> ObtenirTous() => throw new NotSupportedException();
    Utilisateur? ObtenirParId(int id) => throw new NotSupportedException();
    int CompterAdminsActifs() => throw new NotSupportedException();
    bool LoginExiste(string login, int? saufId = null) => throw new NotSupportedException();
    ResultatChangementAdmin Modifier(UtilisateurListeItem utilisateur, int utilisateurCourantId) => throw new NotSupportedException();
    ResultatChangementAdmin ChangerEtat(int id, bool actif, int utilisateurCourantId) => throw new NotSupportedException();
    void ReinitialiserMotDePasse(int id, string hash) => MettreAJourMotDePasse(id, hash, true);
    /// <summary>
    /// Recherche un utilisateur par son identifiant de connexion (insensible à la casse, après Trim).
    /// Renvoie null s'il n'existe pas.
    /// </summary>
    Utilisateur? ObtenirParLogin(string login);

    /// <summary>
    /// Met à jour le hash du mot de passe et le drapeau de changement obligatoire.
    /// </summary>
    void MettreAJourMotDePasse(int utilisateurId, string nouveauHash, bool doitChanger);

    /// <summary>
    /// Ajoute un nouvel utilisateur en base et renvoie son identifiant généré.
    /// </summary>
    int Ajouter(Utilisateur utilisateur);
}
