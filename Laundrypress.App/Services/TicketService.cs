using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml;
using Laundrypress.App.Helpers;
using Laundrypress.App.Models;

namespace Laundrypress.App.Services;

/// <summary>
/// Résultat de l'impression ou de l'aperçu du ticket.
/// </summary>
public record ResultatTicket(bool Succes, string Message);

/// <summary>
/// Produit le ticket de dépôt (impression thermique simulée via PrintDialog WPF
/// ou génération d'un document FlowDocument ASCII pour tests sans imprimante).
/// Le ticket est sans images pour garder l'impression rapide.
/// </summary>
public class TicketService
{
    private readonly IParametresService _parametres;

    public TicketService(IParametresService parametres)
    {
        _parametres = parametres ?? throw new ArgumentNullException(nameof(parametres));
    }

    /// <summary>
    /// Génère le contenu du ticket sous forme de lignes de texte brut.
    /// Utilisable pour les tests unitaires (sans UI WPF).
    /// </summary>
    public IReadOnlyList<string> GenererLignes(ResultatCreation creation, Client client, NouvelleCommande commande)
    {
        ArgumentNullException.ThrowIfNull(creation);
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(commande);

        var parametres = _parametres.Courants;
        var devise = parametres.Devise;
        var lignes = new List<string>();
        var sep = new string('─', 38);

        lignes.Add(sep);
        lignes.Add(CentrerTexte(parametres.NomPressing, 38));
        if (!string.IsNullOrWhiteSpace(parametres.Adresse))
            lignes.Add(CentrerTexte(parametres.Adresse, 38));
        if (!string.IsNullOrWhiteSpace(parametres.Telephone))
            lignes.Add(CentrerTexte(parametres.Telephone, 38));
        lignes.Add(sep);

        lignes.Add($"TICKET : {creation.NumeroTicket}");
        lignes.Add($"Date   : {DateTime.Now:dd/MM/yyyy HH:mm}");
        lignes.Add($"Client : {client.Nom}");
        lignes.Add($"Tél.   : {TelephoneHelper.Formater(client.Telephone)}");

        if (commande.Urgent)
            lignes.Add("*** URGENT ***");

        lignes.Add(sep);

        foreach (var ligne in commande.Lignes)
        {
            var nom = $"Art. {ligne.TypeVetementId}/{ligne.ServiceId}";
            var prix = MonnaieHelper.Formater(
                (ligne.PrixUnitaire ?? 0m) * ligne.Quantite, devise);
            lignes.Add($"  {ligne.Quantite}x {TronquerTexte(nom, 20),-20} {prix,10}");
        }

        lignes.Add(sep);

        if (commande.RemisePourcent > 0)
        {
            lignes.Add($"Remise fidélité       : -{commande.RemisePourcent:0.##}%");
        }

        lignes.Add($"TOTAL                 : {MonnaieHelper.Formater(creation.MontantTotal, devise),10}");
        lignes.Add(sep);
        lignes.Add($"Date prévue  : {creation.DatePrevue:dd/MM/yyyy}");
        lignes.Add(sep);
        lignes.Add(CentrerTexte("Merci de votre confiance !", 38));
        lignes.Add(sep);

        return lignes;
    }

    /// <summary>
    /// Affiche la boîte de dialogue d'impression Windows et imprime le ticket
    /// sur l'imprimante sélectionnée (thermique ou standard).
    /// Renvoie Succes=false si l'utilisateur annule ou si l'impression échoue.
    /// </summary>
    public ResultatTicket Imprimer(ResultatCreation creation, Client client, NouvelleCommande commande)
    {
        try
        {
            var lignes = GenererLignes(creation, client, commande);
            var document = CreerFlowDocument(lignes);

            var dialog = new PrintDialog();
            if (dialog.ShowDialog() != true)
                return new ResultatTicket(false, "Impression annulée.");

            // Paginator pour l'impression via IDocumentPaginatorSource
            var paginator = ((IDocumentPaginatorSource)document).DocumentPaginator;
            paginator.PageSize = new Size(dialog.PrintableAreaWidth, dialog.PrintableAreaHeight);

            dialog.PrintDocument(paginator, $"Ticket {creation.NumeroTicket}");

            return new ResultatTicket(true, "Ticket imprimé.");
        }
        catch (Exception ex)
        {
            Journal.Erreur("Échec de l'impression du ticket", ex);
            return new ResultatTicket(false, "Impossible d'imprimer le ticket.");
        }
    }

    // ==================== PRIVÉ ====================

    private static FlowDocument CreerFlowDocument(IReadOnlyList<string> lignes)
    {
        // Police monospace pour aligner les colonnes comme sur un ticket thermique
        var police = new FontFamily("Courier New");
        var document = new FlowDocument
        {
            FontFamily = police,
            FontSize   = 11,
            PageWidth  = 300,
            ColumnWidth = double.MaxValue
        };

        foreach (var ligne in lignes)
        {
            var para = new Paragraph(new Run(ligne))
            {
                Margin = new Thickness(0)
            };
            document.Blocks.Add(para);
        }

        return document;
    }

    private static string CentrerTexte(string texte, int largeur)
    {
        if (texte.Length >= largeur)
            return texte;
        var margeGauche = (largeur - texte.Length) / 2;
        return new string(' ', margeGauche) + texte;
    }

    private static string TronquerTexte(string texte, int max)
    {
        return texte.Length <= max ? texte : texte[..max];
    }
}
