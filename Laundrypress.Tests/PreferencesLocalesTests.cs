using System.Text.Json;
using Laundrypress.App.Services;

namespace Laundrypress.Tests;

public sealed class PreferencesLocalesTests
{
    [Theory]
    [InlineData(0, ThemeMode.Sombre)]
    [InlineData(1, ThemeMode.Clair)]
    [InlineData(null, ThemeMode.Clair)]
    [InlineData(42, ThemeMode.Clair)]
    public void ModeSysteme_ConvertitLaValeurDuRegistre(int? valeur, ThemeMode attendu) =>
        Assert.Equal(attendu, Laundrypress.App.Helpers.ModeSysteme.Determiner(valeur));

    [Fact]
    public void FichierAbsent_RetourneUnIdentifiantVide()
    {
        var chemin = CheminTemporaire();
        Assert.Equal(string.Empty, new PreferencesLocales(chemin).LireDernierIdentifiant());
    }

    [Fact]
    public void IdentifiantEtOptionsSontPersistesAvecLesClesAutorisees()
    {
        var chemin = CheminTemporaire();
        var preferences = new PreferencesLocales(chemin);
        preferences.EnregistrerDernierIdentifiant("agent.local");

        Assert.Equal("agent.local", preferences.LireDernierIdentifiant());
        using var document = JsonDocument.Parse(File.ReadAllText(chemin));
        var proprietes = document.RootElement.EnumerateObject().ToArray();
        Assert.Contains(proprietes, p => p.Name == "DernierIdentifiant" && p.Value.GetString() == "agent.local");
        Assert.Contains(proprietes, p => p.Name == "CameraIndex");
        Assert.Contains(proprietes, p => p.Name == "Theme");
        Assert.Contains(proprietes, p => p.Name == "Accent");
        Assert.Contains(proprietes, p => p.Name == "TaillePolice");
        Assert.Contains(proprietes, p => p.Name == "Animations");
        Assert.Equal(6, proprietes.Length);
        Assert.DoesNotContain("password", File.ReadAllText(chemin), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Apparence_FaitUnAllerRetourEtConserveCameraEtIdentifiant()
    {
        var preferences = new PreferencesLocales(CheminTemporaire());
        preferences.EnregistrerDernierIdentifiant("agent.local");
        preferences.EnregistrerCameraIndex(2);
        preferences.EnregistrerApparence(new ApparenceLocale(ThemeMode.Sombre, AccentCouleur.Violet, TaillePolice.Grande, ReglageAnimations.Reduites));
        Assert.Equal(new ApparenceLocale(ThemeMode.Sombre, AccentCouleur.Violet, TaillePolice.Grande, ReglageAnimations.Reduites), preferences.LireApparence());
        Assert.Equal(2, preferences.LireCameraIndex());
        Assert.Equal("agent.local", preferences.LireDernierIdentifiant());
    }

    [Fact]
    public void ValeursInvalides_RetournentLesValeursParDefaut()
    {
        var chemin = CheminTemporaire();
        Directory.CreateDirectory(Path.GetDirectoryName(chemin)!);
        File.WriteAllText(chemin, "{\"Theme\":\"Inconnu\",\"Accent\":\"42\",\"TaillePolice\":\"xx\",\"Animations\":\"Non\"}");
        Assert.Equal(new ApparenceLocale(), new PreferencesLocales(chemin).LireApparence());
    }

    [Fact]
    public void JsonInvalide_RetourneVideSansException()
    {
        var chemin = CheminTemporaire();
        Directory.CreateDirectory(Path.GetDirectoryName(chemin)!);
        File.WriteAllText(chemin, "{ invalide");
        Assert.Equal(string.Empty, new PreferencesLocales(chemin).LireDernierIdentifiant());
    }

    [Fact]
    public void DossierNonAccessible_NeFaitPasPlanterLaConnexion()
    {
        var racine = Path.Combine(Path.GetTempPath(), "Laundrypress-tests", Guid.NewGuid().ToString("N"), "bloqueur");
        Directory.CreateDirectory(Path.GetDirectoryName(racine)!);
        File.WriteAllText(racine, "fichier empêchant la création du dossier");
        var preferences = new PreferencesLocales(Path.Combine(racine, "preferences.json"));

        var exception = Record.Exception(() => preferences.EnregistrerDernierIdentifiant("agent.local"));
        Assert.Null(exception);
        Assert.Equal(string.Empty, preferences.LireDernierIdentifiant());
    }

    private static string CheminTemporaire() => Path.Combine(Path.GetTempPath(), "Laundrypress-tests", Guid.NewGuid().ToString("N"), "preferences.json");
}
