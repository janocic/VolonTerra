using DBLayer;
using System;
using System.Windows.Forms;
using VolonTerra.Repositories;
using VolonTerra.Models;
using VolonTerra.Forms;

namespace VolonTerra
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            DB.SetConfiguration("PI2425_janocic23_DB", "PI2425_janocic23_User", "+W3S8UeH");

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmEvents());
        }
    }
}
