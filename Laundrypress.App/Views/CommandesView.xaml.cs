using System.Windows.Controls;
using Laundrypress.App.Helpers;
using Laundrypress.App.ViewModels;

namespace Laundrypress.App.Views;

/// <summary>
/// Vue provisoire du suivi des commandes.
/// </summary>
public partial class CommandesView : UserControl
{
    public CommandesView()
    {
        InitializeComponent();
        DataContext = new CommandesViewModel();
        Loaded += (_, _) => Animations.FadeIn(ConteneurPrincipal);
    }
}
