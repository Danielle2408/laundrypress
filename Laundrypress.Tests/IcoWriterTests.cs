using System.Buffers.Binary;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Laundrypress.App.Helpers;

namespace Laundrypress.Tests;

public sealed class IcoWriterTests
{
    private static readonly int[] Tailles = [16, 24, 32, 48, 64, 256];
    private static readonly byte[] SignaturePng = [137, 80, 78, 71, 13, 10, 26, 10];

    [Fact]
    public void AssembleUnIcoValideAvecPlusieursImagesPng()
    {
        var png = SignaturePng.Concat(new byte[8]).ToArray();
        var ico = IcoWriter.Ecrire(Tailles.Select(t => (t, png)).ToArray());
        Assert.Equal((ushort)0, BinaryPrimitives.ReadUInt16LittleEndian(ico.AsSpan(0, 2)));
        Assert.Equal((ushort)1, BinaryPrimitives.ReadUInt16LittleEndian(ico.AsSpan(2, 2)));
        Assert.Equal((ushort)Tailles.Length, BinaryPrimitives.ReadUInt16LittleEndian(ico.AsSpan(4, 2)));
        for (var i = 0; i < Tailles.Length; i++)
        {
            var entree = 6 + i * 16;
            Assert.Equal(Tailles[i] == 256 ? 0 : Tailles[i], ico[entree]);
            Assert.Equal(Tailles[i] == 256 ? 0 : Tailles[i], ico[entree + 1]);
            var longueur = BinaryPrimitives.ReadUInt32LittleEndian(ico.AsSpan(entree + 8, 4));
            var offset = BinaryPrimitives.ReadUInt32LittleEndian(ico.AsSpan(entree + 12, 4));
            Assert.Equal(SignaturePng, ico.AsSpan((int)offset, (int)longueur)[..8].ToArray());
        }
    }

    [Fact]
    public void IconeAppDuDepotEstLisibleEtContientAuMoinsQuatreTailles()
    {
        var chemin = Path.Combine(RacineDepot.Trouver(), "Laundrypress.App", "Resources", "app.ico");
        var ico = File.ReadAllBytes(chemin);
        Assert.True(ico.Length > 0);
        Assert.Equal((ushort)0, BinaryPrimitives.ReadUInt16LittleEndian(ico.AsSpan(0, 2)));
        Assert.Equal((ushort)1, BinaryPrimitives.ReadUInt16LittleEndian(ico.AsSpan(2, 2)));
        var nombre = BinaryPrimitives.ReadUInt16LittleEndian(ico.AsSpan(4, 2));
        Assert.True(nombre >= 4);
        for (var i = 0; i < nombre; i++)
        {
            var entree = 6 + i * 16;
            var longueur = BinaryPrimitives.ReadUInt32LittleEndian(ico.AsSpan(entree + 8, 4));
            var offset = BinaryPrimitives.ReadUInt32LittleEndian(ico.AsSpan(entree + 12, 4));
            Assert.Equal(SignaturePng, ico.AsSpan((int)offset, (int)longueur)[..8].ToArray());
        }
    }

    [Fact(Skip = "Outil de génération : à lancer manuellement")]
    public void GenererIconeApp()
    {
        var pngs = GenererPngsSurSta();
        var ico = IcoWriter.Ecrire(pngs);
        var destination = Path.Combine(RacineDepot.Trouver(), "Laundrypress.App", "Resources", "app.ico");
        File.WriteAllBytes(destination, ico);
        Assert.True(new FileInfo(destination).Length > 0);
    }

    private static (int Taille, byte[] Png)[] GenererPngsSurSta() => ThreadSta.ExecuterEnStaSynchrone(() =>
    {
        var images = new List<(int Taille, byte[] Png)>();
        foreach (var taille in Tailles)
        {
            var visuel = new DrawingVisual();
            using (var dessin = visuel.RenderOpen())
            {
                dessin.DrawRoundedRectangle(new SolidColorBrush(Color.FromRgb(0x0E, 0x7C, 0x86)), null,
                    new Rect(0, 0, taille, taille), taille * 0.2, taille * 0.2);
                var geometrie = new StreamGeometry();
                using (var contexte = geometrie.Open())
                {
                    contexte.BeginFigure(new Point(taille * .5, taille * .40), false, false);
                    contexte.LineTo(new Point(taille * .5, taille * .30), true, false);
                    contexte.BezierTo(new Point(taille * .50, taille * .18), new Point(taille * .68, taille * .20), new Point(taille * .67, taille * .31), true, false);
                    contexte.BezierTo(new Point(taille * .66, taille * .39), new Point(taille * .58, taille * .40), new Point(taille * .53, taille * .38), true, false);
                    contexte.LineTo(new Point(taille * .18, taille * .64), true, false);
                    contexte.LineTo(new Point(taille * .82, taille * .64), true, false);
                    contexte.LineTo(new Point(taille * .5, taille * .40), true, false);
                }
                geometrie.Freeze();
                dessin.DrawGeometry(null, new Pen(Brushes.White, Math.Max(1.4, taille * .055))
                { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round }, geometrie);
            }
            var rendu = new RenderTargetBitmap(taille, taille, 96, 96, PixelFormats.Pbgra32);
            rendu.Render(visuel);
            var encodeur = new PngBitmapEncoder();
            encodeur.Frames.Add(BitmapFrame.Create(rendu));
            using var flux = new MemoryStream();
            encodeur.Save(flux);
            images.Add((taille, flux.ToArray()));
        }
        return images.ToArray();
    });
}
