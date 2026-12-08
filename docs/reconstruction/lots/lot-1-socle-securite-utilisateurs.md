# Lot 1 — Socle, sécurité, navigation et utilisateurs

## 1. Identité

- Issue : `[Reconstruction fidèle] Socle, sécurité, navigation et utilisateurs`
- Branche : `lot-1-<nom>`
- Responsable : `Personne 1 : ______`
- Charge/fichiers/lignes/tests : à calculer après inventaire complet; ne pas estimer au jugé.

## 2. Périmètre fonctionnel

Démarrage WPF, configuration, connexion PostgreSQL, schéma et seed, dépôts d’identité, sessions, authentification, politiques de rôle, fenêtre Login/connexion base/changement et mot de passe temporaire, utilisateurs, navigation, journalisation et infrastructure de test commune.

## 3. Fichiers du lot

Attribuer les fichiers sous `App.xaml*`, `Data/` (hors dépôts propriétaires d’un autre module après validation du graphe), `Services/AuthService.cs`, `Services/Session.cs`, `Services/SessionGardeService.cs`, `Services/UtilisateurService.cs`, contrats partagés de démarrage, `Views/LoginWindow*`, `Views/ConnexionBaseWindow*`, `Views/ChangerMotDePasseWindow*`, `Views/MotDePasseTemporaireWindow*`, `Views/UtilisateursView*`, ViewModels associés et tests de sécurité/utilisateur. Ajouter `.slnx`, `.csproj`, `.gitignore`, CI, fixtures génériques et documentation transversale à un lot après inventaire; les chemins définitifs/empreintes sont à fournir dans l’inventaire.

## 4. Contrats utilisés hors lot et fournis

Consomme les interfaces de connexion, dépôts et rôles; fournit `Session`, `AuthService`, `UtilisateurService`, contexte utilisateur, `Ecrans`, résultats et `App.*` aux autres lots. Signatures complètes et empreintes de la référence dans `02-contrats-partages.md` restent à verrouiller.

## 5. Spécification fichier par fichier

Pour chaque chemin du §3, transcrire namespace, toutes signatures publiques, membres privés déterminants, constantes, exceptions, messages, SQL, flux, dépendances, rôles et thread. Aucun login/secret de configuration ne doit être copié. Le cycle exact d’authentification et les messages observés sont dans `01-architecture.md`, `04-regles-metier.md` et `06-textes-et-messages.md`.

## 6. Données et SQL

Propriétaire du fichier maître `Database/schema.sql`, `seed.sql`, `seed_demo.sql` et `DatabaseInitializer` après accord des demandes des lots. Préserver versions 1 à 6, migrations idempotentes, login unique insensible à la casse, séquences et seed uniquement sur base vierge. DDL exact à lire depuis `03-base-de-donnees.md`/sources avant production.

## 7. Interface

Fenêtres principales du lot : connexion utilisateur, connexion base, changement de mot de passe, mot de passe temporaire, gestion des utilisateurs, fenêtre principale et navigation. Reproduire chaque propriété de contrôle, grille, style, couleur, icône, texte et binding depuis XAML; l’instantané STA est obligatoire. `UtilisateursView` doit rester dans ce lot.

## 8. Règles métier avec exemples chiffrés

Rôles : Admin tous écrans; Caissier Dashboard/Commandes/Incidents/Depot/Retrait/Caisse/Clients/Rappels; Operateur Dashboard/Commandes/Incidents. Cinq échecs d’identifiants bloquent 30 secondes; compte inactif rejeté; mot de passe BCrypt; changement obligatoire si demandé. Ajouter exemples issus des tests et toutes les opérations protégées avant clôture.

## 9. Textes et messages

Reproduire exactement les chaînes d’authentification, validation, mot de passe et erreurs listées au catalogue. Il reste à extraire celles des XAML et des services Utilisateur complets.

## 10. Tests à fournir (liste fermée)

`AuthServiceTests`, `ChargementVuesBindingTests`, `ConfigServiceTests`, `ConformiteSourceTests`, `DbConnectionFactoryTests`, `EcransTests`, `EnumTests`, `ErreurBaseHelperTests`, `EtatStatiqueCollection`, `GestionUtilisateursTests`, `LoginWindowTests`, `ModelTests`, `MotDePasseHelperTests`, `ReseauHelperTests`, `SessionTests`, `UtilisateurServiceTests`, `WpfTestResources`. Les fichiers d’infrastructure sans attribut de test restent inclus dans le lot et dans la couverture. Reproduire tous les noms de méthode et leurs jeux de données depuis la référence.

## 11. Leçons à ne pas répéter

Connexion ouverte avant transaction/commande; paramètres PostgreSQL facultatifs typés; pas de secret dans les journaux; encodage UTF-8; état statique nettoyé/isolé en collection `EtatStatique`; erreur « injoignable » réservée à une vraie panne réseau; resynchronisation des séquences; une exception WPF ne doit pas fermer silencieusement l’application.

## 12. Critères d’acceptation vérifiables par commandes

`dotnet build -c Release`; `dotnet test`; tests d’authentification, accès, schéma, démarrage et bindings verts; aucun fichier hors lot; API publique inchangée.

## 13. Liste de contrôle de remise de la Pull Request

- Branche issue de la référence convenue; uniquement fichiers inventoriés du lot.
- Aucune donnée sensible ajoutée aux docs/logs/tests.
- Utilisateurs, Windows de connexion, session, rôles et démarrage comparés à la référence.
- Tests, build, empreintes SQL/projet et rapport d’avertissements joints.

## 14. Annexe : liste des fichiers de référence

À générer après gel de la référence, à partir de l’inventaire CSV; ne pas compléter manuellement avec des fichiers non suivis.

