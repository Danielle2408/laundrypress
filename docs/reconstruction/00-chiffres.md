# Chiffres et inventaire — état provisoire

## Référence

- HEAD : `3f5abf8231db72e4c3fb941f032a40247264eeac`
- Branche : `develop`
- État de travail : modifié; 355 chemins suivis annoncés par `git ls-files`, plus fichiers nouveaux non suivis. Les chiffres finaux doivent inclure une photographie propre et gelée.
- `appsettings.json` a été exclu des lectures. Les fichiers de configuration sensibles ne sont jamais exportés.

## Projets et packages observés

| Projet | Cible | Packages directs |
|---|---|---|
| `Laundrypress.App` | `net10.0-windows`, WPF, nullable, implicit usings | Npgsql `9.*`; Dapper `2.*`; BCrypt.Net-Next `4.*`; QuestPDF `2026.9.2`; QRCoder `1.9.0`; OpenCvSharp4, runtime.win et WpfExtensions `4.14.0.20261127` |
| `Laundrypress.Tests` | `net10.0-windows`, nullable, non packable | coverlet.collector `6.0.4`; Microsoft.NET.Test.Sdk `17.14.1`; xunit `2.9.3`; xunit.runner.visualstudio `3.1.4` |

`GalerieWindow` et `GalerieViewModel` sont retirés de la compilation Release par le `.csproj`; cette différence de configuration doit être conservée.

## Inventaire fonctionnel observé

- 12 routes de menu dans `Helpers/Ecrans.cs`.
- 23 fichiers XAML sous `Views` au relevé local; fenêtres et vues comprennent aussi aperçu photo/ticket, scan QR, connexion/configuration, dialogue, galerie et saisie.
- 18 ViewModels sous `ViewModels`.
- 39 fichiers `.cs` sous `Services`, 27 sous `Data`, 57 sous `Models` et 64 sous `Helpers` dans le contenu local courant.
- `Controls` contient 15 contrôles WPF avec XAML/code-behind, plus `.gitkeep`; les contrôles réutilisables incluent `GraphiqueBarres` et `LogoLP`.
- 13 tables dans le schéma SQL : `schema_version`, `utilisateur`, `client`, `service`, `type_vetement`, `tarif`, `commande`, `ligne_commande`, `paiement`, `incident`, `historique_statut`, `notification_client`, `parametre`.
- 6 versions de schéma insérées (1 à 6).
- Projet App : 46 fichiers XAML et 253 fichiers C# au relevé incluant les vues/contrôles; ces nombres comptent le répertoire de travail actuel et pas uniquement HEAD.
- 23 vues/fenêtres XAML : 12 UserControls de navigation et 11 fenêtres. `GalerieWindow` est exclue de la compilation Release par le `.csproj`.
- Une workflow GitHub Actions `.github/workflows/build.yml`; deux projets `.csproj` et une solution `.slnx`.

## Tests

53 fichiers C# de test/infrastructure ont été relevés, avec 373 attributs `[Fact]` ou `[Theory]` et trois tests conditionnels `FaitSiBaseDeTest` (376 déclarations de test). Ces nombres ne comptent pas les cas produits par `InlineData`/`MemberData` et ne sont donc pas le nombre d’exécutions xUnit. Les deux classes d’intégration dépendent de `LAUNDRYPRESS_TEST_DB`.

| Classe/fichier test | Tests déclarés |
|---|---:|
| `AccessibilitePaletteTests` | 8 |
| `AuthServiceTests` | 13 |
| `CaisseTests` | 11 |
| `ChargementVuesBindingTests` | 1 |
| `ClientServiceTests` | 12 |
| `CommandesAffichageTests` | 9 |
| `CommandeServiceTests` | 41 |
| `ConfigServiceTests` | 13 |
| `ConformiteSourceTests` | 8 |
| `CouleursStatutTests` | 2 |
| `DashboardHelpersTests` | 6 |
| `DbConnectionFactoryTests` | 3 |
| `DepotBrouillonTests` | 10 |
| `EcransTests` | 3 |
| `EnumTests` | 8 |
| `ErreurBaseHelperTests` | 1 |
| `EtatStatiqueCollection` | 0 |
| `FactureQrTests` | 10 |
| `FideliteServiceTests` | 8 |
| `GestionUtilisateursTests` | 4 |
| `GraphiqueBarresTests` | 1 |
| `GrillePrixTests` | 8 |
| `IcoWriterTests` | 3 |
| `ImageHelperTests` | 6 |
| `IncidentServiceTests` | 17 |
| `LoginWindowTests` | 1 |
| `LogoLPTests` | 3 |
| `MessagerieWhatsAppTests` | 13 |
| `ModelTests` | 5 |
| `MonnaieHelperTests` | 8 |
| `MotDePasseHelperTests` | 5 |
| `NotificationClientServiceTests` | 6 |
| `PaiementRetraitServiceTests` | 8 |
| `PaiementsRetraitsTests` | 4 |
| `ParametresPressingTests` | 23 |
| `ParametresServiceTests` | 11 |
| `PreferencesLocalesTests` | 4 |
| `RegleRetardTests` | 5 |
| `ReseauHelperTests` | 2 |
| `RessourcesTests` | 11 |
| `SauvegardeServiceTests` | 9 |
| `ScanQrViewModelTests` | 2 |
| `SessionTests` | 6 |
| `StatistiquesHelpersTests` | 6 |
| `StatsServiceTests` | 3 |
| `TarifServiceTests` | 20 |
| `TelephoneHelperTests` | 7 |
| `TicketServiceTests` | 3 |
| `UtilisateurServiceTests` | 2 |
| `WpfTestResources` | 0 |
| `BaseDeTestIntegration` | 0 |
| `NotificationRepositoryIntegrationTests` (`FaitSiBaseDeTest`) | 2 |
| `StatsRepositoryIntegrationTests` (`FaitSiBaseDeTest`) | 1 |
| **Total déclarations** | **376** |

Répartition provisoire par lot (les 376 déclarations, sans dérouler `InlineData`/`MemberData`) : Lot 1 = 75; Lot 2 = 102; Lot 3 = 65; Lot 4 = 88; Lot 5 = 46. La répartition des cas réellement exécutés, y compris données paramétrées et tests ignorés, reste à vérifier par le runner.

## Charge pondérée

Non calculée. Formule prescrite : lignes C# et SQL × 1; lignes XAML × 0,7; lignes de tests × 0,6; lignes ressources × 0,3. Les autres types seront classés selon les règles d’inventaire. Pour chaque lot, `charge = somme(lignes × poids)` et `écart = |charge - moyenne| / moyenne × 100`. L’équilibre cible est un écart maximal de 20 %.

## À compléter avant gel

Lignes/taille/SHA-256 par fichier; compte exact par dossier/type; total tests par classe et par lot; inventaire SQL complet; vues et fenêtres par rôle; tous services/dépôts/contrôles/packages; graphe d’imports; attribution unique de chaque fichier; charge équilibrée. Aucun nombre non mesuré ne sera présenté comme vérifié.

