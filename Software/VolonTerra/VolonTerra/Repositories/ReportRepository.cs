using DBLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
                    IdDogadaja = int.Parse(reader["Id"].ToString()),
                    NazivDogadaja = reader["NazivDogadaja"].ToString(),
                    Lokacija = reader["Lokacija"].ToString(),
                    VrijemePocetka = DateTime.Parse(reader["VrijemePocetka"].ToString()),
                    VrijemeZavrsetka = DateTime.Parse(reader["VrijemeZavrsetka"].ToString()),
                    Opis = reader["Opis"].ToString(),
                    BrojVolontera = int.Parse(reader["BrojVolontera"].ToString()),
                    PrijavljenoSati = int.TryParse(reader["PrijavljenoSati"].ToString(), out var ps) ? ps : 0,
                    OdradjenoSati = int.TryParse(reader["OdradjenoSati"].ToString(), out var os) ? os : 0
                };

                lista.Add(izvjestaj);
            }

            reader.Close();
            DB.CloseConnection();

            return lista;
        }


        public static Izvjestaj DohvatiIzvjestajZaDogadaj(int idDogadaja)
        {
            Izvjestaj izvjestaj = null;

            string sqlDogadaj = $@"
        SELECT Id, Naziv, Lokacija, VrijemePocetka, VrijemeZavrsetka, Opis
        FROM Events
        WHERE Id = {idDogadaja}";

            DB.OpenConnection();
            var reader = DB.GetDataReader(sqlDogadaj);

            if (reader.Read())
            {
                izvjestaj = new Izvjestaj
                {
                    IdDogadaja = int.Parse(reader["Id"].ToString()),
                    NazivDogadaja = reader["Naziv"].ToString(),
                    Lokacija = reader["Lokacija"].ToString(),
                    VrijemePocetka = DateTime.Parse(reader["VrijemePocetka"].ToString()),
                    VrijemeZavrsetka = DateTime.Parse(reader["VrijemeZavrsetka"].ToString()),
                    Opis = reader["Opis"].ToString(),
                    Volonteri = new List<VolunteerReport>()
                };
            }
            reader.Close();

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
                    Ime = reader["Ime"].ToString(),
                    Prezime = reader["Prezime"].ToString(),
                    Email = reader["Email"].ToString(),
                    PrijavljenoSati = int.TryParse(reader["PrijavljenoSati"].ToString(), out var ps) ? ps : 0,
                    OdradjenoSati = int.TryParse(reader["OdradjenoSati"].ToString(), out var os) ? os : 0
                };

                izvjestaj?.Volonteri.Add(volonter);
            }

            reader.Close();
            DB.CloseConnection();

            return izvjestaj;
        }

    }

}