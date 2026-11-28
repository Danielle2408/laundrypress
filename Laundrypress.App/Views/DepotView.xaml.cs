using System.Windows.Controls;
using Laundrypress.App.Helpers;

namespace Laundrypress.App.Views;

/// <summary>
/// Vue provisoire de création d'un nouveau dépôt.
/// </summary>
public partial class DepotView : UserControl
{
    public object? ParametreInitial { get; }

    public DepotView()
    {
        InitializeComponent();
        ParametreInitial = ParametreNavigation.Consommer<object>();
        Loaded += (_, _) => Animations.FadeIn(ConteneurPrincipal);
    }
}
