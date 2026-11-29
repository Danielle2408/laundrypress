namespace Laundrypress.App.Models;

/// <summary>
/// Utilisateur du système (employé du pressing).
/// </summary>
public class Utilisateur
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string MotDePasseHash { get; set; } = string.Empty;
    public RoleUtilisateur Role { get; set; }
    public bool Actif { get; set; }
    public bool DoitChangerMotDePasse { get; set; }
    public DateTime CreeLe { get; set; }
}
