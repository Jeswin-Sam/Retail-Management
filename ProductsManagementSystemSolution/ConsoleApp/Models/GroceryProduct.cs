//For Category enum
using ConsoleApp.Utilities;


namespace ConsoleApp.Models
{
    internal class GroceryProduct : Product
    {


        public DateOnly ExpiryDate { get; set; }


        public GroceryProduct(string name, int quantity, float price, DateOnly expiryDate) : base(Category.Grocery, name, quantity, price)
        {
            //need validator here for date to make sure its not less than today
            ExpiryDate = expiryDate;

        }

        public override string ProductDetailString()
        {
            return $"Expiry Date: {ExpiryDate}";
        }
    }
}
