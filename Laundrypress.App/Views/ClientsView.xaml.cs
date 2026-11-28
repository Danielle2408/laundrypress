using System.Windows.Controls;
using Laundrypress.App.Helpers;

namespace Laundrypress.App.Views;

/// <summary>
/// Vue provisoire du répertoire clients.
/// </summary>
public partial class ClientsView : UserControl
{
    public ClientsView()
    {
        InitializeComponent();
        Loaded += (_, _) => Animations.FadeIn(ConteneurPrincipal);
    }
}
