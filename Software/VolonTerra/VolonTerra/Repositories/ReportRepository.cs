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
                    e.Naziv AS NazivDogadaja,
                    e.Lokacija,
                    e.VrijemePocetka,
                    e.VrijemeZavrsetka,
                    e.Opis,
                    COUNT(ep.StudentId) AS BrojVolontera
                FROM Events e
                LEFT JOIN EventParticipants ep ON e.Id = ep.EventId
                GROUP BY e.Id, e.Naziv, e.Lokacija, e.VrijemePocetka, e.VrijemeZavrsetka, e.Opis";

            DB.OpenConnection();
            var reader = DB.GetDataReader(sql);

            while (reader.Read())
            {
                var izvjestaj = new Izvjestaj
                {
                    NazivDogadaja = reader["NazivDogadaja"].ToString(),
                    Lokacija = reader["Lokacija"].ToString(),
                    VrijemePocetka = DateTime.Parse(reader["VrijemePocetka"].ToString()),
                    VrijemeZavrsetka = DateTime.Parse(reader["VrijemeZavrsetka"].ToString()),
                    Opis = reader["Opis"].ToString(),
                    Volonteri = new List<string>() // prazna lista, koristi se samo u detaljnoj metodi
                };

                for (int i = 0; i < int.Parse(reader["BrojVolontera"].ToString()); i++)
                    izvjestaj.Volonteri.Add(""); // samo za ispravnost BrojVolontera svojstva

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
                SELECT Naziv, Lokacija, VrijemePocetka, VrijemeZavrsetka, Opis
                FROM Events
                WHERE Id = {idDogadaja}";

            DB.OpenConnection();
            var reader = DB.GetDataReader(sqlDogadaj);

            if (reader.Read())
            {
                izvjestaj = new Izvjestaj
                {
                    NazivDogadaja = reader["Naziv"].ToString(),
                    Lokacija = reader["Lokacija"].ToString(),
                    VrijemePocetka = DateTime.Parse(reader["VrijemePocetka"].ToString()),
                    VrijemeZavrsetka = DateTime.Parse(reader["VrijemeZavrsetka"].ToString()),
                    Opis = reader["Opis"].ToString(),
                    Volonteri = new List<string>()
                };
            }
            reader.Close();

            string sqlVolonteri = $@"
                SELECT v.Ime, v.Prezime
                FROM EventParticipants ep
                JOIN Volunteers v ON ep.StudentId = v.Id
                WHERE ep.EventId = {idDogadaja}";

            reader = DB.GetDataReader(sqlVolonteri);

            while (reader.Read())
            {
                string punoIme = $"{reader["Ime"]} {reader["Prezime"]}";
                izvjestaj?.Volonteri.Add(punoIme);
            }

            reader.Close();
            DB.CloseConnection();

            return izvjestaj;
        }
    }
}
