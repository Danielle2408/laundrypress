using Laundrypress.App.Models;

namespace Laundrypress.App.Data;

/// <summary>
/// Contrat d'accès aux données des utilisateurs (permet les tests unitaires sans base réelle).
/// </summary>
public interface IUtilisateurRepository
{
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
