using ConsoleApp.Models;
using ConsoleApp.Repositories;
using System;

namespace ConsoleApp.Services
{
    internal class SaleService
    {
        private readonly SaleRepository repository = new();

        public void ProcessSale()
        {
            Console.Write("\nEnter product ID: ");
            if (!int.TryParse(Console.ReadLine(), out int productId))
            {
                Console.WriteLine("Invalid product ID!");
                return;
            }

            Console.Write("Enter quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int quantity))
            {
                Console.WriteLine("Invalid quantity!");
                return;
            }

            if (repository.ProcessSale(productId, quantity, out decimal totalAmount))
            {
                Console.WriteLine($"Sale successful! Total amount: {totalAmount:C}");
            }
            else
            {
                Console.WriteLine("Sale failed. Check product ID, quantity, or stock availability.");
            }
        }

        public void PrintAllSales()
        {
            var sales = repository.GetAllSales();
            if (sales.Count == 0)
            {
                Console.WriteLine("No sales recorded.");
                return;
            }

            Console.WriteLine("ID | Date & Time           | Product       | Quantity | Total Amount");
            Console.WriteLine("---------------------------------------------------------------------");
            foreach (var sale in sales)
            {
                Console.WriteLine($"{sale.Id,-3} | {sale.DateTime,-20} | {sale.Product.Name,-12} | {sale.Quantity,-8} | {sale.TotalAmount,-12}");
            }
        }

        public void SalesReport()
        {
            var report = repository.GetSalesReport();
            if (report.Count == 0)
            {
                Console.WriteLine("No sales to report.");
                return;
            }

            Console.WriteLine("Product       | Total Quantity | Total Revenue");
            Console.WriteLine("--------------------------------------------");
            foreach (var item in report)
            {
                Console.WriteLine($"{item.ProductName,-13} | {item.TotalQuantity,-14} | {item.TotalRevenue,-13:C}");
            }
        }
    }
}
