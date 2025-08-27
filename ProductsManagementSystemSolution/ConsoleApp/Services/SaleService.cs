using ConsoleApp.ConsoleUI;
using ConsoleApp.Models;
using ConsoleApp.Repositories;
using ConsoleApp.Utilities;

namespace ConsoleApp.Services
{
    internal class SaleService
    {
        private readonly SaleRepository repository = new();
        private readonly ProductRepository productRepository = new();

        public void ProcessSale()
        {
            try
            {
                // Show available products first
                var products = productRepository.GetAllProducts();
                if (products.Count == 0)
                {
                    Basic.warningText("No products available for sale!");
                    return;
                }

                Basic.infoText("Available Products:");
                ProductPrinter.Print(products);

                //Borders.SingleLineBorder();
                //foreach (var p in products.Where(x => x.Quantity > 0))
                //{
                //    Console.WriteLine($"ID: {p.ProductId} | {p.Name} | Stock: {p.Quantity} | Price: ${p.Price}");
                //}
                //Borders.SingleLineBorder();

                int productId = Basic.askIntInput("\nEnter product ID");

                var product = productRepository.FindProductById(productId);
                if (product == null)
                {
                    Basic.warningText("Product not found!");
                    return;
                }

                if (product.Quantity <= 0)
                {
                    Basic.warningText("Product is out of stock!");
                    return;
                }

                Basic.infoText($"Selected Product: {product.Name}");
                Basic.infoText($"Available Stock: {product.Quantity}");
                Basic.infoText($"Price per unit: ${product.Price}");

                int quantity = Basic.askIntInput("Enter quantity to sell");

                if (quantity <= 0)
                {
                    Basic.warningText("Quantity must be greater than 0!");
                    return;
                }

                if (quantity > product.Quantity)
                {
                    Basic.warningText($"Insufficient stock! Available: {product.Quantity}");
                    return;
                }

                decimal totalAmount = product.Price * quantity;
                Basic.infoText($"Total Amount: ${totalAmount}");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Confirm sale? (y/N): ");
                Console.ResetColor();

                string confirmation = Console.ReadLine()?.ToLower();

                if (confirmation == "y" || confirmation == "yes")
                {
                    if (repository.ProcessSale(productId, quantity, out decimal actualTotal))
                    {
                        Basic.successText($"Sale successful! Total amount: ${actualTotal:F2}");
                        Basic.infoText($"Remaining stock: {product.Quantity - quantity}");
                    }
                    else
                    {
                        Basic.warningText("Sale failed. Please try again.");
                    }
                }
                else
                {
                    Basic.infoText("Sale cancelled.");
                }
            }
            catch (Exception ex)
            {
                Basic.warningText($"Error processing sale: {ex.Message}");
            }
        }

        public void PrintAllSales()
        {
            try
            {
                var sales = repository.GetAllSales();
                if (sales.Count == 0)
                {
                    Basic.warningText("No sales recorded.");
                    return;
                }

                Basic.infoText($"Total Sales Records: {sales.Count}");
                Borders.SingleLineBorder();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"{"ID",-4} | {"Date & Time",-20} | {"Product",-15} | {"Quantity",-8} | {"Total Amount",-12}");
                Console.ResetColor();
                Console.WriteLine(new string('-', 75));

                decimal totalRevenue = 0;
                foreach (var sale in sales)
                {
                    Console.WriteLine($"{sale.Id,-4} | {sale.DateTime,-20:yyyy-MM-dd HH:mm} | {sale.Product.Name,-15} | {sale.Quantity,-8} | ${sale.TotalAmount,-11:F2}");
                    totalRevenue += sale.TotalAmount;
                }

                Console.WriteLine(new string('-', 75));
                Basic.successText($"Total Revenue: ${totalRevenue:F2}");
            }
            catch (Exception ex)
            {
                Basic.warningText($"Error retrieving sales: {ex.Message}");
            }
        }

        public void SalesReport()
        {
            try
            {
                var report = repository.GetSalesReport();
                if (report.Count == 0)
                {
                    Basic.warningText("No sales to report.");
                    return;
                }

                Basic.infoText("Sales Report by Product:");
                Borders.SingleLineBorder();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"{"Product",-20} | {"Total Quantity",-14} | {"Total Revenue",-13}");
                Console.ResetColor();
                Console.WriteLine(new string('-', 50));

                decimal grandTotal = 0;
                int totalQuantity = 0;

                foreach (var item in report.OrderByDescending(x => x.TotalRevenue))
                {
                    Console.WriteLine($"{item.ProductName,-20} | {item.TotalQuantity,-14} | ${item.TotalRevenue,-12:F2}");
                    grandTotal += item.TotalRevenue;
                    totalQuantity += item.TotalQuantity;
                }

                Console.WriteLine(new string('-', 50));
                Basic.successText($"Total Items Sold: {totalQuantity}");
                Basic.successText($"Grand Total Revenue: ${grandTotal:F2}");
            }
            catch (Exception ex)
            {
                Basic.warningText($"Error generating sales report: {ex.Message}");
            }
        }
    }
}