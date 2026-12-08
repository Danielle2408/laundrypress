using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Laundrypress.App.Helpers;

namespace Laundrypress.App.Services;

/// <summary>Persiste les préférences non sensibles propres à ce poste.</summary>
public sealed class PreferencesLocales
{
    private static readonly object Verrou = new();
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private readonly string _chemin;

    public PreferencesLocales(string? chemin = null)
    {
        _chemin = chemin ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Laundrypress", "preferences.json");
    }

    public string LireDernierIdentifiant() => Lire().DernierIdentifiant ?? string.Empty;
    public int LireCameraIndex() => Lire().CameraIndex;

    public ApparenceLocale LireApparence()
    {
        var preferences = Lire();
        return new ApparenceLocale(
            EnumValide(preferences.Theme, ThemeMode.Clair),
            EnumValide(preferences.Accent, AccentCouleur.Orange),
            EnumValide(preferences.TaillePolice, global::Laundrypress.App.Services.TaillePolice.Normale),
            EnumValide(preferences.Animations, ReglageAnimations.Completes));
    }

    public void EnregistrerDernierIdentifiant(string? identifiant) =>
        Modifier(preferences => preferences.DernierIdentifiant = identifiant ?? string.Empty);

    public void EffacerDernierIdentifiant() => EnregistrerDernierIdentifiant(string.Empty);

    public void EnregistrerCameraIndex(int index) =>
        Modifier(preferences => preferences.CameraIndex = index);

    public void EnregistrerApparence(ApparenceLocale apparence)
    {
        ArgumentNullException.ThrowIfNull(apparence);
        Modifier(preferences =>
        {
            preferences.Theme = Enum.IsDefined(apparence.Theme) ? apparence.Theme.ToString() : ThemeMode.Clair.ToString();
            preferences.Accent = Enum.IsDefined(apparence.Accent) ? apparence.Accent.ToString() : AccentCouleur.Orange.ToString();
            preferences.TaillePolice = Enum.IsDefined(apparence.TaillePolice) ? apparence.TaillePolice.ToString() : global::Laundrypress.App.Services.TaillePolice.Normale.ToString();
            preferences.Animations = Enum.IsDefined(apparence.Animations) ? apparence.Animations.ToString() : ReglageAnimations.Completes.ToString();
        });
    }

    private Preferences Lire()
    {
        lock (Verrou)
        {
            try
            {
                if (!File.Exists(_chemin)) return new Preferences();
                return JsonSerializer.Deserialize<Preferences>(File.ReadAllText(_chemin)) ?? new Preferences();
            }
            catch
            {
                return new Preferences();
            }
        }
    }

    private void Modifier(Action<Preferences> modifier)
    {
        lock (Verrou)
        {
            try
            {
                var preferences = ChargerSansBruit();
                modifier(preferences);
                var dossier = Path.GetDirectoryName(_chemin);
                if (!string.IsNullOrWhiteSpace(dossier)) Directory.CreateDirectory(dossier);
                File.WriteAllText(_chemin, JsonSerializer.Serialize(preferences, Options));
            }
            catch
            {
                // Une préférence locale ne doit jamais empêcher l'ouverture de l'application.
            }
        }
    }

    private Preferences ChargerSansBruit()
    {
        try
        {
            if (!File.Exists(_chemin)) return new Preferences();
            return JsonSerializer.Deserialize<Preferences>(File.ReadAllText(_chemin)) ?? new Preferences();
        }
        catch
        {
            return new Preferences();
        }
    }

    private static T EnumValide<T>(string? valeur, T defaut) where T : struct, Enum =>
        Enum.TryParse<T>(valeur, true, out var resultat) && Enum.IsDefined(resultat) ? resultat : defaut;

    private sealed class Preferences
    {
        [JsonPropertyName("DernierIdentifiant")]
        public string DernierIdentifiant { get; set; } = string.Empty;

        [JsonPropertyName("CameraIndex")]
        public int CameraIndex { get; set; } = -1;

        [JsonPropertyName("Theme")]
        public string Theme { get; set; } = ThemeMode.Clair.ToString();

        [JsonPropertyName("Accent")]
        public string Accent { get; set; } = AccentCouleur.Orange.ToString();

        [JsonPropertyName("TaillePolice")]
        public string TaillePolice { get; set; } = global::Laundrypress.App.Services.TaillePolice.Normale.ToString();

        [JsonPropertyName("Animations")]
        public string Animations { get; set; } = ReglageAnimations.Completes.ToString();
    }
}
