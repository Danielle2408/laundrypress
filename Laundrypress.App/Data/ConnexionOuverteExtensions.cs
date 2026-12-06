namespace Laundrypress.App.Data;

/// <summary>Centralise l'ouverture afin que les dépôts ne puissent pas exécuter une commande à connexion fermée.</summary>
public static class ConnexionOuverteExtensions
{
    public static Npgsql.NpgsqlConnection CreerOuverte(this DbConnectionFactory fabrique, Laundrypress.App.Models.ParametresConnexion? parametres = null)
    {
        var connexion = fabrique.Creer(parametres);
        try { connexion.Open(); return connexion; }
        catch { connexion.Dispose(); throw; }
    }

    public static async Task<Npgsql.NpgsqlConnection> CreerOuverteAsync(this DbConnectionFactory fabrique, Laundrypress.App.Models.ParametresConnexion? parametres = null)
    {
        var connexion = fabrique.Creer(parametres);
        try { await connexion.OpenAsync().ConfigureAwait(false); return connexion; }
        catch { await connexion.DisposeAsync().ConfigureAwait(false); throw; }
    }
}
