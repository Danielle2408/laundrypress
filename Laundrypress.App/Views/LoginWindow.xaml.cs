using System.Windows;
using System.Windows.Input;
using Laundrypress.App.Helpers;
using Laundrypress.App.ViewModels;

namespace Laundrypress.App.Views;

/// <summary>
/// Fenêtre d'authentification utilisateur sans chrome Windows.
/// </summary>
public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();

        var viewModel = new LoginViewModel
        {
            ObtenirFenetreParente = () => this
        };
        viewModel.FermerAvecResultat += resultat => DialogResult = resultat;
        DataContext = viewModel;

        Loaded += (_, _) =>
        {
            Animations.FadeIn(CarteConnexion, 300);
            ChampIdentifiant.DonnerFocus();
        };
    }

    private void Fenetre_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            DialogResult = false;
            e.Handled = true;
        }
    }

    private void CarteConnexion_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left && e.ButtonState == MouseButtonState.Pressed)
            DragMove();
    }
}
