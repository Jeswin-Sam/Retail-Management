using System.Configuration;
using MySql.Data.MySqlClient;

namespace ConsoleApp.Database
{
    internal class DatabaseConnection
    {
        private readonly string connectionString;

        public DatabaseConnection()
        {
            connectionString = ConfigurationManager
                .ConnectionStrings["RailwayDb"].ConnectionString;
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
