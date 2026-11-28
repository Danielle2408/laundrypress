using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Laundrypress.App.Helpers;

/// <summary>
/// Fonctions pures pour la gestion des images des articles déposés.
/// Pas de dépendances WPF au moment du chargement ; uniquement instanciées à l'usage.
/// </summary>
public static class ImageHelper
{
    // Largeur maximale stockée en base : au-delà, l'image est redimensionnée
    // pour limiter le volume des données (environ 50-80 Ko par photo).
    private const int LargeurMaxPx = 800;
    private const int HauteurMaxPx = 800;

    // Qualité JPEG choisie pour limiter la taille sans perdre en lisibilité
    private const int QualiteJpeg = 82;

    /// <summary>
    /// Redimensionne un tableau d'octets représentant une image (JPEG, PNG, BMP…)
    /// pour que ni la largeur ni la hauteur ne dépassent 800 px,
    /// puis réencode en JPEG avec un niveau de qualité de 82.
    /// Le ratio d'aspect original est préservé.
    /// Renvoie <c>null</c> si le tableau est vide ou ne contient pas une image valide.
    /// </summary>
    public static byte[]? Redimensionner(byte[]? donnees)
    {
        if (donnees is null || donnees.Length == 0)
            return null;

        try
        {
            using var entree = new MemoryStream(donnees);

            var source = new BitmapImage();
            source.BeginInit();
            source.CacheOption  = BitmapCacheOption.OnLoad;
            source.StreamSource = entree;
            source.EndInit();
            source.Freeze();

            // Si l'image est déjà dans les limites, réencode quand même en JPEG
            // pour harmoniser le format de stockage.
            var facteur = Math.Min(
                (double)LargeurMaxPx / source.PixelWidth,
                (double)HauteurMaxPx / source.PixelHeight);

            BitmapSource imageFinalee;

            if (facteur >= 1.0)
            {
                // Pas de redimensionnement nécessaire
                imageFinalee = source;
            }
            else
            {
                var nouvelleLargeur  = (int)(source.PixelWidth  * facteur);
                var nouvelleHauteur  = (int)(source.PixelHeight * facteur);

                var transformee = new TransformedBitmap(
                    source,
                    new ScaleTransform(facteur, facteur));
                transformee.Freeze();

                // WriteableBitmap copie pour « détacher » de TransformedBitmap
                // et éviter un objet Freezable non-freezable en background thread.
                var wb = new WriteableBitmap(transformee);
                wb.Freeze();
                imageFinalee = wb;
            }

            using var sortie = new MemoryStream();
            var encodeur = new JpegBitmapEncoder
            {
                QualityLevel = QualiteJpeg
            };
            encodeur.Frames.Add(BitmapFrame.Create(imageFinalee));
            encodeur.Save(sortie);

            return sortie.ToArray();
        }
        catch (Exception ex)
        {
            Journal.Erreur("Échec du redimensionnement de l'image", ex);
            return null;
        }
    }

    /// <summary>
    /// Convertit un tableau d'octets en <see cref="BitmapImage"/> prêt à être
    /// utilisé comme source d'une Image WPF.
    /// Renvoie <c>null</c> si les données sont vides ou invalides.
    /// </summary>
    public static BitmapImage? VersBitmapImage(byte[]? donnees)
    {
        if (donnees is null || donnees.Length == 0)
            return null;

        try
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption  = BitmapCacheOption.OnLoad;
            image.StreamSource = new MemoryStream(donnees);
            image.EndInit();
            image.Freeze();
            return image;
        }
        catch (Exception ex)
        {
            Journal.Erreur("Impossible de décoder l'image", ex);
            return null;
        }
    }
}
