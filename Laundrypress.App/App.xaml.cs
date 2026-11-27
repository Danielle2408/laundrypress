using System.Windows;
using Laundrypress.App.Data;
using Laundrypress.App.Helpers;
using Laundrypress.App.Services;

namespace Laundrypress.App;

/// <summary>
/// Point d'entrée de l'application WPF.
/// Configure les services partagés et initialise la base de données.
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// Service de configuration (lecture/écriture de appsettings.json).
    /// </summary>
    public static ConfigService Config { get; } = new ConfigService();

    /// <summary>
    /// Fabrique de connexions PostgreSQL.
    /// </summary>
    public static DbConnectionFactory Connexions { get; } = new DbConnectionFactory(Config);

    protected override void OnStartup(StartupEventArgs e)
    {
        // Configuration de Dapper avant tout accès aux données
        DapperConfiguration.Initialiser();

        // Initialisation du schéma et des données de la base
        try
        {
            var initialiseur = new DatabaseInitializer(Connexions);
            Task.Run(() => initialiseur.InitialiserAsync()).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Journal.Erreur("Erreur fatale lors de l'initialisation de la base", ex);

            // TEMPORAIRE : sera remplacé par ConnexionBaseWindow et MessageService
            MessageBox.Show(
                ex.Message,
                "Erreur d'initialisation",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }

        base.OnStartup(e);
    }
}
