namespace Laundrypress.App.Helpers;

/// <summary>Déclare les couples texte/fond dont le contraste est contrôlé à la livraison.</summary>
public sealed record CoupleContraste(string CleTexte, string CleFond, string Usage, double RatioMinimum = 4.5);

public static class PaletteAccessibilite
{
    public static IReadOnlyList<CoupleContraste> Couples { get; } =
    [
        new("CouleurTexte", "CouleurCarte", "Texte principal"),
        new("CouleurTexte", "CouleurFondApp", "Texte principal sur fond d'application"),
        new("CouleurTexteSecondaire", "CouleurFondApp", "Texte secondaire"),
        new("CouleurTexteDiscretAccessible", "CouleurCarte", "Indication et placeholder"),
        new("CouleurTexteMenuAccessible", "CouleurPrimaire", "Texte du menu"),
        new("CouleurTexteMenuAccessible", "CouleurPrimaireSurvol", "Texte du menu survolé"),
        new("CouleurTexteMenuAccessible", "CouleurPrimaireFonce", "Texte du menu actif"),
        new("CouleurTexteSurPrimaire", "CouleurPrimaire", "Bouton primaire"),
        new("CouleurTexteSurPrimaire", "CouleurPrimaireSurvol", "Bouton primaire survolé"),
        new("CouleurTexteSurPrimaire", "CouleurDangerBouton", "Bouton danger"),
        new("CouleurTexteSurPrimaire", "CouleurDangerBoutonSurvol", "Bouton danger survolé"),
        new("CouleurTexteSurPrimaire", "CouleurDangerBoutonPresse", "Bouton danger pressé"),
        new("CouleurTexteAccentAccessible", "CouleurAccent", "Texte sur accent orange"),
        new("CouleurStatutRecuTexte", "CouleurStatutRecuFond", "Badge reçu"),
        new("CouleurStatutEnTraitementTexte", "CouleurStatutEnTraitementFond", "Badge en traitement"),
        new("CouleurStatutPretTexte", "CouleurStatutPretFond", "Badge prêt"),
        new("CouleurStatutRetireTexte", "CouleurStatutRetireFond", "Badge retiré"),
        new("CouleurStatutAnnuleTexte", "CouleurStatutAnnuleFond", "Badge annulé et retard"),
        new("CouleurTexteDangerAccessible", "CouleurTypeIncidentPerteFond", "Badge incident perte"),
        new("CouleurTexteAccentAccessible", "CouleurTypeIncidentDommageFond", "Badge incident dommage"),
        new("CouleurTexteSecondaire", "CouleurTypeIncidentAutreFond", "Badge incident autre"),
        new("CouleurTexteSuccesAccessible", "CouleurSuccesClair", "Toast de succès et état actif"),
        new("CouleurTexteDangerAccessible", "CouleurDangerClair", "Toast d'erreur et état désactivé"),
        new("CouleurTexteInfoAccessible", "CouleurInfoClair", "Toast d'information"),
        // Les icônes de ces états ont une taille inférieure à 24 px : seuil WCAG 3:1.
        new("CouleurSucces", "CouleurSuccesClair", "Icône de succès", 3),
        new("CouleurDanger", "CouleurDangerClair", "Icône d'erreur", 3),
        new("CouleurInfo", "CouleurInfoClair", "Icône d'information", 3)
    ];
}
