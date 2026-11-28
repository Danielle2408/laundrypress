using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Laundrypress.App.Helpers;
using Laundrypress.App.Models;

namespace Laundrypress.App.Controls;

/// <summary>
/// Pastille arrondie affichant le libellé français d'un statut et sa couleur,
/// complétée par un badge rouge "En retard" lorsque EstEnRetard est vrai.
/// </summary>
public partial class BadgeStatut : UserControl
{
    public static readonly DependencyProperty StatutProperty =
        DependencyProperty.Register(
            nameof(Statut),
            typeof(StatutCommande),
            typeof(BadgeStatut),
            new PropertyMetadata(StatutCommande.Recu, OnProprieteChangee));

    public static readonly DependencyProperty EstEnRetardProperty =
        DependencyProperty.Register(
            nameof(EstEnRetard),
            typeof(bool),
            typeof(BadgeStatut),
            new PropertyMetadata(false, OnProprieteChangee));

    public BadgeStatut()
    {
        InitializeComponent();
        MettreAJourVisuel();
    }

    public StatutCommande Statut
    {
        get => (StatutCommande)GetValue(StatutProperty);
        set => SetValue(StatutProperty, value);
    }

    public bool EstEnRetard
    {
        get => (bool)GetValue(EstEnRetardProperty);
        set => SetValue(EstEnRetardProperty, value);
    }

    private static void OnProprieteChangee(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is BadgeStatut badge)
            badge.MettreAJourVisuel();
    }

    private void MettreAJourVisuel()
    {
        var hex = CouleursStatut.PourStatut(Statut);
        var couleur = (Color)ColorConverter.ConvertFromString(hex);

        PastilleStatut.Background = new SolidColorBrush(Color.FromArgb(28, couleur.R, couleur.G, couleur.B));
        PastilleStatut.BorderBrush = new SolidColorBrush(Color.FromArgb(95, couleur.R, couleur.G, couleur.B));
        PointCouleur.Fill = new SolidColorBrush(couleur);
        TexteStatut.Text = Statut.Libelle();

        PastilleRetard.Visibility = EstEnRetard ? Visibility.Visible : Visibility.Collapsed;
    }
}
