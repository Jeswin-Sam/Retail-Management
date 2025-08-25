using ConsoleApp.Exceptions;
using ConsoleApp.Utilities;

namespace ConsoleApp.Models
{
    // Base class
    internal class Product
    {
        public int ProductId { get; private set; }
        public string Name { get; private set; }
        public Category Category { get; private set; }   // Immutable after creation
        public int Quantity { get; private set; }
        public decimal Price { get; private set; }

        // Constructor for NEW products
        public Product(string name, Category category, int price, int quantity)
        {
            Validator.NameCheck(name);

            Category = category;
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        // Constructor for DB/JSON loading
        public Product(int productId, string name, Category category, int quantity, decimal price)
        {
            ProductId = productId;
            Name = name;
            Category = category;   // set only once here
            Quantity = quantity;
            Price = price;
        }

        // Update product fields safely (except Category)
        public void Update(string? name = null, int? quantity = null, decimal? price = null)
        {
            try
            {
                if (name != null)
                {
                    Validator.NameCheck(name);
                    Name = name;
                }

                if (quantity != null)
                {
                    Quantity = (int)quantity;
                }

                if (price != null)
                {
                    Price = (decimal)price;
                }
            }
            catch (Exception ex)
            {
                throw new ProductUpdateException("Error Updating Product: " + ex.Message, ex);
            }
        }

        public override string ToString()
        {
            return $"\nId: {ProductId}" +
                $"\nName: {Name}" +
                $"\nCategory: {Category}" +
                $"\nPrice: {Price}" +
                $"\nQuantity: {Quantity}";
        }
    }
}
