using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using FStats.Models;
using Match = FStats.Models.Match;

namespace FStats.Repository
{
    public class MatchRepository
    {
        string _dbPath;

        public string StatusMessage { get; set; }

        private SQLiteAsyncConnection conn;

        private async Task Init()
        {
            if (conn != null)
                return;

            conn = new SQLiteAsyncConnection(_dbPath);

            await conn.CreateTableAsync<Match>();
        }

        public MatchRepository(string dbPath)
        {
            _dbPath = dbPath;
        }

        public async Task AddNewMatch(DateTime Date, int TeamA, int TeamB, int Nbuts, int Nbpasses)
        {
            int result = 0;
            try
            {
                // TODO: Call Init()
                await Init();

                int ga = Nbuts + Nbpasses;
                string _color;
                if(TeamA > TeamB)
                {
                    _color = "#859F3D";
                }
                else if (TeamB > TeamA)
                {
                    _color = "#a02b2b";
                }
                else
                {
                    _color = "#939393";
                }

                result = await conn.InsertAsync(new Match { Date = Date, TeamA = TeamA, TeamB = TeamB, Nbuts = Nbuts, Nbpasses = Nbpasses, ga = ga, _color = _color});
            }
            catch (Exception ex)
            {
                StatusMessage = string.Format("Failed to add {0}. Error: {1}", ex.Message);
            }

        }

        public async Task delMatch(Match match)
        {
            int result = 0;
            try
            {
                // TODO: Call Init()
                await Init();

                result = await conn.DeleteAsync(match);
            }
            catch (Exception ex)
            {
                StatusMessage = string.Format("Failed to del. Error: {1}", ex.Message);
            }

        }

        public async Task<List<Match>> GetAllMatchs()
        {
            // TODO: Init then retrieve a list of Person objects from the database into a list
            try
            {
                await Init();
                return await conn.Table<Match>().ToListAsync();
            }
            catch (Exception ex)
            {
                StatusMessage = string.Format("Failed to retrieve data. {0}", ex.Message);
            }

            return new List<Match>();
        }
    }
}
