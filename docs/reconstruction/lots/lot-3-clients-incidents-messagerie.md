# Lot 3 — Clients, fidélité, incidents et messagerie

## 1. Identité

- Issue : `[Reconstruction fidèle] Clients, fidélité, incidents et communications`
- Branche : `lot-3-<nom>`
- Responsable : `Personne 3 : ______`
- Charge/fichiers/lignes/tests : à calculer après inventaire.

## 2. Périmètre fonctionnel

Clients/recherche/fiche/historique, téléphone et consentement; fidélité; incidents et résolution; messages Recu/Rappel/Pret, gabarits, WhatsApp lien/API, pièces jointes, journal notifications et écran Rappels.

## 3. Fichiers du lot

`Views/ClientsView*`, `ViewModels/ClientsViewModel.cs`, `ClientService.cs`, `ClientRepository.cs`, `Models/Client.cs`; Incidents View/ViewModel/service/repository/models; `RappelsView*`, `RappelsViewModel`; `NotificationClientService`, `NotificationRepository`, `INotificationRepository`, `ConfigurationWhatsApp`, `NotificationClient`, `GabaritMessage`, `RegleRappel`, `ErreurWhatsAppHelper`, `Services/Messagerie/**`; tests Client, fidélité, téléphone, incident, WhatsApp, notifications et éventuellement QR opt-in. Affectation finale CSV obligatoire.

## 4. Contrats utilisés hors lot et fournis

Consomme `CommandeService` pour détail/commande, `FactureService` pour le PDF, `ParametresService`, `AuthService`, `DbConnectionFactory`. Fournit interfaces de client/incident/notification, règles d’éligibilité, factory messagerie et modèles notification. SQL/repository signature à figer par lot.

## 5. Spécification fichier par fichier

Décrire chaque méthode de service/repository, SQL exact, casts, exceptions et transaction; numéro normalisé, consentement, PDF/media, API/template et UI. L’API Meta exige les modèles de message approuvés lorsque le message est initié hors fenêtre de conversation; reproduire le routage réel et ne pas prétendre qu’un lien web a envoyé un PDF.

## 6. Données et SQL

Tables : `client` (consentement WhatsApp), `incident` (déclarant/résolution/résolveur), `notification_client` (Recu/Rappel/Pret, Lien/Api, Prepare/Envoye/Echec). Schéma maître sous responsabilité Lot 1; les besoins de migration sont transmis par PR.

## 7. Interface

Clients, Incidents, Rappels; dialogues et aperçu photo utilisés depuis détail. Respecter recherches, filtres, listes, consentement, raisons de rappel, état vide/erreur, chargement, boutons resoumettre et actions de notification tels qu’en XAML.

## 8. Règles métier avec exemples chiffrés

Rappel seulement statut Pret; âge minimum en jours; plafond et intervalle; consentement WhatsApp et téléphone valide. Textes de refus exacts dans `RegleRappel` et §06. Fidélité et téléphone : utiliser formules et données de tests; les exemples chiffrés restent à copier de leurs tests.

## 9. Textes et messages

Tous gabarits WhatsApp et variables, libellés, messages d’échec API et états notification doivent figurer dans le catalogue exhaustif. Les secrets/IDs privés sont omis.

## 10. Tests à fournir (liste fermée)

`ClientServiceTests`, `FideliteServiceTests`, `IncidentServiceTests`, `MessagerieWhatsAppTests`, `NotificationClientServiceTests`, `NotificationRepositoryIntegrationTests`, `TelephoneHelperTests`. Intégration conditionnelle `_test`.

## 11. Leçons à ne pas répéter

Consentement obligatoire; consentement séparé de numéro valide; aucune fuite de jeton/connexion; mode lien manuel distingué de l’API; fichier joint uniquement confirmé par l’API; aucune tâche réseau bloquante sur UI; connexion DB ouverte et casts SQL exacts.

## 12. Critères d’acceptation

Tests et build verts; tous statuts/canaux/historiques visibles; consentement contrôlé; notification prêt/rappel fidèle; PDF téléversé et attaché en mode API; mode lien ne revendique aucun envoi auto; textes/snapshots inchangés.

## 13. Liste de contrôle PR

Prouver chaque chemin envoie/prépare/échoue, vérifier destinataire fictif, joindre résultats de tests et liste complète des fichiers attribués; pas de secrets.

## 14. Annexe : fichiers de référence

À exporter automatiquement du CSV final.

