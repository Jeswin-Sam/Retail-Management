using ConsoleApp.Services;

namespace ConsoleApp.ConsoleUI
{
    internal class SamUi
    {
        public static void run()
        {
            ProductService productService = new ProductService();
            SaleService saleService = new SaleService();

            Console.WriteLine("Welcome to Retail Store Management!");

            while (true)

            {
                Console.WriteLine("\n------------Menu------------");
                Console.WriteLine("1. View Products");
                Console.WriteLine("2. Add Product");
                Console.WriteLine("3. Update Product");
                Console.WriteLine("4. Delete Product");
                Console.WriteLine("5. Add Stock");
                Console.WriteLine("6. New Sale");
                Console.WriteLine("7. View Sales record");
                Console.WriteLine("8. Sales Report");
                Console.WriteLine("9. Exit");
                Console.Write("\nChoose option: ");

                string choice = Console.ReadLine();

                switch (choice)

                {
                    case "1": productService.PrintAllProducts(); break;
                    case "2": productService.AddNewProduct(); break;
                    case "3": productService.UpdateProduct(); break;
                    case "4": productService.DeleteProduct(); break;
                    case "5": productService.AddStock(); break;
                    case "6": saleService.ProcessSale(); break;
                    case "7": saleService.PrintAllSales(); break;
                    case "8": saleService.SalesReport(); break;
                    case "9": return;
                    default: Console.WriteLine("Invalid choice. Try again."); break;

                }

            }
        }

    }
}
