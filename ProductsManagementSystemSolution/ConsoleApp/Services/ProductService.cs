using ConsoleApp.Models;
using ConsoleApp.Utilities;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace ConsoleApp.Services
{
    internal class ProductService
    {
        private DatabaseConnection databaseConnection;

        public ProductService()
        {
            databaseConnection = new DatabaseConnection();
        }

        // Find product by Id
        public Product FindProductById(int Id)
        {
            using (var db = databaseConnection.GetConnection())
            {
                db.Open();
                string query = "SELECT * FROM Products WHERE Id = @Id";

                using (var cmd = new MySqlCommand(query, db))
                {
                    cmd.Parameters.AddWithValue("@Id", Id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Product(
                                Convert.ToInt32(reader["Id"]),
                                reader["Name"].ToString(),
                                Enum.Parse<Category>(reader["Category"].ToString()),
                                Convert.ToInt32(reader["Quantity"]),
                                Convert.ToDecimal(reader["Price"])
                            );
                        }
                    }
                }
            }
            return null; // not found
        }

        // Get all products
        public List<Product> GetAllProducts()
        {
            var products = new List<Product>();

            using (var db = databaseConnection.GetConnection())
            {
                db.Open();
                string query = "SELECT * FROM Products";

                using (var cmd = new MySqlCommand(query, db))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product(
                            Convert.ToInt32(reader["Id"]),
                            reader["Name"].ToString(),
                            Enum.Parse<Category>(reader["Category"].ToString()),
                            Convert.ToInt32(reader["Quantity"]),
                            Convert.ToDecimal(reader["Price"])
                        ));
                    }
                }
            }

            return products;
        }

        // print products
        public void printProducts(List<Product> products)
        {
            if (products.Count == 0)
            {
                Console.WriteLine("\nNo products available!");
                Console.WriteLine("Add some products first.");
                return;
            }
            Console.WriteLine("\nProducts");
            Console.WriteLine(new string('-', 62));

            Console.WriteLine(
                    $"| {"Id",-3} " +
                    $"| {"Name",-15} " +
                    $"| {"Category",-12} " +
                    $"| {"Price",8} " +
                    $"| {"Quantity",8} |"
                );
            foreach (Product product in products)
            {
                Console.WriteLine(new string('-', 62));


                Console.WriteLine(
                    $"| {product.ProductId,-3} " +
                    $"| {product.Name,-15} " +
                    $"| {product.Category,-12} " +
                    $"| {product.Price,8} " +
                    $"| {product.Quantity,8} |"
                );
            }
            Console.WriteLine(new string('-', 62));
        }


        // print all products
        public void PrintAllProducts()
        {
            printProducts(GetAllProducts());
        }

        // Add new product
        public void AddNewProduct()
        {
            Console.WriteLine("\nAdding new product");

            // Get product name
            Console.Write("\nEnter product name: ");
            string productName = Console.ReadLine();


            // Display categories
            Console.WriteLine("\nSelect product category: ");

            var availableCategories = Enum.GetValues<Category>();

            int n = 1;
            foreach (var category in availableCategories)
            {
                Console.WriteLine($"{n++}. {category}");
            }

            // Get category
            Console.Write("\nEnter product category: ");
            int categoryOption = int.Parse(Console.ReadLine());
            Category selectedCategory = (Category)availableCategories[categoryOption - 1];

            // Get Price
            Console.Write("\nEnter price: ");
            int price = int.Parse(Console.ReadLine());

            // Get Price
            Console.Write("\nEnter quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            Product newProduct = new Product(productName, selectedCategory, price, quantity);

            using (var db = databaseConnection.GetConnection())
            {
                db.Open();

                string query = "INSERT INTO Products (Name, Price, Quantity, Category) " +
                               "VALUES (@Name, @Price, @Quantity, @Category)";

                using (var cmd = new MySqlCommand(query, db))
                {
                    cmd.Parameters.AddWithValue("@Name", newProduct.Name);
                    cmd.Parameters.AddWithValue("@Price", newProduct.Price);
                    cmd.Parameters.AddWithValue("@Quantity", newProduct.Quantity);
                    cmd.Parameters.AddWithValue("@Category", newProduct.Category.ToString());

                    cmd.ExecuteNonQuery();
                }
            }

            Console.WriteLine($"\n{newProduct.Name} added successfully!");
        }

        // Update product (Name, Quantity, Price only – Category stays immutable)
        public void UpdateProduct()
        {
            Console.WriteLine("\nUpdate product");

            PrintAllProducts();

            Console.Write("\nEnter product id to update: ");
            int productId = int.Parse(Console.ReadLine());

            Product existingProduct = FindProductById(productId);
            Console.WriteLine(existingProduct);

            string name = existingProduct.Name;
            decimal price = existingProduct.Price;
            int quantity = existingProduct.Quantity;

            Console.WriteLine("\nWhat do you want to update?");
            Console.WriteLine("1. Name");
            Console.WriteLine("2. Price");
            Console.WriteLine("3. Quantity");

            Console.Write("\nEnter choice: ");
            int choice = int.Parse(Console.ReadLine());


            switch (choice)
            {
                case 1:
                    {
                        Console.Write("\nEnter new name: ");
                        name = Console.ReadLine();
                    }
                    break;

                case 2:
                    {
                        Console.Write("\nEnter new price: ");
                        price = decimal.Parse(Console.ReadLine());
                    }
                    break;

                case 3:
                    {
                        Console.Write("\nEnter new quantity: ");
                        quantity = int.Parse(Console.ReadLine());
                    }
                    break;
            }


            using (var db = databaseConnection.GetConnection())
            {
                db.Open();

                string query = "UPDATE Products " +
                               "SET Name = @Name, Price = @Price, Quantity = @Quantity " +
                               "WHERE Id = @Id";

                using (var cmd = new MySqlCommand(query, db))
                {
                    cmd.Parameters.AddWithValue("@Id", existingProduct.ProductId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);

                    cmd.ExecuteNonQuery();
                }
            }

            Console.WriteLine("Product updated successfully!");
        }

        // Delete product
        public void DeleteProduct()
        {
            Console.WriteLine("\nDelete product");

            PrintAllProducts();

            Console.Write("\nEnter product id to delete: ");
            int productId = int.Parse(Console.ReadLine());

            using (var db = databaseConnection.GetConnection())
            {
                db.Open();

                string query = "DELETE FROM Products WHERE Id = @Id";

                using (var cmd = new MySqlCommand(query, db))
                {
                    cmd.Parameters.AddWithValue("@Id", productId);
                    cmd.ExecuteNonQuery();
                }
            }
            Console.WriteLine("Product deleted successfully!");
        }

        // Update stock
        public void UpdateStock()
        {
            Console.WriteLine("\nUpdate stock");

            PrintAllProducts();

            Console.Write("\nEnter product id to update stock: ");
            int productId = int.Parse(Console.ReadLine());
            Console.Write("\nEnter stock to add: ");
            int stock = int.Parse(Console.ReadLine());

            using (var db = databaseConnection.GetConnection())
            {
                db.Open();

                string query = "UPDATE Products SET Quantity = @Quantity WHERE Id = @Id";

                using (var cmd = new MySqlCommand(query, db))
                {
                    cmd.Parameters.AddWithValue("@Id", productId);
                    cmd.Parameters.AddWithValue("@Quantity", stock);
                    cmd.ExecuteNonQuery();
                }
            }
            Console.WriteLine("Stock updated successfully!");
        }

        // New Sale
        // todo
        internal void ProcessSale()
        {
            Console.WriteLine("\nNew Sale");
            PrintAllProducts();

            Console.Write("\nEnter the product id to buy: ");
            int productId = int.Parse(Console.ReadLine());


        }
    }
}
