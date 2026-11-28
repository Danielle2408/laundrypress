using Laundrypress.App.Helpers;
using Laundrypress.App.Services;

namespace Laundrypress.App.ViewModels;

/// <summary>
/// ViewModel provisoire de l'écran des commandes.
/// </summary>
public class CommandesViewModel : ViewModelBase
{
    public CommandesViewModel()
    {
        NouveauDepotCommand = new RelayCommand(() => NavigationService.Naviguer(Ecrans.Depot));
    }

    public RelayCommand NouveauDepotCommand { get; }
}
