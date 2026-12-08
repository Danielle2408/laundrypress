# Design system observé

## Règles

WPF en français; ressources mutualisées; fond app gris clair, cartes blanches, navigation anthracite et accent orange. Conserver strictement les clés XAML, l’ordre des dictionnaires fusionnés, les styles/templates, tailles, alignements, espacements, rayons, typos, icônes et états. Ne pas coder des couleurs hexadécimales dans les vues/styles hors ressources et `CouleursPdf`.

## Palette `Resources/Couleurs.xaml`

| Clé | Hex | Clé | Hex |
|---|---|---|---|
| CouleurPrimaire | #F97316 | CouleurPrimaireSurvol | #FF8A3D |
| CouleurPrimaireFonce | #FF7A1A | CouleurPrimaireClair | #FFEDD5 |
| CouleurPrimaireAnneau | #C2410C | CouleurVoileChargement | #99F3F4F6 |
| CouleurFondApp | #F3F4F6 | CouleurCarte | #FFFFFF |
| CouleurAnthraciteProfond | #111827 | CouleurMenuFond | #1F2937 |
| CouleurMenuSurvolSolide | #374151 | CouleurGrisSecondaire | #4B5563 |
| CouleurGrisIndication | #626B76 | CouleurGrisBordure | #D1D5DB |
| CouleurGrisSeparateur | #E5E7EB | CouleurAccent | #F97316 |
| CouleurAccentSurvol | #C2410C | CouleurAccentClair | #FFEDD5 |
| CouleurAccentVetementTransparente | #FED7AA | CouleurPantalonTransparente | #181F2D3D |
| CouleurSucces | #2E9E5B | CouleurSuccesClair | #EAF7EF |
| CouleurDanger | #D64545 | CouleurDangerSurvol | #B53535 |
| CouleurDangerFonce | #962929 | CouleurDangerClair | #FDECEC |
| CouleurDangerAnneau | #33D64545 | CouleurInfo | #3B82F6 |
| CouleurInfoClair | #EFF6FF | CouleurTexte | #1F2937 |
| CouleurTexteSecondaire | #4B5563 | CouleurTexteDiscret | #626B76 |
| CouleurTexteSurPrimaire | #1F2937 | CouleurTexteDiscretAccessible | #626B76 |
| CouleurTexteMenuAccessible | #FFFFFF | CouleurTexteSurAnthracite | #FFFFFF |
| CouleurTexteAccentAccessible | #1F2937 | CouleurTexteDangerAccessible | #8C2626 |
| CouleurTexteSuccesAccessible | #176138 | CouleurTexteInfoAccessible | #1D4FA3 |
| CouleurFondAccentAccessible | #FFEDD5 | CouleurDangerBouton | #A52F32 |
| CouleurDangerBoutonSurvol | #8C2626 | CouleurDangerBoutonPresse | #711E22 |
| CouleurStatutRecuTexte | #1E4A8A | CouleurStatutRecuFond | #EAF2FF |
| CouleurStatutEnTraitementTexte | #754000 | CouleurStatutEnTraitementIndicateur | #8A4B00 |
| CouleurStatutEnTraitementFond | #FFF3D6 | CouleurStatutPretTexte | #176138 |
| CouleurStatutPretFond | #EAF7EF | CouleurStatutRetireTexte | #4B5563 |
| CouleurStatutRetireFond | #F3F4F6 | CouleurStatutAnnuleTexte | #8C2626 |
| CouleurStatutAnnuleFond | #FDECEC | CouleurTypeIncidentPerteFond | #FDECEC |
| CouleurTypeIncidentDommageFond | #FFEDD5 | CouleurTypeIncidentAutreFond | #F3F4F6 |
| CouleurBordure | #D1D5DB | CouleurBordureSurvol | #9CA3AF |
| CouleurSeparateur | #E5E7EB | CouleurFondSurvol | #E5E7EB |
| CouleurFondDesactive | #F3F4F6 | CouleurPrimaireDesactive | #FFEDD5 |
| CouleurDangerDesactive | #FDECEC | CouleurMenuSurvol | #374151 |
| CouleurMenuActif | #374151 | CouleurMenuTexte | #FFFFFF |
| CouleurMenuSeparateur | #4B5563 | CouleurStatutRecu | #3B82F6 |
| CouleurStatutEnTraitement | #F59E0B | CouleurStatutPret | #2E9E5B |
| CouleurStatutRetire | #6B7280 | CouleurStatutAnnule | #D64545 |
| CouleurTexteSurDanger | #FFFFFF | CouleurFocus | #C2410C |

La liste est une transcription des déclarations `Color` observées; le test de cohérence futur devra vérifier égalité complète avec la ressource et inclure les brosses, styles, géométries, ordre des dictionnaires et contrastes de `PaletteAccessibilite`.

## Contrôles communs

Inventaire repéré : BadgeStatut, BarreEtapes, BarrePourcentage, ChampMotDePasse, ChampTexte, CompteurAnime, ConveyorStatus, EtatVide, FolderCard, GraphiqueBarres, HangerBar, IndicateurChargement, LogoLP, Stepper, SuccesAnimation. Les fichiers `.xaml` et `.xaml.cs` définissent leurs propriétés de dépendance et modes TwoWay; signatures, animations et styles individuels restent à spécifier à l’inventaire XAML.

## Fenêtres XAML : dimensions déclarées

Les UserControls de navigation n’ont aucune dimension racine déclarée et s’adaptent à la zone de contenu de `MainWindow`. Les valeurs ci-dessous sont celles explicitement écrites sur la racine XAML; les valeurs de style/`SizeToContent` restent à vérifier lors de l’arbre visuel.

| Fichier | Type | Width | Height | MinWidth | MinHeight |
|---|---|---:|---:|---:|---:|
| `ApercuPhotoWindow.xaml` | Window | auto | auto | auto | auto |
| `ChangerMotDePasseWindow.xaml` | Window | 460 | auto | auto | auto |
| `ConnexionBaseWindow.xaml` | Window | 580 | auto | auto | auto |
| `GalerieWindow.xaml` | Window | 1180 | 800 | 960 | 640 |
| `LoginWindow.xaml` | Window | 960 | 600 | 960 | 600 |
| `MainWindow.xaml` | Window | 1280 | 780 | 1100 | 700 |
| `MessageDialogWindow.xaml` | Window | auto | auto | auto | auto |
| `MotDePasseTemporaireWindow.xaml` | Window | 520 | auto | auto | auto |
| `SaisieTexteWindow.xaml` | Window | auto | auto | auto | auto |
| `ScanQrWindow.xaml` | Window | 720 | 620 | auto | auto |
| `TicketApercuWindow.xaml` | Window | 520 | 760 | 440 | 600 |

Vues sans dimension fixe au root : `CaisseView`, `ClientsView`, `CommandesView`, `DashboardView`, `DepotView`, `IncidentsView`, `ParametresView`, `RappelsView`, `RetraitView`, `StatistiquesView`, `TarifsView`, `UtilisateursView`.

## Accessibilité et bindings

Préserver noms d’automatisation, contrastes de `PaletteAccessibilite`, tabulation et focus. Les propriétés en lecture seule sont liées en OneWay/OneTime; contrôles WPF accédant aux propriétés TwoWay par défaut doivent préciser le mode attendu. L’instantané STA vérifiera les erreurs de binding et les arbres visuels.

