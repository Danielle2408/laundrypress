using System.Windows;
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

    private string _identifiant = string.Empty;
    private string _motDePasse = string.Empty;
    private string _messageErreur = string.Empty;
    private string _messageSucces = string.Empty;
    private bool _estEnCours;

    public LoginViewModel(AuthService? authService = null)
    {
        _authService = authService ?? App.Auth;

        SeConnecterCommand = new RelayCommand(() => _ = SeConnecterAsync(), () => !EstEnCours);
        ConfigurerServeurCommand = new RelayCommand(ConfigurerServeur, () => !EstEnCours);
        FermerCommand = new RelayCommand(() => FermerAvecResultat?.Invoke(false));
    }

    public event Action<bool>? FermerAvecResultat;

    public Func<Window?>? ObtenirFenetreParente { get; set; }

    public string Identifiant
    {
        get => _identifiant;
        set
        {
            if (SetProperty(ref _identifiant, value))
                ReinitialiserMessages();
        }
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
