using System.Windows.Controls;
using Laundrypress.App.Helpers;

namespace Laundrypress.App.Views;

/// <summary>
/// Vue provisoire du retrait et paiement.
/// </summary>
public partial class RetraitView : UserControl
{
    public string? NumeroTicketInitial { get; }

    public RetraitView()
    {
        InitializeComponent();
        NumeroTicketInitial = ParametreNavigation.Consommer<string>();
        Loaded += (_, _) => Animations.FadeIn(ConteneurPrincipal);
    }
}
