using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using Microsoft.Win32;
using Laundrypress.App.Helpers;

namespace Laundrypress.App.Services;

public sealed class ThemeChangeEventArgs(ThemeMode modeEffectif) : EventArgs
{
    public ThemeMode ModeEffectif { get; } = modeEffectif;
}

/// <summary>Gère les dictionnaires visuels dans des emplacements fixes pour éviter leur accumulation.</summary>
public sealed class ThemeService : IDisposable
{
    private readonly PreferencesLocales _preferences;
    private ThemeMode _mode = ThemeMode.Clair;
    private ThemeMode _modeEffectifApplique = ThemeMode.Clair;
    private AccentCouleur _accent = AccentCouleur.Orange;
    private TaillePolice _taille = TaillePolice.Normale;
    private bool _animationsReduites;
    private bool _abonneSysteme;
    private readonly Dictionary<Window, FonduActif> _fondusActifs = new();

    private sealed record FonduActif(AdornerLayer Couche, Adorner Adorner, EventHandler Fermeture);

    private sealed class AdornerCaptureTheme : Adorner
    {
        private readonly Image _image;
        private readonly VisualCollection _enfants;

        public AdornerCaptureTheme(UIElement element, BitmapSource capture) : base(element)
        {
            _image = new Image { Source = capture, Stretch = Stretch.Fill, IsHitTestVisible = false };
            _enfants = new VisualCollection(this);
            _enfants.Add(_image);
            IsHitTestVisible = false;
        }

        protected override int VisualChildrenCount => _enfants?.Count ?? 0;
        protected override Visual GetVisualChild(int index) => _enfants![index];
        protected override Size MeasureOverride(Size constraint)
        {
            _image.Measure(constraint);
            return constraint;
        }
        protected override Size ArrangeOverride(Size finalSize)
        {
            _image.Arrange(new Rect(finalSize));
            return finalSize;
        }
    }

    public ThemeService(PreferencesLocales? preferences = null) => _preferences = preferences ?? new PreferencesLocales();
    public event EventHandler<ThemeChangeEventArgs>? ThemeChange;
    public ThemeMode ModeEffectif => _mode == ThemeMode.Systeme ? ModeSysteme.Determiner(ModeSysteme.LireValeurRegistre()) : _mode;
    public bool AnimationsReduites => _animationsReduites;

    public void Initialiser()
    {
        if (Application.Current is { } app) FenetreHelper.Installer(app);
        var choix = _preferences.LireApparence();
        Appliquer(choix.Theme, choix.Accent, choix.TaillePolice, choix.Animations == ReglageAnimations.Reduites);
    }

    public void Appliquer(ThemeMode mode, AccentCouleur accent, TaillePolice taille, bool animationsReduites)
    {
        var modeEffectifAvant = _modeEffectifApplique;
        if (!Enum.IsDefined(mode)) mode = ThemeMode.Clair;
        if (!Enum.IsDefined(accent)) accent = AccentCouleur.Orange;
        if (!Enum.IsDefined(taille)) taille = TaillePolice.Normale;
        var modeEffectifCible = mode == ThemeMode.Systeme ? ModeSysteme.Determiner(ModeSysteme.LireValeurRegistre()) : mode;
        var changementVisuel = modeEffectifCible != _modeEffectifApplique || _accent != accent || _taille != taille;
        var changement = _mode != mode || _accent != accent || _taille != taille || _animationsReduites != animationsReduites;
        _mode = mode; _accent = accent; _taille = taille; _animationsReduites = animationsReduites;
        Animations.Initialiser(animationsReduites);
        if (Application.Current is { } app)
        {
            app.Dispatcher.VerifyAccess();
            var captures = changementVisuel && !Animations.Reduites
                ? CapturerFenêtres(app.Windows.Cast<Window>())
                : new List<(Window Fenetre, UIElement Contenu, AdornerLayer Couche, BitmapSource Capture)>();
            var dictionnaires = app.Resources.MergedDictionaries;
            Remplacer(dictionnaires, 0, mode == ThemeMode.Sombre || mode == ThemeMode.Systeme && ModeEffectif == ThemeMode.Sombre ? "Couleurs.Sombre.xaml" : "Couleurs.Clair.xaml");
            Remplacer(dictionnaires, 1, $"Accent.{accent}.xaml");
            Remplacer(dictionnaires, 2, mode == ThemeMode.Sombre || mode == ThemeMode.Systeme && ModeEffectif == ThemeMode.Sombre ? "Mode.Sombre.xaml" : "Mode.Clair.xaml");
            Remplacer(dictionnaires, 4, taille == TaillePolice.Grande ? "Typographie.Grande.xaml" : "Typographie.Normale.xaml");
            foreach (Window fenetre in app.Windows)
            {
                FenetreHelper.AppliquerBarreTitre(fenetre, ModeEffectif == ThemeMode.Sombre);
                ActualiserPinceauxLies(fenetre);
            }
            foreach (var capture in captures) AppliquerFondu(capture);
        }
        if (mode == ThemeMode.Systeme) AbonnerSysteme(); else DesabonnerSysteme();
        _modeEffectifApplique = ModeEffectif;
        _preferences.EnregistrerApparence(new ApparenceLocale(mode, accent, taille, animationsReduites ? ReglageAnimations.Reduites : ReglageAnimations.Completes));
        if (changement || modeEffectifAvant != ModeEffectif) ThemeChange?.Invoke(this, new ThemeChangeEventArgs(ModeEffectif));
    }

    public void BasculerClairSombre() => Appliquer(ModeEffectif == ThemeMode.Sombre ? ThemeMode.Clair : ThemeMode.Sombre, _accent, _taille, _animationsReduites);

    private List<(Window Fenetre, UIElement Contenu, AdornerLayer Couche, BitmapSource Capture)> CapturerFenêtres(IEnumerable<Window> fenêtres)
    {
        var captures = new List<(Window, UIElement, AdornerLayer, BitmapSource)>();
        foreach (var fenetre in fenêtres)
        {
            // On enlève le fondu précédent avant la capture pour éviter d'empiler des images anciennes.
            RetirerFondu(fenetre);
            if (!fenetre.IsVisible || fenetre.Content is not UIElement contenu) continue;
            contenu.UpdateLayout();
            if (contenu.RenderSize.Width <= 0 || contenu.RenderSize.Height <= 0) continue;
            var couche = AdornerLayer.GetAdornerLayer(contenu);
            if (couche is null) continue;

            var dpi = VisualTreeHelper.GetDpi(contenu);
            var largeur = Math.Max(1, (int)Math.Ceiling(contenu.RenderSize.Width * dpi.DpiScaleX));
            var hauteur = Math.Max(1, (int)Math.Ceiling(contenu.RenderSize.Height * dpi.DpiScaleY));
            var capture = new RenderTargetBitmap(largeur, hauteur, 96 * dpi.DpiScaleX, 96 * dpi.DpiScaleY, PixelFormats.Pbgra32);
            capture.Render(contenu);
            if (capture.CanFreeze) capture.Freeze();
            captures.Add((fenetre, contenu, couche, capture));
        }
        return captures;
    }

    private void AppliquerFondu((Window Fenetre, UIElement Contenu, AdornerLayer Couche, BitmapSource Capture) capture)
    {
        var adorner = new AdornerCaptureTheme(capture.Contenu, capture.Capture);
        capture.Couche.Add(adorner);
        EventHandler fermeture = (_, _) => RetirerFondu(capture.Fenetre);
        _fondusActifs[capture.Fenetre] = new FonduActif(capture.Couche, adorner, fermeture);
        capture.Fenetre.Closed += fermeture;

        // La capture laisse voir l'ancien thème pendant que le nouvel aspect apparaît dessous.
        var animation = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(250))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        animation.Completed += (_, _) => RetirerFondu(capture.Fenetre);
        adorner.BeginAnimation(UIElement.OpacityProperty, animation, HandoffBehavior.SnapshotAndReplace);
    }

    private void RetirerFondu(Window fenetre)
    {
        if (!_fondusActifs.Remove(fenetre, out var fondu)) return;
        fenetre.Closed -= fondu.Fermeture;
        fondu.Adorner.BeginAnimation(UIElement.OpacityProperty, null);
        fondu.Couche.Remove(fondu.Adorner);
    }

    private static void Remplacer(IList<ResourceDictionary> dictionnaires, int index, string fichier)
    {
        var uri = new Uri($"/Laundrypress.App;component/Resources/Themes/{fichier}", UriKind.Relative);
        if (dictionnaires[index].Source?.OriginalString == uri.OriginalString) return;
        dictionnaires[index] = new ResourceDictionary { Source = uri };
    }

    private static void ActualiserPinceauxLies(DependencyObject racine)
    {
        var visites = new HashSet<DependencyObject>();
        var pile = new Stack<DependencyObject>();
        pile.Push(racine);
        while (pile.Count > 0)
        {
            var element = pile.Pop();
            if (!visites.Add(element)) continue;
            var valeurs = element.GetLocalValueEnumerator();
            while (valeurs.MoveNext())
            {
                var propriete = valeurs.Current.Property;
                if (propriete.PropertyType != typeof(Brush) && propriete.PropertyType != typeof(Color)) continue;
                BindingOperations.GetBindingExpressionBase(element, propriete)?.UpdateTarget();
            }
            if (element is Visual or Visual3D)
                for (var i = 0; i < VisualTreeHelper.GetChildrenCount(element); i++) pile.Push(VisualTreeHelper.GetChild(element, i));
            foreach (var enfant in LogicalTreeHelper.GetChildren(element).OfType<DependencyObject>()) pile.Push(enfant);
        }
    }

    private void AbonnerSysteme()
    {
        if (_abonneSysteme) return;
        SystemEvents.UserPreferenceChanged += PreferenceSystemeChangee;
        _abonneSysteme = true;
    }
    private void DesabonnerSysteme()
    {
        if (!_abonneSysteme) return;
        SystemEvents.UserPreferenceChanged -= PreferenceSystemeChangee;
        _abonneSysteme = false;
    }
    private void PreferenceSystemeChangee(object sender, UserPreferenceChangedEventArgs e)
    {
        if (Application.Current is not { } app) return;
        app.Dispatcher.BeginInvoke(() => Appliquer(ThemeMode.Systeme, _accent, _taille, _animationsReduites));
    }
    public void Dispose() => DesabonnerSysteme();
}
