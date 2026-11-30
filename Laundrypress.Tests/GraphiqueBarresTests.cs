using System.Windows;
using Laundrypress.App.Controls;
using Laundrypress.App.Helpers;
using Laundrypress.App.Models;

namespace Laundrypress.Tests;

public class GraphiqueBarresTests
{
    [Fact]
    public void MiseEnPage_GereUneTrentaineDeBarresVideEtValeursNullesSurSta()
    {
        var reussi=ThreadSta.ExecuterEnStaSynchrone(() =>
        {
            var app=new Application();
            foreach(var nom in new[]{"Couleurs","Typographie","Icones","Boutons","Champs","Tableaux","Divers"})
                app.Resources.MergedDictionaries.Add(new ResourceDictionary{Source=new Uri($"/Laundrypress.App;component/Resources/{nom}.xaml",UriKind.Relative)});
            var graphique=new GraphiqueBarres{Donnees=[new("29/11",100,true,"Recette") ]};
            graphique.Measure(new Size(800,300));graphique.Arrange(new Rect(0,0,800,300));graphique.UpdateLayout();
            graphique.Donnees=Enumerable.Range(0,30).Select(i=>new DonneeGraphique(i.ToString(),i*100,false,"Tooltip")).ToArray();graphique.UpdateLayout();
            graphique.Donnees=[];graphique.UpdateLayout();
            graphique.Donnees=Enumerable.Range(0,5).Select(i=>new DonneeGraphique(i.ToString(),0,false,"Tooltip")).ToArray();graphique.UpdateLayout();
            return double.IsFinite(graphique.ActualWidth);
        });
        Assert.True(reussi);
    }
}
