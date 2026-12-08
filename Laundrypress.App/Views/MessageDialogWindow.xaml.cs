using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Laundrypress.App.Helpers;
using Laundrypress.App.Services;
using ThemeMode = Laundrypress.App.Services.ThemeMode;

namespace Laundrypress.App.Views;

/// <summary>
/// Type visuel d'une boîte de dialogue personnalisée.
/// </summary>
public enum TypeMessageDialog
{
    Info,
    Erreur,
    Confirmation
}

/// <summary>
/// Fenêtre de dialogue modale personnalisée remplaçant MessageBox.
/// Sans chrome Windows, avec apparition en fondu de 200 ms.
/// </summary>
public partial class MessageDialogWindow : Window
{
    private readonly TypeMessageDialog _typeMessage;
    public MessageDialogWindow(
        TypeMessageDialog type,
        string message,
        string titre,
        string texteOui = "OK",
        string? texteNon = null)
    {
        InitializeComponent();
        _typeMessage = type;

        TexteTitre.Text = titre;
        TexteMessage.Text = message;
        BoutonOui.Content = texteOui;

        if (string.IsNullOrWhiteSpace(texteNon))
        {
            BoutonNon.Visibility = Visibility.Collapsed;
            BoutonOui.IsCancel = true;
        }
        else
        {
            BoutonNon.Content = texteNon;
            BoutonNon.Visibility = Visibility.Visible;
        }

        ConfigurerApparenceType(type);

        Loaded += (_, _) => { App.Theme.ThemeChange += Theme_Changee; FenetreHelper.AppliquerBarreTitre(this, App.Theme.ModeEffectif == Laundrypress.App.Services.ThemeMode.Sombre); Animations.FadeIn(CarteDialogue, 200); };
        Closed += (_, _) => App.Theme.ThemeChange -= Theme_Changee;
    }

    private void Theme_Changee(object? sender, ThemeChangeEventArgs e) => Dispatcher.BeginInvoke(() => ConfigurerApparenceType(_typeMessage));

    private void ConfigurerApparenceType(TypeMessageDialog type)
    {
        switch (type)
        {
            case TypeMessageDialog.Erreur:
                PastilleIcone.Background = TryFindResource("BrosseDangerClair") as Brush;
                IconeDialogue.Stroke = TryFindResource("BrosseDanger") as Brush;
                IconeDialogue.Data = TryFindResource("IconeErreur") as Geometry;
                BoutonOui.Style = TryFindResource("BoutonDanger") as Style;
                break;

            case TypeMessageDialog.Confirmation:
                PastilleIcone.Background = TryFindResource("BrossePrimaireClair") as Brush;
                IconeDialogue.Stroke = TryFindResource("BrossePrimaire") as Brush;
                IconeDialogue.Data = TryFindResource("IconeInfo") as Geometry;
                break;

            default:
                PastilleIcone.Background = TryFindResource("BrosseInfoClair") as Brush;
                IconeDialogue.Stroke = TryFindResource("BrosseInfo") as Brush;
                IconeDialogue.Data = TryFindResource("IconeInfo") as Geometry;
                break;
        }
    }

    private void BoutonOui_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
    }

    private void BoutonNon_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void Fenetre_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            DialogResult = false;
            e.Handled = true;
        }
    }

    private void CarteDialogue_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
            DragMove();
    }
}
