using ConsoleApp.Models;
using ConsoleApp.Utilities;

namespace ConsoleApp.Repositories
{
    internal static class ProductFactory
    {
        public static Product Create(Category category, int id, string name, decimal price, int quantity, DateTime? specialDate, string specialText)
        {
            return category switch
            {
                Category.Electronics => new ElectronicsProduct { ProductId = id, Name = name, Price = price, Quantity = quantity, Category = category, WarrantyDate = specialDate ?? DateTime.MinValue },
                Category.Grocery => new GroceryProduct { ProductId = id, Name = name, Price = price, Quantity = quantity, Category = category, ExpiryDate = specialDate ?? DateTime.MinValue },
                Category.Clothing => new ClothingProduct { ProductId = id, Name = name, Price = price, Quantity = quantity, Category = category, Size = specialText },
                Category.Book => new BookProduct { ProductId = id, Name = name, Price = price, Quantity = quantity, Category = category, Author = specialText },
                Category.Furniture => new FurnitureProduct { ProductId = id, Name = name, Price = price, Quantity = quantity, Category = category, Material = specialText },
                Category.Other => new OtherProduct { ProductId = id, Name = name, Price = price, Quantity = quantity, Category = category },
                _ => throw new ArgumentException("Invalid category")
            };
        }
    }
}
