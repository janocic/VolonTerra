using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DBLayer;

namespace VolonTerra
{
    internal static class Program
    {
      
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

       
            DB.SetConfiguration("PI2425_janocic23_DB", "PI2425_janocic23_User", "+W3S8UeH");

        }
    }
}

