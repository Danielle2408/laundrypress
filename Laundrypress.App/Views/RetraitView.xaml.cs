using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Laundrypress.App.Helpers;
using Laundrypress.App.ViewModels;

namespace Laundrypress.App.Views;

public partial class RetraitView : UserControl
{
    private readonly RetraitViewModel _viewModel;
    public RetraitView()
    {
        InitializeComponent();
        _viewModel = new RetraitViewModel(ParametreNavigation.Consommer<string>());
        DataContext = _viewModel;
        _viewModel.PropertyChanged += ViewModel_PropertyChanged;
        Loaded += Vue_Loaded;
        Unloaded += (_, _) => _viewModel.PropertyChanged -= ViewModel_PropertyChanged;
        SizeChanged += Vue_SizeChanged;
    }

    private void Vue_Loaded(object sender, RoutedEventArgs e)
    {
        Animations.FadeIn(ConteneurPrincipal);
        if (string.IsNullOrWhiteSpace(_viewModel.Ticket)) FocaliserTicket();
        AdapterDisposition();
    }

    private void Vue_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        _viewModel.RechercherCommand.Execute(null);
        e.Handled = true;
    }

    private void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(RetraitViewModel.RevisionFocus)) FocaliserTicket();
        if (e.PropertyName == nameof(RetraitViewModel.ACommande) && _viewModel.ACommande) Animations.SlideIn(CarteCommande, 18, 300);
        if (e.PropertyName == nameof(RetraitViewModel.SuccesRetrait) && _viewModel.SuccesRetrait)
        {
            if (Animations.Reduites)
            {
                PointsGagnes.BeginAnimation(OpacityProperty, null);
                PointsGagnes.Opacity = .35;
                PointsGagnes.RenderTransform = new System.Windows.Media.TranslateTransform(0, -8);
                return;
            }
            PointsGagnes.Opacity = 0;
            var translation = new System.Windows.Media.TranslateTransform(0, 18);
            PointsGagnes.RenderTransform = translation;
            var monter = new System.Windows.Media.Animation.DoubleAnimation(18, -8, TimeSpan.FromMilliseconds(500))
                { EasingFunction = new System.Windows.Media.Animation.CubicEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut } };
            translation.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, monter);
            var apparaitre = new System.Windows.Media.Animation.DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(230));
            apparaitre.Completed += (_, _) => PointsGagnes.BeginAnimation(OpacityProperty,
                new System.Windows.Media.Animation.DoubleAnimation(1, .35, TimeSpan.FromMilliseconds(300)));
            PointsGagnes.BeginAnimation(OpacityProperty, apparaitre);
        }
        if (e.PropertyName == nameof(RetraitViewModel.ResteTexte))
        {
            if (Animations.Reduites) { TexteReste.BeginAnimation(UIElement.RenderTransformProperty, null); TexteReste.RenderTransform = System.Windows.Media.Transform.Identity; return; }
            TexteReste.RenderTransformOrigin = new Point(.5, .5);
            var zoom = new System.Windows.Media.ScaleTransform();
            TexteReste.RenderTransform = zoom;
            var animation = new System.Windows.Media.Animation.DoubleAnimation(1, 1.04, TimeSpan.FromMilliseconds(220)) { AutoReverse = true };
            zoom.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty, animation);
            zoom.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, animation);
        }
    }

    private void Vue_SizeChanged(object sender, SizeChangedEventArgs e) => AdapterDisposition();
    private void AdapterDisposition()
    {
        if (Zones is null || ZonePaiement is null) return;
        var empile = ActualWidth < 1000;
        Grid.SetColumnSpan(CarteResultat, empile ? 3 : 1);
        Grid.SetColumn(ZonePaiement, empile ? 0 : 2);
        Grid.SetColumnSpan(ZonePaiement, empile ? 3 : 1);
        Grid.SetRow(ZonePaiement, empile ? 1 : 0);
        Zones.RowDefinitions[1].Height = empile ? GridLength.Auto : new GridLength(0);
        if (empile) ZonePaiement.Margin = new Thickness(0, 16, 0, 0);
        else ZonePaiement.Margin = new Thickness(0);
    }

    private void FocaliserTicket()
    {
        ChampTicket.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Input, () =>
        {
            ChampTicket.DonnerFocus();
        });
    }
}
