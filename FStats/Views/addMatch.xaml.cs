using FStats.Repository;

namespace FStats.Views;

public partial class addMatch : ContentPage
{
    private MatchRepository _matchRepository;
    public addMatch()
	{
		InitializeComponent();
        // Initialisez le repository avec le chemin vers la base de donn�es
        string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "matches.db");
        _matchRepository = new MatchRepository(dbPath);
    }

    private async void addMatch_Clicked(object sender, EventArgs e)
    {
        try
        {
            // R�cup�rer les valeurs des champs
            DateTime matchDate = Date.Date; // DatePicker
            TimeSpan matchTime = Time.Time; // TimePicker
            int teamA = int.TryParse(TeamA.Text, out int tempTeamA) ? tempTeamA : 0; // Entry
            int teamB = int.TryParse(TeamB.Text, out int tempTeamB) ? tempTeamB : 0; // Entry
            int nbuts = int.TryParse(Nbuts.Text, out int tempNbuts) ? tempNbuts : 0; // Entry
            int nbpasses = int.TryParse(Nbpasses.Text, out int tempNbpasses) ? tempNbpasses : 0; // Entry

            if((nbuts + nbpasses) > teamA)
            {
                // Message de confirmation
                await DisplayAlert("Erreur", "Menteur ! La somme des buts et des PD est sup�rieur au nombre de buts marqu�s par ton �quipe...", "OK");
            }
            else
            {
                // Combine Date and Time
                DateTime fullDateTime = matchDate.Date.Add(matchTime);

                // Ajouter le match dans la base de donn�es
                await _matchRepository.AddNewMatch(fullDateTime, teamA, teamB, nbuts, nbpasses);

                // Message de confirmation
                await DisplayAlert("Succ�s", "Le match a �t� ajout� avec succ�s !", "OK");

                // Naviguer vers MainPage
                await Shell.Current.GoToAsync("//MainPage");
                clearInputs();
            }          
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erreur", $"Une erreur est survenue : {ex.Message}", "OK");
        }
    }

    private async void clearInputs()
    {
        try
        {
            Date.Date = DateTime.Now;
            TeamA.Text = "0";
            TeamB.Text = "0";
            Nbpasses.Text = "0";
            Nbuts.Text = "0";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erreur", $"Une erreur est survenue : {ex.Message}", "OK");
        }
    }
}