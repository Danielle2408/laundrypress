using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Laundrypress.App.Helpers;
using Laundrypress.App.Models;
using Laundrypress.App.Services;

namespace Laundrypress.App.ViewModels;

public sealed record FiltreStatut(string Libelle, StatutCommande? Statut, int Nombre, string Couleur, bool EstActif)
{
    public Brush PinceauFond => EstActif
        ? System.Windows.Application.Current?.TryFindResource(Statut.HasValue ? CouleursStatut.CleFond(Statut.Value) : "BrosseAccentClairTheme") as Brush ?? Brushes.Transparent
        : Brushes.Transparent;
    public Brush PinceauTexte => System.Windows.Application.Current?.TryFindResource(Statut.HasValue ? CouleursStatut.CleTexte(Statut.Value) : "BrosseAccentSurvolTheme") as Brush ?? Brushes.Gray;
}

/// <summary>État et décisions de l'écran de suivi des commandes.</summary>
public sealed class CommandesViewModel : ViewModelBase
{
    private string _texteRecherche = string.Empty;
    private StatutCommande? _statutFiltre;
    private bool _enRetardSeulement;
    private bool _estChargement;
    private bool _estAutorise;
    private bool _erreurChargement;
    private int _nombreRetard;
    private int _total;
    private CommandeListeItem? _selection;
    private DetailCommande? _detail;
    private bool _actionEnCours;
    private long _versionRecherche;
    private long _versionDetail;
    private bool _chargementInitialTermine;
    private Dictionary<StatutCommande, int> _comptes = [];
    private string? _ticketDepuisIncidents;

    public CommandesViewModel()
    {
        EstAutorise = App.Auth.PeutAcceder(Ecrans.Commandes);
        var parametre=ParametreNavigation.ConsommerObjet();
        _ticketDepuisIncidents=parametre switch { string ticket=>ticket, ParametreIncidentTicket incident=>incident.NumeroTicket, _=>null };
        var filtreInitial=FiltreCommandes.VersEtat(parametre as ParametreCommandesFiltre);
        _statutFiltre=filtreInitial.Statut;
        _enRetardSeulement=filtreInitial.EnRetardSeulement;
        _texteRecherche = _ticketDepuisIncidents ?? string.Empty;
        NouveauDepotCommand = new RelayCommand(() => NavigationService.Naviguer(Ecrans.Depot), () => App.Auth.PeutAcceder(Ecrans.Depot));
        ActualiserCommand = new RelayCommand(async () => await ActualiserAsync());
        ChoisirStatutCommand = new RelayCommand(p => { if (p is FiltreStatut f) StatutFiltre = f.Statut; });
        ReinitialiserFiltresCommand = new RelayCommand(ReinitialiserFiltres);
        FermerDetailCommand = new RelayCommand(() => Selection = null);
        AvancerCommand = new RelayCommand(async () => await ExecuterTransitionAsync(StatutAction));
        RetraitCommand = new RelayCommand(() => NavigationService.Naviguer(Ecrans.Retrait, Selection?.NumeroTicket));
        RelaverCommand = new RelayCommand(async () => await RelaverAsync());
        AnnulerCommand = new RelayCommand(async () => await AnnulerAsync(), () => !ActionEnCours);
        DeclarerIncidentCommand = new RelayCommand(() =>
        {
            if (Selection is { } commande)
                NavigationService.Naviguer(Ecrans.Incidents, new ParametreIncidentTicket(commande.NumeroTicket));
        }, () => PeutDeclarerIncident && Selection is not null);
        _ = ChargerInitialAsync();
    }

    public ObservableCollection<CommandeListeItem> Commandes { get; } = [];
    public ObservableCollection<FiltreStatut> FiltresStatut { get; } = [];
    public RelayCommand NouveauDepotCommand { get; }
    public RelayCommand ActualiserCommand { get; }
    public RelayCommand ChoisirStatutCommand { get; }
    public RelayCommand ReinitialiserFiltresCommand { get; }
    public RelayCommand FermerDetailCommand { get; }
    public RelayCommand AvancerCommand { get; }
    public RelayCommand RetraitCommand { get; }
    public RelayCommand RelaverCommand { get; }
    public RelayCommand AnnulerCommand { get; }
    public RelayCommand DeclarerIncidentCommand { get; }
    public bool PeutDeclarerIncident => App.Auth.PeutAcceder(Ecrans.Incidents);
    public StatutCommande StatutAction => Selection?.Statut switch
    { StatutCommande.Recu => StatutCommande.EnTraitement, StatutCommande.EnTraitement => StatutCommande.Pret, _ => StatutCommande.Recu };
    public bool NouveauDepotVisible => App.Auth.PeutAcceder(Ecrans.Depot);
    public string TexteFin => Selection?.Statut == StatutCommande.Annule ? "Commande annulée" : "Commande terminée";
    public bool SelectionTerminee => Selection?.Statut is StatutCommande.Retire or StatutCommande.Annule;
    public ActionsDisponibles? Actions => Selection is null || Session.UtilisateurCourant is null ? null
        : ActionsCommande.Pour(Selection.Statut, Session.UtilisateurCourant.Role, Selection.MontantPaye);

    public string TexteRecherche { get => _texteRecherche; set { if (SetProperty(ref _texteRecherche, value)) _ = RechercherAsync(); } }
    public StatutCommande? StatutFiltre { get => _statutFiltre; set { if (SetProperty(ref _statutFiltre, value)) { ActualiserFiltres(); _ = RechercherAsync(); } } }
    public bool EnRetardSeulement { get => _enRetardSeulement; set { if (SetProperty(ref _enRetardSeulement, value)) _ = RechercherAsync(); } }
    public bool EstChargement { get => _estChargement; private set => SetProperty(ref _estChargement, value); }
    public bool EstAutorise { get => _estAutorise; private set => SetProperty(ref _estAutorise, value); }
    public bool ErreurChargement { get => _erreurChargement; private set => SetProperty(ref _erreurChargement, value); }
    public int NombreRetard { get => _nombreRetard; private set => SetProperty(ref _nombreRetard, value); }
    public string TexteEnRetard => $"En retard seulement ({NombreRetard})";
    public int Total { get => _total; private set => SetProperty(ref _total, value); }
    public bool AucunResultat => !EstChargement && Commandes.Count == 0;
    public bool AucuneCommande => AucunResultat && string.IsNullOrWhiteSpace(TexteRecherche) && StatutFiltre is null && !EnRetardSeulement;
    public bool AfficherPlusDe200 => Total > 200;
    public CommandeListeItem? Selection
    {
        get => _selection;
        set { if (SetProperty(ref _selection, value)) { OnPropertyChanged(nameof(AfficherDetail)); OnPropertyChanged(nameof(StatutAction)); OnPropertyChanged(nameof(Actions)); OnPropertyChanged(nameof(TexteFin)); OnPropertyChanged(nameof(SelectionTerminee)); DeclarerIncidentCommand.RaiseCanExecuteChanged(); _ = ChargerDetailAsync(value); } }
    }
    public bool AfficherDetail => Selection is not null;
    public DetailCommande? Detail { get => _detail; private set => SetProperty(ref _detail, value); }
    public bool ActionEnCours { get => _actionEnCours; private set { if (SetProperty(ref _actionEnCours, value)) AnnulerCommand.RaiseCanExecuteChanged(); } }
    public string Compteur => $"{Total} commandes";

    public async Task ActualiserAsync()
    {
        if (!EstAutorise) { NotificationService.Erreur("Accès refusé"); return; }
        await RechercherAsync();
        await ChargerCompteursAsync();
        if (Selection is not null) await ChargerDetailAsync(Selection);
    }

    public async Task RechercherAsync()
    {
        var version = Interlocked.Increment(ref _versionRecherche);
        await Task.Delay(250);
        if (version != Volatile.Read(ref _versionRecherche) || !EstAutorise) return;
        var premierChargement = !_chargementInitialTermine;
        if (premierChargement) EstChargement = true;
        var selectionId = Selection?.Id;
        var resultat = await App.Commandes.RechercherAsync(TexteRecherche, StatutFiltre, EnRetardSeulement, 200);
        if (version != Volatile.Read(ref _versionRecherche)) return;
        EstChargement = false;
        _chargementInitialTermine = true;
        ErreurChargement = !resultat.Succes;
        if (!resultat.Succes) { NotificationService.Erreur(resultat.Message); return; }
        Commandes.Clear(); foreach (var commande in resultat.Commandes) Commandes.Add(commande);
        Total = resultat.Total;
        if (!string.IsNullOrWhiteSpace(_ticketDepuisIncidents))
        {
            Selection = Commandes.FirstOrDefault(c => string.Equals(c.NumeroTicket, _ticketDepuisIncidents, StringComparison.OrdinalIgnoreCase));
            _ticketDepuisIncidents = null;
        }
        if (selectionId.HasValue) Selection = Commandes.FirstOrDefault(c => c.Id == selectionId.Value);
        NotifierListe();
    }

    private async Task ChargerInitialAsync()
    {
        if (!EstAutorise) { NotificationService.Erreur("Accès refusé"); return; }
        EstChargement = true;
        await Task.WhenAll(RechercherAsync(), ChargerCompteursAsync());
    }

    private async Task ChargerCompteursAsync()
    {
        try
        {
            var resultat = await App.Commandes.CompterParStatutAsync();
            if (resultat.Succes && resultat.Valeur is not null) _comptes = resultat.Valeur;
            var retards = await App.Commandes.ObtenirEnRetardAsync();
            if (retards.Succes) { NombreRetard = retards.Valeur?.Count ?? 0; OnPropertyChanged(nameof(TexteEnRetard)); }
            ActualiserFiltres();
        }
        catch (Exception ex) { Journal.Erreur("Impossible d'actualiser les compteurs de commandes", ex); }
    }

    private void ActualiserFiltres()
    {
        FiltresStatut.Clear();
        FiltresStatut.Add(CreerFiltre("Tous", null, _comptes.Values.Sum(), _statutFiltre is null));
        foreach (var statut in Enum.GetValues<StatutCommande>())
            FiltresStatut.Add(CreerFiltre(statut.Libelle(), statut, _comptes.GetValueOrDefault(statut), _statutFiltre == statut));
    }

    private static FiltreStatut CreerFiltre(string libelle, StatutCommande? statut, int nombre, bool actif) =>
        new($"{libelle} ({nombre})", statut, nombre, statut.HasValue ? CouleursStatut.PourIndicateur(statut.Value) : CouleursStatut.CouleurRecu, actif);

    private async Task ChargerDetailAsync(CommandeListeItem? commande)
    {
        var version = Interlocked.Increment(ref _versionDetail);
        Detail = null;
        if (commande is null) return;
        try
        {
            var resultat = await App.Commandes.ObtenirDetailAsync(commande.Id);
            if (version != Volatile.Read(ref _versionDetail)) return;
            if (resultat.Succes) Detail = resultat.Valeur;
            else NotificationService.Erreur(resultat.Message);
        }
        catch (Exception ex)
        {
            if (version != Volatile.Read(ref _versionDetail)) return;
            Journal.Erreur($"Impossible de charger le détail de la commande #{commande.Id}", ex);
            NotificationService.Erreur("Base de données injoignable. Vérifiez la connexion au serveur.");
        }
    }

    private async Task ExecuterTransitionAsync(StatutCommande statut)
    {
        var commande = Selection;
        if (commande is null || ActionEnCours) return;
        ActionEnCours = true;
        try
        {
            var resultat = await App.Commandes.ChangerStatutAsync(commande.Id, statut);
            if (!resultat.Succes) { NotificationService.Erreur(resultat.Message); if (resultat.Message.Contains("modifiée", StringComparison.OrdinalIgnoreCase)) await ActualiserAsync(); return; }
            NotificationService.Succes($"{commande.NumeroTicket} : {statut.Libelle()}");
            await ActualiserAsync();
        }
        catch (Exception ex) { Journal.Erreur("Action de commande impossible", ex); NotificationService.Erreur("Base de données injoignable. Vérifiez la connexion au serveur."); }
        finally { ActionEnCours = false; }
    }

    private async Task RelaverAsync()
    {
        var commande = Selection;
        if (commande is null || ActionEnCours) return;
        var commentaire = MessageService.DemanderTexte("Pourquoi cette commande doit-elle être relavée ?", "Relavage", indication: "Commentaire facultatif", plusieursLignes: true);
        if (commentaire is null) return;
        ActionEnCours = true;
        try
        {
            var resultat = await App.Commandes.ChangerStatutAsync(commande.Id, StatutCommande.EnTraitement, commentaire);
            if (!resultat.Succes) { NotificationService.Erreur(resultat.Message); if (resultat.Message.Contains("modifiée", StringComparison.OrdinalIgnoreCase)) await ActualiserAsync(); return; }
            NotificationService.Succes($"{commande.NumeroTicket} : En traitement"); await ActualiserAsync();
        }
        catch (Exception ex) { Journal.Erreur("Relavage de commande impossible", ex); NotificationService.Erreur("Base de données injoignable. Vérifiez la connexion au serveur."); }
        finally { ActionEnCours = false; }
    }

    private async Task AnnulerAsync()
    {
        var commande = Selection;
        if (commande is null || ActionEnCours || !MessageService.Confirmer("Confirmer l'annulation de cette commande ?", "Annuler la commande")) return;
        var motif = MessageService.DemanderTexte("Motif de l'annulation (facultatif)", "Annulation", indication: "Motif", plusieursLignes: true);
        if (motif is null) return;
        ActionEnCours = true;
        try
        {
            var resultat = await App.Commandes.AnnulerAsync(commande.Id, motif);
            if (!resultat.Succes) { NotificationService.Erreur(resultat.Message); if (resultat.Message.Contains("modifiée", StringComparison.OrdinalIgnoreCase)) await ActualiserAsync(); return; }
            NotificationService.Succes($"{commande.NumeroTicket} : Annulé"); await ActualiserAsync();
        }
        catch (Exception ex) { Journal.Erreur("Annulation de commande impossible", ex); NotificationService.Erreur("Base de données injoignable. Vérifiez la connexion au serveur."); }
        finally { ActionEnCours = false; }
    }

    private void ReinitialiserFiltres() { TexteRecherche = string.Empty; StatutFiltre = null; EnRetardSeulement = false; }
    private void NotifierListe() { OnPropertyChanged(nameof(AucunResultat)); OnPropertyChanged(nameof(AucuneCommande)); OnPropertyChanged(nameof(AfficherPlusDe200)); OnPropertyChanged(nameof(Compteur)); }
}
