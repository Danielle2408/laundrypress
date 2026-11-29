using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;
using Laundrypress.App.Helpers;
using Laundrypress.App.Models;
using Laundrypress.App.Services;
using Microsoft.Win32;

namespace Laundrypress.App.ViewModels;

public sealed class CaisseViewModel : ViewModelBase
{
    private readonly Func<DateTime> _horloge;
    private readonly DispatcherTimer _minuteur;
    private bool _autorise;
    private bool _chargementInitial = true;
    private bool _chargement;
    private bool _actualisationActive;
    private bool _rechargeDemandee;
    private string _erreur = string.Empty;
    private DateTime _dateSelectionnee;
    private ResumeJournee _resume = new();
    private ImpayesCaisse _impayes = new([], 0m, 0, 0);
    private int _ongletSelectionne;
    private int _sequenceChargement;

    public CaisseViewModel()
    {
        _horloge = () => DateTime.Now;
        PaiementsJour = [];
        CommandesImpayees = [];
        _dateSelectionnee = _horloge().Date;
        PrecedentCommand = new RelayCommand(Precedent, () => DateSelectionnee > DateTime.MinValue.Date);
        SuivantCommand = new RelayCommand(Suivant, () => DateSelectionnee < AujourdHui);
        AujourdHuiCommand = new RelayCommand(ChoisirAujourdHui);
        ActualiserCommand = new RelayCommand(async _ => await ChargerAsync(silencieuse: true), _ => !Chargement);
        ReessayerCommand = new RelayCommand(async _ => await ChargerAsync(silencieuse: false), _ => !Chargement);
        ExporterCommand = new RelayCommand(async _ => await ExporterAsync(), _ => PaiementsJour.Count > 0 && !Chargement);
        OuvrirRecuCommand = new RelayCommand(async p => { if (p is int id) await OuvrirRecuAsync(id); });
        EncaisserCommand = new RelayCommand(p =>
        {
            if (p is CommandeListeItem commande) NavigationService.Naviguer(Ecrans.Retrait, commande.NumeroTicket);
        });
        _minuteur = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromSeconds(30) };
        _minuteur.Tick += async (_, _) => await ActualiserSiNecessaireAsync();

        _autorise = App.Auth.PeutAcceder(Ecrans.Caisse) && App.Auth.PeutVoirRecette();
        if (!_autorise)
        {
            NotificationService.Erreur("Accès refusé");
            _chargementInitial = false;
            return;
        }
        _ = ChargerAsync(silencieuse: false);
    }

    public ObservableCollection<PaiementDetail> PaiementsJour { get; }
    public ObservableCollection<CommandeListeItem> CommandesImpayees { get; }
    public RelayCommand PrecedentCommand { get; }
    public RelayCommand SuivantCommand { get; }
    public RelayCommand AujourdHuiCommand { get; }
    public RelayCommand ActualiserCommand { get; }
    public RelayCommand ReessayerCommand { get; }
    public RelayCommand ExporterCommand { get; }
    public RelayCommand OuvrirRecuCommand { get; }
    public RelayCommand EncaisserCommand { get; }

    public DateTime DateSelectionnee
    {
        get => _dateSelectionnee;
        set
        {
            var date = NavigationDate.Limiter(value, AujourdHui);
            if (!SetProperty(ref _dateSelectionnee, date)) return;
            OnPropertyChanged(nameof(LibelleJour));
            NotifierNavigationDate();
            MettreAJourMinuteur();
            _ = ChargerAsync(silencieuse: false);
        }
    }

    public DateTime AujourdHui => _horloge().Date;
    public string Devise => App.Parametres.Courants.Devise;
    public ResumeJournee Resume { get => _resume; private set { if (SetProperty(ref _resume, value)) NotifierResume(); } }
    public ImpayesCaisse Impayes { get => _impayes; private set { if (SetProperty(ref _impayes, value)) NotifierImpayes(); } }
    public int OngletSelectionne { get => _ongletSelectionne; set => SetProperty(ref _ongletSelectionne, value); }
    public bool ChargementInitial { get => _chargementInitial; private set => SetProperty(ref _chargementInitial, value); }
    public bool Chargement { get => _chargement; private set { if (SetProperty(ref _chargement, value)) { ActualiserCommand.RaiseCanExecuteChanged(); ReessayerCommand.RaiseCanExecuteChanged(); ExporterCommand.RaiseCanExecuteChanged(); } } }
    public string Erreur { get => _erreur; private set { if (SetProperty(ref _erreur, value)) OnPropertyChanged(nameof(AfficherErreur)); } }
    public bool AfficherErreur => !string.IsNullOrWhiteSpace(Erreur);
    public bool EstAujourdhui => NavigationDate.EstAujourdhui(DateSelectionnee, AujourdHui);
    public string LibelleJour => EstAujourdhui ? "Aujourd'hui" : FormatDate.Complet(DateSelectionnee);
    public string NombrePaiementsTexte => Resume.NombrePaiements == 1 ? "1 paiement" : $"{Resume.NombrePaiements} paiements";
    public string MessagePaiementsVides => EstAujourdhui ? "Aucun paiement pour le moment" : "Aucun paiement ce jour-là";
    public string NombreImpayesTexte => $"{Impayes.NombreCommandes} commande{(Impayes.NombreCommandes == 1 ? string.Empty : "s")} à encaisser dont {Impayes.NombreEnRetard} en retard";
    public string TotalImpayeTexte => MonnaieHelper.Formater(Impayes.TotalImpaye, App.Parametres.Courants.Devise);
    public string TotalTexte => MonnaieHelper.Formater(Resume.Total, App.Parametres.Courants.Devise);
    public string EspecesTexte => MonnaieHelper.Formater(Resume.Especes, App.Parametres.Courants.Devise);
    public string MobileMoneyTexte => MonnaieHelper.Formater(Resume.MobileMoney, App.Parametres.Courants.Devise);
    public string CarteTexte => MonnaieHelper.Formater(Resume.Carte, App.Parametres.Courants.Devise);
    public string PartEspeces => Pourcentage(Resume.FractionEspeces);
    public string PartMobileMoney => Pourcentage(Resume.FractionMobileMoney);
    public string PartCarte => Pourcentage(Resume.FractionCarte);
    public bool AucunPaiement => Resume.NombrePaiements == 0;
    public bool AucunImpayes => Impayes.NombreCommandes == 0;

    public void Activer()
    {
        if (!_autorise) return;
        _actualisationActive = true;
        MettreAJourMinuteur();
    }

    public void Desactiver()
    {
        _actualisationActive = false;
        _minuteur.Stop();
    }

    public async Task ChargerAsync(bool silencieuse)
    {
        if (!_autorise) return;
        if (Chargement)
        {
            if (!silencieuse) _rechargeDemandee = true;
            return;
        }
        Chargement = true;
        var sequence = Interlocked.Increment(ref _sequenceChargement);
        var jour = DateSelectionnee;
        try
        {
            var journeeTask = App.Caisse.ObtenirJourneeAsync(jour);
            var impayesTask = App.Caisse.ObtenirImpayesAsync();
            await Task.WhenAll(journeeTask, impayesTask);
            if (sequence != _sequenceChargement || jour != DateSelectionnee) return;

            var journee = await journeeTask;
            var impayes = await impayesTask;
            var messages = new[] { journee.Succes ? null : journee.Message, impayes.Succes ? null : impayes.Message }
                .Where(m => !string.IsNullOrWhiteSpace(m));
            Erreur = string.Join(" ", messages);
            if (journee.Succes && journee.Valeur is not null)
            {
                Resume = journee.Valeur.Resume;
                Synchroniser(PaiementsJour, journee.Valeur.Paiements, p => p.Id);
            }
            if (impayes.Succes && impayes.Valeur is not null)
            {
                Impayes = impayes.Valeur;
                Synchroniser(CommandesImpayees, impayes.Valeur.Commandes, c => c.Id);
            }
            OnPropertyChanged(nameof(MessagePaiementsVides));
            OnPropertyChanged(nameof(AucunPaiement));
            ExporterCommand.RaiseCanExecuteChanged();
        }
        catch (Exception ex)
        {
            Journal.Erreur("Échec inattendu de l'actualisation de la caisse", ex);
            Erreur = "Base de données injoignable. Vérifiez la connexion au serveur.";
        }
        finally
        {
            Chargement = false;
            if (ChargementInitial) ChargementInitial = false;
            if (_rechargeDemandee)
            {
                _rechargeDemandee = false;
                _ = ChargerAsync(silencieuse: false);
            }
        }
    }

    private async Task ActualiserSiNecessaireAsync()
    {
        if (_actualisationActive && EstAujourdhui && !Chargement)
            await ChargerAsync(silencieuse: true);
    }

    private void MettreAJourMinuteur()
    {
        if (_actualisationActive && EstAujourdhui) _minuteur.Start();
        else _minuteur.Stop();
    }

    private void Precedent() => DateSelectionnee = NavigationDate.Precedent(DateSelectionnee);
    private void Suivant() => DateSelectionnee = NavigationDate.Suivant(DateSelectionnee, AujourdHui);
    private void ChoisirAujourdHui() => DateSelectionnee = AujourdHui;

    private async Task ExporterAsync()
    {
        if (PaiementsJour.Count == 0) return;
        var dialogue = new SaveFileDialog
        {
            Title = "Exporter la journée de caisse",
            Filter = "Fichier CSV (*.csv)|*.csv",
            FileName = $"caisse_{DateSelectionnee:yyyy-MM-dd}.csv",
            AddExtension = true,
            DefaultExt = ".csv",
            OverwritePrompt = true
        };
        if (dialogue.ShowDialog(Application.Current?.MainWindow) != true) return;
        var resultat = await App.Caisse.ExporterCsvAsync(DateSelectionnee, dialogue.FileName);
        if (resultat.Succes) NotificationService.Succes($"Export enregistré : {System.IO.Path.GetFileName(dialogue.FileName)}");
        else { Erreur = resultat.Message; NotificationService.Erreur(resultat.Message); }
    }

    private async Task OuvrirRecuAsync(int paiementId)
    {
        var resultat = await App.Recus.ApercuAsync(paiementId);
        if (!resultat.Succes) NotificationService.Erreur(resultat.Message);
    }

    private void NotifierNavigationDate()
    {
        OnPropertyChanged(nameof(EstAujourdhui)); OnPropertyChanged(nameof(LibelleJour));
        OnPropertyChanged(nameof(MessagePaiementsVides));
        PrecedentCommand.RaiseCanExecuteChanged(); SuivantCommand.RaiseCanExecuteChanged();
    }

    private void NotifierResume()
    {
        foreach (var nom in new[] { nameof(TotalTexte), nameof(EspecesTexte), nameof(MobileMoneyTexte), nameof(CarteTexte), nameof(PartEspeces), nameof(PartMobileMoney), nameof(PartCarte), nameof(NombrePaiementsTexte), nameof(AucunPaiement) }) OnPropertyChanged(nom);
    }

    private void NotifierImpayes()
    {
        OnPropertyChanged(nameof(TotalImpayeTexte)); OnPropertyChanged(nameof(NombreImpayesTexte));
        OnPropertyChanged(nameof(AucunImpayes));
    }

    private static string Pourcentage(double fraction) => $"{Math.Round(fraction * 100d, MidpointRounding.AwayFromZero):0}%";

    private static void Synchroniser<T>(ObservableCollection<T> cible, IReadOnlyList<T> source, Func<T, int> identifiant)
    {
        // Les insertions ciblées conservent l'instance de la grille et sa position de défilement.
        for (var index = 0; index < source.Count; index++)
        {
            if (index < cible.Count && identifiant(cible[index]) == identifiant(source[index]))
            {
                cible[index] = source[index];
                continue;
            }
            var existant = -1;
            for (var recherche = index + 1; recherche < cible.Count; recherche++)
                if (identifiant(cible[recherche]) == identifiant(source[index])) { existant = recherche; break; }
            if (existant >= 0) cible.Move(existant, index);
            else cible.Insert(index, source[index]);
            cible[index] = source[index];
        }
        while (cible.Count > source.Count) cible.RemoveAt(cible.Count - 1);
    }
}
