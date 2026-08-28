using FStats.Models;
using FStats.Repository;

namespace FStats.Views;

public partial class Stats : ContentPage
{
    private MatchRepository _matchRepository;
    public Stats()
	{
		InitializeComponent();
        // Initialisez le repository avec le chemin vers la base de donn�es
        string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "matches.db");
        _matchRepository = new MatchRepository(dbPath);

        calculStats();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        calculStats(); // Recharge les donn�es � chaque fois que la page est affich�e
    }


    public async void calculStats()
    {
        try
        {
            int _totalMatchs = 0;
            int _totalButs = 0;
            int _totalPD = 0;
            int _totalDef = 0;
            int _totalWin = 0;
            int _totalNul = 0;
            int _totalGA = 0;
            int _totalTeamA_buts = 0;
            float _totalPM = 0;
            float _totalBM = 0;
            float _implication = 0;
            // R�cup�rer les donn�es depuis le repository
            List<Match> matches = await _matchRepository.GetAllMatchs();
            
            if(matches.Count != 0)
            {
                foreach (Match match in matches)
                {
                    _totalMatchs++;
                    _totalPD += match.Nbpasses;
                    _totalGA += match.ga;
                    _totalButs += match.Nbuts;
                    _totalTeamA_buts += match.TeamA;

                    if (match.TeamA > match.TeamB)
                        _totalWin++;
                    else if (match.TeamB > match.TeamA)
                        _totalDef++;
                    else
                        _totalNul++;
                }
                // CALCULS
                _totalBM = (float)_totalButs / _totalMatchs;
                _totalPM = (float)_totalPD / _totalMatchs;
                _implication = ((float)_totalGA / _totalTeamA_buts) * 100;
            }
            totalMatchs.Text = _totalMatchs.ToString();
            totalWin.Text = _totalWin.ToString();
            totalDef.Text = _totalDef.ToString();
            totalPD.Text = _totalPD.ToString();
            totalButs.Text = _totalButs.ToString();
            totalNul.Text = _totalNul.ToString();
            totalGA.Text = _totalGA.ToString();
            totalBM.Text = _totalBM.ToString("F1");
            totalPM.Text = _totalPM.ToString("F1");
            totalImplication.Text = _implication.ToString("F1") + "%";

        }
        catch (Exception ex)
        {
            await DisplayAlert("Erreur", $"Impossible de charger les matchs : {ex.Message}", "OK");
        }
    }
}