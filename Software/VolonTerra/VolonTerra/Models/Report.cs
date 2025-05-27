using System;
using System.Collections.Generic;

namespace VolonTerra.Models
{
    public class Izvjestaj
    {
        public string NazivDogadaja { get; set; }
        public string Lokacija { get; set; }
        public DateTime VrijemePocetka { get; set; }
        public DateTime VrijemeZavrsetka { get; set; }
        public string Opis { get; set; }

        public List<string> Volonteri { get; set; } = new List<string>();

        public int BrojVolontera => Volonteri.Count;

        public override string ToString()
        {
            return NazivDogadaja;
        }
    }
}
