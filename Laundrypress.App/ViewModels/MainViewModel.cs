using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using Laundrypress.App.Helpers;
using Laundrypress.App.Services;

namespace Laundrypress.App.ViewModels;

/// <summary>
/// ViewModel de la fenêtre principale.
/// Gère les entrées du menu filtrées selon le rôle, la session affichée et le chargement.
/// </summary>
public class MainViewModel : ViewModelBase, IDisposable
{
    private bool _estOccupe;

    public MainViewModel()
    {
        EntreesMenu = new ObservableCollection<EntreeMenu>();
        ChargerEntreesMenu();

        NaviguerCommand = new RelayCommand(
            param =>
            {
                if (param is string nomEcran)
                    NavigationService.Naviguer(nomEcran);
            });

        DeconnecterCommand = new RelayCommand(Deconnecter, () => Session.EstConnecte);

        NavigationService.EcranChange += OnEcranChange;
        Session.Changee += OnSessionChangee;
    }

    public event EventHandler? DeconnexionDemandee;

    public ObservableCollection<EntreeMenu> EntreesMenu { get; }

    public RelayCommand NaviguerCommand { get; }

    public RelayCommand DeconnecterCommand { get; }

    public string UtilisateurAffiche =>
        Session.EstConnecte ? Session.UtilisateurCourant!.Nom : "Non connecté";

    public string RoleAffiche =>
        Session.EstConnecte ? Session.UtilisateurCourant!.Role.Libelle() : "Aucune session";

    public bool EstOccupe
    {
        get => _estOccupe;
        set => SetProperty(ref _estOccupe, value);
    }

    public void Dispose()
    {
        NavigationService.EcranChange -= OnEcranChange;
        Session.Changee -= OnSessionChangee;
    }

    private void OnEcranChange(object? sender, string nomEcran)
    {
        MettreAJourEntreeActive(nomEcran);
    }

    private void OnSessionChangee(object? sender, EventArgs e)
    {
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher is not null && !dispatcher.CheckAccess())
        {
            dispatcher.Invoke(RafraichirSession);
            return;
        }

        RafraichirSession();
    }

    private void Deconnecter()
    {
        if (!MessageService.Confirmer("Voulez-vous vous déconnecter ?", "Déconnexion"))
            return;

        App.Auth.Deconnecter();
        DeconnexionDemandee?.Invoke(this, EventArgs.Empty);
    }

    private void ChargerEntreesMenu()
    {
        EntreesMenu.Clear();
        var app = Application.Current;

        foreach (var ecran in Ecrans.Tous)
        {
            if (!App.Auth.PeutAcceder(ecran.Nom))
                continue;

            var icone = app?.TryFindResource(ecran.CleIcone) as Geometry;
            var entree = new EntreeMenu(ecran.Nom, ecran.Libelle, icone)
            {
                EstActif = string.Equals(ecran.Nom, NavigationService.EcranCourant, StringComparison.Ordinal)
            };
            EntreesMenu.Add(entree);
        }
    }

    private void MettreAJourEntreeActive(string nomEcran)
    {
        foreach (var entree in EntreesMenu)
            entree.EstActif = string.Equals(entree.NomEcran, nomEcran, StringComparison.Ordinal);
    }

    private void RafraichirSession()
    {
        ChargerEntreesMenu();
        OnPropertyChanged(nameof(UtilisateurAffiche));
        OnPropertyChanged(nameof(RoleAffiche));
        DeconnecterCommand.RaiseCanExecuteChanged();
    }
}
