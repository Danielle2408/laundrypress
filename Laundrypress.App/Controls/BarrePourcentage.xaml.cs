using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Laundrypress.App.Helpers;

namespace Laundrypress.App.Controls;

public partial class BarrePourcentage : UserControl
{
    public static readonly DependencyProperty FractionProperty = DependencyProperty.Register(
        nameof(Fraction), typeof(double), typeof(BarrePourcentage), new PropertyMetadata(0d, FractionChangee, BornerFraction));
    public static readonly DependencyProperty PinceauProperty = DependencyProperty.Register(
        nameof(Pinceau), typeof(Brush), typeof(BarrePourcentage), new PropertyMetadata(null));

    public BarrePourcentage()
    {
        InitializeComponent();
        Loaded += Controle_Loaded;
        Unloaded += Controle_Unloaded;
        ActualiserPinceau();
    }
    public double Fraction { get => (double)GetValue(FractionProperty); set => SetValue(FractionProperty, value); }
    public Brush? Pinceau { get => (Brush?)GetValue(PinceauProperty); set => SetValue(PinceauProperty, value); }

    private static object BornerFraction(DependencyObject d, object valeur) =>
        valeur is double fraction && double.IsFinite(fraction) ? Math.Clamp(fraction, 0d, 1d) : 0d;

    private static void FractionChangee(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is BarrePourcentage barre && barre.IsLoaded) barre.AnimerVers((double)e.NewValue);
    }

    private void Controle_Loaded(object sender, RoutedEventArgs e)
    {
        App.Theme.ThemeChange += Theme_Changee;
        ActualiserPinceau();
        Echelle.ScaleX = 0d;
        AnimerVers(Fraction);
    }

    private void Controle_Unloaded(object sender, RoutedEventArgs e)
    {
        App.Theme.ThemeChange -= Theme_Changee;
        Echelle.BeginAnimation(ScaleTransform.ScaleXProperty, null);
        Echelle.ScaleX = Fraction;
    }

    private void Theme_Changee(object? sender, Laundrypress.App.Services.ThemeChangeEventArgs e) => Dispatcher.BeginInvoke(ActualiserPinceau);
    private void ActualiserPinceau() => Pinceau = Application.Current?.TryFindResource("BrosseAccentSurvolTheme") as Brush ?? Brushes.DarkOrange;

    private void AnimerVers(double cible)
    {
        if (Animations.Reduites) { Echelle.BeginAnimation(ScaleTransform.ScaleXProperty, null); Echelle.ScaleX = cible; return; }
        var depart = Echelle.ScaleX;
        var animation = new DoubleAnimation(depart, cible, TimeSpan.FromMilliseconds(400))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        animation.Completed += (_, _) => { Echelle.BeginAnimation(ScaleTransform.ScaleXProperty, null); Echelle.ScaleX = cible; };
        Echelle.BeginAnimation(ScaleTransform.ScaleXProperty, animation, HandoffBehavior.SnapshotAndReplace);
    }
}
