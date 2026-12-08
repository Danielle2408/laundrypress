# PDF, tickets et impressions

## Services et modèles repérés

- `TicketService`, `TicketModele`, `TicketHelper`, `RecuService`, `RecuModele`, `ImpressionService`.
- `FactureService`, `FactureModele`, `Services/Pdf/FacturePdf.cs`, `Services/Pdf/CouleursPdf.cs`.
- QuestPDF est configuré en Community par `App`; QRCoder est utilisé pour le QR de facture.
- `TicketApercuWindow` et `ApercuPhotoWindow` exposent les aperçus WPF; l’impression et l’export fichier doivent suivre les commandes UI existantes.

## Invariants de présentation

Une facture/receipt correspond à une commande et inclut l’ensemble de ses lignes; le document reproduit identité laundrypress, ticket, client, dates, service/type/libellé personnalisé, quantité, prix, total, remise, urgence, paiement/solde et informations de pressing actuellement présentes dans les modèles. Ne pas inventer un champ absent. L’ordre, les formats de nombres/dates, marges, polices, logo, couleurs, séparateurs, textes de pied de page et pagination doivent être capturés depuis `FacturePdf`, `TicketService` et leurs tests.

## QR signé

La facture peut contenir un QR avec secret et validation côté application (`QrSecretService`, `QrFactureHelper`). Le payload, encodage, signature, secret persistant et comportement d’erreur ne sont pas recopiés ici avant examen complet des fichiers; ne pas générer un autre format incompatible.

## Instantané requis

Documenter les modèles `TicketModele` et `FactureModele` propriété par propriété; capturer une instance fixe sans données personnelles, puis comparer `golden/facture-modele.txt`. Générer un PDF exemple avec captures PNG pour revue visuelle. Le contenu graphique du PDF doit être comparé séparément du QR aléatoire/secret, dont la valeur n’est jamais stockée dans un fichier golden.

