using System.Runtime.InteropServices;
using System.Windows;

namespace Laundrypress.App.Helpers;

public static class FenetreHelper
{
    private static bool _initialise;
    private const int AttributModeSombre = 20;
    private const int AttributModeSombreAncien = 19;
    [DllImport("dwmapi.dll", EntryPoint = "DwmSetWindowAttribute")]
    private static extern int DefinirAttribut(IntPtr fenetre, int attribut, ref int valeur, int taille);

    public static void AppliquerBarreTitre(Window fenetre, bool sombre)
    {
        try
        {
            var valeur = sombre ? 1 : 0;
            if (DefinirAttribut(new System.Windows.Interop.WindowInteropHelper(fenetre).Handle, AttributModeSombre, ref valeur, sizeof(int)) != 0)
                DefinirAttribut(new System.Windows.Interop.WindowInteropHelper(fenetre).Handle, AttributModeSombreAncien, ref valeur, sizeof(int));
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException or ExternalException or InvalidOperationException) { }
    }

    public static void Installer(Application application)
    {
        if (_initialise) return;
        _initialise = true;
        EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent, new RoutedEventHandler((source, _) =>
        {
            if (source is Window fenetre) AppliquerBarreTitre(fenetre, App.Theme.ModeEffectif == Laundrypress.App.Services.ThemeMode.Sombre);
        }));
    }
}
