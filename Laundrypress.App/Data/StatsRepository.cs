using Dapper;
using Laundrypress.App.Models;
using Laundrypress.App.Models.Stats;
namespace Laundrypress.App.Data;
public sealed class StatsRepository : IStatsRepository
{
    private readonly DbConnectionFactory _fabrique;
    public StatsRepository(DbConnectionFactory fabrique)=>_fabrique=fabrique;
    public ResumeDuJourStats ObtenirResumeDuJour(DateTime jour,bool inclureMontants)
    {
        var recette=inclureMontants?"(SELECT COALESCE(SUM(montant),0) FROM paiement WHERE date_paiement>=@jour AND date_paiement<@fin)":"NULL::numeric";
        var impayesMontant=inclureMontants?"(SELECT COALESCE(SUM(montant_total-montant_paye),0) FROM commande WHERE statut<>'Annule' AND montant_paye<montant_total)":"NULL::numeric";
        var sql=$@"
SELECT @jour::timestamp AS ""Jour"",
 (SELECT COUNT(*)::int FROM commande WHERE date_depot>=@jour AND date_depot<@fin AND statut<>'Annule') AS ""Depots"",
 (SELECT COUNT(*)::int FROM commande WHERE date_retrait>=@jour AND date_retrait<@fin) AS ""Retraits"",
 {recette} AS ""Recette"",
 (SELECT COUNT(*)::int FROM commande WHERE statut IN ('Recu','EnTraitement','Pret') AND date_prevue<now()) AS ""Retards"",
 (SELECT COUNT(*)::int FROM commande WHERE statut='Pret') AS ""PretsNonRetires"",
 {impayesMontant} AS ""ImpayesMontant"",
 (SELECT COUNT(*)::int FROM commande WHERE statut<>'Annule' AND montant_paye<montant_total) AS ""ImpayesNombre"";";
        using var c=_fabrique.Creer();return c.QuerySingle<ResumeDuJourStats>(sql,new{jour=jour.Date,fin=jour.Date.AddDays(1)});
    }
    public IReadOnlyList<RecetteJour> ObtenirRecettesParJour(PeriodeStats p)
    {
        const string sql=@"SELECT date_trunc('day',date_paiement) AS ""Jour"",SUM(montant) AS ""Montant"",COUNT(*)::int AS ""NombrePaiements"" FROM paiement WHERE date_paiement>=@debut AND date_paiement<@fin GROUP BY date_trunc('day',date_paiement) ORDER BY 1;";
        using var c=_fabrique.Creer();return c.Query<RecetteJour>(sql,new{debut=p.Debut,fin=p.FinExclue}).ToList();
    }
    public ResumePeriode ObtenirResumePeriode(PeriodeStats p)
    {
        const string sql=@"SELECT
 (SELECT COALESCE(SUM(montant),0) FROM paiement WHERE date_paiement>=@debut AND date_paiement<@fin) AS ""Encaisse"",
 (SELECT COALESCE(SUM(montant_total),0) FROM commande WHERE date_depot>=@debut AND date_depot<@fin AND statut<>'Annule') AS ""Facture"",
 (SELECT COUNT(*)::int FROM commande WHERE date_depot>=@debut AND date_depot<@fin AND statut<>'Annule') AS ""NombreDepots"",
 (SELECT COALESCE(SUM(montant_total-montant_paye),0) FROM commande WHERE statut<>'Annule' AND montant_paye<montant_total) AS ""ImpayesMontant"",
 (SELECT COUNT(*)::int FROM commande WHERE statut<>'Annule' AND montant_paye<montant_total) AS ""ImpayesNombre"";";
        using var c=_fabrique.Creer();var r=c.QuerySingle<ResumePeriodeSql>(sql,new{debut=p.Debut,fin=p.FinExclue});return new(r.Encaisse,r.Facture,r.NombreDepots,0,r.ImpayesMontant,r.ImpayesNombre);
    }
    private sealed class ResumePeriodeSql { public decimal Encaisse{get;set;} public decimal Facture{get;set;} public int NombreDepots{get;set;} public decimal ImpayesMontant{get;set;} public int ImpayesNombre{get;set;} }
    public IReadOnlyList<TopService> ObtenirTopServices(PeriodeStats p,int limite=5)
    {
        const string sql=@"SELECT s.id AS ""ServiceId"",s.nom AS ""Nom"",SUM(l.quantite)::int AS ""Quantite"",SUM(l.quantite*l.prix_unitaire) AS ""ChiffreAffaires"" FROM ligne_commande l JOIN commande c ON c.id=l.commande_id JOIN service s ON s.id=l.service_id WHERE c.date_depot>=@debut AND c.date_depot<@fin AND c.statut<>'Annule' GROUP BY s.id,s.nom ORDER BY ""ChiffreAffaires"" DESC,""Quantite"" DESC LIMIT @limite;";
        using var c=_fabrique.Creer();return c.Query<TopService>(sql,new{debut=p.Debut,fin=p.FinExclue,limite=Math.Clamp(limite,0,100)}).ToList();
    }
    public IReadOnlyList<TopClient> ObtenirTopClients(PeriodeStats p,int limite=5)
    {
        const string sql=@"SELECT cl.id AS ""ClientId"",cl.nom AS ""Nom"",cl.telephone AS ""Telephone"",COUNT(*)::int AS ""NombreCommandes"",SUM(c.montant_total) AS ""TotalFacture"" FROM commande c JOIN client cl ON cl.id=c.client_id WHERE c.date_depot>=@debut AND c.date_depot<@fin AND c.statut<>'Annule' GROUP BY cl.id,cl.nom,cl.telephone ORDER BY ""TotalFacture"" DESC LIMIT @limite;";
        using var c=_fabrique.Creer();return c.Query<TopClient>(sql,new{debut=p.Debut,fin=p.FinExclue,limite=Math.Clamp(limite,0,100)}).ToList();
    }
    public IReadOnlyList<RepartitionStatut> ObtenirRepartitionStatuts(PeriodeStats p)
    {
        const string sql=@"SELECT statut AS ""Statut"",COUNT(*)::int AS ""Nombre"" FROM commande WHERE date_depot>=@debut AND date_depot<@fin GROUP BY statut;";
        using var c=_fabrique.Creer();return c.Query<RepartitionStatut>(sql,new{debut=p.Debut,fin=p.FinExclue}).ToList();
    }
}
