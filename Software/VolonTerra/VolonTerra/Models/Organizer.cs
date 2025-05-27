using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VolonTerra.Models
{
    public class Organizer
    {
        public int Id { get; set; }
        public string KorisnickoIme { get; set; }
        public string Lozinka { get; set; }

        public bool ProvjeriLozinku(string lozinka)
        {
            return Lozinka == lozinka;
        }
    }
}
