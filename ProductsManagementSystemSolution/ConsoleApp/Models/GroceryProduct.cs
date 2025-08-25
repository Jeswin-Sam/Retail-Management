using System;

namespace ConsoleApp.Models
{
    public class GroceryProduct : Product
    {
        public DateTime ExpiryDate { get; set; }

        public override string ProductDetailString()
            => $"Expires on {ExpiryDate:d}";

        public override object GetSpecialDateOrNull()
            => ExpiryDate;
    }
}
