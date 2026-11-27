using System.IO;
using System.Text.Json;
using Laundrypress.App.Helpers;
using Laundrypress.App.Models;

namespace Laundrypress.App.Services;

/// <summary>
/// Lecture et écriture du fichier de configuration local (appsettings.json).
/// Le chemin est injectable pour faciliter les tests unitaires.
/// </summary>
public class ConfigService
{
    private readonly string? _cheminExplicite;

    /// <summary>
    /// Le paramètre optionnel permet aux tests d'utiliser un fichier temporaire
    /// au lieu du vrai appsettings.json de l'application.
    /// </summary>
    public ConfigService(string? cheminFichier = null)
    {
        _cheminExplicite = cheminFichier;
    }

    /// <summary>
    /// Résout le chemin du fichier appsettings.json.
    /// Cherche d'abord le chemin explicite si spécifié,
    /// puis dans AppContext.BaseDirectory,
    /// et enfin dans Environment.CurrentDirectory.
    /// </summary>
    private string ResoudreChemin()
    {
        if (!string.IsNullOrEmpty(_cheminExplicite))
            return _cheminExplicite;

        var cheminBase = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (File.Exists(cheminBase))
            return cheminBase;

        var cheminCourant = Path.Combine(Environment.CurrentDirectory, "appsettings.json");
        if (File.Exists(cheminCourant))
            return cheminCourant;

        return cheminBase;
    }

    /// <summary>
    /// Lit les paramètres de connexion depuis le fichier JSON.
    /// Supporte les clés à la racine ou imbriquées sous "BaseDeDonnees",
    /// avec ou sans BOM UTF-8, et de manière insensible à la casse.
    /// Renvoie les valeurs par défaut si le fichier est absent,
    /// et journalise l'erreur si le JSON est invalide.
    /// </summary>
    public ParametresConnexion Obtenir()
    {
        try
        {
            var chemin = ResoudreChemin();
            if (!File.Exists(chemin))
                return new ParametresConnexion();

            var json = File.ReadAllText(chemin);
            using var doc = JsonDocument.Parse(json, new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            });
            var racine = doc.RootElement;

            // Détermine la section contenant les clés de configuration :
            // soit une sous-section "BaseDeDonnees" (ou "Database"),
            // soit directement la racine du document JSON.
            var section = racine;
            if (EssayerObtenirPropriete(racine, "BaseDeDonnees", out var secBase) && secBase.ValueKind == JsonValueKind.Object)
            {
                section = secBase;
            }
            else if (EssayerObtenirPropriete(racine, "Database", out var secDb) && secDb.ValueKind == JsonValueKind.Object)
            {
                section = secDb;
            }

            return new ParametresConnexion(
                Hote: LireProprieteTexte(section, ["Hote", "Host", "Server"], "localhost"),
                Port: LireProprieteEntier(section, ["Port"], 5432),
                Base: LireProprieteTexte(section, ["Base", "Database", "Db", "NomBase"], "laundrypress_db"),
                Utilisateur: LireProprieteTexte(section, ["Utilisateur", "User", "Username"], "laundrypress_user"),
                MotDePasse: LireProprieteTexte(section, ["MotDePasse", "Password", "Mdp"], "")
            );
        }
        catch (Exception ex)
        {
            // JSON invalide ou erreur de lecture : on continue avec les valeurs par défaut
            // pour ne pas empêcher le démarrage de l'application
            Journal.Erreur("Impossible de lire le fichier de configuration", ex);
            return new ParametresConnexion();
        }
    }

    /// <summary>
    /// Enregistre les paramètres de connexion dans le fichier JSON.
    /// Valide les entrées avant écriture.
    /// </summary>
    public void Enregistrer(ParametresConnexion parametres)
    {
        ArgumentNullException.ThrowIfNull(parametres);

        if (string.IsNullOrWhiteSpace(parametres.Hote))
            throw new ArgumentException("L'hôte ne peut pas être vide.", nameof(parametres));

        if (parametres.Port < 1 || parametres.Port > 65535)
            throw new ArgumentException("Le port doit être compris entre 1 et 65535.", nameof(parametres));

        if (string.IsNullOrWhiteSpace(parametres.Base))
            throw new ArgumentException("Le nom de la base ne peut pas être vide.", nameof(parametres));

        if (string.IsNullOrWhiteSpace(parametres.Utilisateur))
            throw new ArgumentException("Le nom d'utilisateur ne peut pas être vide.", nameof(parametres));

        var chemin = ResoudreChemin();

        var objet = new
        {
            Hote = parametres.Hote,
            Port = parametres.Port,
            Base = parametres.Base,
            Utilisateur = parametres.Utilisateur,
            MotDePasse = parametres.MotDePasse
        };

        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(objet, options);

        // Crée le dossier parent si nécessaire (cas d'un premier lancement)
        var dossier = Path.GetDirectoryName(chemin);
        if (!string.IsNullOrEmpty(dossier))
            Directory.CreateDirectory(dossier);

        File.WriteAllText(chemin, json);
    }

    private static bool EssayerObtenirPropriete(JsonElement element, string nom, out JsonElement resultat)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var prop in element.EnumerateObject())
            {
                if (string.Equals(prop.Name, nom, StringComparison.OrdinalIgnoreCase))
                {
                    resultat = prop.Value;
                    return true;
                }
            }
        }
        resultat = default;
        return false;
    }

    private static string LireProprieteTexte(JsonElement element, string[] noms, string parDefaut)
    {
        foreach (var nom in noms)
        {
            if (EssayerObtenirPropriete(element, nom, out var prop) && prop.ValueKind == JsonValueKind.String)
                return prop.GetString() ?? parDefaut;
        }
        return parDefaut;
    }

    private static int LireProprieteEntier(JsonElement element, string[] noms, int parDefaut)
    {
        foreach (var nom in noms)
        {
            if (EssayerObtenirPropriete(element, nom, out var prop))
            {
                if (prop.ValueKind == JsonValueKind.Number && prop.TryGetInt32(out var entier))
                    return entier;
                if (prop.ValueKind == JsonValueKind.String && int.TryParse(prop.GetString(), out var entierStr))
                    return entierStr;
            }
        }
        return parDefaut;
    }
}
