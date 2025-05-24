using DBLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using VolonTerra.Models;

namespace VolonTerra.Repositories
{
    public class DogadajRepozitorij
    {
        public static List<Dogadaj> DohvatiSve()
        {
            var lista = new List<Dogadaj>();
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

        public static Dogadaj DohvatiPoId(int id)
        {
            Dogadaj d = null;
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

        public static void Dodaj(Dogadaj d)
        {
            string sql = $"INSERT INTO Events (Name, Description, Location, StartDateTime, EndDateTime, VolunteersCount, IsArchived) " +
                         $"VALUES ('{d.Naziv}', '{d.Opis}', '{d.Lokacija}', '{d.VrijemePocetka}', '{d.VrijemeZavrsetka}', {d.BrojVolontera}, {(d.Arhiviran ? 1 : 0)})";
            DB.OpenConnection();
            DB.ExecuteCommand(sql);
            DB.CloseConnection();
        }

        public static void Azuriraj(Dogadaj d)
        {
            string sql = $"UPDATE Events SET Name = '{d.Naziv}', Description = '{d.Opis}', Location = '{d.Lokacija}', " +
                         $"StartDateTime = '{d.VrijemePocetka}', EndDateTime = '{d.VrijemeZavrsetka}', VolunteersCount = {d.BrojVolontera}, " +
                         $"IsArchived = {(d.Arhiviran ? 1 : 0)} WHERE Id = {d.Id}";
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

        public static List<Dogadaj> DohvatiPoDatumu(DateTime od, DateTime doDatuma)
        {
            var lista = new List<Dogadaj>();
            string sql = $"SELECT * FROM Events WHERE StartDateTime >= '{od}' AND EndDateTime <= '{doDatuma}'";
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

        private static Dogadaj StvoriObjekt(SqlDataReader reader)
        {
            return new Dogadaj
            {
                Id = int.Parse(reader["Id"].ToString()),
                Naziv = reader["Name"].ToString(),
                Opis = reader["Description"].ToString(),
                Lokacija = reader["Location"].ToString(),
                VrijemePocetka = DateTime.Parse(reader["StartDateTime"].ToString()),
                VrijemeZavrsetka = DateTime.Parse(reader["EndDateTime"].ToString()),
                BrojVolontera = int.Parse(reader["VolunteersCount"].ToString()),
                Arhiviran = bool.Parse(reader["IsArchived"].ToString())
            };
        }
    }
}
