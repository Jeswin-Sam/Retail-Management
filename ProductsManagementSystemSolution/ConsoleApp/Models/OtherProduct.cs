//For Category enum
using ConsoleApp.Utilities;


namespace ConsoleApp.Models
{
    internal class OtherProduct : Product
    {




        public OtherProduct(string name, int quantity, float price) : base(Category.Other, name, quantity, price)
        {
          

        }

        public override string ProductDetailString()
        {
            return base.ToString();
        }
    }
}
