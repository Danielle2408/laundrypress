using System.Windows.Controls;
using Laundrypress.App.Helpers;

namespace Laundrypress.App.Views;

/// <summary>
/// Vue provisoire de gestion des utilisateurs.
/// </summary>
public partial class UtilisateursView : UserControl
{
    public UtilisateursView()
    {
        InitializeComponent();
        Loaded += (_, _) => Animations.FadeIn(ConteneurPrincipal);
    }
}
