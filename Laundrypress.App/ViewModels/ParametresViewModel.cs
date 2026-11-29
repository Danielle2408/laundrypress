using System.Globalization;
using System.Windows;
using Microsoft.Win32;
using Laundrypress.App.Data;
using Laundrypress.App.Helpers;
using Laundrypress.App.Models;
using Laundrypress.App.Services;
using Laundrypress.App.Views;

namespace Laundrypress.App.ViewModels;

/// <summary>
/// ViewModel de l'écran Paramètres (M12).
/// Gère les quatre cartes : identité, règles, serveur et sauvegarde.
/// </summary>
public class ParametresViewModel : ViewModelBase
{
    private readonly IParametresService _parametresService;
    private readonly AuthService _auth;
    private readonly ConfigService _configService;
    private readonly DbConnectionFactory _fabrique;
    private readonly SauvegardeService _sauvegardeService;

    // --- Carte identité ---
    private string _nomPressing = string.Empty;
    private string _adresse = string.Empty;
    private string _telephone = string.Empty;
    private string _devise = string.Empty;
    private string _erreurNomPressing = string.Empty;
    private string _erreurAdresse = string.Empty;
    private string _erreurTelephone = string.Empty;
    private string _erreurDevise = string.Empty;

    // --- Carte règles ---
    private string _delaiStandardTexte = string.Empty;
    private string _delaiUrgenceTexte = string.Empty;
    private string _supplementUrgenceTexte = string.Empty;
    private string _seuilPointsTexte = string.Empty;
    private string _remiseFideliteTexte = string.Empty;
    private string _joursAbandonTexte = string.Empty;
    private string _erreurDelaiStandard = string.Empty;
    private string _erreurDelaiUrgence = string.Empty;
    private string _erreurSupplementUrgence = string.Empty;
    private string _erreurSeuilPoints = string.Empty;
    private string _erreurRemiseFidelite = string.Empty;
    private string _erreurJoursAbandon = string.Empty;

    // --- Carte serveur ---
    private string _hoteAffiche = string.Empty;
    private string _portAffiche = string.Empty;
    private string _baseAffichee = string.Empty;
    private bool _serveurConnecte;
    private bool _testServeurEnCours;
    private string _statutServeur = "Vérification…";

    // --- Carte sauvegarde et états d'attente ---
    private bool _sauvegardeEnCours;
    private bool _enregistrementIdentiteEnCours;
    private bool _enregistrementReglesEnCours;

    public ParametresViewModel()
        : this(App.Parametres, App.Auth, App.Config, App.Connexions)
    {
    }

    public ParametresViewModel(
        IParametresService parametresService,
        AuthService auth,
        ConfigService configService,
        DbConnectionFactory fabrique)
    {
        _parametresService = parametresService ?? throw new ArgumentNullException(nameof(parametresService));
        _auth = auth ?? throw new ArgumentNullException(nameof(auth));
        _configService = configService ?? throw new ArgumentNullException(nameof(configService));
        _fabrique = fabrique ?? throw new ArgumentNullException(nameof(fabrique));
        _sauvegardeService = new SauvegardeService(_configService);

        EnregistrerIdentiteCommand = new RelayCommand(() => _ = EnregistrerIdentiteAsync(), () => !EnregistrementIdentiteEnCours);
        AnnulerIdentiteCommand = new RelayCommand(ChargerIdentite, () => !EnregistrementIdentiteEnCours);
        EnregistrerReglesCommand = new RelayCommand(() => _ = EnregistrerReglesAsync(), () => !EnregistrementReglesEnCours);
        AnnulerReglesCommand = new RelayCommand(ChargerRegles, () => !EnregistrementReglesEnCours);
        TesterConnexionCommand = new RelayCommand(() => _ = TesterConnexionAsync(), () => !TestServeurEnCours);
        ConfigurerServeurCommand = new RelayCommand(ConfigurerServeur, () => !TestServeurEnCours);
        SauvegarderCommand = new RelayCommand(() => _ = SauvegarderAsync(), () => !SauvegardeEnCours);
        OuvrirGalerieCommand = new RelayCommand(OuvrirGalerie);

        ChargerIdentite();
        ChargerRegles();
        ChargerInfoServeur();
    }

    // ==================== COMMANDES ====================

    public RelayCommand EnregistrerIdentiteCommand { get; }
    public RelayCommand AnnulerIdentiteCommand { get; }
    public RelayCommand EnregistrerReglesCommand { get; }
    public RelayCommand AnnulerReglesCommand { get; }
    public RelayCommand TesterConnexionCommand { get; }
    public RelayCommand ConfigurerServeurCommand { get; }
    public RelayCommand SauvegarderCommand { get; }
    public RelayCommand OuvrirGalerieCommand { get; }

    // ==================== PROPRIÉTÉS IDENTITÉ ====================

    public string NomPressing
    {
        get => _nomPressing;
        set { if (SetProperty(ref _nomPressing, value)) ErreurNomPressing = string.Empty; }
    }

    public string Adresse
    {
        get => _adresse;
        set { if (SetProperty(ref _adresse, value)) ErreurAdresse = string.Empty; }
    }

    public string Telephone
    {
        get => _telephone;
        set { if (SetProperty(ref _telephone, value)) ErreurTelephone = string.Empty; }
    }

    public string Devise
    {
        get => _devise;
        set { if (SetProperty(ref _devise, value)) ErreurDevise = string.Empty; }
    }

    public string ErreurNomPressing { get => _erreurNomPressing; set => SetProperty(ref _erreurNomPressing, value); }
    public string ErreurAdresse { get => _erreurAdresse; set => SetProperty(ref _erreurAdresse, value); }
    public string ErreurTelephone { get => _erreurTelephone; set => SetProperty(ref _erreurTelephone, value); }
    public string ErreurDevise { get => _erreurDevise; set => SetProperty(ref _erreurDevise, value); }

    // ==================== PROPRIÉTÉS RÈGLES ====================

    public string DelaiStandardTexte
    {
        get => _delaiStandardTexte;
        set { if (SetProperty(ref _delaiStandardTexte, value)) ErreurDelaiStandard = string.Empty; }
    }

    public string DelaiUrgenceTexte
    {
        get => _delaiUrgenceTexte;
        set { if (SetProperty(ref _delaiUrgenceTexte, value)) ErreurDelaiUrgence = string.Empty; }
    }

    public string SupplementUrgenceTexte
    {
        get => _supplementUrgenceTexte;
        set { if (SetProperty(ref _supplementUrgenceTexte, value)) ErreurSupplementUrgence = string.Empty; }
    }

    public string SeuilPointsTexte
    {
        get => _seuilPointsTexte;
        set { if (SetProperty(ref _seuilPointsTexte, value)) ErreurSeuilPoints = string.Empty; }
    }

    public string RemiseFideliteTexte
    {
        get => _remiseFideliteTexte;
        set { if (SetProperty(ref _remiseFideliteTexte, value)) ErreurRemiseFidelite = string.Empty; }
    }

    public string JoursAbandonTexte
    {
        get => _joursAbandonTexte;
        set { if (SetProperty(ref _joursAbandonTexte, value)) ErreurJoursAbandon = string.Empty; }
    }

    public string ErreurDelaiStandard { get => _erreurDelaiStandard; set => SetProperty(ref _erreurDelaiStandard, value); }
    public string ErreurDelaiUrgence { get => _erreurDelaiUrgence; set => SetProperty(ref _erreurDelaiUrgence, value); }
    public string ErreurSupplementUrgence { get => _erreurSupplementUrgence; set => SetProperty(ref _erreurSupplementUrgence, value); }
    public string ErreurSeuilPoints { get => _erreurSeuilPoints; set => SetProperty(ref _erreurSeuilPoints, value); }
    public string ErreurRemiseFidelite { get => _erreurRemiseFidelite; set => SetProperty(ref _erreurRemiseFidelite, value); }
    public string ErreurJoursAbandon { get => _erreurJoursAbandon; set => SetProperty(ref _erreurJoursAbandon, value); }

    // ==================== PROPRIÉTÉS SERVEUR ====================

    public string HoteAffiche { get => _hoteAffiche; set => SetProperty(ref _hoteAffiche, value); }
    public string PortAffiche { get => _portAffiche; set => SetProperty(ref _portAffiche, value); }
    public string BaseAffichee { get => _baseAffichee; set => SetProperty(ref _baseAffichee, value); }

    public bool ServeurConnecte
    {
        get => _serveurConnecte;
        set => SetProperty(ref _serveurConnecte, value);
    }

    public bool TestServeurEnCours
    {
        get => _testServeurEnCours;
        set
        {
            if (SetProperty(ref _testServeurEnCours, value))
            {
                TesterConnexionCommand.RaiseCanExecuteChanged();
                ConfigurerServeurCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string StatutServeur { get => _statutServeur; set => SetProperty(ref _statutServeur, value); }

    // ==================== PROPRIÉTÉS ÉTATS ====================

    public bool SauvegardeEnCours
    {
        get => _sauvegardeEnCours;
        set
        {
            if (SetProperty(ref _sauvegardeEnCours, value))
                SauvegarderCommand.RaiseCanExecuteChanged();
        }
    }

    public bool EnregistrementIdentiteEnCours
    {
        get => _enregistrementIdentiteEnCours;
        set
        {
            if (SetProperty(ref _enregistrementIdentiteEnCours, value))
            {
                EnregistrerIdentiteCommand.RaiseCanExecuteChanged();
                AnnulerIdentiteCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public bool EnregistrementReglesEnCours
    {
        get => _enregistrementReglesEnCours;
        set
        {
            if (SetProperty(ref _enregistrementReglesEnCours, value))
            {
                EnregistrerReglesCommand.RaiseCanExecuteChanged();
                AnnulerReglesCommand.RaiseCanExecuteChanged();
            }
        }
    }

    // ==================== CHARGEMENT PAR CARTE ====================

    private void ChargerIdentite()
    {
        var c = _parametresService.Courants;
        NomPressing = c.NomPressing;
        Adresse = c.Adresse;
        Telephone = c.Telephone;
        Devise = c.Devise;
        EffacerErreursIdentite();
    }

    private void ChargerRegles()
    {
        var c = _parametresService.Courants;
        DelaiStandardTexte = c.DelaiStandardJours.ToString(CultureInfo.InvariantCulture);
        DelaiUrgenceTexte = c.DelaiUrgenceJours.ToString(CultureInfo.InvariantCulture);
        SupplementUrgenceTexte = c.SupplementUrgencePourcent.ToString(CultureInfo.InvariantCulture);
        SeuilPointsTexte = c.SeuilPointsRemise.ToString(CultureInfo.InvariantCulture);
        RemiseFideliteTexte = c.RemiseFidelitePourcent.ToString(CultureInfo.InvariantCulture);
        JoursAbandonTexte = c.JoursAbandon.ToString(CultureInfo.InvariantCulture);
        EffacerErreursRegles();
    }

    private void EffacerErreursIdentite()
    {
        ErreurNomPressing = string.Empty;
        ErreurAdresse = string.Empty;
        ErreurTelephone = string.Empty;
        ErreurDevise = string.Empty;
    }

    private void EffacerErreursRegles()
    {
        ErreurDelaiStandard = string.Empty;
        ErreurDelaiUrgence = string.Empty;
        ErreurSupplementUrgence = string.Empty;
        ErreurSeuilPoints = string.Empty;
        ErreurRemiseFidelite = string.Empty;
        ErreurJoursAbandon = string.Empty;
    }

    // ==================== ENREGISTREMENT IDENTITÉ ====================

    private async Task EnregistrerIdentiteAsync()
    {
        if (!_auth.PeutAcceder(Ecrans.Parametres))
        {
            NotificationService.Erreur("Accès refusé");
            return;
        }

        // Chaque carte ne modifie que ses propres propriétés sur la base enregistrée
        var candidats = _parametresService.Courants.Copier();
        candidats.NomPressing = NomPressing ?? string.Empty;
        candidats.Adresse = Adresse ?? string.Empty;
        candidats.Telephone = Telephone ?? string.Empty;
        candidats.Devise = Devise ?? string.Empty;

        var erreurs = candidats.Valider();
        EffacerErreursIdentite();

        ErreurNomPressing = erreurs.GetValueOrDefault(nameof(ParametresPressing.NomPressing), string.Empty);
        ErreurAdresse = erreurs.GetValueOrDefault(nameof(ParametresPressing.Adresse), string.Empty);
        ErreurTelephone = erreurs.GetValueOrDefault(nameof(ParametresPressing.Telephone), string.Empty);
        ErreurDevise = erreurs.GetValueOrDefault(nameof(ParametresPressing.Devise), string.Empty);

        if (!string.IsNullOrEmpty(ErreurNomPressing) ||
            !string.IsNullOrEmpty(ErreurAdresse) ||
            !string.IsNullOrEmpty(ErreurTelephone) ||
            !string.IsNullOrEmpty(ErreurDevise))
        {
            return;
        }

        EnregistrementIdentiteEnCours = true;
        try
        {
            var resultat = await _parametresService.EnregistrerAsync(candidats);
            if (resultat.Succes)
            {
                ChargerIdentite();
                NotificationService.Succes("Paramètres enregistrés");
            }
            else
            {
                NotificationService.Erreur(resultat.Message);
            }
        }
        finally
        {
            EnregistrementIdentiteEnCours = false;
        }
    }

    // ==================== ENREGISTREMENT RÈGLES ====================

    private static bool EssayerLireEntier(string? texte, out int valeur, out string messageErreur)
    {
        if (int.TryParse(texte?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out valeur))
        {
            messageErreur = string.Empty;
            return true;
        }

        valeur = 0;
        messageErreur = "Saisissez un nombre entier valide.";
        return false;
    }

    private async Task EnregistrerReglesAsync()
    {
        if (!_auth.PeutAcceder(Ecrans.Parametres))
        {
            NotificationService.Erreur("Accès refusé");
            return;
        }

        EffacerErreursRegles();

        var candidats = _parametresService.Courants.Copier();
        var erreurParsing = false;

        var standardOk = EssayerLireEntier(DelaiStandardTexte, out var delaiStandard, out var errStandard);
        if (standardOk) candidats.DelaiStandardJours = delaiStandard; else { ErreurDelaiStandard = errStandard; erreurParsing = true; }

        if (EssayerLireEntier(DelaiUrgenceTexte, out var delaiUrgence, out var errUrgence))
            candidats.DelaiUrgenceJours = delaiUrgence;
        else { ErreurDelaiUrgence = errUrgence; erreurParsing = true; }

        if (EssayerLireEntier(SupplementUrgenceTexte, out var supplement, out var errSupplement))
            candidats.SupplementUrgencePourcent = supplement;
        else { ErreurSupplementUrgence = errSupplement; erreurParsing = true; }

        if (EssayerLireEntier(SeuilPointsTexte, out var seuil, out var errSeuil))
            candidats.SeuilPointsRemise = seuil;
        else { ErreurSeuilPoints = errSeuil; erreurParsing = true; }

        if (EssayerLireEntier(RemiseFideliteTexte, out var remise, out var errRemise))
            candidats.RemiseFidelitePourcent = remise;
        else { ErreurRemiseFidelite = errRemise; erreurParsing = true; }

        if (EssayerLireEntier(JoursAbandonTexte, out var abandon, out var errAbandon))
            candidats.JoursAbandon = abandon;
        else { ErreurJoursAbandon = errAbandon; erreurParsing = true; }

        var erreurs = candidats.Valider();

        if (string.IsNullOrEmpty(ErreurDelaiStandard))
            ErreurDelaiStandard = erreurs.GetValueOrDefault(nameof(ParametresPressing.DelaiStandardJours), string.Empty);

        // On n'affiche pas d'erreur comparative sur le délai d'urgence si le standard est illisible
        if (string.IsNullOrEmpty(ErreurDelaiUrgence) && standardOk)
            ErreurDelaiUrgence = erreurs.GetValueOrDefault(nameof(ParametresPressing.DelaiUrgenceJours), string.Empty);

        if (string.IsNullOrEmpty(ErreurSupplementUrgence))
            ErreurSupplementUrgence = erreurs.GetValueOrDefault(nameof(ParametresPressing.SupplementUrgencePourcent), string.Empty);

        if (string.IsNullOrEmpty(ErreurSeuilPoints))
            ErreurSeuilPoints = erreurs.GetValueOrDefault(nameof(ParametresPressing.SeuilPointsRemise), string.Empty);

        if (string.IsNullOrEmpty(ErreurRemiseFidelite))
            ErreurRemiseFidelite = erreurs.GetValueOrDefault(nameof(ParametresPressing.RemiseFidelitePourcent), string.Empty);

        if (string.IsNullOrEmpty(ErreurJoursAbandon))
            ErreurJoursAbandon = erreurs.GetValueOrDefault(nameof(ParametresPressing.JoursAbandon), string.Empty);

        if (erreurParsing ||
            !string.IsNullOrEmpty(ErreurDelaiStandard) ||
            !string.IsNullOrEmpty(ErreurDelaiUrgence) ||
            !string.IsNullOrEmpty(ErreurSupplementUrgence) ||
            !string.IsNullOrEmpty(ErreurSeuilPoints) ||
            !string.IsNullOrEmpty(ErreurRemiseFidelite) ||
            !string.IsNullOrEmpty(ErreurJoursAbandon))
        {
            return;
        }

        EnregistrementReglesEnCours = true;
        try
        {
            var resultat = await _parametresService.EnregistrerAsync(candidats);
            if (resultat.Succes)
            {
                ChargerRegles();
                NotificationService.Succes("Paramètres enregistrés");
            }
            else
            {
                NotificationService.Erreur(resultat.Message);
            }
        }
        finally
        {
            EnregistrementReglesEnCours = false;
        }
    }

    // ==================== SERVEUR ET SAUVEGARDE ====================

    private void ChargerInfoServeur()
    {
        var p = _configService.Obtenir();
        HoteAffiche = p.Hote;
        PortAffiche = p.Port.ToString(CultureInfo.InvariantCulture);
        BaseAffichee = p.Base;

        _ = TesterConnexionAsync();
    }

    private async Task TesterConnexionAsync()
    {
        TestServeurEnCours = true;
        StatutServeur = "Vérification…";
        try
        {
            var resultat = await _fabrique.TesterAsync();
            ServeurConnecte = resultat.Succes;
            StatutServeur = resultat.Succes ? "Connecté" : "Injoignable";
        }
        catch
        {
            ServeurConnecte = false;
            StatutServeur = "Injoignable";
        }
        finally
        {
            TestServeurEnCours = false;
        }
    }

    private void ConfigurerServeur()
    {
        var fenetre = new ConnexionBaseWindow();
        var principale = Application.Current?.MainWindow;
        if (principale is not null && principale.IsVisible)
        {
            fenetre.Owner = principale;
            fenetre.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }

        if (fenetre.ShowDialog() == true)
        {
            // Recharge les informations serveur et relance le test après enregistrement
            ChargerInfoServeur();
        }
    }

    private async Task SauvegarderAsync()
    {
        // Nom proposé avec la date et l'heure pour identifier facilement la sauvegarde
        var nomPropose = $"laundrypress_{DateTime.Now:yyyyMMdd_HHmm}.backup";

        var dialogue = new SaveFileDialog
        {
            Title = "Sauvegarder la base de données",
            FileName = nomPropose,
            DefaultExt = ".backup",
            Filter = "Sauvegarde PostgreSQL (*.backup)|*.backup|Tous les fichiers (*.*)|*.*"
        };

        if (dialogue.ShowDialog() != true)
            return;

        SauvegardeEnCours = true;
        try
        {
            var resultat = await _sauvegardeService.SauvegarderAsync(dialogue.FileName);
            if (resultat.Succes)
                NotificationService.Succes(resultat.Message);
            else
                NotificationService.Erreur(resultat.Message);
        }
        finally
        {
            SauvegardeEnCours = false;
        }
    }

    private static void OuvrirGalerie()
    {
        var galerie = new GalerieWindow();
        var principale = Application.Current?.MainWindow;
        if (principale is not null && principale.IsVisible)
            galerie.Owner = principale;

        galerie.Show();
    }
}
