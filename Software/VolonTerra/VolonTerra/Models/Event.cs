using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace VolonTerra.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }
        public string Lokacija { get; set; }
        public DateTime VrijemePočetka { get; set; }
        public DateTime VrijemeZavršetka { get; set; }
        public int BrojVolontera { get; set; }
        public bool Arhiviran { get; set; }

        public override string ToString()
        {
            return Naziv;
        }
    }
}

