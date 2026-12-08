# Architecture observée

## Arbre logique

```text
Laundrypress.App/
  App.xaml[.cs]       cycle de vie WPF, instances applicatives partagées
  Controls/           contrôles WPF réutilisables
  Data/               connexions PostgreSQL, initialisation, Dapper, dépôts, unité de travail
  Helpers/            règles pures, formatage, commandes, navigation, images et conversions
  Models/              entités, paramètres, valeurs et résultats
  Resources/           couleurs, icônes, styles, géométrie de l'icône applicative
  Services/            services métier, PDF, scan et messagerie WhatsApp
  ViewModels/           état et commandes des vues
  Views/                vues, fenêtres modales/non modales et code-behind
Database/               schéma, seed initial et données de démonstration
Laundrypress.Tests/     tests xUnit, STA, tests unitaires et intégration conditionnelle
docs/                   guides et documentation produit/exploitation
```

## Démarrage observé dans `App.xaml.cs`

1. Le constructeur initialise QuestPDF en licence Community et abonne les handlers `DispatcherUnhandledException`, `AppDomain.CurrentDomain.UnhandledException`, `TaskScheduler.UnobservedTaskException`, fermeture de session Windows et changement de session.
2. `OnStartup` appelle le démarrage WPF de base, journalise `Info: Démarrage`, fixe `ShutdownMode.OnExplicitShutdown` et initialise le mapping Dapper.
3. `DatabaseInitializer.InitialiserAsync()` est exécuté via `Task.Run(...).GetAwaiter().GetResult()`. En cas d’erreur, journalisation puis `ConnexionBaseWindow`; annulation déclenche l’arrêt.
4. Après initialisation, journal `Info: Base initialisée`, puis cycle de connexion.
5. `LoginWindow` est affichée en modal; son événement Loaded journalise `Info: LoginWindow affichée`. Le succès de session écrit `Info: Connexion réussie`.
6. Si `DoitChangerMotDePasse`, `ChangerMotDePasseWindow` est affichée; annulation déconnecte puis recommence le cycle de connexion.
7. Les paramètres sont rechargés avant `MainWindow`. La fenêtre principale est affichée puis journal `Info: MainWindow affichée`.
8. La fermeture pour déconnexion redémarre le cycle de connexion; une fermeture normale appelle l’arrêt avec le motif `Fermeture de MainWindow`.
9. Le Dashboard doit écrire `Dashboard chargé` au moment exact trouvé dans son code-behind/ViewModel; ce point d’instrumentation doit être relevé lors de l’inventaire détaillé.
10. `OnExit`, `Shutdown` et `ArreterApplication` consignent raison et code de sortie; signature/texte exacts à confirmer dans le reste de `App.xaml.cs`.

## Instances partagées `App.*` visibles

Les instances statiques constatées : `BrouillonDepot`, `Config`, `Connexions`, `Auth`, `Utilisateurs`, `Stats`, `DonneesDemo`, `Parametres`, `Tarifs`, `Clients`, `Fidelite`, `UnitesDeTravail`, `Commandes`, `Paiements`, `Retraits`, `Recus`, `SecretQr`, `Factures`, `MessagerieWhatsApp`, `NotificationsClients`, `Caisse`, `Incidents`. Chaque service partage la fabrique/paramètres/contextes indiqués par son initialiseur dans `App.xaml.cs`; l’inventaire complet des types et méthodes doit être recopié dans `02-contrats-partages.md`.

## Flux applicatifs

```text
App -> ConfigService -> DbConnectionFactory -> DatabaseInitializer / repositories
LoginWindow -> LoginViewModel -> AuthService -> UtilisateurRepository -> Session
MainWindow -> MainViewModel -> NavigationService -> une des 12 vues
Vue -> ViewModel -> service métier -> dépôt(s) -> unité de travail/connexion PostgreSQL
CommandeService -> TarifService + ClientService + FideliteService + ParametresService
FactureService -> CommandeService + PaiementService + ParametresService + QrSecretService
NotificationClientService -> NotificationRepository + ClientRepository + FactureService + IMessagerieWhatsAppFactory
MessagerieWhatsAppFactory -> WhatsAppApiService ou WhatsAppLienService
```

## Couche de messages et d’erreurs

Le code utilise `Journal`, `MessageService`, `ErreurBaseHelper`, `ErreurWhatsAppHelper` et des résultats métier. Les messages exacts sont inventoriés séparément dans `06-textes-et-messages.md`; ne pas remplacer les erreurs métier par un message générique « base injoignable ». Les secrets de configuration ne sont pas des données de journal.

