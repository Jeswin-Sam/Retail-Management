//For Category enum
using ConsoleApp.Utilities;


namespace ConsoleApp.Models
{
    internal class ClothingProduct : Product
    {


        public string Size { get; set; }


        public ClothingProduct(string name, int quantity, float price, string size) : base(Category.Clothing, name, quantity, price)
        {
            Size = size;

        }

        public override string ProductDetailString()
        {
            return $"Size: {Size}";
        }
    }
}
