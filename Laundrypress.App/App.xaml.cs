using System.Windows;
using Laundrypress.App.Data;
using Laundrypress.App.Helpers;
using Laundrypress.App.Models;
using Laundrypress.App.Services;
using Laundrypress.App.Views;

namespace Laundrypress.App;

/// <summary>
/// Point d'entrée de l'application WPF.
/// Orchestre l'initialisation de la base, la configuration serveur,
/// l'authentification et l'ouverture de la fenêtre principale.
/// </summary>
public partial class App : Application
{
    public App()
    {
        Session.Changee += (_, _) =>
        {
            if (!Session.EstConnecte) BrouillonDepot.Reinitialiser();
        };
    }

    /// <summary>Brouillon unique conservé jusqu'à la fin de la session utilisateur.</summary>
    public static DepotBrouillon BrouillonDepot { get; } = new();

    /// <summary>
    /// Service de configuration (lecture/écriture de appsettings.json).
    /// </summary>
    public static ConfigService Config { get; } = new ConfigService();

    /// <summary>
    /// Fabrique de connexions PostgreSQL.
    /// </summary>
    public static DbConnectionFactory Connexions { get; } = new DbConnectionFactory(Config);

    /// <summary>
    /// Service d'authentification et de contrôle des droits d'accès.
    /// </summary>
    public static AuthService Auth { get; } = new AuthService(new UtilisateurRepository(Connexions));
    public static UtilisateurService Utilisateurs { get; } = new(new UtilisateurRepository(Connexions), new ContexteSessionUtilisateur(Auth), () => Auth.PeutAcceder(Ecrans.Utilisateurs));
    public static StatsService Stats { get; } = new(new StatsRepository(Connexions), () => Auth.PeutAcceder(Ecrans.Statistiques));
#if DEBUG
    public static DonneesDemoService DonneesDemo { get; } = new(Connexions);
#endif

    /// <summary>
    /// Service centralisé des paramètres du pressing (chargés depuis la base).
    /// </summary>
    public static IParametresService Parametres { get; } =
        new ParametresService(new ParametreRepository(Connexions), Auth);

    /// <summary>
    /// Service métier des services, types de vêtements et tarifs du pressing.
    /// </summary>
    public static TarifService Tarifs { get; } =
        new TarifService(new TarifRepository(Connexions), () => Auth.PeutAcceder(Ecrans.Tarifs));

    /// <summary>
    /// Service métier de gestion des clients et de leur historique.
    /// </summary>
    public static ClientService Clients { get; } =
        new ClientService(new ClientRepository(Connexions), () => Auth.PeutAcceder(Ecrans.Clients));

    /// <summary>
    /// Service de calcul et de consommation des points de fidélité.
    /// </summary>
    public static FideliteService Fidelite { get; } =
        new FideliteService(new ClientRepository(Connexions), Parametres);

    /// <summary>Fabrique les transactions métier partagées par les dépôts et la fidélité.</summary>
    public static IFabriqueUniteDeTravail UnitesDeTravail { get; } = new FabriqueUniteDeTravail(Connexions);

    /// <summary>
    /// Service métier de gestion des commandes et de leur cycle de vie.
    /// </summary>
    public static CommandeService Commandes { get; } = new CommandeService(
        new CommandeRepository(Connexions),
        new ClientRepository(Connexions),
        Tarifs,
        Parametres,
        new ContexteSessionUtilisateur(Auth),
        Fidelite,
        UnitesDeTravail,
        () => DateTime.Now);

    public static PaiementService Paiements { get; } = new PaiementService(
        new PaiementRepository(Connexions), new CommandeRepository(Connexions), Parametres,
        new ContexteSessionUtilisateur(Auth), () => Auth.PeutAcceder(Ecrans.Retrait));

    public static RetraitService Retraits { get; } = new RetraitService(
        new CommandeRepository(Connexions), Fidelite, UnitesDeTravail, Parametres,
        new ContexteSessionUtilisateur(Auth));

    public static RecuService Recus { get; } = new RecuService(new PaiementRepository(Connexions), Parametres);

    public static CaisseService Caisse { get; } = new CaisseService(
        new PaiementRepository(Connexions), Parametres, () => Auth.PeutAcceder(Ecrans.Caisse));

    public static IncidentService Incidents { get; } = new IncidentService(
        new IncidentRepository(Connexions), new CommandeRepository(Connexions), Parametres,
        new ContexteSessionUtilisateur(Auth), () => Auth.PeutAcceder(Ecrans.Incidents));

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Mode explicite conservé sur toute la durée de vie pour éviter qu'une fenêtre
        // de dialogue, de connexion ou de déconnexion ne ferme l'application par erreur.
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        DapperConfiguration.Initialiser();

        if (!InitialiserBaseAvecReessai())
        {
            Shutdown();
            return;
        }

        DemarrerCycleAuthentification();
    }

    private bool InitialiserBaseAvecReessai()
    {
        while (true)
        {
            try
            {
                var initialiseur = new DatabaseInitializer(Connexions);
                Task.Run(() => initialiseur.InitialiserAsync()).GetAwaiter().GetResult();
                return true;
            }
            catch (Exception ex)
            {
                Journal.Erreur("Impossible d'initialiser la base au démarrage", ex);

                var fenetreServeur = new ConnexionBaseWindow(estDemarrage: true);
                MainWindow = fenetreServeur;

                if (fenetreServeur.ShowDialog() != true)
                    return false;
            }
        }
    }

    private void DemarrerCycleAuthentification()
    {
        while (true)
        {
            var fenetreConnexion = new LoginWindow();
            MainWindow = fenetreConnexion;

            if (fenetreConnexion.ShowDialog() != true || !Session.EstConnecte)
            {
                Shutdown();
                return;
            }

            if (Session.UtilisateurCourant!.DoitChangerMotDePasse)
            {
                var fenetreChangement = new ChangerMotDePasseWindow(Session.UtilisateurCourant);
                MainWindow = fenetreChangement;

                if (fenetreChangement.ShowDialog() != true)
                {
                    Auth.Deconnecter();
                    continue;
                }
            }

            break;
        }

        // Charge les paramètres métier depuis la base avant d'ouvrir la fenêtre principale
        // afin que le nom du pressing, la devise et les règles soient immédiatement disponibles.
        Task.Run(() => Parametres.RechargerAsync()).GetAwaiter().GetResult();

        var fenetrePrincipale = new Views.MainWindow();
        MainWindow = fenetrePrincipale;
        fenetrePrincipale.Closed += (_, _) =>
        {
            if (fenetrePrincipale.EstFermeturePourDeconnexion)
                DemarrerCycleAuthentification();
            else
                Shutdown();
        };
        fenetrePrincipale.Show();
    }
}
