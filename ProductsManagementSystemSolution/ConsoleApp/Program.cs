using ConsoleApp.Models;
using ConsoleApp.Services;
using ConsoleApp.Utilities;

namespace ConsoleApp
{
    internal class Program
    {
        static void run()
        {
            ProductService productService = new ProductService();

            Console.WriteLine("Welcome to Retail Store Management!");

            while (true)

            {
                Console.WriteLine("\n------------Menu------------");
                Console.WriteLine("1. View Products");
                Console.WriteLine("2. Add Product");
                Console.WriteLine("3. Update Product");
                Console.WriteLine("4. Delete Product");
                Console.WriteLine("5. Restock Product");
                Console.WriteLine("6. New Sale");
                Console.WriteLine("7. Exit");
                Console.Write("\nChoose option: ");

                string choice = Console.ReadLine();

                switch (choice)

                {
                    case "1": productService.PrintAllProducts(); break;
                    case "2": productService.AddNewProduct(); break;
                    case "3": productService.UpdateProduct(); break;
                    case "4": productService.DeleteProduct(); break;
                    case "5": productService.UpdateStock(); break;
                    case "6": productService.ProcessSale(); break;
                    case "7": return;
                    default: Console.WriteLine("Invalid choice. Try again."); break;

                }

            }
        }
        static void Main(string[] args)
        {
            run();
        }
    }
}
