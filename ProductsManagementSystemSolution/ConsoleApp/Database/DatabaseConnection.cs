using System.Configuration;
using ConsoleApp.ConsoleUI;
using MySql.Data.MySqlClient;

namespace ConsoleApp.Database
{
    internal class DatabaseConnection
    {
        private readonly string connectionString;

        public DatabaseConnection()
        {
            try
            {
                connectionString = ConfigurationManager
                    .ConnectionStrings["RailwayDb"].ConnectionString;
            }
            catch {

                Basic.warningTextwithClear("Wrong Database Configuration");
                Environment.Exit(1);

            }
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
