namespace Laundrypress.App.Models;

/// <summary>
/// Rôle d'un utilisateur du système.
/// Stocké en TEXTE dans la base (monEnum.ToString()).
/// </summary>
public enum RoleUtilisateur
{
    Admin,
    Caissier,
    Operateur
}
