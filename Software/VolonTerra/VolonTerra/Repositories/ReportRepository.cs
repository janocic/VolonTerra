using DBLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq; // Potrebno za korištenje .Sum() i .Count()
using VolonTerra.Models;

namespace VolonTerra.Repositories
{
    public class IzvjestajRepozitorij
    {
        public static List<Izvjestaj> DohvatiSve()
        {
            var lista = new List<Izvjestaj>();

            string sql = @"
        SELECT 
            e.Id,
            e.Naziv AS NazivDogadaja,
            e.Lokacija,
            e.VrijemePocetka,
            e.VrijemeZavrsetka,
            e.Opis,
            COUNT(ep.VolunteerId) AS BrojVolontera,
            SUM(ISNULL(ep.PrijavljenoSati, 0)) AS PrijavljenoSati,
            SUM(ISNULL(ep.OdradjenoSati, 0)) AS OdradjenoSati
        FROM Events e
        LEFT JOIN EventParticipants ep ON e.Id = ep.EventId
        GROUP BY e.Id, e.Naziv, e.Lokacija, e.VrijemePocetka, e.VrijemeZavrsetka, e.Opis";

            DB.OpenConnection();
            var reader = DB.GetDataReader(sql);

            while (reader.Read())
            {
                var izvjestaj = new Izvjestaj
                {
                    // Sigurnije čitanje podataka
                    IdDogadaja = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0,
                    NazivDogadaja = reader["NazivDogadaja"] != DBNull.Value ? reader["NazivDogadaja"].ToString() : string.Empty,
                    Lokacija = reader["Lokacija"] != DBNull.Value ? reader["Lokacija"].ToString() : string.Empty,
                    VrijemePocetka = reader["VrijemePocetka"] != DBNull.Value ? Convert.ToDateTime(reader["VrijemePocetka"]) : DateTime.MinValue,
                    VrijemeZavrsetka = reader["VrijemeZavrsetka"] != DBNull.Value ? Convert.ToDateTime(reader["VrijemeZavrsetka"]) : DateTime.MinValue,
                    Opis = reader["Opis"] != DBNull.Value ? reader["Opis"].ToString() : string.Empty,
                    BrojVolontera = reader["BrojVolontera"] != DBNull.Value ? Convert.ToInt32(reader["BrojVolontera"]) : 0,
                    PrijavljenoSati = reader["PrijavljenoSati"] != DBNull.Value ? Convert.ToInt32(reader["PrijavljenoSati"]) : 0,
                    OdradjenoSati = reader["OdradjenoSati"] != DBNull.Value ? Convert.ToInt32(reader["OdradjenoSati"]) : 0
                };
                // Ovdje možete dodati izračun za PostotakObavljenosti ako je potrebno za DohvatiSve
                if (izvjestaj.PrijavljenoSati > 0)
                {
                    // Pretpostavka da PostotakObavljenosti treba biti setabilno svojstvo
                    // izvjestaj.PostotakObavljenosti = ((double)izvjestaj.OdradjenoSati / izvjestaj.PrijavljenoSati) * 100.0;
                }
                lista.Add(izvjestaj);
            }

            reader.Close();
            DB.CloseConnection();

            return lista;
        }


        public static Izvjestaj DohvatiIzvjestajZaDogadaj(int idDogadaja)
        {
            Izvjestaj izvjestaj = null;
            DB.OpenConnection(); // Otvori konekciju jednom na početku

            try // Koristi try-finally da osiguraš zatvaranje konekcije
            {
                string sqlDogadaj = $@"
            SELECT Id, Naziv, Lokacija, VrijemePocetka, VrijemeZavrsetka, Opis
            FROM Events
            WHERE Id = {idDogadaja}";

                var reader = DB.GetDataReader(sqlDogadaj);
                bool imaRedaka = reader.HasRows;
                if (reader.Read())
                {
                    izvjestaj = new Izvjestaj
                    {
                        // Sigurnije čitanje podataka
                        IdDogadaja = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0,
                        NazivDogadaja = reader["Naziv"] != DBNull.Value ? reader["Naziv"].ToString() : string.Empty,
                        Lokacija = reader["Lokacija"] != DBNull.Value ? reader["Lokacija"].ToString() : string.Empty,
                        VrijemePocetka = reader["VrijemePocetka"] != DBNull.Value ? Convert.ToDateTime(reader["VrijemePocetka"]) : DateTime.MinValue,
                        VrijemeZavrsetka = reader["VrijemeZavrsetka"] != DBNull.Value ? Convert.ToDateTime(reader["VrijemeZavrsetka"]) : DateTime.MinValue,
                        Opis = reader["Opis"] != DBNull.Value ? reader["Opis"].ToString() : string.Empty
                        // Volonteri se inicijaliziraju u konstruktoru klase Izvjestaj
                    };
                }
                reader.Close();

                if (izvjestaj != null)
                {
                    string sqlVolonteri = $@"
                SELECT v.Ime, v.Prezime, v.Email, ep.PrijavljenoSati, ep.OdradjenoSati
                FROM EventParticipants ep
                JOIN Volunteers v ON ep.VolunteerId = v.Id
                WHERE ep.EventId = {idDogadaja}";

                    reader = DB.GetDataReader(sqlVolonteri); 

                    while (reader.Read())
                    {
                        var volonter = new VolunteerReport
                        {
                            Ime = reader["Ime"] != DBNull.Value ? reader["Ime"].ToString() : string.Empty,
                            Prezime = reader["Prezime"] != DBNull.Value ? reader["Prezime"].ToString() : string.Empty,
                            Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : string.Empty,
                            PrijavljenoSati = reader["PrijavljenoSati"] != DBNull.Value ? Convert.ToInt32(reader["PrijavljenoSati"]) : 0,
                            OdradjenoSati = reader["OdradjenoSati"] != DBNull.Value ? Convert.ToInt32(reader["OdradjenoSati"]) : 0
                        };
                        izvjestaj.Volonteri.Add(volonter);
                    }
                    reader.Close();

                    if (izvjestaj.Volonteri.Any()) 
                    {
                        izvjestaj.BrojVolontera = izvjestaj.Volonteri.Count;
                        izvjestaj.PrijavljenoSati = izvjestaj.Volonteri.Sum(v => v.PrijavljenoSati);
                        izvjestaj.OdradjenoSati = izvjestaj.Volonteri.Sum(v => v.OdradjenoSati);
                    }
                    else
                    {
                        izvjestaj.BrojVolontera = 0;
                        izvjestaj.PrijavljenoSati = 0;
                        izvjestaj.OdradjenoSati = 0;
                    }
                    
                    if (izvjestaj.PrijavljenoSati > 0)
                    {
                        izvjestaj.PostotakObavljenosti = ((double)izvjestaj.OdradjenoSati / izvjestaj.PrijavljenoSati) * 100.0;
                    }
                    else
                    {
                        izvjestaj.PostotakObavljenosti = 0.0;
                    }
                    // Ovdje možete izračunati i postaviti izvjestaj.PreostaloSati ako je potrebno
                    // npr. izvjestaj.PreostaloSati = izvjestaj.PrijavljenoSati - izvjestaj.OdradjenoSati;
                }
            }
            finally
            {
                DB.CloseConnection(); 
            }

            return izvjestaj;
        }
    }
}