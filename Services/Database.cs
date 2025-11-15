using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EGestion.Services
{
    public class Database
    {
        private string connectString = "Host=localhost;Port=5432;Database=GestionVente;Username=postgres;Password=root";

        public NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(connectString);
            conn.Open();
            return conn;
        }
        public void TestConnection()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    Console.WriteLine("Connexion réussie !");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

    }
}
