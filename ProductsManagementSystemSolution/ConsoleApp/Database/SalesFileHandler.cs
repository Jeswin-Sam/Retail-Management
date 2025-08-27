using ConsoleApp.ConsoleUI;
using ConsoleApp.Database;
using ConsoleApp.Models;
using ConsoleApp.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ConsoleApp.Services
{
    internal class SalesFileHandler
    {
        private readonly SaleRepository saleRepository;
        private readonly string backupPath = Path.Combine("../../../FileStorage/Sales.json");

        private readonly JsonSerializerOptions options = new()
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public SalesFileHandler()
        {
            saleRepository = new SaleRepository();
        }

        // Save Sales to JSON
        public void SaveSalesToFile()
        {
            Console.Write("Save Sales data to file");

            Basic.warningText("\nWARNING: This will overwrite Sales.json.");
            Console.Write("Do you want to continue? (y/n): ");
            if (Console.ReadLine()?.ToLower() != "y")
            {
                Console.WriteLine("Operation cancelled.");
                return;
            }

            var sales = saleRepository.GetAllSales();  
            var json = JsonSerializer.Serialize(sales, options);
            File.WriteAllText(backupPath, json);

            Basic.successText($"\nSales backed up to {backupPath}");
        }

        // Load JSON to SQL
        public void LoadSalesFromFile()
        {
            Console.WriteLine("Load Sales data from file");

            Basic.warningText("\nWARNING: This will DELETE all Sales in SQL and restore from JSON!");
            Console.Write("Do you want to continue? (y/n): ");
            if (Console.ReadLine()?.ToLower() != "y")
            {
                Console.WriteLine("Operation cancelled.");
                return;
            }

            if (!File.Exists(backupPath))
            {
                Console.WriteLine("Sales.json not found.");
                return;
            }

            var json = File.ReadAllText(backupPath);
            var sales = JsonSerializer.Deserialize<List<Sale>>(json, options);

            if (sales == null || sales.Count == 0)
            {
                Console.WriteLine("Sales.json is empty or invalid.");
                return;
            }

            // delete all existing records first
            saleRepository.DeleteAllSales();

            // reinsert from JSON
            foreach (var s in sales)
                saleRepository.InsertSaleFromFile(s);

            Basic.successText($"\nDatabase restored from {backupPath}");
        }
    }
}
