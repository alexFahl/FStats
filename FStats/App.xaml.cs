using FStats.Repository;
using System.Globalization;

namespace FStats
{
    public partial class App : Application
    {
        public static MatchRepository MatchRepo { get; set; }
        public App(MatchRepository repo)
        {
            InitializeComponent();
            MatchRepo = repo;

            // Définir la culture française
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("fr-FR");
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("fr-FR");
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}