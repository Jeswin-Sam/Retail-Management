using ConsoleApp.Database;
using ConsoleApp.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace ConsoleApp.Repositories
{
    internal class SaleRepository
    {
        private readonly DatabaseConnection databaseConnection;
        private readonly ProductRepository productRepository;

        public SaleRepository()
        {
            databaseConnection = new DatabaseConnection();
            productRepository = new ProductRepository();
        }

        // For normal insertt
        internal void InsertSale(Sale s, MySqlConnection? db = null, MySqlTransaction? transaction = null)
        {
            var connection = db ?? databaseConnection.GetConnection();
            if (db == null) connection.Open();

            string insertQuery = @"
        INSERT INTO Sales (ProdId, Quantity, TotalAmount, SaleDate)
        VALUES (@ProdId, @Quantity, @TotalAmount, @SaleDate)";

            using var insertCmd = new MySqlCommand(insertQuery, connection, transaction);
            insertCmd.Parameters.AddWithValue("@ProdId", s.ProductId);
            insertCmd.Parameters.AddWithValue("@Quantity", s.Quantity);
            insertCmd.Parameters.AddWithValue("@TotalAmount", s.TotalAmount);
            insertCmd.Parameters.AddWithValue("@SaleDate", s.DateTime);

            insertCmd.ExecuteNonQuery();

            if (db == null) connection.Close();
        }

        // For restoring from JSON (preserve SaleId & ProdId)
        public void InsertSaleFromFile(Sale s, MySqlConnection? db = null, MySqlTransaction? tx = null)
        {
            var connection = db ?? databaseConnection.GetConnection();
            if (db == null) connection.Open();

            string insertQuery = @"
        INSERT INTO Sales (SaleId, ProdId, Quantity, TotalAmount, SaleDate)
        VALUES (@SaleId, @ProdId, @Quantity, @TotalAmount, @SaleDate)";

            using var insertCmd = new MySqlCommand(insertQuery, connection, tx);
            insertCmd.Parameters.AddWithValue("@SaleId", s.Id);  
            insertCmd.Parameters.AddWithValue("@ProdId", s.ProductId); 
            insertCmd.Parameters.AddWithValue("@Quantity", s.Quantity);
            insertCmd.Parameters.AddWithValue("@TotalAmount", s.TotalAmount);
            insertCmd.Parameters.AddWithValue("@SaleDate", s.DateTime);

            insertCmd.ExecuteNonQuery();

            if (db == null) connection.Close();
        }


        // Process a sale
        public bool ProcessSale(int productId, int quantity, out decimal totalAmount)
        {
            totalAmount = 0m;

            var product = productRepository.FindProductById(productId);
            if (product == null || quantity <= 0 || product.Quantity < quantity)
                return false;

            using var db = databaseConnection.GetConnection();
            db.Open();
            using var transaction = db.BeginTransaction();

            try
            {
                // Deduct stock
                product.Quantity -= quantity;
                string updateQuery = "UPDATE Products SET Quantity=@Quantity WHERE ProdId=@ProdId";
                using var updateCmd = new MySqlCommand(updateQuery, db, transaction);
                updateCmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                updateCmd.Parameters.AddWithValue("@ProdId", product.ProductId);
                updateCmd.ExecuteNonQuery();

                // Build sale object
                totalAmount = product.Price * quantity;
                var sale = new Sale
                {
                    ProductId = product.ProductId,
                    Quantity = quantity,
                    TotalAmount = totalAmount,
                    DateTime = DateTime.Now
                };

                // Insert new sale
                InsertSale(sale, db, transaction);

                transaction.Commit();
                return true;
            }

            catch
            {
                transaction.Rollback();
                return false;
            }
        }

        // Get all sales
        public List<Sale> GetAllSales()
        {
            var sales = new List<Sale>();
            using var db = databaseConnection.GetConnection();
            db.Open();

            string query = @"SELECT s.SaleId, s.ProdId, s.Quantity, s.TotalAmount, s.SaleDate,
                                    p.Category, p.Name, p.Price, p.Quantity AS StockQuantity,
                                    p.SpecialDate, p.SpecialText
                             FROM Sales s
                             INNER JOIN Products p ON s.ProdId = p.ProdId
                             ORDER BY s.SaleDate DESC";

            using var cmd = new MySqlCommand(query, db);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var product = productRepository.MapReaderToProduct(reader);

                sales.Add(new Sale
                {
                    Id = reader.GetInt32("SaleId"),
                    ProductId = product.ProductId,
                    Product = product,
                    Quantity = reader.GetInt32("Quantity"),
                    TotalAmount = reader.GetDecimal("TotalAmount"),
                    DateTime = reader.GetDateTime("SaleDate")
                });
            }

            return sales;
        }

        // Sales report per product
        public List<(string ProductName, int TotalQuantity, decimal TotalRevenue)> GetSalesReport()
        {
            var report = new List<(string, int, decimal)>();
            using var db = databaseConnection.GetConnection();
            db.Open();

            string query = @"SELECT p.Name, SUM(s.Quantity) AS TotalQty, SUM(s.TotalAmount) AS TotalRev
                             FROM Sales s
                             INNER JOIN Products p ON s.ProdId = p.ProdId
                             GROUP BY p.Name";

            using var cmd = new MySqlCommand(query, db);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                report.Add((
                    reader.GetString("Name"),
                    reader.GetInt32("TotalQty"),
                    reader.GetDecimal("TotalRev")
                ));
            }

            return report;
        }

        internal void DeleteAllSales()
        {
            using var db = databaseConnection.GetConnection();
            db.Open();
            string query = "DELETE FROM Sales";
            using var cmd = new MySqlCommand(query, db);
            cmd.ExecuteNonQuery();
        }

    }
}
