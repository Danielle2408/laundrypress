using System.Windows.Controls;
using Laundrypress.App.Helpers;

namespace Laundrypress.App.Views;

/// <summary>
/// Vue provisoire des incidents.
/// </summary>
public partial class IncidentsView : UserControl
{
    public IncidentsView()
    {
        InitializeComponent();
        Loaded += (_, _) => Animations.FadeIn(ConteneurPrincipal);
    }
}
