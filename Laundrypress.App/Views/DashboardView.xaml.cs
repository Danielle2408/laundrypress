using System.Windows.Controls;
using Laundrypress.App.Helpers;
using Laundrypress.App.ViewModels;

namespace Laundrypress.App.Views;

/// <summary>
/// Vue provisoire du tableau de bord principal.
/// </summary>
public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
        DataContext = new DashboardViewModel();
        Loaded += (_, _) => Animations.FadeIn(ConteneurPrincipal);
    }
}
