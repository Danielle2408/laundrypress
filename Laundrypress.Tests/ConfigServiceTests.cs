using Laundrypress.App.Models;
using Laundrypress.App.Services;

namespace Laundrypress.Tests;

/// <summary>
/// Tests du service de configuration.
/// Utilise des fichiers temporaires pour ne pas dépendre du vrai appsettings.json.
/// </summary>
public class ConfigServiceTests : IDisposable
{
    private readonly string _dossierTemp;

    public ConfigServiceTests()
    {
        _dossierTemp = Path.Combine(Path.GetTempPath(), "LaundrypressTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dossierTemp);
    }

    public void Dispose()
    {
        try { Directory.Delete(_dossierTemp, true); } catch { }
    }

    private string CheminTemp(string nom = "appsettings.json") =>
        Path.Combine(_dossierTemp, nom);

    [Fact]
    public void Obtenir_FichierAbsent_RenvoieValeursParDefaut()
    {
        var service = new ConfigService(CheminTemp("inexistant.json"));
        var p = service.Obtenir();

        Assert.Equal("localhost", p.Hote);
        Assert.Equal(5432, p.Port);
        Assert.Equal("laundrypress_db", p.Base);
        Assert.Equal("laundrypress_user", p.Utilisateur);
        Assert.Equal("", p.MotDePasse);
    }

    [Fact]
    public void EnregistrerPuisObtenir_AllerRetour()
    {
        var chemin = CheminTemp();
        var service = new ConfigService(chemin);

        var original = new ParametresConnexion(
            Hote: "192.168.1.10",
            Port: 5433,
            Base: "ma_base",
            Utilisateur: "mon_user",
            MotDePasse: "secret"
        );

        service.Enregistrer(original);
        var relu = service.Obtenir();

        Assert.Equal(original, relu);
    }

    [Fact]
    public void Obtenir_JsonInvalide_RenvoieValeursParDefaut()
    {
        var chemin = CheminTemp();
        File.WriteAllText(chemin, "{ ceci n'est pas du JSON valide }}}");

        var service = new ConfigService(chemin);
        var p = service.Obtenir();

        Assert.Equal("localhost", p.Hote);
        Assert.Equal(5432, p.Port);
    }

    [Fact]
    public void Enregistrer_PortZero_LeveArgumentException()
    {
        var service = new ConfigService(CheminTemp());
        var parametres = new ParametresConnexion(Port: 0);

        Assert.Throws<ArgumentException>(() => service.Enregistrer(parametres));
    }

    [Fact]
    public void Enregistrer_HoteVide_LeveArgumentException()
    {
        var service = new ConfigService(CheminTemp());
        var parametres = new ParametresConnexion(Hote: "   ");

        Assert.Throws<ArgumentException>(() => service.Enregistrer(parametres));
    }

    [Fact]
    public void Enregistrer_BaseVide_LeveArgumentException()
    {
        var service = new ConfigService(CheminTemp());
        var parametres = new ParametresConnexion(Base: "");

        Assert.Throws<ArgumentException>(() => service.Enregistrer(parametres));
    }

    [Fact]
    public void Enregistrer_UtilisateurVide_LeveArgumentException()
    {
        var service = new ConfigService(CheminTemp());
        var parametres = new ParametresConnexion(Utilisateur: "");

        Assert.Throws<ArgumentException>(() => service.Enregistrer(parametres));
    }

    [Fact]
    public void Obtenir_FichierSansBom_RenvoieMotDePasse()
    {
        // Simule un fichier écrit manuellement (sans BOM UTF-8) avec clés à la racine
        var chemin = CheminTemp();
        File.WriteAllText(chemin, """
        {
          "Hote": "localhost",
          "Port": 5432,
          "Base": "laundrypress_db",
          "Utilisateur": "laundrypress_user",
          "MotDePasse": "monsecret"
        }
        """, new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        var service = new ConfigService(chemin);
        var p = service.Obtenir();

        Assert.Equal("monsecret", p.MotDePasse);
    }

    [Fact]
    public void Obtenir_FichierAvecBom_RenvoieMotDePasse()
    {
        // Simule un fichier édité avec le Bloc-notes Windows (BOM UTF-8) avec clés à la racine
        var chemin = CheminTemp();
        File.WriteAllText(chemin, """
        {
          "Hote": "localhost",
          "Port": 5432,
          "Base": "laundrypress_db",
          "Utilisateur": "laundrypress_user",
          "MotDePasse": "autresecret"
        }
        """, new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

        var service = new ConfigService(chemin);
        var p = service.Obtenir();

        Assert.Equal("autresecret", p.MotDePasse);
    }

    [Fact]
    public void Obtenir_FichierAvecSectionBaseDeDonnees_RenvoieMotDePasse()
    {
        // Vérifie la compatibilité avec un fichier contenant la section "BaseDeDonnees"
        var chemin = CheminTemp();
        File.WriteAllText(chemin, """
        {
          "BaseDeDonnees": {
            "Hote": "localhost",
            "Port": 5432,
            "Base": "laundrypress_db",
            "Utilisateur": "laundrypress_user",
            "MotDePasse": "sectionsecret"
          }
        }
        """);

        var service = new ConfigService(chemin);
        var p = service.Obtenir();

        Assert.Equal("sectionsecret", p.MotDePasse);
    }

    [Fact]
    public void Obtenir_CasseInsensible_RenvoieMotDePasse()
    {
        // Tolère les variations de casse dans les noms des clés (ex: camelCase)
        var chemin = CheminTemp();
        File.WriteAllText(chemin, """
        {
          "hote": "localhost",
          "port": 5432,
          "base": "laundrypress_db",
          "utilisateur": "laundrypress_user",
          "motDePasse": "secretCasse"
        }
        """);

        var service = new ConfigService(chemin);
        var p = service.Obtenir();

        Assert.Equal("secretCasse", p.MotDePasse);
    }
}
