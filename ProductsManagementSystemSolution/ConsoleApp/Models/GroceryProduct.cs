//For Category enum
using ConsoleApp.Utilities;


namespace ConsoleApp.Models
{
    internal class GroceryProduct : Product
    {


        public DateOnly ExpiryDate { get; set; }


        public GroceryProduct(string name, int quantity, float price, DateOnly expiryDate) : base(Category.Grocery, name, quantity, price)
        {
            ExpiryDate = expiryDate;

        }

        public override string ProductDetailString()
        {
            return $"Expiry Date: {ExpiryDate}";
        }
    }
}
