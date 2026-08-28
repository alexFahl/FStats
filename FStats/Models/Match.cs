using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FStats.Models
{
    public class Match
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public DateTime Date { get; set; }

        public int TeamA { get; set; } = 0;
        public int TeamB { get; set; } = 0;

        public int Nbuts { get; set; } = 0;

        public int Nbpasses { get; set; } = 0;

        public int ga { get; set; } = 0;

        public string _color { get; set; } = "#939393";



    }
}
