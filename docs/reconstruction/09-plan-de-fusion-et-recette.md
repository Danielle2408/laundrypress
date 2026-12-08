# Plan de fusion et recette

## Préalables

1. Stabiliser une référence propre; consigner le SHA, créer le tag `reference-v1` par le propriétaire du dépôt.
2. Terminer l’inventaire de couverture et équilibrer les cinq lots à ±20 % de la moyenne.
3. Publier les contrats publics verrouillés et l’ordre de fusion validé par le graphe de compilation.
4. Vérifier que chaque fichier suivi appartient à un seul lot; inclure tests, CI, solution/projets, docs, icône et ressources.

## Ordre d’intégration provisoire

| Ordre | Lot | Raison |
|---:|---|---|
| 1 | Lot 1 — Socle, sécurité, données, navigation, utilisateurs | Fournit les contrats partagés et les accès. |
| 2 | Lot 2 — Design system, contrôles, tarifs, paramètres | Les autres vues consomment ses ressources; intégrer tôt si dépendances le confirment. |
| 3 | Lot 3 — Clients, fidélité, incidents, rappels et WhatsApp | Domaine relationnel et notifications. |
| 4 | Lot 4 — Dépôt, commandes, retraits, tickets/photos/scan | Flux opérationnel central. |
| 5 | Lot 5 — Caisse, stats/dashboard, factures/reçus/exports | Agrégats et documents utilisent le cycle des commandes. |

## Vérifications de chaque PR

- Branche partie du SHA/tag prévu; aucun fichier hors lot.
- Build Release sans erreur et sans avertissement nouveau.
- Tests unitaires du lot et suite complète réussis; test d’écrans WPF en STA, asserts et binding listener inclus.
- Tests d’intégration seulement si `LAUNDRYPRESS_TEST_DB` désigne une base suffixée `_test`.
- Textes, règles, contrats, DDL, palette et modèles de sortie comparés aux golden.
- Résumé de différences et liste de contrôle PR remplis.

## Recette fonctionnelle fixe à définir

Le dataset doit être déterministe, non personnel et créé sur la base de test : compte Admin, Caissier, Opérateur; clients avec/sans consentement; lignes tarifées et type `Autre`; commandes dans chaque statut, avec/délai dépassé, urgentes/remisées, payées/partielles/impayées; paiements des trois modes; incident ouvert/résolu; notifications de tous types/canaux/statuts. Les montants et dates exacts doivent provenir des tests de référence existants et seront copiés dans un fixture de recette.

Parcours : connexion et droits; dépôt de commande multi-lignes; aperçu/ticket/PDF; historique de transition; notification Recu; avis Pret; rappel éligible/non éligible; scan QR; retrait et paiement; recherche client/historique/fidélité; caisse; Dashboard; statistiques; incident; gestion utilisateur; paramètres/tarifs; sauvegarde et seed démo. Résultats attendus exacts encore à compléter avec les exemples des tests.

## Équivalence finale

`verifier-equivalence.ps1` n’existe pas encore et aucun résultat OK/KO n’a été produit. Le contrôle devra comparer fichiers hors exclusions au tag de référence pour le niveau A, puis comparer build, tests, bindings, golden visuels, SQL/textes et modèles pour niveau B.

