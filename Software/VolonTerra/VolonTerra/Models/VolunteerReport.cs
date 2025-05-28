using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VolonTerra.Models
{
    public class VolunteerReport

    {
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Email { get; set; }
        public int PrijavljenoSati { get; set; }
        public int OdradjenoSati { get; set; }

        public double Postotak =>
            PrijavljenoSati == 0 ? 0 : (double)OdradjenoSati / PrijavljenoSati * 100;

        public string PunoIme => $"{Ime} {Prezime}";
    }
}
