using System.Windows;
using Laundrypress.App.Helpers;
using Laundrypress.App.Views;

namespace Laundrypress.App.ViewModels;

/// <summary>
/// ViewModel provisoire des paramètres permettant d'ouvrir la galerie de développement.
/// </summary>
public class ParametresViewModel : ViewModelBase
{
    public ParametresViewModel()
    {
        OuvrirGalerieCommand = new RelayCommand(OuvrirGalerie);
    }

    public RelayCommand OuvrirGalerieCommand { get; }

    private static void OuvrirGalerie()
    {
        var galerie = new GalerieWindow();
        var principale = Application.Current?.MainWindow;
        if (principale is not null && principale.IsVisible)
            galerie.Owner = principale;

        galerie.Show();
    }
}
