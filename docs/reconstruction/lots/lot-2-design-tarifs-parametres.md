# Lot 2 — Design system, tarifs et paramètres

## 1. Identité

- Issue : `[Reconstruction fidèle] Design system, tarifs et paramètres`
- Branche : `lot-2-<nom>`
- Responsable : `Personne 2 : ______`
- Charge/fichiers/lignes/tests : calcul après inventaire.

## 2. Périmètre fonctionnel

Ressources WPF, palette et accessibilité, styles et contrôles communs, écrans Tarifs et Paramètres, paramètres du pressing, sauvegarde et données de démonstration si dépendance/attribution confirmée.

## 3. Fichiers du lot

`Resources/**`, `Controls/**`, `Helpers/PaletteAccessibilite.cs`, `Helpers/ContrastHelper.cs`, `Helpers/CouleursStatut.cs`, Tarifs View/ViewModel/service/repository/modèles/tests; Paramètres View/ViewModel/service/repository/modèles/tests; `SauvegardeService`, `DonneesDemoService`, scripts seed associés ou réaffectés explicitement. Inclure `Resources/app.ico`, `LogoLP`, `LogoLPGeometrie`, `Interpolation`, `IcoWriter` selon le calcul de cohérence.

## 4. Contrats utilisés hors lot et fournis

Consomme `IParametresService`, `ITarifLecture`, `AuthService` et models communs; fournit `TarifService`, `ParametresService`, `ParametresPressing`, ressources dynamiques, contrôles et règles de tarif à Dépôt/Commande/Facture. Signatures complètes à verrouiller avant branches.

## 5. Spécification fichier par fichier

Recenser pour chaque dictionnaire la clé, valeur, ordre de merge, styles, TargetType, setters, triggers, template et brosse. Pour chaque contrôle, propriétés de dépendance, valeur par défaut, `BindsTwoWayByDefault`, events, animation et comportement clavier. Les valeurs Color sont consignées dans `05-design-system.md` et doivent rester identiques.

## 6. Données et SQL

La grille `tarif` est unique par couple service/type, prix numeric entier FCFA non négatif. `service.actif` pilote la disponibilité. La règle exacte de tarif de référence est contradictoire et doit être alignée sur les tests/courant de la référence, voir `ECARTS.md`; tout DDL est demandé au propriétaire du Lot 1.

## 7. Interface

`TarifsView` et `ParametresView` à décrire XAML élément par élément avant démarrage IA. Préserver validations, chargement, erreurs, focus et actions admin. Le thème est fusionné avant les vues dans l’application, mais l’ordre effectif de merge doit être extrait de `App.xaml`/`MainWindow.xaml`.

## 8. Règles métier avec exemples chiffrés

Seed de quatre services, huit vêtements nommés hors Autre et 16 tarifs initiaux; valeurs unitaires détaillées dans `Database/seed.sql`, à reporter en table. Tous services accessibles pour tous les types n’est pas affirmable sans réconciliation entre code courant, schéma et tests. Paramètres connus en §03.

## 9. Textes et messages

Extraire tous les labels, validations, boutons, tooltips, dialogues, messages d’erreur et messages de sauvegarde. Aucun libellé n’est traduit ou corrigé pendant la reconstruction.

## 10. Tests à fournir (liste fermée)

`AccessibilitePaletteTests`, `CouleursStatutTests`, `GrillePrixTests`, `IcoWriterTests`, `LogoLPTests`, `ParametresPressingTests`, `ParametresServiceTests`, `PreferencesLocalesTests`, `RessourcesTests`, `SauvegardeServiceTests`, `TarifServiceTests`.

## 11. Leçons à ne pas répéter

Liaisons read-only OneWay; contraste vérifié; pas d’hex hardcodé hors ressources/CouleursPdf; les références de ressource restent stables; PostgreSQL nullable typé; ne pas remplacer un paramètre existant ou renommer des clés.

## 12. Critères d’acceptation vérifiables par commandes

Test de comparaison palette; build/tests verts; comparaison des arbres visuels Tarifs/Paramètres et des textes; aucune clé de ressource manquante; aucun changement hors lot.

## 13. Liste de contrôle PR

Inclure empreintes ressources/icône/projet, test de contraste, snapshot, test tarif/paramètre, preuve de permission et liste des fichiers du lot.

## 14. Annexe : fichiers de référence

À générer de `inventaire-fichiers.csv` après réconciliation de tous les fichiers partagés.

