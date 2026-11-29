using Laundrypress.App.Models;

namespace Laundrypress.App.Helpers;

/// <summary>Associe les incidents à des libellés, icônes et couleurs du design system.</summary>
public static class IncidentVisuel
{
    public static (string Libelle, string CleIcone, string CleCouleur) PourType(TypeIncident type) => type switch
    {
        TypeIncident.Perte => ("Perte", "IconeErreur", "BrosseDanger"),
        TypeIncident.Dommage => ("Dommage", "IconeIncidents", "BrosseAccent"),
        TypeIncident.Autre => ("Autre", "IconeInfo", "BrosseTexteSecondaire"),
        _ => ("Inconnu", "IconeInfo", "BrosseTexteSecondaire")
    };

    public static (string Libelle, string CleCouleur) PourEtat(bool resolu) =>
        resolu ? ("Résolu", "BrosseSucces") : ("Ouvert", "BrosseDanger");
}
