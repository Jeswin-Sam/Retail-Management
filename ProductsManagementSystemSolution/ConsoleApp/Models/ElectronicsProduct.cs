using System;

namespace ConsoleApp.Models
{
    public class ElectronicsProduct : Product
    {
        public DateTime WarrantyDate { get; set; }

        public override string ProductDetailString()
            => $"Warranty until {WarrantyDate:d}";

        public override object GetSpecialDateOrNull()
            => WarrantyDate;
    }
}
