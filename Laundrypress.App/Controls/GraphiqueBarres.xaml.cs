using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using Laundrypress.App.Helpers;
using Laundrypress.App.Models;
using Laundrypress.App.Services;

namespace Laundrypress.App.Controls;

public partial class GraphiqueBarres : UserControl
{
    public static readonly DependencyProperty DonneesProperty=DependencyProperty.Register(nameof(Donnees),typeof(IReadOnlyList<DonneeGraphique>),typeof(GraphiqueBarres),new PropertyMetadata(Array.Empty<DonneeGraphique>(),(d,_)=>((GraphiqueBarres)d).Dessiner(true)));
    private Storyboard? _animation;
    public IReadOnlyList<DonneeGraphique> Donnees {get=>(IReadOnlyList<DonneeGraphique>)GetValue(DonneesProperty);set=>SetValue(DonneesProperty,value);}
    public GraphiqueBarres(){InitializeComponent();}
    private void Charge(object sender,RoutedEventArgs e){App.Theme.ThemeChange+=Theme_Changee;Dessiner(!Animations.Reduites);}
    private void Redimensionne(object sender,SizeChangedEventArgs e)=>Dessiner(false);
    private void Decharge(object sender,RoutedEventArgs e){App.Theme.ThemeChange-=Theme_Changee;_animation?.Stop();_animation=null;}
    private void Theme_Changee(object? sender,ThemeChangeEventArgs e)=>Dispatcher.BeginInvoke(()=>Dessiner(!Animations.Reduites));
    private void Dessiner(bool animer)
    {
        if(Dessin is null||!IsLoaded)return;
        _animation?.Stop();_animation=null;Dessin.Children.Clear();
        var donnees=Donnees??Array.Empty<DonneeGraphique>();
        if(donnees.Count==0){Vide.Visibility=Visibility.Visible;return;} Vide.Visibility=Visibility.Collapsed;
        animer &= !Animations.Reduites;var largeur=Dessin.ActualWidth;var hauteur=Dessin.ActualHeight;if(largeur<80||hauteur<80)return;
        const double gauche=58,droite=12,haut=14,bas=38;
        var w=Math.Max(1,largeur-gauche-droite);var h=Math.Max(1,hauteur-haut-bas);
        var echelle=EchelleHelper.CalculerGraduations(donnees.Max(d=>Math.Max(0,d.Valeur)));
        var couleur=TryFindResource("BrosseAccentSurvolTheme") as Brush??Brushes.DarkOrange;var accent=TryFindResource("BrossePrimaire") as Brush??Brushes.DarkSlateGray;
        var separateur=TryFindResource("BrosseSeparateur") as SolidColorBrush;
        foreach(var graduation in echelle.Graduations)
        {
            var y=haut+h-(double)(graduation/echelle.Maximum)*h;
            var couleurSeparateur=separateur?.Color ?? Colors.Gray;
            var ligne=new Line{X1=gauche,X2=largeur-droite,Y1=y,Y2=y,Stroke=new SolidColorBrush(Color.FromArgb(110,couleurSeparateur.R,couleurSeparateur.G,couleurSeparateur.B)),StrokeThickness=1};Dessin.Children.Add(ligne);
            var texte=new TextBlock{Text=MonnaieHelper.FormatCompact(graduation),Foreground=TryFindResource("BrosseTexteSecondaire") as Brush??Brushes.Gray};texte.SetResourceReference(TextBlock.FontSizeProperty,"TaillePolice12");Canvas.SetLeft(texte,0);Canvas.SetTop(texte,y-8);Dessin.Children.Add(texte);
        }
        var largeBarre=Math.Max(2,w/donnees.Count*.56);var pasEtiquette=Math.Max(1,(int)Math.Ceiling(donnees.Count/10d));_animation=new Storyboard();
        for(var i=0;i<donnees.Count;i++)
        {
            var d=donnees[i];var hauteurBarre=BarresLayout.CalculerHauteurs([d.Valeur],h,echelle.Maximum)[0];var centre=gauche+(i+.5)*w/donnees.Count;var y=haut+h-hauteurBarre;
            if(hauteurBarre>0)
            {
                var barre=new Rectangle{Width=largeBarre,Height=hauteurBarre,RadiusX=4,RadiusY=4,Fill=d.EstAujourdhui?accent:couleur,ToolTip=d.Infobulle,RenderTransformOrigin=new Point(.5,1),RenderTransform=new ScaleTransform(1,animer?0:1)};
                barre.MouseEnter+=(_,_)=>barre.Opacity=.75;barre.MouseLeave+=(_,_)=>barre.Opacity=1;
                Canvas.SetLeft(barre,centre-largeBarre/2);Canvas.SetTop(barre,y);Dessin.Children.Add(barre);
                if(animer){var a=new DoubleAnimation(0,1,TimeSpan.FromMilliseconds(400)){BeginTime=TimeSpan.FromMilliseconds(25*i),EasingFunction=new CubicEase{EasingMode=EasingMode.EaseOut}};Storyboard.SetTarget(a,barre);Storyboard.SetTargetProperty(a,new PropertyPath("(UIElement.RenderTransform).(ScaleTransform.ScaleY)"));_animation.Children.Add(a);}
            }
            if(i%pasEtiquette==0||i==donnees.Count-1){var label=new TextBlock{Text=d.Etiquette,Foreground=TryFindResource("BrosseTexteSecondaire") as Brush??Brushes.Gray,Width=Math.Max(34,w/donnees.Count+8),TextAlignment=TextAlignment.Center};label.SetResourceReference(TextBlock.FontSizeProperty,"TaillePolice12");Canvas.SetLeft(label,centre-label.Width/2);Canvas.SetTop(label,hauteur-bas+4);Dessin.Children.Add(label);}
        }
        if(animer&&_animation.Children.Count>0)_animation.Begin(Dessin,true);
    }
}
