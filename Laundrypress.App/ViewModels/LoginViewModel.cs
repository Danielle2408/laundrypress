using System.Windows;
using System.Reflection;
using Laundrypress.App.Helpers;
using Laundrypress.App.Services;
using Laundrypress.App.Views;

namespace Laundrypress.App.ViewModels;

/// <summary>
/// ViewModel de l'écran de connexion utilisateur.
/// </summary>
public class LoginViewModel : ViewModelBase
{
    private readonly AuthService _authService;
    private readonly PreferencesLocales _preferencesLocales;

    private string _identifiant = string.Empty;
    private string _motDePasse = string.Empty;
    private string _messageErreur = string.Empty;
    private string _messageSucces = string.Empty;
    private bool _estEnCours;
    private bool _seSouvenirIdentifiant;
    private bool _afficherMotDePasse;
    private bool _capsLockActif;

    public LoginViewModel(AuthService? authService = null, PreferencesLocales? preferencesLocales = null)
    {
        _authService = authService ?? App.Auth;
        _preferencesLocales = preferencesLocales ?? new PreferencesLocales();
        _identifiant = _preferencesLocales.LireDernierIdentifiant();
        _seSouvenirIdentifiant = !string.IsNullOrWhiteSpace(_identifiant);

        SeConnecterCommand = new RelayCommand(() => _ = SeConnecterAsync(), () => !EstEnCours);
        ConfigurerServeurCommand = new RelayCommand(ConfigurerServeur, () => !EstEnCours);
        FermerCommand = new RelayCommand(() => FermerAvecResultat?.Invoke(false));
    }

    public event Action<bool>? FermerAvecResultat;
    public event Action? ConnexionEchouee;

    public Func<Window?>? ObtenirFenetreParente { get; set; }

    public string Identifiant
    {
        get => _identifiant;
        set
        {
            if (SetProperty(ref _identifiant, value))
            {
                ReinitialiserMessages();
                if (SeSouvenirIdentifiant) _preferencesLocales.EnregistrerDernierIdentifiant(Identifiant);
            }
        }
    }

    public bool SeSouvenirIdentifiant
    {
        get => _seSouvenirIdentifiant;
        set
        {
            if (!SetProperty(ref _seSouvenirIdentifiant, value)) return;
            if (value) _preferencesLocales.EnregistrerDernierIdentifiant(Identifiant);
            else _preferencesLocales.EffacerDernierIdentifiant();
        }
    }

    public string VersionApplication => Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0";

    public bool AfficherMotDePasse
    {
        get => _afficherMotDePasse;
        set => SetProperty(ref _afficherMotDePasse, value);
    }

    public bool CapsLockActif
    {
        get => _capsLockActif;
        set => SetProperty(ref _capsLockActif, value);
    }

    public string MotDePasse
    {
        get => _motDePasse;
        set
        {
            if (SetProperty(ref _motDePasse, value))
                ReinitialiserMessages();
        }
    }

    public string MessageErreur
    {
        get => _messageErreur;
        set
        {
            if (SetProperty(ref _messageErreur, value))
                OnPropertyChanged(nameof(AUneErreur));
        }
    }

    public bool AUneErreur => !string.IsNullOrWhiteSpace(MessageErreur);

    public string MessageSucces
    {
        get => _messageSucces;
        set
        {
            if (SetProperty(ref _messageSucces, value))
                OnPropertyChanged(nameof(AUnSucces));
        }
    }

    public bool AUnSucces => !string.IsNullOrWhiteSpace(MessageSucces);

    public bool EstEnCours
    {
        get => _estEnCours;
        set
        {
            if (SetProperty(ref _estEnCours, value))
            {
                SeConnecterCommand.RaiseCanExecuteChanged();
                ConfigurerServeurCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public RelayCommand SeConnecterCommand { get; }
    public RelayCommand ConfigurerServeurCommand { get; }
    public RelayCommand FermerCommand { get; }

    private void ReinitialiserMessages()
    {
        MessageErreur = string.Empty;
        MessageSucces = string.Empty;
    }

    private async Task SeConnecterAsync()
    {
        ReinitialiserMessages();
        if (SeSouvenirIdentifiant) _preferencesLocales.EnregistrerDernierIdentifiant(Identifiant);
        else _preferencesLocales.EffacerDernierIdentifiant();
        EstEnCours = true;

        try
        {
            var identifiantSaisi = Identifiant;
            var motDePasseSaisi = MotDePasse;

            var resultat = await Task.Run(() => _authService.Connecter(identifiantSaisi, motDePasseSaisi));

            if (resultat.Succes)
            {
                FermerAvecResultat?.Invoke(true);
            }
            else
            {
                MessageErreur = resultat.Message;
                ConnexionEchouee?.Invoke();
            }
        }
        finally
        {
            EstEnCours = false;
        }
    }

    private void ConfigurerServeur()
    {
        ReinitialiserMessages();

        var fenetre = new ConnexionBaseWindow(estDemarrage: false);
        var parente = ObtenirFenetreParente?.Invoke();
        if (parente is not null && parente.IsVisible)
            fenetre.Owner = parente;

        if (fenetre.ShowDialog() == true)
            MessageSucces = "Configuration enregistrée";
    }
}
