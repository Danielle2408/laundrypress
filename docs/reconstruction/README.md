# Reconstruction fidèle de Laundrypress

## But

Ce dossier donne à cinq contributeurs une base commune pour reconstruire l’application représentée par le code du dépôt. La règle est l’équivalence stricte : aucune modification fonctionnelle, visuelle, textuelle, de données ou de droits n’est admise. Les règles communes ne remplacent jamais le comportement vérifié dans les sources.

## Référence de travail

- Commit `HEAD` observé : `3f5abf8231db72e4c3fb941f032a40247264eeac` (`develop`).
- Le répertoire de travail est modifié et contient des fichiers non suivis. À la demande de continuer d’abord la documentation, le contenu de travail actuel est pris comme cible documentaire provisoire. Il ne faut pas présenter ce commit comme une photographie complète du contenu de travail.
- Aucun tag `reference-v1` n’a été créé par ce travail. Le dépôt local est la seule référence inspectée.
- Les changements préexistants au dossier documentaire n’ont pas été annulés ni reformatés.

## Parcours de lecture

1. `ETAT.md` : avancement réel et limites.
2. `DECISIONS.md` et `ECARTS.md` : hypothèses retenues, contradictions observées.
3. `00-chiffres.md`, `01-architecture.md`, `02-contrats-partages.md`, `03-base-de-donnees.md`.
4. `04-regles-metier.md` à `09-plan-de-fusion-et-recette.md`.
5. `lots/` et `prompts/` : périmètres individuels et instructions à copier aux IA.

## Mode de travail GitHub prévu

Après gel d’une référence propre et vérifiée, chaque personne part du tag convenu, crée `lot-N-nom`, puis ne modifie que les fichiers attribués à son lot. Le remplacement complet de fichiers est interdit tant que la couverture des lots, les contrats publics verrouillés et les exports de référence ne sont pas établis : une personne ne doit pas supprimer un fichier avant d’avoir son instantané de référence et ses dépendances. Les changements sont soumis en PR, sans fusion directe. Ordre provisoire : socle; expérience et ressources; clients/incidents/notifications; opérations de commande; caisse/statistiques/PDF. L’ordre sera confirmé après calcul des dépendances réelles.

## Niveaux de comparaison

- **Niveau A — identité binaire** : SHA-256 identique pour SQL/seed, ressources graphiques et icône, configuration de projet et fichiers dont le contrat exige la conservation exacte.
- **Niveau B — équivalence contrôlée** : build sans nouvel avertissement, mêmes tests et résultats, mêmes textes, structure visuelle, règles métier, données et modèles PDF. Ce niveau ne prouve pas l’identité des octets.

Le niveau applicable à chaque fichier sera fixé dans l’inventaire de référence; aucune attribution n’est inventée avant l’inventaire exhaustif.

## Commandes prévues

Les commandes de génération/export/contrôle seront ajoutées sous `scripts/` après stabilisation des documents. Les tests d’intégration ne doivent utiliser qu’une base de test configurée par `LAUNDRYPRESS_TEST_DB`, dont le nom se termine par `_test`. Ne jamais ouvrir ni recopier `appsettings.json`; les noms de configuration non secrets peuvent être décrits depuis les types et l’exemple public.

## Répartition proposée

Les cinq propositions initiales sont détaillées dans `lots/`. Elles restent provisoires tant que le calcul de charge pondérée et le graphe d’imports ne sont pas finalisés. Les lots doivent inclure chaque fichier suivi par Git exactement une fois, y compris tests, CI, docs, icône et fichiers projet.

## Modèle de PR

**Titre :** `[Lot N] Reconstruction fidèle — <module>`

**Description obligatoire :**

- Référence de départ et commit du lot
- Fichiers modifiés appartenant au lot
- Contrats publics consommés, inchangés ou évolution justifiée
- Contrôles exécutés et résultat exact
- Différences d’instantané et explication; aucune différence produit n’est recevable
- Liste de contrôle d’acceptation du document de lot

**Bloqueurs :** fichier hors lot modifié; secret ajouté; texte/couleur/DDL/contrat différent; test manquant; avertissement nouveau; résultat de recette différent.

