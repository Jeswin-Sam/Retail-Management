//For Category enum
using ConsoleApp.Utilities;


namespace ConsoleApp.Models
{
    internal class ElectronicsProduct : Product
    {


        public DateOnly WarrantyDate { get; set; }


        public ElectronicsProduct(string name, int quantity, float price, DateOnly warrantyDate) : base(Category.Electronics, name, quantity, price)
        {
            WarrantyDate = warrantyDate;

        }

        public override string ProductDetailString()
        {
            return $"Warranty Date: {WarrantyDate}";
        }
    }
}
