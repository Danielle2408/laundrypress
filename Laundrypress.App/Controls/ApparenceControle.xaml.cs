using System.Windows;
using System.Windows.Controls;
using Laundrypress.App.Services;
using ThemeMode = Laundrypress.App.Services.ThemeMode;

namespace Laundrypress.App.Controls;

public partial class ApparenceControle : UserControl
{
    private bool _initialisation;
    public ApparenceControle()
    {
        InitializeComponent();
        _initialisation = true;
        var choix = new PreferencesLocales().LireApparence();
        Selectionner(choix);
        _initialisation = false;
    }
    private void Selectionner(ApparenceLocale choix)
    {
        Clair.IsChecked = choix.Theme == ThemeMode.Clair; Sombre.IsChecked = choix.Theme == ThemeMode.Sombre; Systeme.IsChecked = choix.Theme == ThemeMode.Systeme;
        Orange.IsChecked = choix.Accent == AccentCouleur.Orange; Bleu.IsChecked = choix.Accent == AccentCouleur.Bleu; Vert.IsChecked = choix.Accent == AccentCouleur.Vert; Violet.IsChecked = choix.Accent == AccentCouleur.Violet;
        Normale.IsChecked = choix.TaillePolice == TaillePolice.Normale; Grande.IsChecked = choix.TaillePolice == TaillePolice.Grande; ReduireAnimations.IsChecked = choix.Animations == ReglageAnimations.Reduites;
    }
    private void Appliquer()
    {
        if (_initialisation) return;
        var mode = Clair.IsChecked == true ? ThemeMode.Clair : Sombre.IsChecked == true ? ThemeMode.Sombre : ThemeMode.Systeme;
        var accent = Bleu.IsChecked == true ? AccentCouleur.Bleu : Vert.IsChecked == true ? AccentCouleur.Vert : Violet.IsChecked == true ? AccentCouleur.Violet : AccentCouleur.Orange;
        var taille = Grande.IsChecked == true ? TaillePolice.Grande : TaillePolice.Normale;
        App.Theme.Appliquer(mode, accent, taille, ReduireAnimations.IsChecked == true);
    }
    private void Theme_Checked(object sender, RoutedEventArgs e) => Appliquer();
    private void Accent_Checked(object sender, RoutedEventArgs e) => Appliquer();
    private void Taille_Checked(object sender, RoutedEventArgs e) => Appliquer();
    private void Options_Checked(object sender, RoutedEventArgs e) => Appliquer();
    private void Reinitialiser_Click(object sender, RoutedEventArgs e)
    {
        _initialisation = true;
        Selectionner(new ApparenceLocale());
        _initialisation = false;
        App.Theme.Appliquer(ThemeMode.Clair, AccentCouleur.Orange, TaillePolice.Normale, false);
    }
}
