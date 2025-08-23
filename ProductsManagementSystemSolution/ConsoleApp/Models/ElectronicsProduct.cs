//For Category enum
using ConsoleApp.Utilities;


namespace ConsoleApp.Models
{
    internal class ElectronicsProduct : Product
    {


        public DateTime WarrantyDate { get; set; }


        public ElectronicsProduct(int productId, string name, int quantity, float price, DateTime warrantyDate) : base(productId, Category.Electronics, name, quantity, price)
        {

            WarrantyDate = warrantyDate;

        }

        public override string ProductDetailString()
        {
            return $"ProductId: {ProductId} - Name: {Name} - Category: {Category} - Quantity: {Quantity} - Price: {Price} - Warranty Date: {WarrantyDate}";
        }
    }
}
