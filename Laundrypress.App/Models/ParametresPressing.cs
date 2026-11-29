using System.Text.RegularExpressions;

namespace Laundrypress.App.Models;

/// <summary>
/// Paramètres métier du pressing, avec des valeurs par défaut conformes
/// au cahier des charges (section 4.8). Objet mutable pour faciliter
/// la liaison WPF bidirectionnelle dans l'écran Paramètres.
/// </summary>
public partial class ParametresPressing
{
    public string NomPressing { get; set; } = "Laundrypress";
    public string Adresse { get; set; } = "Yaoundé, Cameroun";
    public string Telephone { get; set; } = "+237 600 000 000";
    public string Devise { get; set; } = "FCFA";
    public int DelaiStandardJours { get; set; } = 3;
    public int DelaiUrgenceJours { get; set; } = 1;
    public int SupplementUrgencePourcent { get; set; } = 30;
    public int SeuilPointsRemise { get; set; } = 50;
    public int RemiseFidelitePourcent { get; set; } = 10;
    public int JoursAbandon { get; set; } = 30;

    /// <summary>
    /// Valide l'ensemble des propriétés. Renvoie un dictionnaire vide
    /// si tout est correct, sinon nom de propriété => message d'erreur.
    /// Fonction pure : aucun effet de bord, entièrement testable.
    /// </summary>
    public Dictionary<string, string> Valider()
    {
        var erreurs = new Dictionary<string, string>();

        // --- Champs textuels obligatoires ---
        if (string.IsNullOrWhiteSpace(NomPressing))
            erreurs[nameof(NomPressing)] = "Le nom du pressing est obligatoire.";
        else if (NomPressing.Trim().Length > 60)
            erreurs[nameof(NomPressing)] = "Le nom ne peut pas dépasser 60 caractères.";

        if (string.IsNullOrWhiteSpace(Adresse))
            erreurs[nameof(Adresse)] = "L'adresse est obligatoire.";

        if (string.IsNullOrWhiteSpace(Telephone))
            erreurs[nameof(Telephone)] = "Le téléphone est obligatoire.";
        else if (!RegexTelephone().IsMatch(Telephone.Trim()))
            erreurs[nameof(Telephone)] = "Le téléphone ne peut contenir que des chiffres, espaces, +, - et parenthèses.";

        if (string.IsNullOrWhiteSpace(Devise))
            erreurs[nameof(Devise)] = "La devise est obligatoire.";

        // --- Champs numériques ---
        if (DelaiStandardJours < 1 || DelaiStandardJours > 60)
            erreurs[nameof(DelaiStandardJours)] = "Le délai standard doit être compris entre 1 et 60 jours.";

        if (DelaiUrgenceJours < 1 || DelaiUrgenceJours > 60)
            erreurs[nameof(DelaiUrgenceJours)] = "Le délai d'urgence doit être compris entre 1 et 60 jours.";
        else if (DelaiUrgenceJours > DelaiStandardJours)
            erreurs[nameof(DelaiUrgenceJours)] = "Le délai d'urgence ne peut pas dépasser le délai standard.";

        if (SupplementUrgencePourcent < 0 || SupplementUrgencePourcent > 100)
            erreurs[nameof(SupplementUrgencePourcent)] = "Le supplément d'urgence doit être compris entre 0 et 100 %.";

        if (SeuilPointsRemise < 1 || SeuilPointsRemise > 100000)
            erreurs[nameof(SeuilPointsRemise)] = "Le seuil de points doit être compris entre 1 et 100 000.";

        if (RemiseFidelitePourcent < 1 || RemiseFidelitePourcent > 100)
            erreurs[nameof(RemiseFidelitePourcent)] = "La remise de fidélité doit être comprise entre 1 et 100 %.";

        if (JoursAbandon < 1 || JoursAbandon > 365)
            erreurs[nameof(JoursAbandon)] = "Le nombre de jours avant abandon doit être compris entre 1 et 365.";

        return erreurs;
    }

    /// <summary>
    /// Crée une copie indépendante pour pouvoir annuler les modifications.
    /// </summary>
    public ParametresPressing Copier() => new()
    {
        NomPressing = NomPressing,
        Adresse = Adresse,
        Telephone = Telephone,
        Devise = Devise,
        DelaiStandardJours = DelaiStandardJours,
        DelaiUrgenceJours = DelaiUrgenceJours,
        SupplementUrgencePourcent = SupplementUrgencePourcent,
        SeuilPointsRemise = SeuilPointsRemise,
        RemiseFidelitePourcent = RemiseFidelitePourcent,
        JoursAbandon = JoursAbandon
    };

    /// <summary>
    /// Regex pour valider un numéro de téléphone : uniquement chiffres ASCII, espaces,
    /// signes + et - et parenthèses. Compilée pour de meilleures performances.
    /// </summary>
    [GeneratedRegex(@"^[0-9\s\+\-\(\)]+$")]
    private static partial Regex RegexTelephone();
}
