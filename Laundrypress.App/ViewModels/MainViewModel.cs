using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using Laundrypress.App.Helpers;
using Laundrypress.App.Services;

namespace Laundrypress.App.ViewModels;

/// <summary>
/// ViewModel de la fenêtre principale.
/// Gère les entrées du menu latéral, la session affichée et l'indicateur de chargement.
/// </summary>
public class MainViewModel : ViewModelBase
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

        DeconnecterCommand = new RelayCommand(
            () =>
            {
                Session.Fermer();
                NotificationService.Info("Session fermée.");
            },
            () => Session.EstConnecte);

        NavigationService.EcranChange += (_, nomEcran) => MettreAJourEntreeActive(nomEcran);
        Session.Changee += (_, _) => RafraichirSession();
    }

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

    private void ChargerEntreesMenu()
    {
        // TODO M3 : filtrer selon le rôle avec AuthService.PeutAcceder
        var app = Application.Current;
        foreach (var ecran in Ecrans.Tous)
        {
            var icone = app?.TryFindResource(ecran.CleIcone) as Geometry;
            EntreesMenu.Add(new EntreeMenu(ecran.Nom, ecran.Libelle, icone));
        }
    }

    private void MettreAJourEntreeActive(string nomEcran)
    {
        foreach (var entree in EntreesMenu)
            entree.EstActif = string.Equals(entree.NomEcran, nomEcran, StringComparison.Ordinal);
    }

    private void RafraichirSession()
    {
        OnPropertyChanged(nameof(UtilisateurAffiche));
        OnPropertyChanged(nameof(RoleAffiche));
        DeconnecterCommand.RaiseCanExecuteChanged();
    }
}
