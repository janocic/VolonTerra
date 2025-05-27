using DBLayer;
using System;
using System.Data.SqlClient;
using VolonTerra.Models;

namespace VolonTerra.Repositories
{
    public class OrganizerRepository
    {
        public static Organizer DohvatiOrganizatora(string korisnickoIme)
        {
            string sql = $"SELECT * FROM Organizers WHERE Username = '{korisnickoIme}'";
            return PronadiOrganizatora(sql);
        }

        public static Organizer DohvatiOrganizatora(int id)
        {
            string sql = $"SELECT * FROM Organizers WHERE Id = {id}";
            return PronadiOrganizatora(sql);
        }

        private static Organizer PronadiOrganizatora(string sql)
        {
            DB.OpenConnection();
            var reader = DB.GetDataReader(sql);
            Organizer organizator = null;

            if (reader.HasRows)
            {
                reader.Read();
                organizator = StvoriObjekt(reader);
                reader.Close();
            }

            DB.CloseConnection();
            return organizator;
        }

        private static Organizer StvoriObjekt(SqlDataReader reader)
        {
            int id = int.Parse(reader["Id"].ToString());
            string korisnickoIme = reader["Username"].ToString();
            string lozinka = reader["Password"].ToString();

            return new Organizer
            {
                Id = id,
                KorisnickoIme = korisnickoIme,
                Lozinka = lozinka
            };
        }
    }
}
