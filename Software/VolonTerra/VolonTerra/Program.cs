using DBLayer;
using System;
using VolonTerra.Repositories;
using VolonTerra.Models;
using System.Collections.Generic;

namespace VolonTerra
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            DB.SetConfiguration("PI2425_janocic23_DB", "PI2425_janocic23_User", "+W3S8UeH");

            try
            {
                List<Event> dogadaji = DogadajRepozitorij.DohvatiSve();
                foreach (var d in dogadaji)
                {
                    Console.WriteLine($"Naziv: {d.Naziv}, Lokacija: {d.Lokacija}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greška: " + ex.Message);
            }

            // Ako nema forme, ne moraš pozivati Application.Run
        }
    }
}


