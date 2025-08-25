using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.Utilities
{
    internal class DatabaseConnection
    {
        private string connectionString;

        public DatabaseConnection()
        {
            // Railway MySQL connection string
            connectionString = "Server=centerbeam.proxy.rlwy.net;Port=10394;Database=railway;Uid=root;Pwd=LIkJZgpoUUpOyBUWAtItnFZznDnVRQYE;SslMode=Preferred;";
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
