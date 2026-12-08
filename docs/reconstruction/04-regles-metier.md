# Règles métier

## Création, calcul et numérotation des commandes

- Une commande associe un client, un utilisateur déclarant, date de dépôt, date prévue, statut, urgence, remise en pourcentage, total, payé et remarque.
- Une commande possède plusieurs `ligne_commande`; une ligne conserve type, service, quantité positive (limites 1 à 999 validées dans `CommandeService`), prix, couleur optionnelle, remarque, photo en octets et libellé personnalisé.
- Le brouillon global `App.BrouillonDepot` survit à la navigation et est réinitialisé lorsque la session se ferme. Il limite le dépôt à 50 lignes et retourne exactement `Maximum 50 lignes par commande` à la 51e; chaque quantité de ligne est de 1 à 999. La remarque générale est trimée puis tronquée à 250 caractères.
- `LigneBrouillon.SousTotal = Quantite × PrixUnitaire`; son résumé est `{Quantite} × {TypeVetementNom} — {ServiceNom}` et ses détails joignent couleur et remarque non vides avec ` · `.
- `DepotBrouillon.Repricer` recharge les tarifs officiels : une ligne sans prix (`null`) est retirée du brouillon et retournée comme retraitée; les lignes restantes reçoivent le nouveau tarif. `VersNouvelleCommande` clone le tableau photo en octets. `CommandeService` ignore systématiquement `NouvelleLigne.PrixUnitaire` transmis par l’UI et relit les tarifs côté serveur.
- L’option `Autre` existe dans `type_vetement`; le texte libre d’article est conservé dans `libelle_personnalise`.
- `CalculerDetail` additionne `quantite × prixUnitaire` de chaque ligne, multiplie par `1 + supplémentUrgence/100` si urgent, puis par `1 - remisePourcent/100` si remise positive, puis applique un seul arrondi à l’entier `MidpointRounding.AwayFromZero`. Il renvoie brut et total net. Les validations de remise et d’articles interviennent dans `CreerAsync`.
- `CalculerDatePrevue(dateDepot, urgent)` prend `dateDepot.Date`, ajoute `DelaiUrgenceJours` ou `DelaiStandardJours`, puis fixe l’échéance à 23:59:59. `RegleRetard` commence à vrai strictement après cette date.
- Le numéro est `PR-{date:yyyyMMdd}-{séquence:D4}`. Création réessaie les collisions avec `EssaisMaxTicket=5`; `TicketHelper` accepte des variantes saisies/QR après normalisation uniquement si résultat match `^PR-\d{8}-\d{4}$`.
- Les services seedés sont Lavage, Repassage, Nettoyage à sec, Lavage + Repassage. La grille tarifaire est unique par service/type et prix non négatif.
- Le seed initial ajoute huit types : Chemise, Pantalon, Robe, Costume, Veste, Jupe, Drap, Couverture; `schema.sql` ajoute aussi `Autre`.
- Les 16 prix initiaux en FCFA sont : Lavage—Chemise 500, Pantalon 700, Robe 1000, Jupe 600, Drap 1200, Couverture 2500; Repassage—Chemise 300, Pantalon 400, Robe 600, Jupe 400; Nettoyage à sec—Costume 4000, Veste 2500, Robe 2000, Pantalon 1500; Lavage + Repassage—Chemise 700, Pantalon 1000.
- Contradiction : le seed ancien décrit une case tarif vide comme service non proposé; l’implémentation actuelle expose tous les services actifs et applique le tarif minimum du service s’il n’existe pas de tarif exact. Si ce service n’a aucun tarif, le résultat est nullable. Voir `ECARTS.md`.

## Statuts, échéance, retard et rôles

Statuts de stockage : `Recu`, `EnTraitement`, `Pret`, `Retire`, `Annule`. `RegleRetard.EstEnRetard(statut, datePrevue, instant)` retourne vrai quand `datePrevue < instant` et que le statut est Recu, EnTraitement ou Pret; l’égalité à l’instant ne constitue pas un retard.

| Statut initial | Statut cible | Admin | Caissier | Opérateur |
|---|---|---:|---:|---:|
| Recu | EnTraitement | Oui | Oui | Oui |
| EnTraitement | Pret | Oui | Oui | Oui |
| Pret | Retire | Oui | Oui | Non |
| Recu | Annule | Oui | Oui | Non |
| EnTraitement | Annule | Oui | Oui | Non |
| Pret | Annule | Oui | Oui | Non |
| Pret | EnTraitement (relavage) | Oui | Non | Non |
| Toute autre paire | Toute autre cible | Non | Non | Non |

### Accès écran × rôle

| Écran | Admin | Caissier | Opérateur |
|---|---:|---:|---:|
| Dashboard | Oui | Oui | Oui |
| Depot | Oui | Oui | Non |
| Commandes | Oui | Oui | Oui |
| Retrait | Oui | Oui | Non |
| Caisse | Oui | Oui | Non |
| Incidents | Oui | Oui | Oui |
| Clients | Oui | Oui | Non |
| Tarifs | Oui | Non | Non |
| Statistiques | Oui | Non | Non |
| Utilisateurs | Oui | Non | Non |
| Parametres | Oui | Non | Non |
| Rappels | Oui | Oui | Non |

### Droits opérationnels explicitement identifiés

| Opération | Admin | Caissier | Opérateur |
|---|---:|---:|---:|
| Passage Recu → EnTraitement | Oui | Oui | Oui |
| Passage EnTraitement → Pret | Oui | Oui | Oui |
| Passage Pret → Retire | Oui | Oui | Non |
| Annulation Recu/EnTraitement/Pret non payée | Oui | Oui | Non |
| Annulation commande déjà payée | Oui | Non | Non |
| Renvoyer Pret → EnTraitement | Oui | Non | Non |
| Consulter montants de recette | Oui | Oui | Non |
| Écrans Tarifs, Statistiques, Utilisateurs, Paramètres | Oui | Non | Non |

Les droits d’écriture Clients et IncidentService pour chaque méthode sont à différencier des droits d’écran avant finalisation; le tableau ci-dessus couvre seulement les restrictions codées déjà établies.

Si commande Retire/Annule, annulation refusée avec `Commande terminée`. L’opérateur reçoit `Seuls un administrateur ou un caissier peuvent annuler cette commande`; si déjà payée et le rôle n’est pas Admin, raison `Commande déjà payée : seul un administrateur peut l'annuler`. L’historique enregistre ancien/nouveau statut, date, utilisateur et commentaire.

## Fidélité et paiements

- Points gagnés : `floor(totalCommande / 1000 FCFA)`; si total ≤ 0, zéro.
- Seuil de remise : `SeuilPointsRemise` (défaut 50); si solde atteint le seuil, remise `RemiseFidelitePourcent` (défaut 10 %). `PointsAvantRemise` vaut `max(0, max(0,seuil)-max(0,solde))`.
- Utilisation retire atomiquement un seuil complet au dépôt; si seuil invalide, message `Le seuil de points de fidélité est invalide.`; si solde insuffisant, `Solde de points insuffisant ({seuil} points requis).`; réussite `{seuil} points utilisés`.
- Au retrait, crédite les points calculés. Messages exacts : `Aucun point gagné pour ce montant` ou `{points} point(s) de fidélité crédité(s)`.
- Remise manuelle non nulle réservée Admin; taux doit être dans [0,100]. Modes de paiement persistés : Especes, MobileMoney, Carte. L’intégrité commande empêche payé > total; le service doit contrôler solde restant et rôle.
- Exemple calcul déterministe à utiliser : ligne de 3 pièces à 500 FCFA = brut 1 500 FCFA; urgence 30 % = 1 950 FCFA; remise 10 % = 1 755 FCFA; arrondi final = 1 755 FCFA. Cet exemple illustre la formule du service; son test correspondant devra encore être cité dans l’inventaire des tests.

Les restrictions complètes de PaiementService et RetraitService, notamment rôles, valeurs minimales et cas d’erreur, doivent être extraites avant clôture.

## Authentification

- `AuthService` limite une identité à cinq tentatives erronées avant blocage de 30 secondes; le login est trimé et la clé de blocage est comparée sans casse.
- Un hash BCrypt factice est vérifié si le compte n’existe pas afin d’égaliser la durée de réponse.
- Compte inactif refusé. Messages exacts visibles dans `AuthService` incluent : « Saisissez votre identifiant et votre mot de passe », « Identifiant ou mot de passe incorrect », « Ce compte est désactivé. Contactez l'administrateur. », « Connexion réussie » et le message de délai.
- Règle de mot de passe : voir `RegleMotDePasse` et tests; longueur, complexité, réutilisation et messages doivent être relevés exhaustivement.

## Validation des paramètres métier

Valeurs initiales de `ParametresPressing`: nom `laundrypress`; délai standard 3 jours; urgence 1 jour; supplément urgence 30 %; seuil 50 points; remise fidélité 10 %; abandon 30 jours; rappel après 2 jours, intervalle 3 jours, maximum 3. Les modèles de messages par défaut sont décrits au §08/§06. Validations exactes relevées : nom obligatoire / max 60; adresse obligatoire; téléphone obligatoire et caractères `[0-9\s+\-()]`; devise obligatoire; email optionnel valide; NIU/RCCM max 30; mention légale max 200; URL facture HTTP(S) max 200; délais standard 1–60; urgence 1–60 et ≤ standard; supplément 0–100 %; seuil points 1–100 000; remise fidélité 1–100 %; abandon 1–365; attente rappel 1–60; intervalle 1–30; maximum rappels 1–10; chacun des trois modèles de message obligatoire max 500 et marqueurs autorisés `{client}`, `{ticket}`, `{date_prevue}`, `{jours}`, `{pressing}`, `{adresse}`, `{telephone}`.

## Notifications / relances

Une notification est `Recu`, `Rappel` ou `Pret`, par canal `Lien` ou `Api`, avec statut `Prepare`, `Envoye` ou `Echec`. `RegleRappel.Evaluer` refuse successivement une commande non prête; une attente insuffisante depuis date prêt; le maximum de rappels; l’intervalle minimum entre rappels; absence de consentement; téléphone invalide. Les messages sont retournés par cette règle, à préserver au caractère près. Aucune notification ne contourne le consentement.

## Téléphone, ticket et QR

La normalisation du téléphone et validation du QR sont encapsulées dans `TelephoneHelper`, `QrFactureHelper`, `QrSecretService`, `TicketHelper` et les tests; leurs formules/signatures/messages restent à extraire en détail. Ne pas confondre QR avec code-barres sans preuve dans le code.

