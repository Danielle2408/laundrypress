using System.Windows.Controls;
using Laundrypress.App.Helpers;
using Laundrypress.App.ViewModels;

namespace Laundrypress.App.Views;

/// <summary>
/// Vue provisoire des paramètres du pressing.
/// </summary>
public partial class ParametresView : UserControl
{
    public ParametresView()
    {
        InitializeComponent();
        DataContext = new ParametresViewModel();
        Loaded += (_, _) => Animations.FadeIn(ConteneurPrincipal);
    }
}
