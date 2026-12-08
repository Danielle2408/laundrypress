# Lot 4 — Dépôt, commandes, retrait, tickets et scan

## 1. Identité

- Issue : `[Reconstruction fidèle] Flux des commandes et retrait`
- Branche : `lot-4-<nom>`
- Responsable : `Personne 4 : ______`
- Charge/fichiers/lignes/tests : à calculer après inventaire.

## 2. Périmètre fonctionnel

Dépôt multi-articles, brouillon, choix type/service/couleur, article Autre, client rapide, photo, urgence et remise; consultation et recherche commandes; statuts/actions; retrait et scan QR; ticket/reçu de dépôt et impression.

## 3. Fichiers du lot

`Views/DepotView*`, `Views/CommandesView*`, `Views/RetraitView*`, `Views/ScanQrWindow*`, `Views/TicketApercuWindow*`, `Views/ApercuPhotoWindow*`, ViewModels correspondants; modèles DepotBrouillon/LigneBrouillon/LigneCommande/NouvelleCommande; `CommandeService`, `RetraitService`, `TicketService`, `RecuService`, `ImpressionService`; repositories de commande/client (propriété unique à décider), scanner/QR/photo et helpers associés; tests dépôt/commande/affichage/scan/image/ticket.

## 4. Contrats utilisés hors lot et fournis

Consomme Lot 1 auth/session/db; Lot 2 styles/tarifs/paramètres; Lot 3 Client/Fidelite/notification; Lot 5 Paiement/Facture selon le graphe final. Fournit `CommandeService` et lectures/actions nécessaires aux autres modules; pas de changement de signatures sans accord.

## 5. Spécification fichier par fichier

Inventorier bindings, modes, messages, limite des lignes et stockage de photo. Flux : construire brouillon; valider; persister commande et lignes dans unité de travail; écrire l’historique; afficher ticket; transmettre prêt/rappel au service de notification au bon point de transition. Les séquences exactes et erreurs sont à copier depuis méthodes/test.

## 6. Données et SQL

`commande`, `ligne_commande`, `historique_statut`; clés étrangères vers client/utilisateur/service/type. Les champs `couleur`, `photo`, `libelle_personnalise` et plusieurs lignes par commande doivent survivre aux lectures et éditions. SQL canonique via Lot 1.

## 7. Interface

Dépôt : lignes répétées, selection service/article, Autre avec saisie libre, quantité, couleur, remarque/photo, total et actions de sauvegarde. Commandes : recherche, filtres statut/retard, liste/détail/historique, actions selon rôle. Retrait : rechercher/scan et afficher solde. Scanner reçoit ses seules opérations caméra/QR. Les valeurs exactes de Grid, x:Name, binding et texte restent à exporter depuis chaque XAML.

## 8. Règles métier avec exemples chiffrés

Conserver les statuts et retards, total de commande et règles de transition de `CommandeService`; prix vient de `TarifService`; remise manuelle Admin; annulation commande payée Admin; pas de retrait non autorisé. La règle service/type contestée est pointée dans `ECARTS.md`.

## 9. Textes et messages

Catalogue `06-textes-et-messages.md` à compléter avec labels, validations, confirmations, erreurs de ticket/QR, scan et photos.

## 10. Tests à fournir (liste fermée)

`CommandesAffichageTests`, `CommandeServiceTests`, `DepotBrouillonTests`, `ImageHelperTests`, `PaiementRetraitServiceTests`, `PaiementsRetraitsTests`, `RegleRetardTests`, `ScanQrViewModelTests`, `TicketServiceTests`.

## 11. Leçons à ne pas répéter

Connexion ouverte avant transaction; casts SQL pour paramètres facultatifs; propriétés read-only liées OneWay; objets WPF (BitmapSource, FlowDocument, Visual) restent dans STA ou sont Freeze; aucun test ne dépend d’une session statique laissée connectée; ticket n’applique pas de frais d’urgence non prévu.

## 12. Critères d’acceptation

Parcours multi-lignes complet; une facture/reçu conforme par commande; Autre personnalisé et couleur persistés; scan QR uniquement; photos sûres; statuts et détails inchangés; tests WPF sous STA propres.

## 13. Liste de contrôle PR

Fichiers uniquement du lot; tests dépôt/commande/ticket/QR/STA; comparaison UI/texte/ticket; preuve qu’aucun objet Dispatcher-affine ne traverse le thread.

## 14. Annexe : fichiers de référence

À exporter depuis l’inventaire final.

