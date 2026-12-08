using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Laundrypress.App.Helpers;
using Laundrypress.App.Services;

namespace Laundrypress.Tests;

[Collection("EtatStatique")]
public sealed class ThemeServiceTests
{
    [Fact]
    public void AlternancesGardentLesDictionnairesStablesEtActualisentLesRessourcesDynamiques()
    {
        var resultat = ThreadSta.ExecuterEnStaSynchrone(() =>
        {
            WpfTestResources.Initialiser();
            var preferences = new PreferencesLocales(CheminTemporaire());
            using var theme = new ThemeService(preferences);
            var application = Application.Current!;
            var nombreDictionnaires = application.Resources.MergedDictionaries.Count;
            var bordure = new Border();
            bordure.SetResourceReference(Border.BackgroundProperty, "BrosseFondApp");
            // Le rattachement à une fenêtre permet de vérifier la mise à jour comme dans l'interface réelle.
            var fenetre = new Window { Content = bordure, Width = 40, Height = 40, ShowInTaskbar = false, WindowStyle = WindowStyle.None };
            fenetre.Show();
            var changements = 0;
            theme.ThemeChange += (_, _) => changements++;

            theme.Appliquer(Laundrypress.App.Services.ThemeMode.Sombre, AccentCouleur.Orange, TaillePolice.Normale, false);
            bordure.UpdateLayout();
            var sombre = ((SolidColorBrush)bordure.Background).Color;
            theme.Appliquer(Laundrypress.App.Services.ThemeMode.Sombre, AccentCouleur.Orange, TaillePolice.Normale, false);
            for (var i = 0; i < 50; i++)
                theme.Appliquer(i % 2 == 0 ? Laundrypress.App.Services.ThemeMode.Clair : Laundrypress.App.Services.ThemeMode.Sombre, AccentCouleur.Orange, TaillePolice.Normale, false);
            theme.Appliquer(Laundrypress.App.Services.ThemeMode.Clair, AccentCouleur.Orange, TaillePolice.Grande, false);
            bordure.UpdateLayout();
            var clair = ((SolidColorBrush)bordure.Background).Color;
            var grande = (double)application.FindResource("TaillePolice12");
            var stable = application.Resources.MergedDictionaries.Count == nombreDictionnaires;
            theme.Appliquer(Laundrypress.App.Services.ThemeMode.Clair, AccentCouleur.Orange, TaillePolice.Normale, false);
            fenetre.Close();
            return (sombre, clair, grande, stable, changements);
        });

        Assert.Equal(Color.FromRgb(0x11, 0x18, 0x27), resultat.sombre);
        Assert.NotEqual(resultat.sombre, resultat.clair);
        Assert.True(resultat.grande >= 12);
        Assert.Equal(14d, resultat.grande);
        Assert.True(resultat.stable);
        Assert.Equal(53, resultat.changements);
    }

    [Fact]
    public void AnimationsReduitesAffichentImmediatementLeCompteur()
    {
        var valeur = ThreadSta.ExecuterEnStaSynchrone(() =>
        {
            WpfTestResources.Initialiser();
            Animations.Initialiser(true);
            var compteur = new Laundrypress.App.Controls.CompteurAnime { Valeur = 1234m, Mode = Laundrypress.App.Controls.ModeCompteur.Entier };
            compteur.Measure(new Size(300, 60));
            compteur.UpdateLayout();
            var texte = ((TextBlock)compteur.Content).Text;
            Animations.Initialiser(false);
            return texte;
        });
        Assert.Contains("1", valeur);
        Assert.Contains("234", valeur);
    }

    private static string CheminTemporaire() => Path.Combine(Path.GetTempPath(), "Laundrypress-tests", Guid.NewGuid().ToString("N"), "preferences.json");
}
