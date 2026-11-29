using System.Windows.Controls;
using Laundrypress.App.Helpers;

namespace Laundrypress.App.Views;

/// <summary>
/// Vue provisoire de la caisse.
/// </summary>
public partial class CaisseView : UserControl
{
    public CaisseView()
    {
        InitializeComponent();
        Loaded += (_, _) => Animations.FadeIn(ConteneurPrincipal);
    }
}
