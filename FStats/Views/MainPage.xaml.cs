using FStats.Repository;
using FStats.Models;
using System.Collections.Generic;
using Microsoft.Maui.Controls;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FStats
{
    public partial class MainPage : ContentPage
    {
        private MatchRepository _matchRepository;
        public Command<Match> OnMatchTappedCommand { get; }
        public MainPage()
        {
            InitializeComponent();

            string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "matches.db");
            _matchRepository = new MatchRepository(dbPath);

            // Initialiser la commande
            OnMatchTappedCommand = new Command<Match>(async (match) => await OnMatchTapped(match));

            // Définir le contexte de liaison
            BindingContext = this;

            LoadMatchs();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadMatchs(); // Recharge les données à chaque fois que la page est affichée
        }

        private async void LoadMatchs()
        {
            try
            {
                // Récupérer les données depuis le repository
                List<Match> matches = await _matchRepository.GetAllMatchs();

                // Trier les matchs par date (plus récent au plus ancien)
                var sortedMatches = matches.OrderByDescending(match => match.Date).ToList();

                // Lier la liste triée directement à la CollectionView
                MatchsCollectionView.ItemsSource = sortedMatches;

            }
            catch (Exception ex)
            {
                await DisplayAlert("Erreur", $"Impossible de charger les matchs : {ex.Message}", "OK");
            }
        }

        private async void MatchsCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                // Récupérer le match sélectionné
                var match = e.CurrentSelection.FirstOrDefault() as Match;

                if (match != null)
                {
                    // Afficher une boîte de dialogue avec "Oui" et "Non"
                    bool confirm = await DisplayAlert("Confirmation",
                        "Voulez-vous supprimer ce match ?",
                        "Oui",
                        "Non");

                    // Si l'utilisateur clique sur "Oui"
                    if (confirm)
                    {
                        // Supprimer le match dans la base de données
                        await _matchRepository.delMatch(match);

                        // Recharger la liste des matchs après la suppression
                        LoadMatchs();
                    }
                }

                // Désélectionner l'élément après la sélection pour éviter des comportements indésirables
                MatchsCollectionView.SelectedItem = null;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erreur", $"Une erreur est survenue : {ex.Message}", "OK");
            }
        }
        private async Task OnMatchTapped(Match match)
        {
            if (match != null)
            {
                // Afficher une boîte de dialogue avec confirmation
                bool confirm = await DisplayAlert("Confirmation",
                    "Voulez-vous supprimer ce match ?",
                    "Oui",
                    "Non");

                if (confirm)
                {
                    // Supprimer le match
                    await _matchRepository.delMatch(match);

                    // Recharger les matchs
                    LoadMatchs();
                }
            }
        }
    }

}
