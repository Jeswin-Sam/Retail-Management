
using System;
using System.Collections.Generic;

namespace Product_Capstone_Own
{
  
        internal class Program
        {
            static List<Product> products = new List<Product>(); // store products

            static void Main(string[] args)
            {
                Console.WriteLine("Welcome to Retail Store Management!");

            while (true)
            {
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. View Products");
                Console.WriteLine("3. Update Product");
                Console.WriteLine("4. Delete Product");
                Console.WriteLine("5. Process Sale");
                Console.WriteLine("6. Restock Product");
                Console.WriteLine("7. Exit");

                Console.Write("Choose option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddProduct(); break;
                    case "2": ViewProducts(); break;
                    case "3": UpdateProduct(); break;
                    case "4": DeleteProduct(); break;
                    case "5": ProcessSale(); break;
                    case "6": RestockProduct(); break;
                    case "7": return;
                    default: Console.WriteLine("❌ Invalid choice. Try again."); break;
                }
            }


        }

        static void AddProduct()
            {
                Product p = new Product();

                Console.Write("Enter ID: ");
                p.Id = int.Parse(Console.ReadLine());

                Console.Write("Enter Name: ");
                p.Name = Console.ReadLine();

                Console.Write("Enter Category: ");
                p.Category = Console.ReadLine();

                Console.Write("Enter Quantity: ");
                p.Quantity = int.Parse(Console.ReadLine());

                Console.Write("Enter Price: ");
                p.Price = decimal.Parse(Console.ReadLine());

                products.Add(p);
                Console.WriteLine("✅ Product added successfully!");
            }


        static void UpdateProduct()
        {
            Console.Write("Enter Product ID to Update: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("❌ Invalid ID");
                return;
            }

            Product product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                Console.WriteLine("❌ Product not found!");
                return;
            }

            Console.Write("Enter new Name (leave blank to keep same): ");
            string newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName))
                product.Name = newName;

            Console.Write("Enter new Category (leave blank to keep same): ");
            string newCategory = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newCategory))
                product.Category = newCategory;

            Console.Write("Enter new Quantity (leave blank to keep same): ");
            string qtyInput = Console.ReadLine();
            if (int.TryParse(qtyInput, out int newQty))
                product.Quantity = newQty;

            Console.Write("Enter new Price (leave blank to keep same): ");
            string priceInput = Console.ReadLine();
            if (decimal.TryParse(priceInput, out decimal newPrice))
                product.Price = newPrice;

            Console.WriteLine("✅ Product updated successfully!");
        }

        static void DeleteProduct()
        {
            Console.Write("Enter Product ID to Delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("❌ Invalid ID");
                return;
            }

            Product product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                Console.WriteLine("❌ Product not found!");
                return;
            }

            products.Remove(product);
            Console.WriteLine("✅ Product deleted successfully!");
        }


        static void ViewProducts()
            {
                Console.WriteLine("\n--- Product List ---");
                foreach (var p in products)
                {
                    Console.WriteLine($"{p.Id} - {p.Name} ({p.Category}), Qty: {p.Quantity}, Price: {p.Price}, Value: {p.GetTotalValue()}");
                }
            }


        //---------------------------------------------------------------

        static void ProcessSale()
        {
            Console.Write("Enter Product ID to Sell: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("❌ Invalid ID");
                return;
            }

            Product product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                Console.WriteLine("❌ Product not found!");
                return;
            }

            Console.Write("Enter quantity to sell: ");
            if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
            {
                Console.WriteLine("❌ Invalid quantity");
                return;
            }

            if (qty > product.Quantity)
            {
                Console.WriteLine("❌ Not enough stock available!");
                return;
            }

            product.Quantity -= qty;
            Console.WriteLine($"✅ Sold {qty} {product.Name}(s). Remaining stock: {product.Quantity}");

        }

            static void RestockProduct()
            {
                Console.Write("Enter Product ID to Restock: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("❌ Invalid ID");
                    return;
                }

                Product product = products.FirstOrDefault(p => p.Id == id);
                if (product == null)
                {
                    Console.WriteLine("❌ Product not found!");
                    return;
                }

                Console.Write("Enter quantity to add: ");
                if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
                {
                    Console.WriteLine("❌ Invalid quantity");
                    return;
                }

                product.Quantity += qty;
                Console.WriteLine($"✅ Restocked {qty} {product.Name}(s). New stock: {product.Quantity}");
            }

        

    }
}
