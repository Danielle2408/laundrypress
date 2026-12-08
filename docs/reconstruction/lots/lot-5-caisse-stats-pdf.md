# Lot 5 — Caisse, Dashboard, statistiques et factures

## 1. Identité

- Issue : `[Reconstruction fidèle] Caisse, analyses et documents PDF`
- Branche : `lot-5-<nom>`
- Responsable : `Personne 5 : ______`
- Charge/fichiers/lignes/tests : à calculer après inventaire.

## 2. Périmètre fonctionnel

Caisse et paiements/résumés, Dashboard et statistiques, génération de facture PDF et QR signé, exports liés. Cette attribution suit la proposition à confronter au graphe; dépendance aux commandes nécessaire.

## 3. Fichiers du lot

`Views/CaisseView*`, `DashboardView*`, `StatistiquesView*`, ViewModels associés; `CaisseService`, `PaiementService`, `StatsService`, `FactureService`, `QrSecretService`, `FacturePdf`, `CouleursPdf`; repositories Paiement/Stats/paramètre QR selon attribution, modèles de reçu/facture/stats, helpers statistiques, export CSV; tests Caisse/Paiement/Stats/FactureQr/Graphique/monnaie. Unicité finale exigée.

## 4. Contrats utilisés hors lot et fournis

Consomme données commande/client/paramètres et accès rôle; fournit paiements, reçus, rapports/statistiques, facture et payload QR aux lots 3/4. Décider ownership `PaiementRepository` et `FactureService` sur le graphe d’imports avant démarrage.

## 5. Spécification fichier par fichier

Recopier requêtes SQL exactes de `StatsRepository` et `PaiementRepository`, types Dapper et casts de dates/valeurs optionnelles; méthodes : résumé du jour, recettes par jour, résumé de période, top services, top clients, répartition statuts. Recopier les ViewModels et rendu PDF élément par élément.

## 6. Données et SQL

Dashboard utilise commande, ligne, paiement et période locale; statistiques masquent les montants selon rôle. `COUNT`/`SUM` PostgreSQL et nullabilité doivent correspondre aux types de DTO. SQL canonique donné au propriétaire Lot 1.

## 7. Interface

Caisse: liste/filtre/agrégat et saisie des modes; Dashboard: cartes et données jour; Statistiques: filtres date, séries, tops et répartitions; PDF: page, logo, QR et sections exactes. Captures golden à valeurs stables sans renseignements personnels.

## 8. Règles métier avec exemples chiffrés

Reprendre exemples chiffrés des tests de Caisse, Paiement et Stats. `Admin` et `Caissier` peuvent consulter recette; opérateur ne reçoit aucun montant de recette. Le résumé journalier s’appuie sur dates et états du schéma, non sur données ajoutées.

## 9. Textes et messages

Énumérer labels des cartes, périodes, graphiques, états vides/erreur, erreurs de paiement et chaînes PDF dans le catalogue; inclure variantes masquant les montants.

## 10. Tests à fournir (liste fermée)

`CaisseTests`, `DashboardHelpersTests`, `FactureQrTests`, `GraphiqueBarresTests`, `MonnaieHelperTests`, `StatistiquesHelpersTests`, `StatsServiceTests`, `StatsRepositoryIntegrationTests`.

## 11. Leçons à ne pas répéter

Dates en `CAST(@jour AS timestamp)`/bornes type explicite; paramètre nullable casté; count bigint et sum numeric nullable correctement mappés; recettes/impayés non demandés restent nulls; montants filtrés par droit; snapshot QR ne stocke pas secret.

## 12. Critères d’acceptation

Méthodes de stats testées base vide et peuplée; build/test verts; montants cachés; PDF modèle identique; QR validé; arbre visuel conforme; pas de requête fautive.

## 13. Liste de contrôle PR

Joindre SQL exact comparé, valeurs de fixture, résultats de test, snapshots PDF et aucune donnée sensible; changements hors lot refusés.

## 14. Annexe : fichiers de référence

À générer depuis l’inventaire CSV final.

