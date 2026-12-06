using Npgsql;
using Laundrypress.App.Helpers;
using Laundrypress.App.Models;
using Laundrypress.App.Services;

namespace Laundrypress.App.Data;

/// <summary>
/// Résultat d'un test de connexion à la base de données.
/// </summary>
public record ResultatTest(bool Succes, string Message);

/// <summary>
/// Fabrique de connexions PostgreSQL.
/// Centralise la construction de la chaîne de connexion et le test de connectivité.
/// </summary>
public class DbConnectionFactory
{
    private readonly ConfigService _configService;
    private readonly ParametresConnexion? _parametresFixes;

    public DbConnectionFactory(ConfigService configService)
    {
        _configService = configService;
    }

    public DbConnectionFactory(ParametresConnexion parametres)
    {
        _configService = null!;
        _parametresFixes = parametres ?? throw new ArgumentNullException(nameof(parametres));
    }

    /// <summary>
    /// Construit la chaîne de connexion Npgsql à partir des paramètres.
    /// </summary>
    public static string ConstruireChaine(ParametresConnexion p)
    {
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = p.Hote,
            Port = p.Port,
            Database = p.Base,
            Username = p.Utilisateur,
            Password = p.MotDePasse,
            Timeout = 5,            // secondes, pour échouer vite si le serveur est injoignable
            CommandTimeout = 30,
            ApplicationName = "Laundrypress"
        };
        return builder.ConnectionString;
    }

    /// <summary>
    /// Crée une connexion PostgreSQL NON ouverte.
    /// Sans paramètre, utilise la configuration locale.
    /// </summary>
    public NpgsqlConnection Creer(ParametresConnexion? parametres = null)
    {
        var p = parametres ?? _parametresFixes ?? _configService.Obtenir();
        return new NpgsqlConnection(ConstruireChaine(p));
    }

    /// <summary>
    /// Teste la connexion à la base. Ne plante jamais.
    /// Les messages d'erreur sont en français et adaptés à l'utilisateur final.
    /// Le détail technique est envoyé au journal (jamais le mot de passe).
    /// </summary>
    public ResultatTest Tester(ParametresConnexion? parametres = null)
    {
        return TesterAsync(parametres).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Version asynchrone du test de connexion.
    /// </summary>
    public async Task<ResultatTest> TesterAsync(ParametresConnexion? parametres = null)
    {
        try
        {
            await using var connexion = Creer(parametres);
            await connexion.OpenAsync();
            await using var commande = connexion.CreateCommand();
            commande.CommandText = "SELECT 1";
            await commande.ExecuteScalarAsync();
            return new ResultatTest(true, "Connexion réussie");
        }
        catch (NpgsqlException ex) when (ex.SqlState is "28P01" or "28000")
        {
            // Erreur d'authentification PostgreSQL
            Journal.Erreur("Échec d'authentification à la base de données", ex);
            return new ResultatTest(false, "Identifiant ou mot de passe de la base incorrect");
        }
        catch (NpgsqlException ex) when (ex.SqlState == "3D000")
        {
            // La base spécifiée n'existe pas
            var p = parametres ?? _parametresFixes ?? _configService.Obtenir();
            Journal.Erreur($"La base '{p.Base}' n'existe pas", ex);
            return new ResultatTest(false, $"La base '{p.Base}' n'existe pas sur ce serveur");
        }
        catch (NpgsqlException ex)
        {
            // Autre erreur PostgreSQL (serveur injoignable, etc.)
            Journal.Erreur("Erreur de connexion à la base de données", ex);
            return new ResultatTest(false, "Serveur injoignable : vérifiez l'adresse, le port et le pare-feu");
        }
        catch (TimeoutException ex)
        {
            Journal.Erreur("Délai de connexion dépassé", ex);
            return new ResultatTest(false, "Serveur injoignable : vérifiez l'adresse, le port et le pare-feu");
        }
        catch (Exception ex)
        {
            Journal.Erreur("Erreur inattendue lors du test de connexion", ex);
            return new ResultatTest(false, "Erreur de connexion à la base");
        }
    }
}
