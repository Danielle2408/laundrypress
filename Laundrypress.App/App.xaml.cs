using System.Windows;
using Laundrypress.App.Data;
using Laundrypress.App.Helpers;
using Laundrypress.App.Services;

namespace Laundrypress.App;

/// <summary>
/// Point d'entrée de l'application WPF.
/// Configure les services partagés, initialise la base de données et ouvre MainWindow.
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
        base.OnStartup(e);

        // Empêche WPF de prendre un dialogue d'erreur pour la fenêtre principale
        // et de fermer l'application prématurément avant l'ouverture de MainWindow.
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        DapperConfiguration.Initialiser();

        try
        {
            var initialiseur = new DatabaseInitializer(Connexions);
            Task.Run(() => initialiseur.InitialiserAsync()).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Journal.Erreur("Erreur fatale lors de l'initialisation de la base", ex);
            MessageService.Erreur(
                ex.Message,
                "Connexion à la base impossible");
        }

        // Affecte explicitement MainWindow avant de réactiver OnMainWindowClose
        var fenetrePrincipale = new Views.MainWindow();
        MainWindow = fenetrePrincipale;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        fenetrePrincipale.Show();
    }
}
