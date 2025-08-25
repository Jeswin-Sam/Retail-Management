//For Category enum
using ConsoleApp.Utilities;


namespace ConsoleApp.Models
{
    internal class FurnitureProduct : Product
    {


        public string Material { get; set; }


        public FurnitureProduct(string name, int quantity, float price, string material) : base(Category.Furniture, name, quantity, price)
        {
            Material = material;

        }

        public override string ProductDetailString()
        {
            return $"Material: {Material}";
        }
    }
}
