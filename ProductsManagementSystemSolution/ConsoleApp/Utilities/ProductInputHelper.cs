using ConsoleApp.Models;
using ConsoleApp.Repositories;

namespace ConsoleApp.Utilities
{
    internal static class ProductInputHelper
    {
        public static Product CollectProductDetails()
        {
            Console.Write("\nEnter product name: ");
            string name = Console.ReadLine();

            Console.WriteLine("\nSelect product category: ");
            var categories = Enum.GetValues<Category>();
            int i = 1;
            foreach (var cat in categories)
                Console.WriteLine($"{i++}. {cat}");

            Console.Write("\nEnter category number: ");
            int categoryOption = int.Parse(Console.ReadLine());
            var selectedCategory = (Category)categories.GetValue(categoryOption - 1);

            Console.Write("\nEnter price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("\nEnter quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            DateTime? specialDate = null;
            string specialText = null;

            switch (selectedCategory)
            {
                case Category.Electronics:
                    Console.Write("Enter warranty date (yyyy-mm-dd): ");
                    specialDate = DateTime.Parse(Console.ReadLine());
                    break;
                case Category.Grocery:
                    Console.Write("Enter expiry date (yyyy-mm-dd): ");
                    specialDate = DateTime.Parse(Console.ReadLine());
                    break;
                case Category.Clothing:
                    Console.Write("Enter size (S/M/L): ");
                    specialText = Console.ReadLine();
                    break;
                case Category.Book:
                    Console.Write("Enter author: ");
                    specialText = Console.ReadLine();
                    break;
                case Category.Furniture:
                    Console.Write("Enter material: ");
                    specialText = Console.ReadLine();
                    break;
            }

            return ProductFactory.Create(selectedCategory, 0, name, price, quantity, specialDate, specialText);
        }
    }
}
