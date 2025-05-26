using DBLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using VolonTerra.Models;

namespace VolonTerra.Repositories
{
    public class VolunteerRepository
    {
        public static List<Volunteer> DohvatiSve()
        {
            var lista = new List<Volunteer>();
            string sql = "SELECT * FROM Volunteers";
            DB.OpenConnection();
            var reader = DB.GetDataReader(sql);

            while (reader.Read())
            {
                var volonter = StvoriObjekt(reader);
                lista.Add(volonter);
            }

            reader.Close();
            DB.CloseConnection();
            return lista;
        }

        public static Volunteer DohvatiPoId(int id)
        {
            Volunteer v = null;
            string sql = $"SELECT * FROM Volunteers WHERE Id = {id}";
            DB.OpenConnection();
            var reader = DB.GetDataReader(sql);

            if (reader.HasRows)
            {
                reader.Read();
                v = StvoriObjekt(reader);
                reader.Close();
            }

            DB.CloseConnection();
            return v;
        }

        private static Volunteer StvoriObjekt(SqlDataReader reader)
        {
            return new Volunteer
            {
                Id = int.Parse(reader["Id"].ToString()),
                FirstName = reader["FirstName"].ToString(),
                LastName = reader["LastName"].ToString(),
                Email = reader["Email"].ToString()
            };
        }
    }
}

