using Laundrypress.App.Helpers;
using Laundrypress.App.Services;

namespace Laundrypress.App.ViewModels;

/// <summary>
/// ViewModel provisoire du tableau de bord permettant les raccourcis vers Dépôt et Retrait.
/// </summary>
public class DashboardViewModel : ViewModelBase
{
    public DashboardViewModel()
    {
        NouveauDepotCommand = new RelayCommand(() => NavigationService.Naviguer(Ecrans.Depot));
        OuvrirRetraitCommand = new RelayCommand(() => NavigationService.Naviguer(Ecrans.Retrait));
    }

    public RelayCommand NouveauDepotCommand { get; }

    public RelayCommand OuvrirRetraitCommand { get; }
}
