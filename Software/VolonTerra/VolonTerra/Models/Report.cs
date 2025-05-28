using System;
using System.Collections.Generic;

namespace VolonTerra.Models
{
    public class Izvjestaj
    {
        public int IdDogadaja { get; set; }
        public string NazivDogadaja { get; set; }
        public string Lokacija { get; set; }
        public DateTime VrijemePocetka { get; set; }
        public DateTime VrijemeZavrsetka { get; set; }
        public string Opis { get; set; }

        public List<VolunteerReport> Volonteri { get; set; } = new List<VolunteerReport>();


        public int PrijavljenoSati { get; set; }
        public int OdradjenoSati { get; set; }
        public int BrojVolontera { get; set; }

        public int PreostaloSati => PrijavljenoSati - OdradjenoSati;

        public double PostotakObavljenosti =>
            PrijavljenoSati == 0 ? 0 : (double)OdradjenoSati / PrijavljenoSati * 100;

        public override string ToString()
        {
            return NazivDogadaja;
        }
    }
}
