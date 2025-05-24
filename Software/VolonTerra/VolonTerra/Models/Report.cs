using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VolonTerra.Models
{
    public class Report
    {
        public string EventName { get; set; }
        public string Location { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public int VolunteersCount { get; set; }
        public string Description { get; set; }

        public override string ToString()
        {
            return EventName;
        }
    }
}

