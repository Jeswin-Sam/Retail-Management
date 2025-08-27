using ConsoleApp.ConsoleUI;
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
            var products = repository.GetAllProducts();
            ProductPrinter.Print(products);
        }

        public void AddNewProduct()
        {
            try
            {
                var newProduct = ProductInputHelper.CollectProductDetails();
                repository.InsertProduct(newProduct);
                Basic.successText("Product added successfully!");
            }
            catch (Exception ex)
            {
                Basic.warningText($"Error adding product: {ex.Message}");
            }
        }

        public void UpdateProduct()
        {
            try
            {

                if (repository.GetAllProducts().Count == 0)
                {
                    Basic.warningText("No products available to update!");
                    return;
                }
                PrintAllProducts();
                int id = Basic.askIntInput("\nEnter product ID to update");

                var product = repository.FindProductById(id);
                if (product == null)
                {
                    Basic.warningText("Product not found!");
                    return;
                }

                Borders.SingleLineBorder();
                Basic.infoText($"Current Product: {product.Name}");
                Basic.infoText($"Category: {product.Category}");
                Basic.infoText($"Price: ${product.Price}");
                Basic.infoText($"Quantity: {product.Quantity}");

                Borders.SingleLineBorder();
                Basic.heading("WHAT TO UPDATE");
                Console.WriteLine("[1] Name");
                Console.WriteLine("[2] Price");
                Console.WriteLine("[3] Quantity");

                int choice = Basic.askIntInput("\nEnter choice");

                switch (choice)
                {
                    case 1:
                        product.Name = Basic.askStringInput("New name");
                        break;
                    case 2:
                        product.Price = Basic.askDecimalInput("New price");
                        if (product.Price < 0)
                        {
                            Basic.warningText("Price cannot be negative!");
                            return;
                        }
                        break;
                    case 3:
                        product.Quantity = Basic.askIntInput("New quantity");
                        if (product.Quantity < 0)
                        {
                            Basic.warningText("Quantity cannot be negative!");
                            return;
                        }
                        break;
                    default:
                        Basic.warningText("Invalid choice!");
                        return;
                }

                repository.UpdateProduct(product);
                Basic.successText("Product updated successfully!");
            }
            catch (Exception ex)
            {
                Basic.warningText($"Error updating product: {ex.Message}");
            }
        }

        public void AddStock()
        {
            try
            {
                

                if (repository.GetAllProducts().Count == 0)
                {
                    Basic.warningText("No products available to restock!");
                    return;
                }
                PrintAllProducts();

                int id = Basic.askIntInput("\nEnter product ID to add stock");

                var product = repository.FindProductById(id);
                if (product == null)
                {
                    Basic.warningText("Product not found!");
                    return;
                }

                Borders.SingleLineBorder();
                Basic.infoText($"Product: {product.Name}");
                Basic.infoText($"Current Stock: {product.Quantity}");

                int additionalQuantity = Basic.askIntInput("Enter quantity to add");

                if (additionalQuantity < 0)
                {
                    Basic.warningText("Cannot add negative stock!");
                    return;
                }

                product.Quantity += additionalQuantity;
                repository.UpdateProduct(product);

                Basic.successText($"Stock updated successfully! New quantity: {product.Quantity}");
            }
            catch (Exception ex)
            {
                Basic.warningText($"Error adding stock: {ex.Message}");
            }
        }

        public void DeleteProduct()
        {
            try
            {
               

                if (repository.GetAllProducts().Count == 0)
                {
                    Basic.warningText("No products available to delete!");
                    return;
                }
                PrintAllProducts();

                int id = Basic.askIntInput("\nEnter product ID to delete");

                var product = repository.FindProductById(id);
                if (product == null)
                {
                    Basic.warningText("Product not found!");
                    return;
                }

                Borders.SingleLineBorder();
                Basic.infoText($"Product to delete: {product.Name}");
                Basic.infoText($"Category: {product.Category}");
                Basic.infoText($"Price: ${product.Price}");
                Basic.infoText($"Quantity: {product.Quantity}");

                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("\nAre you sure you want to delete this product? (y/N): ");
                Console.ResetColor();

                string confirmation = Console.ReadLine()?.ToLower();

                if (confirmation == "y" || confirmation == "yes")
                {
                    repository.DeleteProductById(id);
                    Basic.successText("Product deleted successfully!");
                }
                else
                {
                    Basic.infoText("Delete operation cancelled.");
                }
            }
            catch (Exception ex)
            {
                Basic.warningText($"Error deleting product: {ex.Message}");
            }
        }
    }
}