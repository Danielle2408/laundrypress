using System.Windows;
using Laundrypress.App.Helpers;
using Laundrypress.App.Services;
using Laundrypress.App.ViewModels;

namespace Laundrypress.App.Views;

/// <summary>
/// Fenêtre principale de l'application avec navigation latérale et zone de contenu animée.
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();

        _viewModel = new MainViewModel();
        _viewModel.DeconnexionDemandee += (_, _) =>
        {
            EstFermeturePourDeconnexion = true;
            Close();
        };
        DataContext = _viewModel;

        Loaded += (_, _) =>
        {
            Animations.Pulse(LogoCintre);
            NavigationService.Initialiser(ZoneContenu);
            NotificationService.Initialiser(ZoneNotifications);
            NavigationService.Naviguer(Ecrans.Dashboard);
        };

        Closed += (_, _) =>
        {
            NotificationService.Desinscrire(ZoneNotifications);
            _viewModel.Dispose();
        };
    }

    /// <summary>
    /// Indique à App.xaml.cs si la fenêtre se ferme pour revenir à l'écran de connexion
    /// ou pour quitter définitivement l'application.
    /// </summary>
    public bool EstFermeturePourDeconnexion { get; private set; }
}
