# Intégrations externes

## PostgreSQL

Npgsql `9.*`; fabrique `DbConnectionFactory`, dépôts Dapper et unité de travail/transactions. Les connexions doivent être ouvertes avant transaction ou commande. Les paramètres optionnels PostgreSQL ont des types explicites, notamment date et nullable. Les informations d’accès ne sont pas documentées; seule la structure non secrète est admise.

## WhatsApp

Les chemins `WhatsAppLienService` et `WhatsAppApiService` sont distincts. Le mode lien prépare une intention à valider manuellement; le mode API utilise une intégration HTTP et peut transmettre un média après upload. Le récepteur doit avoir consenti. L’historique `notification_client` conserve type, canal, statut, détail, date et utilisateur. La configuration comprend des clés/types définis dans `ConfigurationWhatsApp` et `ConfigService`; seules leurs appellations et défauts non secrets seront publiés après revue.

Pour les messages initiés par l’entreprise hors fenêtre de service WhatsApp, l’API Meta requiert un modèle approuvé correspondant à la langue et à la catégorie; les gabarits/variables effectifs de l’application doivent être extraits de `GabaritMessage` et des tests. Aucun jeton, identifiant privé, adresse réseau privée ou chaîne de connexion n’est reproduit dans ce dossier.

Le mode lien ne peut pas joindre un fichier local au simple lancement d’un lien `wa.me`; vérifier le code actuel d’export/copie et en décrire précisément le geste manuel. Ne qualifier un document de joint que si le canal API confirme l’envoi média.

## Caméra et QR

`OpenCvSharp4`, son runtime Windows et ses extensions WPF alimentent `ScannerCameraOpenCv`, `IScannerCamera`, `DecodeurQrImage` et `ScanQrWindow`. Les formats, résolution, permissions caméra, cycle de démarrage/arrêt et erreurs doivent être reproduits depuis les sources. Le scan QR n’implique pas la lecture de code-barres.

## PDF et QR

QuestPDF (licence Community configurée au démarrage) produit le PDF; QRCoder produit les QR. Les packages et versions sont détaillés dans `00-chiffres.md`. Préserver polices, rendu, payload QR et images; ne pas inclure secrets dans les snapshots.

## Réseau et sauvegarde

`ReseauHelper` sert au diagnostic réseau; `SauvegardeService` et `DonneesDemoService` couvrent sauvegardes et jeu de démonstration. `docs/guide-reseau.md`, `docs/guide-sauvegarde.md` sont les références opérateur en plus des classes. Aucune synchronisation temps réel n’est présumée sans mécanisme constaté (notification, SignalR, écoute PostgreSQL ou poller); la recherche exhaustive reste à faire.

