# Cahier des charges — reconstruction fidèle de Laundrypress

## 1. Objet et règle de fidélité

Ce document décrit l’application Laundrypress présente dans le dépôt au moment de sa rédaction. Il sert à répartir sa reconstruction en cinq lots GitHub. Le résultat intégré doit reproduire l’application actuelle sans changement fonctionnel, visuel ou de données : aucun écran, champ, règle métier, message, droit, valeur par défaut, raccourci ou comportement ne doit être ajouté, supprimé ou réinterprété.

Le dépôt et ses ressources sont la référence en cas d’ambiguïté : `Laundrypress.App`, `Database/schema.sql`, `Database/seed.sql`, les tests existants et les ressources WPF. Les lots sont une organisation du travail, pas une autorisation à faire évoluer le produit. La reconstruction doit notamment préserver les noms visibles, l’ordre du menu, les couleurs, les formats, les états de chargement/erreur et les intégrations réellement disponibles.

## 2. Produit et environnement

- Application de bureau Windows écrite en C# avec WPF et architecture MVVM.
- Persistance PostgreSQL, requêtes via Dapper/Npgsql, schéma SQL versionné et rejouable.
- Factures/reçus PDF, impression, lecture de QR et interactions WhatsApp.
- Tests automatisés xUnit, dont tests WPF en STA, tests de règles métier et tests d’intégration conditionnels.
- Identité affichée de l’application : **laundrypress**, en minuscules. Aucun ancien nom commercial ne doit rester dans l’interface, les PDF, messages ou données migrées.

## 3. Utilisateurs et autorisations

Les rôles existants sont strictement conservés :

| Rôle | Accès actuels |
|---|---|
| Admin | Tous les écrans et opérations autorisées par les règles métier. Gestion des utilisateurs, paramètres, tarifs et opérations réservées à l’administrateur. |
| Caissier | Tableau de bord, Commandes, Incidents, Dépôt, Retrait, Caisse, Clients et Rappels. |
| Opérateur | Tableau de bord, Commandes et Incidents. |

L’accès doit être vérifié dans la navigation et dans les services concernés, pas seulement en masquant les boutons. Préserver l’authentification, les mots de passe hachés, les comptes actifs/inactifs, les règles de changement obligatoire du mot de passe, la création éventuelle d’un mot de passe temporaire et les restrictions liées aux dernières fonctions d’administration. Ne jamais journaliser un mot de passe, un jeton, une chaîne de connexion ou une donnée secrète.

## 4. Parcours et fonctionnalités à reproduire

### 4.1 Démarrage, connexion et navigation

- Initialiser la base et appliquer le schéma idempotent à chaque démarrage; réserver les données de démonstration/seed à leur parcours prévu.
- Afficher la fenêtre de connexion, accepter les identifiants valides, refuser les comptes invalides ou inactifs et appliquer les règles de rôle/changement de mot de passe.
- Afficher la fenêtre de configuration de connexion à la base lorsqu’elle est nécessaire, sans divulguer les secrets.
- Ouvrir la fenêtre principale avec menu latéral et zone de contenu; garder l’ordre des écrans ci-dessous, les libellés, les icônes, les transitions et les autorisations.
- Gérer proprement erreurs globales, messages utilisateur, journalisation, fermeture et reprise des erreurs récupérables comme le fait la version de référence.

### 4.2 Écrans de navigation

| Ordre | Écran / libellé | Périmètre à conserver |
|---:|---|---|
| 1 | Dashboard — Tableau de bord | Salutation et date; cartes dépôts du jour, retraits du jour, recette du jour, retards, prêts non retirés et impayés selon les montants autorisés; actualisation et listes/commandes prioritaires prévues par l’écran. Une erreur de chargement doit rester explicite et récupérable selon le comportement existant. |
| 2 | Depot — Nouveau dépôt | Sélectionner un client ou en créer un rapidement; saisir son identité/contact et son consentement WhatsApp; composer une commande avec plusieurs lignes d’articles; pour chaque ligne choisir type d’article, service, quantité, couleur, remarque et photo selon les champs disponibles; afficher prix et récapitulatif; appliquer échéance, urgence, remise et fidélité selon les droits; valider et générer un seul ticket/facture PDF pour toute la commande. |
| 3 | Commandes | Rechercher et filtrer (dont statut et retard); consulter liste, détail, articles, montants, paiements et historique; appliquer les transitions permises; signaler/consulter un incident lié; annuler selon rôle et paiements; renvoyer au lavage/en traitement selon l’action prévue; visualiser/imprimer/enregistrer la facture PDF; préparer le rappel et les messages disponibles. |
| 4 | Retrait | Retrouver une commande par recherche, numéro ou scan QR/barres pris en charge; afficher identité, lignes, montant dû et historique utile; enregistrer le retrait et le paiement associé; respecter les contrôles de statut, de montant et de rôle; produire le reçu correspondant. |
| 5 | Caisse | Consulter les paiements et le résumé de journée; filtrer/agréger selon les critères de l’écran; enregistrer les paiements via les modes existants (espèces, Mobile Money, carte); conserver la cohérence entre total, payé et solde, ainsi que les droits et traces utilisateur. |
| 6 | Incidents | Déclarer un incident pour une commande (perte, dommage ou autre), description et déclarant; consulter le détail et les noms du déclarant/résolveur; résoudre avec commentaire/traçabilité, date et utilisateur; filtrer et suivre l’état. |
| 7 | Clients | Rechercher et sélectionner un client; créer/modifier ses coordonnées; gérer l’acceptation WhatsApp; consulter fiche, historique des commandes, situation de paiement et fidélité; respecter l’unicité du téléphone et la validation existante. |
| 8 | Tarifs | Gérer services actifs et grille des prix par service/type de vêtement; activer/désactiver, créer/modifier tarifs et appliquer les contrôles de saisie. Tous les services actifs doivent rester disponibles pour chaque type d’article : tarif exact s’il existe, sinon tarif de référence le plus bas existant pour ce service; si aucun tarif de référence n’existe, appliquer le message et le blocage actuels qui demandent de définir un tarif. |
| 9 | Statistiques | Choisir les périodes prévues; consulter recettes quotidiennes, résumés de période, top services, top clients et répartition des statuts; graphiques, tableaux, formats et masquage des montants selon autorisation. Les plages de dates sont inclusives/exclusives selon les règles présentes dans les services. |
| 10 | Utilisateurs | Lister, créer, modifier, activer/désactiver et gérer les rôles/comptes selon les protections actuelles; préserver unicité du login sans distinction de casse, règles du dernier administrateur, changement de mot de passe et mot de passe temporaire. |
| 11 | Paramètres | Identité fixe laundrypress, paramètres du pressing (coordonnées/mentions utiles au ticket et à la facture), réglages applicatifs, messages et gabarits, configuration WhatsApp, options de rappel, sauvegarde/restauration et données de démonstration lorsqu’elles sont disponibles; contrôler les permissions et ne jamais exposer les secrets. |
| 12 | Rappels | Lister les commandes éligibles, montrer les coordonnées, l’état et l’historique pertinent; préparer/envoyer un rappel selon le canal configuré, le consentement et les règles de fréquence/éligibilité; inclure le PDF de facture/reçu selon les capacités du canal; enregistrer résultat et erreurs. |

Le menu actuel référence douze écrans. Toute référence ancienne à « onze écrans » est remplacée par cette liste constatée dans `Helpers/Ecrans.cs`.

### 4.3 Dépôt et règles articles/prix

- Une commande peut contenir plusieurs lignes d’articles (jusqu’à la limite métier actuelle de 50); un seul ticket et une seule facture récapitulent toutes les lignes.
- Chaque ligne conserve type, service, quantité positive, prix unitaire, couleur, remarque, photo éventuelle et libellé personnalisé éventuel.
- La dernière option du choix d’article est **Autre**. Elle permet de saisir un libellé libre; ce texte est sauvegardé et réaffiché comme article personnalisé. Ne pas remplacer le type technique « Autre » ni perdre le texte libre.
- Le champ Couleur par article est distinct du thème graphique de l’application. Conserver son format, son caractère facultatif, sa longueur maximale et sa restitution sur détail/ticket/facture comme dans le code.
- Tout service actif est proposé avec chaque vêtement. Choisir le tarif propre au couple s’il existe; sinon le prix de référence défini par la version actuelle. Ne pas inventer de tarif à zéro lorsqu’aucune référence n’existe.
- Calculer les sous-totaux, quantités, total de commande, urgence, remise et points de fidélité avec les règles et arrondis de la version actuelle; empêcher les incohérences et conserver les traces de l’utilisateur.

### 4.4 Cycle de vie d’une commande

Conserver les statuts exacts : `Recu`, `EnTraitement`, `Pret`, `Retire`, `Annule` (libellés UI inchangés). Tracer chaque changement dans l’historique avec ancien/nouveau statut, date, utilisateur et commentaire éventuel. Les transitions permises, leurs rôles, les montants déjà payés et les contrôles d’annulation/retrait restent ceux du code existant. Le passage à **Prêt** peut déclencher l’avis de disponibilité selon consentement, configuration et historique d’envoi; le message peut également être renvoyé manuellement depuis l’action prévue.

### 4.5 PDF, impression, QR et partage WhatsApp

- Générer le ticket/reçu et la facture PDF avec toutes les lignes de la commande, identité laundrypress, numéro unique, dates, prix, réductions, total, paiement/solde, mentions et couleurs de PDF définis actuellement.
- Préserver le QR de facture et les règles de validation/signature/secret; préserver le scanner de QR et ses erreurs explicites.
- WhatsApp dispose d’un mode lien (préparation d’un message destiné à être envoyé manuellement par l’utilisateur) et d’un mode API lorsque configuré. Ne pas présenter le mode lien comme un envoi automatique.
- Gérer consentement client, normalisation du numéro, gabarits et variables, reçu/rappel/avis prêt, historique `Prepare`/`Envoye`/`Echec`, messages d’erreur et règles d’éligibilité.
- En mode API, joindre le PDF à l’envoi comme document via le mécanisme d’upload média avant l’envoi du message. En mode lien, le lien WhatsApp ne sait pas joindre silencieusement un fichier local : générer/ouvrir le PDF et fournir le mécanisme actuel de copie/ajout manuel du document avant validation de l’envoi. Ne jamais annoncer qu’une pièce jointe a été envoyée si le canal ne l’a pas réellement fait.
- Les coordonnées de configuration WhatsApp, jetons et secrets ne doivent apparaître ni dans les logs ni dans les messages d’erreur.

## 5. Données et invariants de persistance

Le schéma courant comprend au minimum les entités suivantes (types/contraintes détaillés dans `Database/schema.sql`) :

| Table | Données et règles structurantes |
|---|---|
| `schema_version` | Versions idempotentes du schéma et descriptions (versions 1 à 6 présentes). |
| `utilisateur` | Nom, login unique, hash du mot de passe, rôle Admin/Caissier/Operateur, actif, changement obligatoire et date de création. |
| `client` | Nom, téléphone unique, email/adresse, points de fidélité non négatifs, consentement WhatsApp, création. |
| `service` | Nom unique, description, état actif. |
| `type_vetement` | Nom unique; inclut `Autre`. |
| `tarif` | Prix non négatif et unique par couple service/type. |
| `commande` | Ticket unique, client et déclarant, dates dépôt/prévue/retrait, statut contrôlé, urgence, remise, total, payé et remarque. |
| `ligne_commande` | Commande, type/service, quantité > 0, prix, couleur, remarque, photo binaire et `libelle_personnalise`. |
| `paiement` | Commande, montant positif, mode contrôlé, date, utilisateur. |
| `incident` | Commande, type, description, résolution, déclarant, date de résolution et résolveur. |
| `historique_statut` | Ancien/nouveau statut, date, utilisateur et commentaire. |
| `notification_client` | Commande/client, type Recu/Rappel/Pret, canal Lien/Api, statut Prepare/Envoye/Echec, détail, date et utilisateur éventuel. |
| `parametre` | Clé/valeur de configuration; `nom_pressing` est normalisé à `laundrypress`. |

Préserver les clés étrangères, contraintes, index, conventions de nombres, dates sans fuseau si elles sont ainsi stockées, migrations idempotentes et compatibilité avec les bases existantes. L’initialisation rejoue le schéma à chaque lancement; le seed ne doit pas écraser les données utilisateur. Toute modification du schéma doit correspondre à une version/migration cohérente et avoir un test de conformité.

## 6. Interface et choix des couleurs

### 6.1 Direction visuelle à conserver

Interface WPF en français, nette et lisible, cartes sur fond gris clair, navigation anthracite, accent orange, états colorés avec contraste suffisant. Préserver dimensions, densité, espacements, rayons, typographies, icônes, animations, états hover/focus/disabled, indicateurs de progression/chargement, tiroirs/dialogues, ordre de tabulation et libellés observés dans les vues. Les composants partagés se trouvent notamment sous `Controls/` et `Resources/`; ne pas créer un deuxième système visuel parallèle.

### 6.2 Palette de référence

Les couleurs sont des valeurs de `Laundrypress.App/Resources/Couleurs.xaml`; les noms de ressources WPF font partie du contrat et ne doivent pas être renommés sans conserver les clés consommées.

| Usage | Clé(s) | Valeur(s) |
|---|---|---|
| Primaire orange | `CouleurPrimaire` | `#F97316` |
| Orange au survol / foncé / clair / anneau | `CouleurPrimaireSurvol`, `CouleurPrimaireFonce`, `CouleurPrimaireClair`, `CouleurPrimaireAnneau` | `#FF8A3D`, `#FF7A1A`, `#FFEDD5`, `#C2410C` |
| Fond / carte | `CouleurFondApp`, `CouleurCarte` | `#F3F4F6`, `#FFFFFF` |
| Panneau/menu | `CouleurAnthraciteProfond`, `CouleurMenuFond`, `CouleurMenuSurvolSolide` | `#111827`, `#1F2937`, `#374151` |
| Gris / indication / bordure / séparateur | `CouleurGrisSecondaire`, `CouleurGrisIndication`, `CouleurGrisBordure`, `CouleurGrisSeparateur` | `#4B5563`, `#626B76`, `#D1D5DB`, `#E5E7EB` |
| Succès | `CouleurSucces`, `CouleurSuccesClair` | `#2E9E5B`, `#EAF7EF` |
| Danger | `CouleurDanger`, `CouleurDangerSurvol`, `CouleurDangerFonce`, `CouleurDangerClair` | `#D64545`, `#B53535`, `#962929`, `#FDECEC` |
| Information | `CouleurInfo`, `CouleurInfoClair` | `#3B82F6`, `#EFF6FF` |
| Texte principal / secondaire / discret | `CouleurTexte`, `CouleurTexteSecondaire`, `CouleurTexteDiscret` | `#1F2937`, `#4B5563`, `#626B76` |
| Statuts : reçu / traitement / prêt / retiré / annulé | `CouleurStatutRecu`, `CouleurStatutEnTraitement`, `CouleurStatutPret`, `CouleurStatutRetire`, `CouleurStatutAnnule` | `#3B82F6`, `#F59E0B`, `#2E9E5B`, `#6B7280`, `#D64545` |
| Menu texte | `CouleurMenuTexte` | `#FFFFFF` |

La palette inclut aussi des variantes accessibles, fonds/textes de badges, états désactivés, bordures, transparences et brosses dérivées. Reprendre toutes les clés existantes et les contrôles de contraste de `Helpers/PaletteAccessibilite.cs`; le tableau ci-dessus est un index des principales couleurs, pas une permission d’omettre les ressources secondaires. Les couleurs d’articles saisies par l’employé et les couleurs de la facture PDF suivent leurs règles propres.

Inventaire complet des clés `Color` de la ressource de référence (les doublons de valeur sont volontairement conservés, car les noms sont utilisés par les vues et styles) :

```text
CouleurPrimaire=#F97316; CouleurPrimaireSurvol=#FF8A3D; CouleurPrimaireFonce=#FF7A1A
CouleurPrimaireClair=#FFEDD5; CouleurPrimaireAnneau=#C2410C; CouleurVoileChargement=#99F3F4F6
CouleurFondApp=#F3F4F6; CouleurCarte=#FFFFFF; CouleurAnthraciteProfond=#111827
CouleurMenuFond=#1F2937; CouleurMenuSurvolSolide=#374151; CouleurGrisSecondaire=#4B5563
CouleurGrisIndication=#626B76; CouleurGrisBordure=#D1D5DB; CouleurGrisSeparateur=#E5E7EB
CouleurAccent=#F97316; CouleurAccentSurvol=#C2410C; CouleurAccentClair=#FFEDD5
CouleurAccentVetementTransparente=#FED7AA; CouleurPantalonTransparente=#181F2D3D
CouleurSucces=#2E9E5B; CouleurSuccesClair=#EAF7EF
CouleurDanger=#D64545; CouleurDangerSurvol=#B53535; CouleurDangerFonce=#962929
CouleurDangerClair=#FDECEC; CouleurDangerAnneau=#33D64545
CouleurInfo=#3B82F6; CouleurInfoClair=#EFF6FF
CouleurTexte=#1F2937; CouleurTexteSecondaire=#4B5563; CouleurTexteDiscret=#626B76
CouleurTexteSurPrimaire=#1F2937; CouleurTexteDiscretAccessible=#626B76
CouleurTexteMenuAccessible=#FFFFFF; CouleurTexteSurAnthracite=#FFFFFF
CouleurTexteAccentAccessible=#1F2937; CouleurTexteDangerAccessible=#8C2626
CouleurTexteSuccesAccessible=#176138; CouleurTexteInfoAccessible=#1D4FA3
CouleurFondAccentAccessible=#FFEDD5; CouleurDangerBouton=#A52F32
CouleurDangerBoutonSurvol=#8C2626; CouleurDangerBoutonPresse=#711E22
CouleurStatutRecuTexte=#1E4A8A; CouleurStatutRecuFond=#EAF2FF
CouleurStatutEnTraitementTexte=#754000; CouleurStatutEnTraitementIndicateur=#8A4B00
CouleurStatutEnTraitementFond=#FFF3D6; CouleurStatutPretTexte=#176138
CouleurStatutPretFond=#EAF7EF; CouleurStatutRetireTexte=#4B5563
CouleurStatutRetireFond=#F3F4F6; CouleurStatutAnnuleTexte=#8C2626
CouleurStatutAnnuleFond=#FDECEC; CouleurTypeIncidentPerteFond=#FDECEC
CouleurTypeIncidentDommageFond=#FFEDD5; CouleurTypeIncidentAutreFond=#F3F4F6
CouleurBordure=#D1D5DB; CouleurBordureSurvol=#9CA3AF; CouleurSeparateur=#E5E7EB
CouleurFondSurvol=#E5E7EB; CouleurFondDesactive=#F3F4F6
CouleurPrimaireDesactive=#FFEDD5; CouleurDangerDesactive=#FDECEC
CouleurMenuSurvol=#374151; CouleurMenuActif=#374151; CouleurMenuTexte=#FFFFFF
CouleurMenuSeparateur=#4B5563
CouleurStatutRecu=#3B82F6; CouleurStatutEnTraitement=#F59E0B
CouleurStatutPret=#2E9E5B; CouleurStatutRetire=#6B7280; CouleurStatutAnnule=#D64545
CouleurTexteSurDanger=#FFFFFF; CouleurFocus=#C2410C
```

### 6.3 Vues et contrôles

Reproduire les vues de navigation et fenêtres existantes : `MainWindow`, `LoginWindow`, `ConnexionBaseWindow`, `ChangerMotDePasseWindow`, `MotDePasseTemporaireWindow`, `TicketApercuWindow`, `ApercuPhotoWindow`, `GalerieWindow`, `ScanQrWindow`, `SaisieTexteWindow`, `MessageDialogWindow` et les vues listées en §4.2. Inclure le comportement des champs personnalisés, boutons, dialogues, listes vides, erreurs, images, aperçu/impression et raccourcis. Toute liaison WPF à une propriété en lecture seule doit rester explicitement OneWay; le chargement des vues ne doit produire aucune erreur de binding.

## 7. Qualité, conformité et critères de réception

La reconstruction est acceptée uniquement si :

1. Elle compile en Release et toute la suite de tests présente sur la branche passe; les tests d’intégration restent conditionnels à `LAUNDRYPRESS_TEST_DB` et refusent une base dont le nom n’est pas suffixé par `_test`.
2. Les parcours dépôt multi-articles → ticket/facture → traitement → prêt/notifier → retrait/paiement → historique fonctionnent de la même manière que la référence.
3. Les permissions des trois rôles, transitions, calculs, tarification, fidélité, consentement et annulation ont les mêmes résultats que la référence.
4. Les migrations partent d’une base neuve et d’une base existante sans perte de données; pas de secret affiché/logué.
5. Toutes les vues s’instancient et passent Measure/Arrange/UpdateLayout sous STA sans exception ni erreur de binding.
6. Comparaison écran par écran et PDF par PDF avec la référence : mêmes contenus, ordre, libellés, valeurs, palette, hiérarchie, états et actions. Toute différence est un défaut, même si elle paraît améliorer l’ergonomie.
7. WhatsApp Link et API sont distingués honnêtement; reçu PDF joint en API et procédure manuelle documentée en lien; résultats d’envoi enregistrés.
8. Aucune référence de marque antérieure ne subsiste dans le code source, ressources, base migrée, gabarits, journaux visibles, ticket, PDF ou documentation livrée.

## 8. Organisation GitHub : cinq tâches parallèles

Chaque personne travaille dans une branche dédiée issue du même commit de référence et ouvre une Pull Request (PR) vers la branche d’intégration. La PR doit rester limitée au lot attribué, expliquer les fichiers touchés, joindre tests/résultats et éviter toute retouche opportuniste. Les noms de lot ci-dessous peuvent être utilisés tels quels dans les Issues.

### Tâche 1 — Socle, base de données, sécurité et démarrage

**Issue :** `Reconstruction fidèle — socle, PostgreSQL et sécurité`  
**Responsable :** Personne 1

**Périmètre :** initialisation WPF/MVVM, configuration non secrète, fabrique de connexions ouvertes, schéma/versionnage/seed, repositories partagés, migrations idempotentes et séquences, erreurs de base, journalisation, services d’authentification/session, rôles, navigation et contrôles de démarrage/arrêt.

**Fichiers principalement concernés :** `App.xaml*`, `Data/`, `Services/AuthService.cs`, `Services/Session.cs`, `Services/NavigationService.cs`, `Helpers/Ecrans.cs`, modèles/contrats partagés, `Database/schema.sql`, tests auth/DB/conformité. Les autres personnes proposent à cette personne les changements de schéma nécessaires; une seule PR propriétaire modifie le fichier maître du schéma.

**Acceptation :** rôles et accès identiques au tableau §3; schéma compatible et idempotent; aucune fuite de secrets; aucun autre lot ne redéfinit connexion, session ou contrat de données.

### Tâche 2 — Clients, fidélité et incidents

**Issue :** `Reconstruction fidèle — relation client, fidélité et incidents`  
**Responsable :** Personne 2

**Périmètre :** écran et ViewModel Clients, recherche/fiche/historique, création/modification, téléphone/email/adresse, consentement WhatsApp, points et règles de fidélité; déclaration, liste, détail, filtres et résolution des incidents avec traçabilité déclarant/résolveur.

**Fichiers principalement concernés :** `Views/ClientsView*`, `ViewModels/ClientsViewModel.cs`, `Services/ClientService.cs`, `Services/FideliteService.cs`, `Views/IncidentsView*`, `ViewModels/IncidentsViewModel.cs`, `Services/IncidentService.cs`, modèles/DTOs propres et tests associés. Le schéma est demandé à la Personne 1 et non modifié dans cette branche.

**Acceptation :** unicité téléphone, consentement, calculs fidélité, historique et permissions ont les mêmes résultats que la version actuelle; tout incident conserve déclaration et résolution auditable.

### Tâche 3 — Production et cycle des commandes

**Issue :** `Reconstruction fidèle — dépôts, commandes, retraits et caisse`  
**Responsable :** Personne 3

**Périmètre :** dépôt multi-lignes, client rapide, articles personnalisés Autre, choix couleur par ligne, photos, services/prix, urgence/remise, commande, recherche/détail/actions, statuts/historique, Retrait, paiement/Caisse, tickets/factures PDF, impression, QR et scans.

**Fichiers principalement concernés :** `Views/DepotView*`, `Views/CommandesView*`, `Views/RetraitView*`, `Views/CaisseView*`; ViewModels correspondants; `Services/Depot*`, `CommandeService`, `RetraitService`, `PaiementService`, `CaisseService`, `FactureService`, `RecuService`, `TicketService`, `FacturePdf`, `Data/CommandeRepository`, `PaiementRepository`, modèles et tests. Contrats de schéma sont transmis à la Personne 1.

**Acceptation :** jusqu’à 50 lignes par commande, une facture par commande, option Autre et couleur par ligne, prix de référence et calculs fidèles; transitions/retrait/paiements et sorties PDF/QR correspondent à la référence.

### Tâche 4 — Tableau de bord et statistiques

**Issue :** `Reconstruction fidèle — dashboard et statistiques`  
**Responsable :** Personne 4

**Périmètre :** cartes et listes prioritaires du Dashboard; calculs journaliers; retards, commandes prêtes et soldes; Statistiques et toutes les périodes, séries, agrégations, tops, répartition par statut et graphiques.

**Fichiers principalement concernés :** `Views/DashboardView*`, `ViewModels/DashboardViewModel.cs`, `Views/StatistiquesView*`, `ViewModels/StatistiquesViewModel.cs`, `Services/StatsService.cs`, `Data/StatsRepository.cs`, helpers/DTOs graphiques et tests unitaires/intégration correspondants. Tout ajout de table/colonne passe par la Personne 1.

**Acceptation :** chiffres identiques pour mêmes données/date/rôle; dates et bornes correctement typées; données financières masquées quand l’autorisation l’impose; écrans et graphiques chargés sans exception ni erreur de binding.

### Tâche 5 — Expérience visuelle, tarifs, paramètres et communications

**Issue :** `Reconstruction fidèle — thème, tarifs, paramètres et WhatsApp`  
**Responsable :** Personne 5

**Périmètre :** ressources de couleur et brosses, styles/contrôles partagés, accessibilité/contraste, Tarifs, Paramètres, Rappels, configuration/gabarits WhatsApp, envoi API/lien, pièce jointe PDF, avis prêt, historique de notification et tests de rendu/bindings. Cette tâche reproduit le thème existant; elle ne redessine pas l’application.

**Fichiers principalement concernés :** `Resources/`, `Controls/`, `Helpers/PaletteAccessibilite.cs`, `Views/TarifsView*`, `ViewModels/TarifsViewModel.cs`, `Views/ParametresView*`, `ViewModels/ParametresViewModel.cs`, `Views/RappelsView*`, `ViewModels/RappelsViewModel.cs`, `Services/WhatsApp*`, `Notification*`, `GabaritMessage.cs`, vues de fenêtre et tests UI/notifications. Les migrations SQL sont soumises à la Personne 1.

**Acceptation :** palette et clés WPF identiques (§6.2); contraste et interactions existants conservés; tarifs/services cohérents avec dépôt; opt-in et historique respectés; API joint réellement le PDF, mode lien demande la pièce jointe manuelle; avis Prêt fonctionne avec les mêmes règles.

## 9. Règles d’intégration entre les cinq personnes

1. Geler un commit de référence avant la création des cinq branches; ne pas développer à partir de branches déjà modifiées différemment.
2. Documenter avant codage les signatures des contrats partagés (models, interfaces, statuts, ressources couleur). Toute évolution nécessaire doit être soumise dans une PR de contrat et approuvée avant que les autres lots s’y appuient.
3. La Personne 1 est propriétaire des changements à `Database/schema.sql`, `seed.sql`, connexion, session et navigation commune. Les demandes des lots 2–5 sont intégrées par cherry-pick contrôlé ou PR dédiée; une seule version de chaque fichier commun est conservée.
4. Aucun doublon de service/repository/ViewModel pour une même fonctionnalité. N’utiliser que les abstractions réellement nécessaires à la compatibilité des lots.
5. Les PR ne changent pas les règles produit. Toute différence avec les critères ci-dessus est bloquante et doit être corrigée avant fusion.
6. Fusionner dans cet ordre : lot 1 (contrats/socle), lots 2, 3 et 4 (fonctionnalités), lot 5 (intégration visuelle et communications), puis une PR de validation finale sans modification fonctionnelle.
7. Après chaque fusion : build Release, tests unitaires, tests d’écrans WPF STA; exécuter les tests PostgreSQL uniquement sur une base de test explicitement suffixée `_test` et via `LAUNDRYPRESS_TEST_DB`.
8. La recette finale utilise le même scénario de données et les mêmes paramètres que la version de référence. Archiver résultats de tests et captures d’écran/exports PDF comparatifs dans les PR.

## 10. Références du dépôt

- Schéma : `Database/schema.sql`; données initiales : `Database/seed.sql`.
- Routes et ordre : `Laundrypress.App/Helpers/Ecrans.cs`.
- Autorisations : `Laundrypress.App/Services/AuthService.cs` et services métier associés.
- Palette : `Laundrypress.App/Resources/Couleurs.xaml`, contrôles et ressources WPF; vérification contraste : `Laundrypress.App/Helpers/PaletteAccessibilite.cs`.
- Sources de vérité des parcours : vues `Laundrypress.App/Views/`, ViewModels `Laundrypress.App/ViewModels/`, services et dépôts `Laundrypress.App/Services/` et `Laundrypress.App/Data/`.
- Tests et configuration d’intégration : `Laundrypress.Tests/` et `docs/tests-integration.md`.

