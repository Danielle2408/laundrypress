# Textes et messages visibles

## Limite d’inventaire

Cette version n’est pas encore un catalogue exhaustif : l’extraction de chaque attribut `Text`, `Content`, `ToolTip`, `AutomationProperties.Name`, chaîne C# et gabarit WhatsApp doit être générée puis relue. Cette déclaration évite de faire passer les extraits ci-dessous pour tous les textes de l’application. Les chaînes visibles doivent être reproduites exactement, accents, apostrophes, ponctuation, casse et espaces compris.

## Textes exacts relevés dans les règles consultées

| Contexte | Texte |
|---|---|
| Authentification, champs vides | `Saisissez votre identifiant et votre mot de passe` |
| Authentification, identifiants incorrects | `Identifiant ou mot de passe incorrect` |
| Authentification, compte désactivé | `Ce compte est désactivé. Contactez l'administrateur.` |
| Authentification, réussite | `Connexion réussie` |
| Authentification, erreur données | `Une erreur est survenue lors de l’accès aux données. Consultez le journal pour le détail.` |
| Relance, commande non prête | `La commande n'est pas prête.` |
| Relance, consentement absent | `Pas de consentement WhatsApp.` |
| Relance, numéro invalide | `Téléphone invalide.` |
| Relance, éligible | `À rappeler.` |
| Relance, jours insuffisants | `Prête depuis {jours} jour{suffixe} seulement.` — suffixe vide pour un jour, `s` au pluriel |
| Relance, plafond atteint | `{RappelMax} rappels déjà envoyés.` |
| Relance, intervalle insuffisant | `Dernier rappel il y a {jours} jour{suffixe}.` — suffixe vide pour un jour, `s` au pluriel |
| Numéro/ticket au retrait | `Format de ticket invalide (exemple : PR-20261128-0003)` |
| Retrait réussi | `Linge remis` |
| Points fidélité, zéro gagné | `Aucun point gagné pour ce montant` |
| Points fidélité, crédit | `{points} point(s) de fidélité crédité(s)` |
| Pointage fidélité impossible | `Une erreur est survenue lors de l’accès aux données. Consultez le journal pour le détail.` |
| Seuil fidélité invalide | `Le seuil de points de fidélité est invalide.` |
| Solde points insuffisant | `Solde de points insuffisant ({seuil} points requis).` |

## Gabarits WhatsApp configurés par défaut

| Type | Texte exact du modèle pressing |
|---|---|
| Reçu/facture | `Bonjour {client}, voici votre facture {ticket}. Prévue le {date_prevue}. {pressing}` |
| Rappel | `Bonjour {client}, votre linge (ticket {ticket}) est prêt depuis {jours} jours. {pressing}, {adresse}, {telephone}` |
| Prêt à retirer | `Bonjour {client}, votre commande {ticket} est prête à être retirée. {pressing}` |

Les marqueurs permis sont exactement `{client}`, `{ticket}`, `{date_prevue}`, `{jours}`, `{pressing}`, `{adresse}`, `{telephone}`. Un modèle est obligatoire, de 500 caractères maximum; marqueur inconnu donne `Le marqueur {nom} n'est pas autorisé.` et marqueur mal formé `Un marqueur de message est mal formé.`. Pour valeur nulle ou trop longue, `Le message est obligatoire et ne peut pas dépasser 500 caractères.`.

## Messages de configuration WhatsApp (mode API)

| Erreur | Texte exact |
|---|---|
| Mode non valide | `Choisissez un mode valide.` |
| ID numéro vide ou non numérique | `L'identifiant du numéro doit contenir uniquement des chiffres.` |
| Jeton vide | `Le jeton d'accès est obligatoire en mode API.` |
| Version API invalide | `Format attendu : v27.0.` |
| Locale invalide | `Format attendu : fr_FR.` |
| Nom de modèle reçu invalide | `Utilisez le nom technique du modèle approuvé.` |
| Nom de modèle rappel invalide | `Utilisez le nom technique du modèle approuvé.` |
| Nom de modèle prêt invalide | `Utilisez le nom technique du modèle approuvé.` |

## Messages de validation de `ParametresPressing`

| Champ | Message exact |
|---|---|
| Nom vide | `Le nom du pressing est obligatoire.` |
| Nom > 60 | `Le nom ne peut pas dépasser 60 caractères.` |
| Adresse vide | `L'adresse est obligatoire.` |
| Téléphone vide | `Le téléphone est obligatoire.` |
| Téléphone caractères non autorisés | `Le téléphone ne peut contenir que des chiffres, espaces, +, - et parenthèses.` |
| Devise vide | `La devise est obligatoire.` |
| Email non valide | `L'adresse e-mail n'est pas valide.` |
| NIU > 30 | `Le NIU ne peut pas dépasser 30 caractères.` |
| RCCM > 30 | `Le RCCM ne peut pas dépasser 30 caractères.` |
| Mention légale > 200 | `La mention légale ne peut pas dépasser 200 caractères.` |
| URL facture invalide ou > 200 | `L'adresse des factures doit être une URL HTTP ou HTTPS de 200 caractères maximum.` |
| Délai de rappel hors 1–60 | `Le délai avant le premier rappel doit être compris entre 1 et 60 jours.` |
| Intervalle rappel hors 1–30 | `L'intervalle entre les rappels doit être compris entre 1 et 30 jours.` |
| Maximum rappel hors 1–10 | `Le nombre maximal de rappels doit être compris entre 1 et 10.` |
| Délai standard hors 1–60 | `Le délai standard doit être compris entre 1 et 60 jours.` |
| Délai urgence hors 1–60 | `Le délai d'urgence doit être compris entre 1 et 60 jours.` |
| Délai urgence supérieur au standard | `Le délai d'urgence ne peut pas dépasser le délai standard.` |
| Supplément urgence hors 0–100 | `Le supplément d'urgence doit être compris entre 0 et 100 %.` |
| Seuil fidélité hors 1–100000 | `Le seuil de points doit être compris entre 1 et 100 000.` |
| Remise fidélité hors 1–100 | `La remise de fidélité doit être comprise entre 1 et 100 %.` |
| Jours abandon hors 1–365 | `Le nombre de jours avant abandon doit être compris entre 1 et 365.` |

Autres retours exacts construits par `RegleRappel` : `Prête depuis {jours} jour{suffixe} seulement.`, `{max} rappels déjà envoyés.`, `Dernier rappel il y a {jours} jour{suffixe}.`; suffixe vide si 1, `s` sinon.

## Termes métier connus

Libellés de menu : `Tableau de bord`, `Nouveau dépôt`, `Commandes`, `Retrait`, `Caisse`, `Incidents`, `Clients`, `Tarifs`, `Statistiques`, `Utilisateurs`, `Paramètres`, `Rappels`. Types de notification : `Recu`, `Rappel`, `Pret`; canaux `Lien`, `Api`; résultats `Prepare`, `Envoye`, `Echec`. Libellés affichés des énumérations doivent être pris dans `EnumExtensions` et ne pas exposer forcément les noms de stockage.

## Table exhaustive à produire

La version finale doit avoir une ligne par texte et les colonnes : identifiant stable, vue/service, fichier et ressource, chemin XAML/identifiant de méthode, texte exact, paramètre formaté, condition d’affichage, langue, test de référence. Aucun regroupement « idem » ni « contenu similaire » n’est acceptable. La génération proposée dans `scripts/extraire-textes.ps1` n’a pas encore été créée.

