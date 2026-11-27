using System.IO;

namespace Laundrypress.App.Helpers;

/// <summary>
/// Journal applicatif minimaliste. Écrit dans un fichier texte quotidien.
/// Thread-safe, ne lève JAMAIS d'exception (un journal en panne ne doit
/// pas faire planter l'application).
/// Ne journalise jamais un mot de passe ni une chaîne de connexion complète.
/// </summary>
public static class Journal
{
    private static readonly object _verrou = new();

    /// <summary>
    /// Enregistre un message d'information.
    /// </summary>
    public static void Info(string message)
    {
        Ecrire("INFO", message, null);
    }

    /// <summary>
    /// Enregistre un message d'erreur avec l'exception complète si fournie.
    /// </summary>
    public static void Erreur(string message, Exception? ex = null)
    {
        Ecrire("ERREUR", message, ex);
    }

    private static void Ecrire(string niveau, string message, Exception? ex)
    {
        try
        {
            var dossier = Path.Combine(AppContext.BaseDirectory, "logs");
            Directory.CreateDirectory(dossier);

            var nomFichier = $"laundrypress-{DateTime.Now:yyyyMMdd}.log";
            var chemin = Path.Combine(dossier, nomFichier);

            var horodatage = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            var ligne = $"[{horodatage}] [{niveau}] {message}";

            if (ex is not null)
                ligne += $"{Environment.NewLine}  Exception : {ex}";

            lock (_verrou)
            {
                File.AppendAllText(chemin, ligne + Environment.NewLine);
            }
        }
        catch
        {
            // On avale l'exception volontairement : un journal en panne
            // ne doit jamais faire planter l'application.
        }
    }
}
