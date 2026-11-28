using System.Windows;
using Laundrypress.App.Services;
using Laundrypress.App.ViewModels;

namespace Laundrypress.App.Views;

/// <summary>
/// TEMPORAIRE : fenêtre de démonstration de tous les styles et composants (à supprimer avant la v1.0).
/// </summary>
public partial class GalerieWindow : Window
{
    public GalerieWindow()
    {
        InitializeComponent();
        DataContext = new GalerieViewModel();

        Loaded += (_, _) => NotificationService.Initialiser(ZoneNotifications);
        Closed += (_, _) => NotificationService.Desinscrire(ZoneNotifications);
    }
}
