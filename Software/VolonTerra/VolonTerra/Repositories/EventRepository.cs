using DBLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using VolonTerra.Models;

namespace VolonTerra.Repositories
{
    public class DogadajRepozitorij
    {
        public static List<Event> DohvatiSve()
        {
            var lista = new List<Event>();
            string sql = "SELECT * FROM Events";
            DB.OpenConnection();
            var reader = DB.GetDataReader(sql);

            while (reader.Read())
            {
                var d = StvoriObjekt(reader);
                lista.Add(d);
            }

            reader.Close();
            DB.CloseConnection();
            return lista;
        }

        public static Event DohvatiPoId(int id)
        {
            Event d = null;
            string sql = $"SELECT * FROM Events WHERE Id = {id}";
            DB.OpenConnection();
            var reader = DB.GetDataReader(sql);

            if (reader.HasRows)
            {
                reader.Read();
                d = StvoriObjekt(reader);
                reader.Close();
            }

            DB.CloseConnection();
            return d;
        }

        public static void Dodaj(Event d)
        {
            string sql = $"INSERT INTO Events (Naziv, Opis, Lokacija, VrijemePocetka, VrijemeZavrsetka, BrojVolontera) " +
                         $"VALUES ('{d.Naziv}', '{d.Opis}', '{d.Lokacija}', '{d.VrijemePocetka:yyyy-MM-dd HH:mm:ss}', '{d.VrijemeZavrsetka:yyyy-MM-dd HH:mm:ss}', {d.BrojVolontera})";
            DB.OpenConnection();
            DB.ExecuteCommand(sql);
            DB.CloseConnection();
        }

        public static void Azuriraj(Event d)
        {
            string sql = $"UPDATE Events SET " +
                         $"Naziv = '{d.Naziv}', " +
                         $"Opis = '{d.Opis}', " +
                         $"Lokacija = '{d.Lokacija}', " +
                         $"VrijemePocetka = '{d.VrijemePocetka:yyyy-MM-dd HH:mm:ss}', " +
                         $"VrijemeZavrsetka = '{d.VrijemeZavrsetka:yyyy-MM-dd HH:mm:ss}', " +
                         $"BrojVolontera = {d.BrojVolontera} " +
                         $"WHERE Id = {d.Id}";

            DB.OpenConnection();
            DB.ExecuteCommand(sql);
            DB.CloseConnection();
        }


        public static void Obrisi(int id)
        {
            string sql = $"DELETE FROM Events WHERE Id = {id}";
            DB.OpenConnection();
            DB.ExecuteCommand(sql);
            DB.CloseConnection();
        }

        public static List<Event> DohvatiPoDatumu(DateTime od, DateTime doDatuma)
        {
            var lista = new List<Event>();
            string sql = $"SELECT * FROM Events WHERE VrijemePocetka >= '{od}' AND VrijemeZavrsetka <= '{doDatuma}'";
            DB.OpenConnection();
            var reader = DB.GetDataReader(sql);

            while (reader.Read())
            {
                var d = StvoriObjekt(reader);
                lista.Add(d);
            }

            reader.Close();
            DB.CloseConnection();
            return lista;
        }

        private static Event StvoriObjekt(SqlDataReader reader)
        {
            return new Event
            {
                Id = int.Parse(reader["Id"].ToString()),
                Naziv = reader["Naziv"].ToString(),
                Opis = reader["Opis"].ToString(),
                Lokacija = reader["Lokacija"].ToString(),
                VrijemePocetka = DateTime.Parse(reader["VrijemePocetka"].ToString()),
                VrijemeZavrsetka = DateTime.Parse(reader["VrijemeZavrsetka"].ToString()),
                BrojVolontera = int.Parse(reader["BrojVolontera"].ToString())
            };
        }
    }
}
