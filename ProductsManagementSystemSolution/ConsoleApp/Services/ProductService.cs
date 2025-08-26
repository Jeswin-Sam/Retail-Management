using ConsoleApp.Models;
using ConsoleApp.Repositories;
using ConsoleApp.Utilities;

namespace ConsoleApp.Services
{
    internal class ProductService
    {
        private readonly ProductRepository repository = new();

        public void PrintAllProducts()
        {
            var products = repository.GetAll();
            ProductPrinter.Print(products);
        }

        public void AddNewProduct()
        {
            var newProduct = ProductInputHelper.CollectProductDetails();
            repository.Insert(newProduct);
            Console.WriteLine("\nProduct added successfully!");
        }

        public void UpdateProduct()
        {
            PrintAllProducts();

            Console.Write("\nEnter product ID to update: ");
            int id = int.Parse(Console.ReadLine());

            var product = repository.FindById(id);
            if (product == null)
            {
                Console.WriteLine("Product not found!");
                return;
            }

            Console.WriteLine(product);
            Console.WriteLine("\nWhat do you want to update?");
            Console.WriteLine("1. Name\n2. Price\n3. Quantity");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1: Console.Write("New name: "); product.Name = Console.ReadLine(); break;
                case 2: Console.Write("New price: "); product.Price = decimal.Parse(Console.ReadLine()); break;
                case 3: Console.Write("New quantity: "); product.Quantity = int.Parse(Console.ReadLine()); break;
            }

            repository.Update(product);
            Console.WriteLine("Product updated successfully!");
        }

        public void AddStock()
        {
            PrintAllProducts();

            Console.Write("\nEnter product ID to add stock: ");
            int id = int.Parse(Console.ReadLine());

            var product = repository.FindById(id);
            if (product == null)
            {
                Console.WriteLine("Product not found!");
                return;
            }

            Console.Write("Enter quantity to add: ");
            int additionalQuantity = int.Parse(Console.ReadLine());

            if (additionalQuantity < 0)
            {
                Console.WriteLine("Invalid quantity. Cannot add negative stock.");
                return;
            }

            product.Quantity += additionalQuantity; // Add to existing stock
            repository.Update(product);

            Console.WriteLine($"Stock updated successfully! New quantity: {product.Quantity}");
        }


        public void DeleteProduct()
        {
            PrintAllProducts();

            Console.Write("\nEnter product ID to delete: ");
            int id = int.Parse(Console.ReadLine());
            repository.Delete(id);
            Console.WriteLine("Product deleted successfully!");
        }
    }
}
