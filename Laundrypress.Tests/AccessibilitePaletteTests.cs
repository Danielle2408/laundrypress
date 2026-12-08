using System.Xml.Linq;
using Laundrypress.App.Helpers;
using Laundrypress.App.Services;

namespace Laundrypress.Tests;

public sealed class AccessibilitePaletteTests
{
    [Theory]
    [InlineData("#000000", "#FFFFFF", 21)]
    [InlineData("#FFFFFF", "#FFFFFF", 1)]
    public void Ratio_CalculsDeReference(string a, string b, double attendu) =>
        Assert.Equal(attendu, ContrastHelper.Ratio(a, b), 6);

    [Fact]
    public void Ratio_EstSymetriqueEtPrimaireLisible()
    {
        Assert.Equal(ContrastHelper.Ratio("#F97316", "#FFFFFF"), ContrastHelper.Ratio("#FFFFFF", "#F97316"), 10);
        Assert.True(ContrastHelper.Ratio("#1F2937", "#F97316") > 4.5);
    }

    [Theory]
    [InlineData("#FF9F1C", "#FFFFFF", 4.5)]
    [InlineData("#F59E0B", "#FFFFFF", 7)]
    [InlineData("#FFFFFF", "#0E7C86", 4.5)]
    [InlineData("#3B82F6", "#FFFFFF", 4.5)]
    public void AjusterPourContraste_AtteintLeRatioEtRetourneUneCouleurValide(string texte, string fond, double minimum)
    {
        var ajuste = ContrastHelper.AjusterPourContraste(texte, fond, minimum);
        Assert.Matches("^#[0-9A-F]{6}$", ajuste);
        Assert.True(ContrastHelper.Ratio(ajuste, fond) >= minimum);
    }

    [Fact]
    public void MeilleurTexte_ChoisitLaCouleurLaPlusLisible()
    {
        Assert.Equal("#1F2937", ContrastHelper.MeilleurTexte("#F59E0B"));
        Assert.Equal("#1F2937", ContrastHelper.MeilleurTexte("#F97316"));
        Assert.Equal("#FFFFFF", ContrastHelper.MeilleurTexte("#111827"));
    }

    [Fact]
    public void CouleursDeclareesAtteignentLeurContrasteMinimum()
    {
        var chemin = Path.Combine(RacineDepot.Trouver(), "Laundrypress.App", "Resources", "Couleurs.xaml");
        var xml = XDocument.Load(chemin);
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        var couleurs = xml.Root!.Elements().Where(e => e.Name.LocalName == "Color")
            .ToDictionary(e => (string)e.Attribute(x + "Key")!, e => e.Value.Trim(), StringComparer.Ordinal);
        var violations = PaletteAccessibilite.Couples
            .Where(c => !couleurs.ContainsKey(c.CleTexte) || !couleurs.ContainsKey(c.CleFond)
                || ContrastHelper.Ratio(couleurs.GetValueOrDefault(c.CleTexte, "#000000"), couleurs.GetValueOrDefault(c.CleFond, "#FFFFFF")) < c.RatioMinimum)
            .Select(c => $"{c.Usage}: {c.CleTexte} sur {c.CleFond} = {(couleurs.ContainsKey(c.CleTexte) && couleurs.ContainsKey(c.CleFond) ? ContrastHelper.Ratio(couleurs[c.CleTexte], couleurs[c.CleFond]).ToString("F2") : "clé manquante")} (minimum {c.RatioMinimum:F1}:1)")
            .ToArray();
        Assert.True(violations.Length == 0, string.Join(Environment.NewLine, violations));
    }

    [Fact]
    public void ToutesLesCombinaisonsThemeEtAccentRespectentLesContrastesDeclarees()
    {
        var racine = Path.Combine(RacineDepot.Trouver(), "Laundrypress.App", "Resources", "Themes");
        var violations = new List<string>();
        foreach (var theme in new[] { "Clair", "Sombre" })
        foreach (var accent in new[] { "Orange", "Bleu", "Vert", "Violet" })
        {
            var couleurs = LireCouleurs(Path.Combine(racine, $"Couleurs.{theme}.xaml"));
            foreach (var paire in LireCouleurs(Path.Combine(racine, $"Accent.{accent}.xaml"))) couleurs[paire.Key] = paire.Value;
            if (theme == "Sombre")
            {
                // Ces clés sont des alias du dictionnaire Mode.Sombre et suivent l'accent actif.
                couleurs["CouleurPrimaireClair"] = couleurs["CouleurAccentFondSombre"];
                couleurs["CouleurPrimaireDesactive"] = couleurs["CouleurAccentFondSombre"];
                couleurs["CouleurAccentSurvol"] = couleurs["CouleurAccentSurvolSombre"];
            }
            foreach (var couple in PaletteAccessibilite.Couples)
            {
                if (!couleurs.TryGetValue(couple.CleTexte, out var texte) || !couleurs.TryGetValue(couple.CleFond, out var fond))
                    violations.Add($"{theme}/{accent} {couple.Usage}: clé absente");
                else
                {
                    var ratio = ContrastHelper.Ratio(texte, fond);
                    if (ratio < couple.RatioMinimum) violations.Add($"{theme}/{accent} {couple.Usage}: {ratio:F2}:1 < {couple.RatioMinimum:F1}:1");
                }
            }
        }
        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    [Fact]
    public void DictionnairesClairEtSombreOntLesMemesClesEtClairConserveCouleurs()
    {
        var racine = Path.Combine(RacineDepot.Trouver(), "Laundrypress.App", "Resources");
        var clair = LireEntrees(Path.Combine(racine, "Themes", "Couleurs.Clair.xaml"));
        var sombre = LireEntrees(Path.Combine(racine, "Themes", "Couleurs.Sombre.xaml"));
        var ancien = LireEntrees(Path.Combine(racine, "Couleurs.xaml"));
        Assert.Equal(clair.Keys.Order(), sombre.Keys.Order());
        Assert.Equal(clair.Keys.Order(), ancien.Keys.Order());
        Assert.Equal(clair.OrderBy(p => p.Key), ancien.OrderBy(p => p.Key));
    }

    private static Dictionary<string, string> LireEntrees(string chemin)
    {
        var xml = XDocument.Load(chemin);
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        return xml.Root!.Elements().Where(e => e.Name.LocalName is "Color" or "SolidColorBrush")
            .ToDictionary(e => (string)e.Attribute(x + "Key")!, e => e.Name.LocalName == "Color" ? e.Value.Trim() : (string?)e.Attribute("Color") ?? string.Empty, StringComparer.Ordinal);
    }

    private static Dictionary<string, string> LireCouleurs(string chemin)
    {
        var xml = XDocument.Load(chemin);
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        return xml.Root!.Elements().Where(e => e.Name.LocalName == "Color")
            .ToDictionary(e => (string)e.Attribute(x + "Key")!, e => e.Value.Trim(), StringComparer.Ordinal);
    }

    [Fact]
    public async Task DonneesDemo_RefuseSansAdministrateurSansExecuterLaBase()
    {
        var service = new DonneesDemoService(new Laundrypress.App.Data.DbConnectionFactory(new Laundrypress.App.Services.ConfigService()), () => false);
        var chargement = await service.ChargerAsync();
        var suppression = await service.SupprimerAsync();
        Assert.False(chargement.Succes);
        Assert.False(suppression.Succes);
        Assert.Contains("administrateur", chargement.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("administrateur", suppression.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ModeCompilation_CorrespondALaConfiguration()
    {
#if DEBUG
        Assert.True(ModeCompilation.EstDebug);
        Assert.NotNull(Type.GetType("Laundrypress.App.Views.GalerieWindow, Laundrypress.App"));
#else
        Assert.False(ModeCompilation.EstDebug);
        Assert.Null(Type.GetType("Laundrypress.App.Views.GalerieWindow, Laundrypress.App"));
        Assert.Null(Type.GetType("Laundrypress.App.ViewModels.GalerieViewModel, Laundrypress.App"));
#endif
    }

    [Fact]
    public void PaletteNouvelleIdentiteContientLesClesGrisOrangeAttendue()
    {
        var chemin = Path.Combine(RacineDepot.Trouver(), "Laundrypress.App", "Resources", "Couleurs.xaml");
        var xml = XDocument.Load(chemin);
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        var couleurs = xml.Root!.Elements().Where(e => e.Name.LocalName == "Color")
            .ToDictionary(e => (string)e.Attribute(x + "Key")!, e => e.Value.Trim(), StringComparer.Ordinal);
        Assert.Equal("#F97316", couleurs["CouleurPrimaire"]);
        Assert.Equal("#C2410C", couleurs["CouleurAccentSurvol"]);
        Assert.Equal("#1F2937", couleurs["CouleurTexteSurPrimaire"]);
        Assert.Equal("#F3F4F6", couleurs["CouleurFondApp"]);
        Assert.Equal("#FFFFFF", couleurs["CouleurCarte"]);
    }
}
