using ConsoleApp.ConsoleUI;
using ConsoleApp.Models;
using ConsoleApp.Repositories;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ConsoleApp.Services
{
    internal class ProductsFileHandler
    {
        private readonly ProductRepository productRepository;
        private readonly string backupPath = Path.Combine("../../../FileStorage/Products.json");

        private readonly JsonSerializerOptions options = new()
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public ProductsFileHandler()
        {
            productRepository = new ProductRepository();
        }


        // Save Products to JSON
        public void SaveProductsToFile()
        {
            Console.Write("Save Products data to file\n");

            Basic.warningText("\nWARNING: This will overwrite Products.json.");
            Console.Write("Do you want to continue? (y/n): ");
            if (Console.ReadLine()?.ToLower() != "y")
            {
                Console.WriteLine("Operation cancelled.");
                return;
            }

            var products = productRepository.GetAllProducts(); 
            var json = JsonSerializer.Serialize(products, options);
            File.WriteAllText(backupPath, json);

            Basic.successText(($"\nProducts backed up to {backupPath}"));
        }


        // Load JSON to SQL
        public void LoadProductsFromFile()
        {
            Console.WriteLine("Load Products data from file");

            Basic.warningText("\nWARNING: This will DELETE all Products in SQL and restore from JSON!");
            Console.Write("Do you want to continue? (y/n): ");
            if (Console.ReadLine()?.ToLower() != "y")
            {
                Console.WriteLine("Operation cancelled.");
                return;
            }

            if (!File.Exists(backupPath))
            {
                Console.WriteLine("Products.json not found.");
                return;
            }

            var json = File.ReadAllText(backupPath);
            var products = JsonSerializer.Deserialize<List<Product>>(json, options);

            if (products == null || products.Count == 0)
            {
                Console.WriteLine("Products.json is empty or invalid.");
                return;
            }

            // delete all existing records first
            productRepository.DeleteAllProducts();

            // reinsert from JSON
            foreach (var p in products)
                productRepository.InsertProductFromFile(p);

            Basic.successText($"\nDatabase restored from {backupPath}");
        }
    }


}
