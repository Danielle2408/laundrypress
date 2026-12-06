namespace Laundrypress.App.Models;

/// <summary>Projection sûre des comptes destinée aux listes et aux écrans.</summary>
public sealed class UtilisateurListeItem
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public RoleUtilisateur Role { get; set; }
    public bool Actif { get; set; }
    public bool DoitChangerMotDePasse { get; set; }
    public DateTime CreeLe { get; set; }
}
