using System.Windows;
using Laundrypress.App.Helpers;
using Laundrypress.App.Services;
using ThemeMode = Laundrypress.App.Services.ThemeMode;

namespace Laundrypress.App.Views;

public partial class ApparenceWindow : Window
{
    public ApparenceWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => FenetreHelper.AppliquerBarreTitre(this, App.Theme.ModeEffectif == Laundrypress.App.Services.ThemeMode.Sombre);
    }
}
