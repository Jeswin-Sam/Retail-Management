using ConsoleApp.ConsoleUI;
using ConsoleApp.Models;
using ConsoleApp.Repositories;

namespace ConsoleApp.Utilities
{
    internal static class ProductInputHelper
    {
        public static Product CollectProductDetails()
        {
            string name = Basic.askStringInput("Enter product name");

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Product name cannot be empty!");
            }

            //Name Starting without letter or number Exception
            if (!char.IsLetterOrDigit(name.Trim()[0]))
            {
                throw new ArgumentException("Name must start with a letter or number");
            }


            Borders.SingleLineBorder();
            Basic.heading("SELECT PRODUCT CATEGORY");

            var categories = Enum.GetValues<Category>();
            int i = 1;
            foreach (var cat in categories)
            {
                Console.WriteLine($"[{i++}] {cat}");
            }

            int categoryOption = Basic.askIntInput("Enter category number");

            if (categoryOption < 1 || categoryOption > categories.Length)
            {
                throw new ArgumentException("Invalid category selection!");
            }

            var selectedCategory = (Category)categories.GetValue(categoryOption - 1);

            decimal price = Basic.askDecimalInput("Enter price");

            if (price == 0)
            {
                throw new ArgumentException("Price cannot be zero");
            }

            if (price < 0)
            {
                throw new ArgumentException("Price cannot be negative");
            }

            int quantity = Basic.askIntInput("Enter quantity");
            if (quantity < 0)
            {
                throw new ArgumentException("Quantity cannot be negative!");
            }

            DateTime? specialDate = null;
            string specialText = null;

            Borders.SingleLineBorder();
            Basic.infoText($"Selected Category: {selectedCategory}");

            switch (selectedCategory)
            {
                case Category.Electronics:
                    Basic.infoText("Electronics products require warranty information.");
                    specialDate = Basic.askDateInput("Enter warranty expiry date");
                    if (specialDate < DateTime.Today)
                    {
                        Basic.warningText("Warning: Warranty date is in the past!");
                    }
                    break;

                case Category.Grocery:
                    Basic.infoText("Grocery products require expiry date information.");
                    specialDate = Basic.askDateInput("Enter expiry date");
                    if (specialDate < DateTime.Today)
                    {
                        throw new ArgumentException("Expiry date cannot be in the past!");
                    }
                    break;

                case Category.Clothing:
                    Basic.infoText("Available sizes: XS, S, M, L, XL, XXL");
                    specialText = Basic.askStringInput("Enter size");
                    if (string.IsNullOrWhiteSpace(specialText))
                    {
                        throw new ArgumentException("Size cannot be empty!");
                    }
                    break;

                case Category.Book:
                    specialText = Basic.askStringInput("Enter author name");
                    if (string.IsNullOrWhiteSpace(specialText))
                    {
                        throw new ArgumentException("Author name cannot be empty!");
                    }
                    break;

                case Category.Furniture:
                    Basic.infoText("Examples: Wood, Metal, Plastic, Glass, etc.");
                    specialText = Basic.askStringInput("Enter material");
                    if (string.IsNullOrWhiteSpace(specialText))
                    {
                        throw new ArgumentException("Material cannot be empty!");
                    }
                    break;


            }

            return ProductFactory.Create(selectedCategory, 0, name, price, quantity, specialDate, specialText);
        }
    }
}
