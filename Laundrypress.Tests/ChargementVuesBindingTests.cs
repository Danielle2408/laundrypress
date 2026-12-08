using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Laundrypress.App.Helpers;
using Laundrypress.App.Models;
using Laundrypress.App.Views;

namespace Laundrypress.Tests;

[Collection("EtatStatique")]
public sealed class ChargementVuesBindingTests
{
    [Fact]
    public void EcransEtFenetres_SeMesurentSansExceptionNiErreurDeLiaisonSurSta()
    {
        var erreurs = ThreadSta.ExecuterEnStaSynchrone(() =>
        {
            WpfTestResources.Initialiser();

            var listener = new ErreursBindingListener();
            var source = PresentationTraceSources.DataBindingSource;
            var niveauInitial = source.Switch.Level;
            source.Switch.Level = SourceLevels.Warning;
            source.Listeners.Add(listener);
            try
            {
                foreach (var modeSombre in new[] { false, true })
                {
                    WpfTestResources.ConfigurerMode(modeSombre);
                    var ecrans = new List<FrameworkElement>
                    {
                        new DashboardView(), new DepotView(), new CommandesView(), new RetraitView(), new CaisseView(),
                        new IncidentsView(), new ClientsView(), new TarifsView(), new StatistiquesView(), new UtilisateursView(),
                        new ParametresView(), new ApparenceWindow(), new LoginWindow(), new ConnexionBaseWindow(),
                        new ChangerMotDePasseWindow(new Utilisateur { Id = 1, Nom = "Audit", Login = "audit", Role = RoleUtilisateur.Admin, Actif = true }),
                        new MotDePasseTemporaireWindow("audit-temporaire"),
                        new TicketApercuWindow(() => new FlowDocument(new Paragraph(new Run("Aperçu"))), "Ticket"),
                        new ApercuPhotoWindow(new BitmapImage()), new MainWindow()
                    };
#if DEBUG
                    ecrans.Add(new GalerieWindow());
#endif

                    foreach (var ecran in ecrans)
                    {
                        if (ecran is Window fenetre && fenetre.Icon is null)
                            listener.Messages.Add($"{fenetre.GetType().Name}: icône de fenêtre absente.");
                        ecran.Measure(new Size(1280, 780));
                        ecran.Arrange(new Rect(0, 0, 1280, 780));
                        ecran.UpdateLayout();
                    }

                // Laisse les opérations DataBind et Background s'exécuter réellement.
                    for (var i = 0; i < 8; i++)
                    {
                        var frame = new DispatcherFrame();
                        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() => frame.Continue = false));
                        Dispatcher.PushFrame(frame);
                        foreach (var ecran in ecrans) ecran.UpdateLayout();
                    }

                    foreach (var fenetre in ecrans.OfType<Window>()) fenetre.Close();
                }
                return listener.Messages.ToArray();
            }
            finally
            {
                source.Listeners.Remove(listener);
                source.Switch.Level = niveauInitial;
            }
        });

        Assert.True(erreurs.Length == 0, "Erreurs WPF de liaison :" + Environment.NewLine + string.Join(Environment.NewLine, erreurs));
    }

    private sealed class ErreursBindingListener : TraceListener
    {
        public List<string> Messages { get; } = [];
        public override void Write(string? message) { if (!string.IsNullOrWhiteSpace(message)) Messages.Add(message); }
        public override void WriteLine(string? message) { if (!string.IsNullOrWhiteSpace(message)) Messages.Add(message); }
    }
}
