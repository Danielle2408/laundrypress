# Plan de reconstruction de Laundrypress en cinq tâches

## Objectif

Répartir la reconstruction de l’application Laundrypress entre cinq personnes qui travaillent sur GitHub. Chaque personne reconstruit un lot distinct à partir de la même version de référence. Après intégration, le résultat doit être **identique à l’application de départ** : mêmes écrans, comportements, règles de gestion, textes français, couleurs, droits, données, fichiers PDF, messages et formats. Aucune amélioration, correction, traduction ou fonctionnalité nouvelle ne fait partie de ce travail.

La source de vérité est le code et les tests du commit choisi pour la reconstruction, pas un ancien prompt ni un document antérieur. Les noms de fichiers ci-dessous sont ceux constatés dans le dépôt. La personne chargée d’un lot doit inclure tous les fichiers de son module, y compris code-behind, ViewModel, service, dépôt, modèles propres, ressources et tests; elle ne modifie pas les fichiers attribués à une autre personne.

## Préparation Git commune

Le propriétaire du dépôt choisit et fige le commit de l’application actuelle, puis crée le tag `reference-v1` sur ce commit. Les cinq branches sont créées à partir de ce même tag :

| Personne | Branche GitHub à créer | Lot |
|---|---|---|
| Personne 1 | `reconstruction/lot-1-socle-utilisateurs` | Socle, base, authentification, navigation et utilisateurs |
| Personne 2 | `reconstruction/lot-2-design-tarifs-parametres` | Design system, couleurs, contrôles, tarifs et paramètres |
| Personne 3 | `reconstruction/lot-3-clients-incidents-whatsapp` | Clients, fidélité, incidents, rappels et WhatsApp |
| Personne 4 | `reconstruction/lot-4-depot-commandes-retrait` | Dépôt, commandes, retraits, tickets, photos et scan QR |
| Personne 5 | `reconstruction/lot-5-caisse-stats-factures` | Paiements, caisse, tableau de bord, statistiques et factures |

Chaque personne conserve sur sa branche les fichiers de référence des quatre autres lots. Elle reconstruit uniquement ses fichiers attribués. Les signatures publiques décrites ci-dessous restent stables : les lots peuvent donc être reconstruits séparément et leurs changements fusionnés sans se partager les mêmes fichiers métier. Les fichiers transverses cités au § « Propriété des fichiers partagés » ont un seul propriétaire.

### Procédure de branche et de Pull Request

1. `git fetch --all --tags`, puis `git switch --create reconstruction/lot-N-nom reference-v1`.
2. Examiner les fichiers de référence du lot et leurs tests avant de toucher au code. Reproduire les comportements présents, pas seulement les commentaires.
3. Ne modifier que les fichiers attribués au lot. Ne pas reformatter ni déplacer les fichiers d’un autre lot.
4. Exécuter `dotnet build -c Release` puis `dotnet test`. Les cinq personnes indiquent le résultat réel dans leur PR. Les tests PostgreSQL restent soumis à la configuration de test dédiée et aux règles de sécurité de la fixture.
5. Ouvrir une PR vers la branche d’intégration avec titre `[Lot N] Reconstruction identique — <nom du lot>`. Inclure commit de départ, liste des fichiers modifiés, commandes exécutées et résultats.
6. Le responsable de l’intégration vérifie qu’aucune différence produit n’a été introduite. Fusionner les PR après revue; ne pas fusionner directement les branches de travail entre elles.

### Propriété des fichiers partagés

| Fichiers transverses | Propriétaire unique | Règle pour les autres lots |
|---|---|---|
| `Laundrypress.App/App.xaml`, `App.xaml.cs`, `AssemblyInfo.cs`, `Laundrypress.App.csproj`, `Laundrypress.Tests/Laundrypress.Tests.csproj`, `Laundrypress.slnx`, `.gitignore`, `.github/workflows/build.yml` | Personne 1 | Ne pas modifier. Toute nouvelle dépendance ou inscription de ressource est demandée à Personne 1 avant PR. |
| `Database/schema.sql`, `Database/seed.sql`, `Database/seed_demo.sql` | Personne 1 | Envoyer les besoins de migration à Personne 1; ne pas modifier les scripts directement. |
| `App.*`, navigation, session et contrats d’identité | Personne 1 | Ne pas ajouter de service directement au conteneur statique. Fournir à Personne 1 le type et constructeur requis. |
| Dictionnaires et contrôles visuels partagés (`Resources/**`, `Controls/**`) | Personne 2 | Les autres lots consomment les clés existantes; toute nouvelle clé/style est demandée à Personne 2. |
| Interfaces partagées d’un domaine | Lot qui possède le domaine | Signature publique inchangée. Une modification nécessaire est proposée à toutes les personnes avant d’être réalisée. |

## Fonctionnalités de référence à préserver

### Application, rôles et navigation

- Application de bureau Windows C# / WPF / MVVM, PostgreSQL, Dapper et Npgsql.
- Rôles exacts : `Admin`, `Caissier`, `Operateur`.
- Douze écrans de navigation dans cet ordre : Tableau de bord, Nouveau dépôt, Commandes, Retrait, Caisse, Incidents, Clients, Tarifs, Statistiques, Utilisateurs, Paramètres, Rappels.
- Admin : accès aux douze écrans. Caissier : Dashboard, Commandes, Incidents, Depot, Retrait, Caisse, Clients, Rappels. Opérateur : Dashboard, Commandes, Incidents.
- Les fenêtres de connexion, configuration de base, changement de mot de passe, mot de passe temporaire, scan QR, aperçu ticket, aperçu photo, saisie et dialogues font partie de l’application.
- Préserver sécurité des mots de passe, comptes inactifs, changement obligatoire, blocage temporaire après échecs, contrôles d’accès dans les services, journalisation et erreurs globales.

### Parcours métier

- **Dépôt** : choisir ou créer un client; enregistrer son consentement WhatsApp; saisir une ou plusieurs lignes d’articles, type, service, quantité, couleur, remarque et photo; choisir urgence; voir récapitulatif; enregistrer une commande et son ticket. Le brouillon peut contenir au plus 50 lignes; une ligne accepte une quantité de 1 à 999. L’article `Autre` permet un nom libre sauvegardé dans `libelle_personnalise`. La couleur est une propriété de chaque ligne.
- **Tarifs et services** : services et grille de prix par vêtement. Le code actuel propose tous les services actifs pour chaque type. Prix exact du couple lorsqu’il existe; sinon prix minimum défini pour le service. Sans aucun tarif pour ce service, aucun prix de référence n’est disponible. Cette règle est conservée même si elle diverge de la règle documentée dans l’ancien seed.
- **Commandes** : recherche, filtre par statut/retard, détails, lignes, historique, paiement, actions disponibles selon rôle; transitions contrôlées; déclaration d’incident; annulation protégée; relavage d’une commande prête réservé à Admin.
- **Statuts** : `Recu`, `EnTraitement`, `Pret`, `Retire`, `Annule`. Transitions : Recu→EnTraitement et EnTraitement→Pret par les trois rôles; Pret→Retire par Admin/Caissier; annulation Recu/EnTraitement/Pret par Admin/Caissier, mais commande déjà payée annulable par Admin seulement; Pret→EnTraitement (relavage) Admin seulement.
- **Retrait et fidélité** : recherche ou scan QR de ticket, vérification d’état/solde, paiement et confirmation de retrait; crédit des points à la remise effective. Points gagnés : une unité par tranche complète de 1 000 FCFA. Une remise de fidélité est proposée au seuil configuré; la consommation des points est transactionnelle.
- **Paiements et caisse** : modes stockés `Especes`, `MobileMoney`, `Carte`; cohérence entre total, paiements et montant restant; journalisation de l’utilisateur; résumé journalier, paiements, impayés et export CSV selon droits.
- **Incidents** : perte, dommage ou autre; commande, description, déclarant, état, résolution, date et utilisateur résolveur.
- **Clients** : recherche, création/modification, téléphone normalisé, email/adresse, historique de commandes, fidélité et consentement WhatsApp.
- **Rappels et messages** : notifications `Recu`, `Rappel`, `Pret`; canaux `Lien` et `Api`; états `Prepare`, `Envoye`, `Echec`; consentement et éligibilité contrôlés; historique conservé. L’avis de disponibilité est disponible lorsque le statut devient Prêt et peut être renvoyé manuellement.
- **WhatsApp** : le mode lien prépare le texte pour un envoi manuel; le mode API envoie via l’API et téléverse le document PDF comme média si la configuration et le modèle approuvé le permettent. Ne jamais prétendre qu’un PDF est joint dans le mode lien. Les identifiants et jetons ne sont jamais journalisés.
- **PDF et QR** : une facture unique par commande inclut toutes ses lignes. Préserver tickets `PR-AAAAMMJJ-NNNN`, reçus, facture, logo, dates, montants, mentions, palette PDF, QR signé et contrôle du scanner.
- **Dashboard et statistiques** : dépôts/retraits/recette jour, retards, commandes prêtes non retirées, impayés; périodes, recettes journalières, résumé, tops services/clients, répartition statuts, export CSV. Les montants restent cachés aux rôles non autorisés.
- **Paramètres** : coordonnées/mentions de pressing, règles de délais, urgence, fidélité et abandon, réglages de rappels, modèles de messages, WhatsApp, sauvegardes, démonstration, version application et version schéma. L’identité par défaut/forcée est `laundrypress`.

### Données persistées

Le schéma actuel contient : `schema_version`, `utilisateur`, `client`, `service`, `type_vetement`, `tarif`, `commande`, `ligne_commande`, `paiement`, `incident`, `historique_statut`, `notification_client`, `parametre`. Conserver contraintes, index, clés étrangères, types, ordre des migrations idempotentes et compatibilité de bases existantes. Le numéro de version le plus récent présent dans `Database/schema.sql` est 6. La mise à jour du schéma est exécutée à chaque démarrage; le seed de base vierge ne doit pas réinitialiser des données utilisateur.

### Identité visuelle et couleurs

Personne 2 conserve toutes les clés, brosses et styles de `Laundrypress.App/Resources/Couleurs.xaml`, les ressources d’icônes, typographie et dictionnaires fusionnés. Palette principale de référence : orange `#F97316`, survol `#FF8A3D`, orange clair `#FFEDD5`, fond `#F3F4F6`, carte `#FFFFFF`, menu `#1F2937`, texte principal `#1F2937`, succès `#2E9E5B`, danger `#D64545`, info `#3B82F6`. Statuts : Reçu `#3B82F6`, traitement `#F59E0B`, prêt `#2E9E5B`, retiré `#6B7280`, annulé `#D64545`. La ressource contient aussi variantes accessibles, badges et brosses dérivées : ne pas reconstruire seulement les couleurs principales, recopier la palette entière depuis la référence.

## Tâche 1 — Socle, authentification, navigation et utilisateurs

**Responsable : Personne 1**  
**Branche : `reconstruction/lot-1-socle-utilisateurs`**

### Travail attendu

- Reproduire le démarrage WPF, gestion globale des exceptions, journal, configuration, connexion PostgreSQL, fabrique de connexions ouvertes, Dapper, initialisation SQL, transactions, séquences, gestion des erreurs base et paramètres de connexion.
- Conserver les scripts SQL/versionnage/seed et l’assemblage des ressources dans le projet; conserver le CI et la solution.
- Reproduire AuthService, Session, garde de session, contexte utilisateur, hachage/règles mot de passe, droits, fenêtre Login, connexion base, changement de mot de passe, mot de passe temporaire et écran Utilisateurs.
- Reproduire la fenêtre principale, routes, ordre de navigation, icônes référencées et affichage selon rôle.
- Conserver `ThreadSta`, fixture de base de test, collection `EtatStatique` et infrastructure WPF partagée.

### Fichiers principaux détenus

`Laundrypress.App/App.xaml`, `App.xaml.cs`, `AssemblyInfo.cs`, `Laundrypress.App.csproj`, `Laundrypress.Tests/Laundrypress.Tests.csproj`, `Laundrypress.slnx`, `.gitignore`, `.github/workflows/build.yml`; `Database/**`; `Data/DbConnectionFactory.cs`, `ConnexionOuverteExtensions.cs`, `DapperConfiguration.cs`, `DatabaseInitializer.cs`, `FabriqueUniteDeTravail.cs`, `IUniteDeTravail.cs`, `UniteDeTravail.cs`, `UtilisateurRepository.cs`, `IUtilisateurRepository.cs`; `Services/AuthService.cs`, `Session.cs`, `SessionGardeService.cs`, `UtilisateurService.cs`, `IContexteUtilisateur.cs`, `NavigationService.cs`, `ConfigService.cs`, `MessageService.cs`; `Models/ParametresConnexion.cs`; `Helpers/Ecrans.cs`, `GardeSession.cs`, `GenerateurMotDePasse.cs`, `MotDePasseHelper.cs`, `RegleMotDePasse.cs`, `ReglesUtilisateurs.cs`, `Journal.cs`, `ErreurBaseHelper.cs`, `ThreadSta.cs`; vues/ViewModels de Login, connexion base, changements de mot de passe, utilisateurs, MainWindow, MessageDialogWindow et SaisieTexteWindow. Les contrats et tests génériques d’accès sont également à ce lot.

### Comment faire

1. Relever les constructeurs et signatures des classes statiques partagées `App.*` dans la référence; les figer avant le travail des autres lots.
2. Refaire l’initialisation de base d’après `DatabaseInitializer` et `schema.sql`; ne jamais exécuter une commande ou transaction avant ouverture explicite de connexion.
3. Refaire les écrans d’authentification et les transitions de session; vérifier permissions au service et au menu.
4. Refaire la gestion utilisateur en appliquant strictement les validations et protections du dernier administrateur.
5. Reproduire les tests de sécurité, session, utilisateur et démarrage.

### Tests de ce lot

`AuthServiceTests`, `ChargementVuesBindingTests`, `ConfigServiceTests`, `ConformiteSourceTests`, `DbConnectionFactoryTests`, `EcransTests`, `EnumTests`, `ErreurBaseHelperTests`, `GestionUtilisateursTests`, `LoginWindowTests`, `ModelTests`, `MotDePasseHelperTests`, `ReseauHelperTests`, `SessionTests`, `UtilisateurServiceTests`, `WpfTestResources`, `EtatStatiqueCollection` et `BaseDeTestIntegration`.

### Prompt à copier pour Personne 1

```text
Tu es la Personne 1 chargée du lot « Socle, authentification, navigation et utilisateurs » du dépôt Laundrypress. Travaille uniquement sur la branche reconstruction/lot-1-socle-utilisateurs, créée depuis le tag reference-v1. Le tag et le code qu’il désigne sont la source de vérité.

Objectif : reconstruire les fichiers détenus par ce lot à l’identique de la référence. Avant chaque changement, examine les fichiers originaux, tests, ressources et appels depuis les autres modules. Reproduis précisément les noms, signatures, comportements, messages, droits, SQL, ordre de démarrage et bindings. N’invente aucune règle et ne corrige aucun défaut apparent : la tâche est une reconstruction, pas une évolution.

Périmètre : App, solution/projets, pipeline CI, base PostgreSQL, SQL versionné/seed, DbConnectionFactory, connexion ouverte, transactions, Dapper, DatabaseInitializer, séquences, AuthService, Session, garde de session, utilisateurs, gestion des mots de passe, permissions, navigation, LoginWindow, ConnexionBaseWindow, ChangerMotDePasseWindow, MotDePasseTemporaireWindow, UtilisateursView, MainWindow et infrastructure de tests WPF/STA. Fichiers de test attribués : AuthServiceTests, ChargementVuesBindingTests, ConfigServiceTests, ConformiteSourceTests, DbConnectionFactoryTests, EcransTests, EnumTests, ErreurBaseHelperTests, GestionUtilisateursTests, LoginWindowTests, ModelTests, MotDePasseHelperTests, ReseauHelperTests, SessionTests, UtilisateurServiceTests, WpfTestResources, EtatStatiqueCollection et BaseDeTestIntegration.

Contrats à fournir aux autres lots : App.* et instances partagées, rôles, Session/AuthService, NavigationService, Ecrans, fabrique de connexion et d’unité de travail, IContexteUtilisateur, configuration partagée. Ne change pas une signature publique consommée hors de ton lot. Les demandes de changement passent d’abord par l’équipe entière; seul toi modifies App.xaml.cs, les projets, le schéma et les scripts seed.

Règles impératives : aucun fichier d’un autre lot modifié; aucun secret, mot de passe, jeton ou chaîne de connexion dans le code, tests, captures ou journaux; ne lis jamais appsettings.json; ne modifie pas les données utilisateur par un seed de démarrage; ne laisse pas un test connecté après son exécution; toute connexion est ouverte avant commande/transaction; conserver UTF-8 et les messages français exacts.

Vérifie les tests, notamment la collection EtatStatique, les accès par rôle, le dernier admin, le changement obligatoire de mot de passe, les migrations sur base existante et vierge, le binding de chaque fenêtre. Lance dotnet build -c Release puis dotnet test. Ouvre une Pull Request vers la branche d’intégration avec seulement les fichiers du lot et indique les commandes et résultats réels.
```

## Tâche 2 — Design system, couleurs, tarifs et paramètres

**Responsable : Personne 2**  
**Branche : `reconstruction/lot-2-design-tarifs-parametres`**

### Travail attendu

- Reproduire les ressources de couleur, brosses, icônes, typographie, boutons, champs, tableaux, contrôles partagés, contrastes et animations.
- Reproduire les vues et ViewModels `Tarifs` et `Paramètres`, gestion des services/types/prix, paramètres pressing, sauvegarde et données de démonstration.
- Reproduire logos géométriques, icône de l’application et helpers de création d’icône.
- Préserver les valeurs d’identité `laundrypress`, les labels UI, tous les défauts de paramètres et validations. Ne pas modifier la palette.

### Fichiers principaux détenus

`Resources/**`, `Controls/**`, `Views/TarifsView.xaml[.cs]`, `Views/ParametresView.xaml[.cs]`, `Views/GalerieWindow.xaml[.cs]`, `ViewModels/TarifsViewModel.cs`, `ViewModels/ParametresViewModel.cs`, `ViewModels/GalerieViewModel.cs`; `Services/TarifService.cs`, `ITarifLecture.cs`, `ParametresService.cs`, `IParametresService.cs`, `SauvegardeService.cs`, `DonneesDemoService.cs`; `Data/TarifRepository.cs`, `ITarifRepository.cs`, `ParametreRepository.cs`, `IParametreRepository.cs`, `IDepotSecretQr.cs`; modèles `Tarif`, `Service`, `TypeVetement`, `Parametre`, `ParametresPressing`, `ModificationPrix`; helpers de palette, contraste, ressources, paramètres et styles; logo et générateur d’icône. `Database/seed_demo.sql` reste au Lot 1 avec les autres scripts de base.

### Comment faire

1. Copier les 76 clés Color et leurs valeurs depuis `Resources/Couleurs.xaml`; conserver noms, brosses, styles et ordre de fusion.
2. Reproduire les contrôles partagés avec mêmes propriétés de dépendance, metadata, mode de binding, styles et animations.
3. Refaire la grille tarifaire et les règles de prix exactement comme `TarifService` et ses tests : service actif accessible pour chaque type; prix exact prioritaire; sinon minimum existant du service; null si le service n’a aucun tarif.
4. Refaire les paramètres depuis `ParametresPressing`, `ParametresService` et l’écran XAML, y compris défauts, validations et libellés. L’écriture SQL du schéma réinitialise `nom_pressing` à `laundrypress` au démarrage; reproduire ce comportement.
5. Refaire la galerie des composants de développement en conservant son exclusion de la compilation Release.
6. Vérifier tous les contrastes existants et les snapshots visuels de ces écrans.

### Tests de ce lot

`AccessibilitePaletteTests`, `CouleursStatutTests`, `GrillePrixTests`, `IcoWriterTests`, `LogoLPTests`, `ParametresPressingTests`, `ParametresServiceTests`, `PreferencesLocalesTests`, `RessourcesTests`, `SauvegardeServiceTests`, `TarifServiceTests`.

### Prompt à copier pour Personne 2

```text
Tu es la Personne 2 du projet Laundrypress. Travaille sur reconstruction/lot-2-design-tarifs-parametres depuis reference-v1. Reconstruis exactement le système visuel, Tarifs et Paramètres comme ils existent dans le code de référence. Ne change pas le produit.

Examine avant d’écrire toutes les ressources et tests du lot. Reproduis les 76 clés de couleur et valeurs de Resources/Couleurs.xaml, toutes les brosses/styles/templates, icônes, ressources fusionnées dans le même ordre, typographie, contrastes PaletteAccessibilite, contrôles WPF, logos, géométrie du logo, app.ico, Tarifs, Paramètres et GalerieWindow/GalerieViewModel (en conservant son exclusion de Release). Conserve dimensions, textes, bindings exacts et modes OneWay/TwoWay; une propriété de contrôle avec BindsTwoWayByDefault ne doit pas changer de comportement.

Reproduis TarifService, TarifsView, TarifsViewModel, dépôts tarif/paramètre et paramètres pressing. La règle actuelle à préserver est : service actif proposé sur chaque type; prix de couple s’il existe, sinon tarif minimum existant du service; null si aucun tarif n’existe pour ce service. Garde les contraintes et messages du code, ne remplis pas les cases absentes autrement. L’identité affichée/forcée reste laundrypress. Données seed/demo, sauvegarde, validation et format visuel restent fidèles.

Tes tests : AccessibilitePaletteTests, CouleursStatutTests, GrillePrixTests, IcoWriterTests, LogoLPTests, ParametresPressingTests, ParametresServiceTests, PreferencesLocalesTests, RessourcesTests, SauvegardeServiceTests et TarifServiceTests. Ne touche pas App.xaml/App.xaml.cs, projets, schéma central ni fichiers d’un autre lot; demande à Personne 1 toute inscription globale ou SQL. Ne lis jamais appsettings.json et n’inclus aucun secret dans ta PR.

Lance dotnet build -c Release puis dotnet test. Vérifie l’égalité des clés couleurs, contraste et vues avant d’ouvrir une PR reconstruction/lot-2-design-tarifs-parametres, limitée aux fichiers de ton lot, avec résultats exacts.
```

## Tâche 3 — Clients, fidélité, incidents, rappels et WhatsApp

**Responsable : Personne 3**  
**Branche : `reconstruction/lot-3-clients-incidents-whatsapp`**

### Travail attendu

- Reproduire gestion et recherche client, création/modification, téléphone, consentement, historique et fidélité.
- Reproduire incidents ouverts/résolus et attribution aux employés.
- Reproduire écran Rappels, règles d’éligibilité, historique notification et les trois types de message : facture reçue, rappel, commande prête.
- Reproduire WhatsApp par lien manuel et par API, modèles, upload et document PDF, gestion des erreurs, secrets masqués.

### Fichiers principaux détenus

`Views/ClientsView.xaml[.cs]`, `Views/IncidentsView.xaml[.cs]`, `Views/RappelsView.xaml[.cs]`; `ViewModels/ClientsViewModel.cs`, `IncidentsViewModel.cs`, `RappelsViewModel.cs`; `Services/ClientService.cs`, `FideliteService.cs`, `IFideliteService.cs`, `IncidentService.cs`, `NotificationClientService.cs`, `NotificationService.cs`, `Services/Messagerie/**`; `Data/ClientRepository.cs`, `IClientRepository.cs`, `IncidentRepository.cs`, `IIncidentRepository.cs`, `NotificationRepository.cs`, `INotificationRepository.cs`; modèles client/incident/notification/configuration WhatsApp; helpers téléphone, règles de rappel, gabarit, erreurs WhatsApp et convertisseurs incidents; migration SQL demandée à Personne 1.

### Comment faire

1. Reproduire normalisation téléphone et unicité en utilisant `TelephoneHelper`; consentement est une donnée du client et bloque l’envoi sans opt-in.
2. Reproduire les points : `floor(total / 1000 FCFA)` au retrait; remise à seuil configuré; débit de points transactionnel au dépôt.
3. Reproduire les incidents en écrivant déclarant, résolution, date et résolveur.
4. Reproduire l’éligibilité des rappels dans l’ordre exact : statut Pret; délai minimal; limite de rappels; intervalle; consentement; numéro valide.
5. Conserver les gabarits français et marqueurs permis. Respecter les modèles Meta approuvés pour le mode API; ne pas inclure de jeton dans ToString, logs, tests ou erreurs.
6. En mode lien, générer le document et guider l’ajout manuel; en API, téléverser le média puis transmettre le PDF comme document avant d’afficher un envoi réussi.

### Tests de ce lot

`ClientServiceTests`, `FideliteServiceTests`, `IncidentServiceTests`, `MessagerieWhatsAppTests`, `NotificationClientServiceTests`, `NotificationRepositoryIntegrationTests`, `TelephoneHelperTests`.

### Prompt à copier pour Personne 3

```text
Tu es la Personne 3 du projet Laundrypress. Ta branche est reconstruction/lot-3-clients-incidents-whatsapp, créée à partir du tag reference-v1. Reconstruis le module clients, fidélité, incidents, rappels et WhatsApp à l’identique.

Lis d’abord les vues et code-behinds, ViewModels, services, dépôts, modèles et tests originaux du lot. Recopie leurs textes, validations, bindings, filtres, commandes, SQL, messages et états. Reproduis ClientService/ClientRepository, normalisation téléphone, consentement, historique et points; IncidentService/Repository et déclaration/résolution auditable; notification Recu/Rappel/Pret et canaux Lien/Api avec statuts Prepare/Envoye/Echec; écran Rappels, gabarits, erreurs, historique et avis automatique de disponibilité.

Respecte exactement RegleRappel et ses raisons de refus, les valeurs ParametresPressing, les marques de temps, les variables de modèles et le traitement actuel des clients. Le consentement WhatsApp est requis. Meta exige les modèles approuvés appropriés en mode API. Le mode Lien ne joint pas un fichier local par lui-même; le mode API doit téléverser et joindre le PDF reçu avant d’annoncer l’envoi. Ne journalise ou n’affiche jamais jeton, secret ou chaîne de connexion.

Contrats externes à garder inchangés : ClientService consommé par Dépôt/Commandes; FideliteService consommé par Dépôt/Retrait; CommandeService et FactureService consommés par notifications; notification accessible aux vues qui ont déjà le droit correspondant. Si un contrat doit évoluer, documente la demande et fais valider avant de modifier une signature. Le schéma est modifié uniquement par Personne 1.

Tests attribués : ClientServiceTests, FideliteServiceTests, IncidentServiceTests, MessagerieWhatsAppTests, NotificationClientServiceTests, NotificationRepositoryIntegrationTests et TelephoneHelperTests. Garde intégration désactivée sans LAUNDRYPRESS_TEST_DB; la fixture doit protéger une base suffixée _test.

Ne touche à aucun fichier d’un autre lot, à App.xaml.cs, aux ressources partagées ou au schéma. N’ouvre pas appsettings.json. Lance dotnet build -c Release puis dotnet test et joins les résultats réels à ta PR dédiée.
```

## Tâche 4 — Dépôt, commandes, retrait, tickets, photos et scan QR

**Responsable : Personne 4**  
**Branche : `reconstruction/lot-4-depot-commandes-retrait`**

### Travail attendu

- Reproduire le brouillon à étapes Client / Articles / Récapitulatif, plusieurs articles, champ Autre, couleurs, remarques, photo, quantités, prix, urgence et fidélité.
- Reproduire création et recherche commandes, affichage/détail, historique et actions du cycle de statut.
- Reproduire retrait, lecture QR par caméra/image, aperçus photo et ticket; l’application lit les QR, pas de lecture code-barres à ajouter.
- Produire un ticket de commande contenant les lignes et un aperçu/impression fidèle.

### Fichiers principaux détenus

`Views/DepotView.xaml[.cs]`, `Views/CommandesView.xaml[.cs]`, `Views/RetraitView.xaml[.cs]`, `Views/ScanQrWindow.xaml[.cs]`, `Views/ApercuPhotoWindow.xaml[.cs]`, `Views/TicketApercuWindow.xaml[.cs]`; `ViewModels/DepotViewModel.cs`, `CommandesViewModel.cs`, `RetraitViewModel.cs`, `ScanQrViewModel.cs`; `Services/CommandeService.cs`, `RetraitService.cs`, `TicketService.cs`, `ImpressionService.cs`, `Services/Scan/**`; `Data/CommandeRepository.cs`, `ICommandeRepository.cs`; modèles Commande, LigneCommande, LigneBrouillon, DepotBrouillon, NouvelleCommande, NouvelleLigne, ticket, retrait et résultats; helpers ActionsCommande, TicketHelper, ValidationScan, ImageHelper, EtapesDepot, filtres/convertisseurs commandes et depot.

### Comment faire

1. Reproduire le brouillon qui survit aux navigations et se réinitialise à la déconnexion, sa limite de 50 lignes, limite de quantité, étapes et validations.
2. Chaque ligne conserve type/service/quantité/prix/couleur/remarque/photo/libellé personnalisé; un seul ticket par commande multi-lignes. Le serveur recalcule à partir des tarifs, ne fait pas confiance au prix envoyé par l’interface.
3. Reproduire numéro ticket `PR-AAAAMMJJ-NNNN`, collision, recherche/filtre, détail, historique et transitions exactes par rôle.
4. Scanner uniquement les QR selon le format et validations de référence. Respecter le thread STA/Dispatcher : ne jamais lire un objet WPF depuis un autre thread; figer les images seulement si nécessaire.
5. Garder les sorties ticket et photos strictement identiques; les PDF/factures sont à Personne 5.

### Tests de ce lot

`CommandesAffichageTests`, `CommandeServiceTests`, `DepotBrouillonTests`, `ImageHelperTests`, `PaiementRetraitServiceTests`, `PaiementsRetraitsTests`, `RegleRetardTests`, `ScanQrViewModelTests`, `TicketServiceTests`.

### Prompt à copier pour Personne 4

```text
Tu es la Personne 4 chargée du dépôt, commandes, retrait, tickets et scan QR dans Laundrypress. Utilise uniquement la branche reconstruction/lot-4-depot-commandes-retrait créée depuis reference-v1.

Reproduis exactement les fichiers originaux de ce lot : DepotView, CommandesView, RetraitView, ScanQrWindow, ApercuPhotoWindow, TicketApercuWindow et leurs code-behinds/ViewModels; DepotBrouillon, LigneBrouillon, NouvelleCommande/NouvelleLigne, modèles de commande, historique, ticket et retrait; CommandeService, RetraitService, TicketService, ImpressionService, scanner OpenCV/QR, repository commande et helpers de ces parcours. Consulte les tests avant implémentation. Ne crée pas un autre workflow.

Conserve les étapes Client/Articles/Récapitulatif, client rapide, consentement, commandes multi-lignes (50 lignes max), option Autre avec libellé libre, couleur propre à chaque article, quantité 1–999, remarques/photos, calculs serveur, urgences, remises, points, numérotation du ticket, filtres et transitions du statut par rôle. Le serveur relit les prix officiels; le prix unitaire transmis par l’écran n’est qu’indicatif. Préserve exactement erreurs, messages, limites et comportement de Repricer. Le scan est QR uniquement; ne rajoute aucun lecteur de code-barres. Les factures PDF et QR de facture sont attribués à Personne 5; conserve leurs contrats actuels.

Contraintes WPF : exécute toute vérification d’objet WPF dans son STA propriétaire; ne retourne hors STA que données simples ou objets Freeze. Les images/photo utilisent les octets selon le code actuel. Les bindings de propriétés read-only sont explicites OneWay.

Tes tests sont CommandesAffichageTests, CommandeServiceTests, DepotBrouillonTests, ImageHelperTests, PaiementRetraitServiceTests, PaiementsRetraitsTests, RegleRetardTests, ScanQrViewModelTests et TicketServiceTests. Paiements consommés au retrait restent au contrat du Lot 5; ne modifie pas PaiementService/PaiementRepository. Ne modifie aucun fichier d’un autre lot et ne touche pas au schéma SQL.

Lance dotnet build -c Release puis dotnet test; vérifie écrans, liens, tickets et STA. Ouvre une PR sur la branche d’intégration qui liste uniquement tes fichiers et le résultat des tests.
```

## Tâche 5 — Paiements, caisse, Dashboard, statistiques et factures

**Responsable : Personne 5**  
**Branche : `reconstruction/lot-5-caisse-stats-factures`**

### Travail attendu

- Reproduire enregistrement/liste des paiements, caisse journalière, résumé et impayés, exports CSV.
- Reproduire Dashboard et tous ses compteurs, retards et montants selon droits.
- Reproduire statistiques et requêtes PostgreSQL/Dapper : séries par jour, résumés, top services/clients, répartition statuts.
- Reproduire facture PDF, reçu de paiement et QR/signature utilisés avec factures; une facture rassemble toutes les lignes d’une commande.

### Fichiers principaux détenus

`Views/CaisseView.xaml[.cs]`, `Views/DashboardView.xaml[.cs]`, `Views/StatistiquesView.xaml[.cs]`; ViewModels Caisse/Dashboard/Statistiques; `Services/CaisseService.cs`, `PaiementService.cs`, `StatsService.cs`, `FactureService.cs`, `RecuService.cs`, `QrSecretService.cs`, `Services/Pdf/**`; `Data/PaiementRepository.cs`, `IPaiementRepository.cs`, `StatsRepository.cs`, `IStatsRepository.cs`; modèles Paiement, PaiementDetail, JourneeCaisse, ResumeJournee, ImpayesCaisse, FactureModele, RecuModele, QR/stats; helpers de périodes, monnaie, graphiques, cartes dashboard, export CSV, QR facture (`QrFactureHelper`); tests Caisse, paiements, stats, Dashboard, graphiques, facture/QR et export.

### Comment faire

1. Reproduire les écritures et requêtes de paiements, contraintes de montant, modes et traces utilisateur; maintenir compatibilité avec RetraitService de Personne 4.
2. Reproduire le résumé du jour et chaque méthode `StatsRepository`, en conservant tables/colonnes, types, paramètres, casts, bornes de dates et mapping Dapper actuels.
3. Respecter le rôle Admin/Caissier pour consulter recette; masquer les montants au rôle Opérateur.
4. Reproduire le Dashboard, ses erreurs récupérables et données prioritaires.
5. Reproduire templates PDF, formats, typographies, mentions, couleurs, paiements, solde, QR. FactureService doit produire une facture par commande et inclure toutes les lignes.

### Tests de ce lot

`CaisseTests`, `DashboardHelpersTests`, `FactureQrTests`, `GraphiqueBarresTests`, `MonnaieHelperTests`, `StatistiquesHelpersTests`, `StatsServiceTests`, `StatsRepositoryIntegrationTests`.

### Prompt à copier pour Personne 5

```text
Tu es la Personne 5 du projet Laundrypress, responsable des paiements, caisse, Dashboard, statistiques, facture PDF et reçus. Crée ta branche reconstruction/lot-5-caisse-stats-factures depuis reference-v1 et reconstruis uniquement les chemins de ton lot.

Avant d’écrire, lis les vues/code-behinds, ViewModels, services, dépôts, modèles, SQL et tests originaux. Reproduis les méthodes et signatures publiques consommées par le Retrait du Lot 4 et les Notifications du Lot 3. Ne change pas les contrats sans accord de l’équipe.

Conserve modes Especes/MobileMoney/Carte, contraintes de paiements/solde, Caissier/Admin autorisés à voir les recettes et masquage des montants pour l’Opérateur. Reproduis chaque requête de StatsRepository exactement avec ses paramètres PostgreSQL typés, casts de dates, bornes, noms de colonne et conversions Dapper. Les méthodes sont résumé du jour, recettes par jour, résumé de période, top services, top clients et répartition des statuts. Vérifie les résultats base vide et après insertions avec la fixture intégration existante, sans utiliser autre base que la base dédiée _test.

Reproduis les cartes Dashboard (dépôts/retraits/recette du jour, retards, prêts non retirés, impayés), chargements/erreurs/actions, caisse, statistiques et exports. Préserve tous les textes, dates, montants, formats et droits. Reproduis FacturePdf, RecuService, CouleursPdf, QrSecretService et facture QR : une facture par commande, toutes les lignes, les montants, remises, soldes, mentions, logo et couleurs identiques. Ne sauvegarde aucun secret dans les snapshots.

Tests attribués : CaisseTests, DashboardHelpersTests, FactureQrTests, GraphiqueBarresTests, MonnaieHelperTests, StatistiquesHelpersTests, StatsServiceTests et StatsRepositoryIntegrationTests. N’ajoute/modifie pas de fichiers détenus par une autre personne. Ne lis pas appsettings.json, n’inclus aucun secret et ne lance pas l’application en production.

Lance dotnet build -c Release puis dotnet test. Joins les résultats, vérifie les fichiers PDF/QR et les tests d’intégration autorisés, puis ouvre une PR limitée à reconstruction/lot-5-caisse-stats-factures.
```

## Ordre de fusion et recette commune

Les branches étant disjointes en fichiers, les travaux peuvent avancer en parallèle après gel des contrats. Ordre de fusion recommandé :

1. Lot 1, car il détient la solution, projet, base, cycle d’application, contrats et accès.
2. Lot 2, pour valider avant les écrans les ressources visuelles qu’ils consomment.
3. Lots 4 et 5, dans l’ordre dicté par leurs contrats de commandes et paiements; les deux peuvent être développés en parallèle depuis la référence.
4. Lot 3, qui consomme commandes/factures pour les notifications, après validation des signatures des deux services.
5. Validation finale sur la branche intégrée avec build/test, contrôle du diff de fichiers, captures comparatives des écrans et PDFs.

Scénario de recette final : connexion de chacun des trois rôles; accès refusés/autorisés sur les douze écrans; création client et consentement; dépôt multi-articles incluant `Autre`, couleurs et photo; tarifs exacts et fallback; ticket/facture unique; transitions statut et historique; incident déclaré/résolu; avis Recu/Pret; rappel éligible et non éligible; scan QR; retrait/paiements; points de fidélité; caisse, Dashboard, statistiques, export CSV; paramètres, sauvegarde et données démo. Les données de recette doivent être fictives et les mêmes à chaque comparaison.

## Conditions d’acceptation globale

- Les cinq branches partent du même tag `reference-v1` et ne modifient que leurs fichiers attribués.
- Même nombre et mêmes résultats de tests que la référence; aucun avertissement nouveau.
- Aucune erreur de binding au chargement WPF; les tests qui touchent WPF restent exécutés sur STA.
- Même palette, clés de ressources, textes français, valeurs par défaut, rôles, SQL, comportement, PDF et QR.
- Aucun secret, vrai nom de client, numéro de téléphone réel ou chaîne de connexion dans les prompts, journaux, captures ou fichiers documentaires.
- Aucune nouvelle fonctionnalité, aucune correction de règle métier et aucun changement visuel ne sont acceptés.

