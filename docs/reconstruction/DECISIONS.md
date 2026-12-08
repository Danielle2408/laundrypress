# Décisions de documentation

| ID | Décision | Motif et conséquence |
|---|---|---|
| D-01 | Suivre la demande directe la plus récente et avancer sur la documentation malgré un arbre Git sale. | Le prompt joint demandait initialement l’arrêt sur arbre sale; la demande ultérieure « rédige d'abord la documentation » autorise le travail documentaire. Aucun changement de production n’est effectué. |
| D-02 | Distinguer commit HEAD et contenu de travail courant. | Plusieurs fichiers suivis sont modifiés et des fichiers non suivis sont présents. Les deux ensembles ne doivent pas être confondus comme référence. |
| D-03 | Ne pas créer ni annoter le tag `reference-v1`. | Le prompt indique que l’utilisateur le créera; aucun tag n’est créé ici. |
| D-04 | Ne pas recenser de valeurs secrètes ni ouvrir le fichier de configuration local. | Seuls types, clés non secrètes et valeurs par défaut présentes dans le code public peuvent être documentés. |
| D-05 | Les détails textuels, XAML et signatures ne seront déclarés exhaustifs qu’après extraction puis revue. | Une synthèse sans preuve dans les sources ne peut pas servir de spécification de reconstruction exacte. |
| D-06 | Pas de synchronisation temps réel présumée. | Aucune technologie temps réel n’a été identifiée dans le périmètre inspecté; à confirmer par inventaire complet des packages et services. |

