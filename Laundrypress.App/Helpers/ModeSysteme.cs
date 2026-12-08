using Microsoft.Win32;

namespace Laundrypress.App.Helpers;

/// <summary>Convertit la préférence Windows en mode visuel explicite.</summary>
public static class ModeSysteme
{
    private const string CheminRegistre = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

    public static Services.ThemeMode Determiner(int? valeurRegistre) => valeurRegistre switch
    {
        0 => Services.ThemeMode.Sombre,
        1 => Services.ThemeMode.Clair,
        _ => Services.ThemeMode.Clair
    };

    public static int? LireValeurRegistre()
    {
        try
        {
            using var cle = Registry.CurrentUser.OpenSubKey(CheminRegistre, writable: false);
            var valeur = cle?.GetValue("AppsUseLightTheme");
            return valeur is int entier ? entier : null;
        }
        catch
        {
            return null;
        }
    }
}