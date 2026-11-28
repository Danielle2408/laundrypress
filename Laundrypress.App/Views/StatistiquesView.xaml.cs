using System.Windows.Controls;
using Laundrypress.App.Helpers;

namespace Laundrypress.App.Views;

/// <summary>
/// Vue provisoire des statistiques.
/// </summary>
public partial class StatistiquesView : UserControl
{
    public StatistiquesView()
    {
        InitializeComponent();
        Loaded += (_, _) => Animations.FadeIn(ConteneurPrincipal);
    }
}
