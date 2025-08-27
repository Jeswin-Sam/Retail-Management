using ConsoleApp.ConsoleUI;
using ConsoleApp.Database;
using MySql.Data.MySqlClient;

namespace ConsoleApp.Utilities
{
    internal static class DatabaseInitializer
    {
        public static void Initialize()
        {
            var databaseConnection = new DatabaseConnection();

            using var db = databaseConnection.GetConnection();


            try
            {
                db.Open();
            }
            catch (TimeoutException ex)
            {

                Basic.warningTextwithClear("Database Connection Timeout");
                Environment.Exit(1);
            }
            catch (Exception ex)
            {

                Basic.warningTextwithClear("Exception occured while connecting to DB");
                Environment.Exit(1);

            }

            // Products table
            string createProductsTable = @"
                CREATE TABLE IF NOT EXISTS Products (
                    ProdId INT AUTO_INCREMENT PRIMARY KEY,
                    Name VARCHAR(100) NOT NULL,
                    Price DECIMAL(10,2) NOT NULL,
                    Quantity INT NOT NULL,
                    Category VARCHAR(20) NOT NULL,
                    SpecialDate DATE NULL,
                    SpecialText VARCHAR(100) NULL
                );";

            using (var cmd = new MySqlCommand(createProductsTable, db))
            {
                cmd.ExecuteNonQuery();
            }

            // Sales table
            string createSalesTable = @"
                CREATE TABLE IF NOT EXISTS Sales (
                    SaleId INT AUTO_INCREMENT PRIMARY KEY,
                    SaleDate DATETIME NOT NULL,
                    ProdId INT NOT NULL,
                    Quantity INT NOT NULL,
                    TotalAmount DECIMAL(10,2) NOT NULL,
                    FOREIGN KEY (ProdId) REFERENCES Products(ProdId) ON DELETE CASCADE
                );";


            using (var cmd = new MySqlCommand(createSalesTable, db))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}
