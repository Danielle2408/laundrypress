using System.Windows;
using System.Windows.Controls;
using Laundrypress.App.Data;
using Laundrypress.App.Helpers;
using Laundrypress.App.Models;
using Laundrypress.App.Services;
using Laundrypress.App.ViewModels;

namespace Laundrypress.App.Views;

/// <summary>
/// TEMPORAIRE : fenêtre de démonstration de tous les styles et composants (à supprimer avant la v1.0).
/// </summary>
public partial class GalerieWindow : Window
{
    public GalerieWindow()
    {
        InitializeComponent();
        DataContext = new GalerieViewModel();

#if DEBUG
        AjouterOutilComptesTest();
#endif

        Loaded += (_, _) => NotificationService.Initialiser(ZoneNotifications);
        Closed += (_, _) => NotificationService.Desinscrire(ZoneNotifications);
    }

#if DEBUG
    // TEMPORAIRE : à supprimer avant la v1.0
    private void AjouterOutilComptesTest()
    {
        var bouton = new Button
        {
            Style = TryFindResource("BoutonSecondaire") as Style,
            Content = "Créer les comptes de test"
        };

        bouton.Click += async (_, _) =>
        {
            bouton.IsEnabled = false;
            try
            {
                var crees = await Task.Run(CreerComptesTestSiAbsents);
                NotificationService.Succes(
                    crees > 0
                        ? $"{crees} compte(s) de test créé(s) (caissier, operateur, ancien)."
                        : "Les comptes de test existent déjà en base.");
            }
            catch (Exception ex)
            {
                Journal.Erreur("Échec lors de la création des comptes de test", ex);
                NotificationService.Erreur("Impossible de créer les comptes de test. Vérifiez la connexion à la base.");
            }
            finally
            {
                bouton.IsEnabled = true;
            }
        };

        ZoneOutilsDebug.Children.Add(bouton);
    }

    // TEMPORAIRE : à supprimer avant la v1.0
    private static int CreerComptesTestSiAbsents()
    {
        var depot = new UtilisateurRepository(App.Connexions);
        var comptes = new[]
        {
            ("caissier",  "Caissier Test",  RoleUtilisateur.Caissier,  true),
            ("operateur", "Opérateur Test", RoleUtilisateur.Operateur, true),
            ("ancien",    "Ancien Employé", RoleUtilisateur.Operateur, false)
        };

        var crees = 0;
        foreach (var (login, nom, role, actif) in comptes)
        {
            if (depot.ObtenirParLogin(login) is not null)
                continue;

            depot.Ajouter(new Utilisateur
            {
                Nom = nom,
                Login = login,
                MotDePasseHash = MotDePasseHelper.Hacher("Test1234"),
                Role = role,
                Actif = actif,
                DoitChangerMotDePasse = false
            });
            crees++;
        }

        return crees;
    }
#endif
}
