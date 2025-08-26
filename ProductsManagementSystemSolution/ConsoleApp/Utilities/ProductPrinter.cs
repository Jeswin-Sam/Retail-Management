using ConsoleApp.Models;

namespace ConsoleApp.Utilities
{
    internal static class ProductPrinter
    {
        public static void Print(List<Product> products)
        {
            if (products.Count == 0)
            {
                Console.WriteLine("\nNo products available!");
                return;
            }

            Console.WriteLine("\nProducts");
            Console.WriteLine(new string('-', 100));
            Console.WriteLine(
                $"| {"Id",-3} | {"Name",-15} | {"Category",-12} | {"Price",8} | {"Quantity",8} | {"Details",-35} |"
            );

            foreach (var product in products)
            {
                Console.WriteLine(new string('-', 100));
                Console.WriteLine(
                    $"| {product.ProductId,-3} | {product.Name,-15} | {product.Category,-12} | {product.Price,8} | {product.Quantity,8} | {product.ProductDetailString(),-35} |"
                );
            }

            Console.WriteLine(new string('-', 100));
        }
    }
}
