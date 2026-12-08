# Contrats partagés

## Règle

Cette première version relève les contrats principaux utilisés entre modules. Elle ne constitue pas encore l’extraction complète de toutes les signatures publiques. Avant de lancer les cinq reconstructions, comparer chaque déclaration aux sources et produire la liste verrouillée par script/API review. Les contributions ne peuvent pas changer ces signatures sans PR de contrat préalable.

## Enums et clés communes

| Type | Valeurs observées |
|---|---|
| `RoleUtilisateur` (`Laundrypress.App.Models`) | `Admin`, `Caissier`, `Operateur` |
| `StatutCommande` (`Laundrypress.App.Models`) | `Recu`, `EnTraitement`, `Pret`, `Retire`, `Annule` |
| `ModePaiement` (`Laundrypress.App.Models`) | `Especes`, `MobileMoney`, `Carte` |
| `TypeIncident` (`Laundrypress.App.Models`) | `Perte`, `Dommage`, `Autre` |
| `ModeWhatsApp` (`Laundrypress.App.Models`) | `Lien`, `Api` |
| Type notification client | `Recu`, `Rappel`, `Pret` |
| Canal WhatsApp | `Lien`, `Api` |
| Résultat notification | `Prepare`, `Envoye`, `Echec` |

Enum labels via `EnumExtensions.Libelle`: statuts `Reçu`, `En traitement`, `Prêt`, `Retiré`, `Annulé`; rôles `Administrateur`, `Caissier`, `Opérateur`; paiements `Espèces`, `Mobile Money`, `Carte`; incidents `Perte`, `Dommage`, `Autre`. L’énumération SQL demeure stockée par `ToString()`, donc l’accent n’apparaît pas dans les valeurs persistées.

## Routes

`DefinitionEcran(string Nom, string Libelle, string CleIcone)`; `Ecrans.Tous` est une `IReadOnlyList<DefinitionEcran>` ordonnée de 12 routes. `EstConnu(string nom)` renvoie faux si vide/inconnu, comparaison ordinale sinon.

## Authentification et résultats

- `ResultatConnexion(bool Succes, string Message, Utilisateur? Utilisateur = null, bool DoitChangerMotDePasse = false)`.
- `ResultatOperation(bool Succes, string Message)`.
- `AuthService(IUtilisateurRepository depot, Func<DateTime>? horloge = null)`.
- `AuthService.Connecter(string login, string motDePasse) : ResultatConnexion`.
- `AuthService.Deconnecter() : void`.
- `AuthService.PeutAcceder(RoleUtilisateur role, string nomEcran) : bool` (statique) et `PeutAcceder(string nomEcran) : bool` (session).
- `PeutAnnulerCommandePayee()`, `PeutAppliquerRemiseManuelle()`, `PeutVoirRecette()` : booléens calculés depuis la session.

## Commandes, actions et paramètres partagés

- `ActionsDisponibles(bool PeutAvancer, StatutCommande? StatutSuivant, string? LibelleAvancer, bool PeutAllerAuRetrait, string LibelleRetrait, bool PeutRelaver, string LibelleRelavage, bool PeutAnnuler, string? RaisonAnnulationImpossible)`.
- `ActionsCommande.Pour(StatutCommande statut, RoleUtilisateur role, decimal montantPaye) : ActionsDisponibles`.
- `ResultatTelephone(bool Valide, string? Valeur, string? Message)`; `TelephoneHelper.Normaliser(string? saisie)`, `Formater(string? numeroNormalise)`, `ExtraireChiffres(string? saisie)`; `IndicatifParDefaut = "+237"`.
- `EvaluationRappel(bool Eligible, string Raison)`; `RegleRappel.Evaluer(StatutCommande statutCommande, DateTime datePret, DateTime maintenant, int nombreRappelsDejaEnvoyes, DateTime? dateDernierRappel, ParametresPressing parametres, bool consentement, bool telephoneValide)`.
- `ParametresPressing` propriétés modifiables : `NomPressing`, `Adresse`, `Telephone`, `Devise`, `DelaiStandardJours`, `DelaiUrgenceJours`, `SupplementUrgencePourcent`, `SeuilPointsRemise`, `RemiseFidelitePourcent`, `JoursAbandon`, `Email`, `Niu`, `Rccm`, `MentionLegale`, `UrlFacture`, `RappelApresJours`, `RappelIntervalleJours`, `RappelMax`, `ModeleMessageRecu`, `ModeleMessageRappel`, `ModeleMessagePret`; `Valider() : Dictionary<string,string>`, `Copier() : ParametresPressing`.
- `ConfigurationWhatsApp` record : `Mode` (défaut Lien), `IdNumero`, `Jeton`, `VersionApi` (défaut `v27.0`), `ModeleRecu` (`facture_laundrypress`), `ModeleRappel` (`rappel_laundrypress`), `ModelePret` (`commande_pret_laundrypress`), `Langue` (défaut `fr`); `Valider() : IReadOnlyDictionary<string,string>`, `Masquer()`, `ToString()` masque le jeton.

La validation de `ConfigurationWhatsApp` exige un format `fr_FR` pour `Langue` en mode API, alors que la valeur initiale est `fr`; conserver cette discordance tant qu’elle est présente dans la référence et vérifier son effet dans l’interface.

Les méthodes de changement de mot de passe, login lockout, `Session`, interfaces de repository et modèles doivent être inscrits avec nullabilité et paramètres par défaut depuis leurs fichiers avant de distribuer le contrat final.

## Identifiants de données

`App` fournit les instances partagées énumérées dans `01-architecture.md`. Les vues sont construites par `NavigationService` et doivent consommer ces contrats au lieu de créer leurs propres connexions. `IFabriqueUniteDeTravail`, `IUniteDeTravail`, `IParametresService`, `ITarifLecture`, `IContexteUtilisateur`, `IFideliteService`, `IIncidentRepository`, `INotificationRepository` et interfaces repository sont des contrats inter-modules.

## Contrats à verrouiller en phase d’inventaire

1. Déclarations intégrales de chaque interface et DTO utilisé hors de son lot.
2. Constructeurs publics de Views/ViewModels et services créés par `NavigationService`.
3. Événements `Session.Changee`, changements de navigation et événements de scan.
4. Propriétés de `ParametresPressing`, `LigneBrouillon`, `NouvelleCommande`, `FactureModele`, `TicketModele`, `ResultatRetrait`, `ResultatPaiement`.
5. Valeurs de retour nullable, paramètres optionnels, exceptions et garanties thread/UI.

## Signatures complètes des interfaces inter-lots relevées

```csharp
// Services/IContexteUtilisateur.cs
Utilisateur? UtilisateurCourant { get; }
bool PeutAnnulerCommandePayee { get; }

// Services/IParametresService.cs
ParametresPressing Courants { get; }
Task<ResultatOperation> RechargerAsync();
Task<ResultatOperation> EnregistrerAsync(ParametresPressing nouveaux);
event EventHandler? ParametresChanges;

// Services/ITarifLecture.cs
decimal? ObtenirPrixPourDepot(int serviceId, int typeVetementId);

// Services/IFideliteService.cs
int CalculerPoints(decimal totalCommande);
bool PeutUtiliserRemise(int pointsClient);
decimal ObtenirRemisePourcent(int pointsClient);
int PointsAvantRemise(int pointsClient);
ResultatOperation UtiliserPoints(int clientId, DbTransaction? transaction = null);
ResultatPointsRetrait AjouterPointsPourRetrait(int clientId, decimal totalCommande, DbTransaction? transaction = null);

// Data/IClientRepository.cs
List<Client> Rechercher(string? texte, int limite = 200);
int CompterClients(string? texte);
Client? ObtenirParId(int id);
Client? ObtenirParTelephone(string telephoneNormalise);
int Ajouter(Client client);
void Modifier(Client client);
void DefinirConsentementWhatsApp(int clientId, bool accepte);
void Supprimer(int id);
int CompterCommandes(int clientId);
List<Commande> ObtenirHistorique(int clientId, int limite = 100);
int AjouterPoints(int clientId, int points, DbTransaction? transaction = null);
int? RetirerPoints(int clientId, int points, DbTransaction? transaction = null);

// Data/ICommandeRepository.cs
int Creer(Commande commande, IReadOnlyList<LigneCommande> lignes, int utilisateurId, DbTransaction? transaction = null);
Commande? ObtenirParId(int id);
Commande? ObtenirParTicket(string numeroTicket);
List<CommandeListeItem> Rechercher(string? texte, StatutCommande? statut, bool enRetardSeulement, int limite = 200);
int CompterRecherche(string? texte, StatutCommande? statut, bool enRetardSeulement);
Dictionary<StatutCommande, int> CompterParStatut();
List<LigneCommandeDetail> ObtenirLignes(int commandeId);
List<HistoriqueStatutDetail> ObtenirHistorique(int commandeId);
bool ChangerStatut(int commandeId, StatutCommande ancienStatut, StatutCommande nouveauStatut, int utilisateurId, string? commentaire, DateTime? dateRetrait, DbTransaction? transaction = null);
int ObtenirDernierNumeroTicket(DateTime jour);
List<CommandeListeItem> ObtenirEnRetard();
List<CommandeListeItem> ObtenirEnCoursLesPlusAnciennes(int limite = 5);

// Data/IPaiementRepository.cs
ResultatEnregistrementPaiement? Enregistrer(Paiement paiement, DbTransaction? transaction = null);
List<PaiementDetail> ObtenirParCommande(int commandeId);
PaiementDetail? ObtenirParId(int paiementId);
List<PaiementDetail> ObtenirParJour(DateTime jour);
List<CommandeListeItem> ObtenirCommandesImpayees();

// Data/IIncidentRepository.cs
int Declarer(Incident incident, DbTransaction? transaction = null);
List<IncidentDetail> ObtenirTous(bool seulementOuverts, string? texte, int limite = 300);
IncidentDetail? ObtenirParId(int id);
List<IncidentDetail> ObtenirParCommande(int commandeId);
bool Resoudre(int id, string resolution, int utilisateurId);
int CompterOuverts();
int CompterResolus();
List<CommandeAbandonnee> ObtenirCommandesAbandonnees(int jours);
int CompterAbandonnees(int jours);

// Data/INotificationRepository.cs
int Enregistrer(NotificationClient notification);
IReadOnlyList<NotificationClient> ObtenirParCommande(int commandeId);
IReadOnlyList<CandidatRappel> ObtenirCandidats();
int CompterRappels(int commandeId);
DateTime? ObtenirDernierRappel(int commandeId);

// Data/IStatsRepository.cs (namespace Laundrypress.App.Data)
ResumeDuJourStats ObtenirResumeDuJour(DateTime jour, bool inclureMontants);
IReadOnlyList<RecetteJour> ObtenirRecettesParJour(PeriodeStats periode);
ResumePeriode ObtenirResumePeriode(PeriodeStats periode);
IReadOnlyList<TopService> ObtenirTopServices(PeriodeStats periode, int limite = 5);
IReadOnlyList<TopClient> ObtenirTopClients(PeriodeStats periode, int limite = 5);
IReadOnlyList<RepartitionStatut> ObtenirRepartitionStatuts(PeriodeStats periode);

// Data/ITarifRepository.cs
List<Service> ObtenirServices(bool seulementActifs = false);
int AjouterService(Service service);
void ModifierService(Service service);
List<TypeVetement> ObtenirTypesVetement();
int AjouterTypeVetement(string nom);
void ModifierTypeVetement(TypeVetement typeVetement);
decimal? ObtenirPrix(int serviceId, int typeVetementId);
List<Tarif> ObtenirTarifs();
void DefinirPrix(int serviceId, int typeVetementId, decimal prix);
void SupprimerPrix(int serviceId, int typeVetementId);
void DefinirPrixPlusieurs(IEnumerable<ModificationPrix> modifications);

// Data/IUtilisateurRepository.cs
IReadOnlyList<UtilisateurListeItem> ObtenirTous();
Utilisateur? ObtenirParId(int id);
int CompterAdminsActifs();
bool LoginExiste(string login, int? saufId = null);
ResultatChangementAdmin Modifier(UtilisateurListeItem utilisateur, int utilisateurCourantId);
ResultatChangementAdmin ChangerEtat(int id, bool actif, int utilisateurCourantId);
void ReinitialiserMotDePasse(int id, string hash);
Utilisateur? ObtenirParLogin(string login);
void MettreAJourMotDePasse(int utilisateurId, string nouveauHash, bool doitChanger);
int Ajouter(Utilisateur utilisateur);
```

Les signatures d’interface ci-dessus sont contractuelles; dans le code, plusieurs méthodes ont des corps par défaut qui lèvent `NotSupportedException` ou délèguent à une autre méthode. Lors du test, conserver aussi ces implémentations par défaut. Les méthodes manquantes (dépôts Paramètre, Fabrique/UoW, interfaces WhatsApp/Scanner, résultats et events complets) restent à ajouter pour atteindre la couverture totale.

