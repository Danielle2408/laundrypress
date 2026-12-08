using System.Windows;

namespace Laundrypress.Tests;

internal static class WpfTestResources
{
    private static readonly object Verrou = new();
    private static readonly string[] Dictionnaires = ["Themes/Couleurs.Clair", "Themes/Accent.Orange", "Themes/Mode.Clair", "Typographie", "Themes/Typographie.Normale", "Icones", "Boutons", "Champs", "Tableaux", "Divers"];

    public static void Initialiser()
    {
        lock (Verrou)
        {
            var application = Application.Current ?? new Application();
            for (var index = 0; index < Dictionnaires.Length; index++)
            {
                var uri = new Uri($"/Laundrypress.App;component/Resources/{Dictionnaires[index]}.xaml", UriKind.Relative);
                var dictionnaires = application.Resources.MergedDictionaries;
                var replacement = new ResourceDictionary { Source = uri };
                if (index < dictionnaires.Count) dictionnaires[index] = replacement;
                else dictionnaires.Add(replacement);
            }
        }
    }

    public static void ConfigurerMode(bool sombre)
    {
        var dictionnaires = Application.Current!.Resources.MergedDictionaries;
        dictionnaires[0] = new ResourceDictionary { Source = new Uri($"/Laundrypress.App;component/Resources/Themes/Couleurs.{(sombre ? "Sombre" : "Clair")}.xaml", UriKind.Relative) };
        dictionnaires[2] = new ResourceDictionary { Source = new Uri($"/Laundrypress.App;component/Resources/Themes/Mode.{(sombre ? "Sombre" : "Clair")}.xaml", UriKind.Relative) };
    }
}
