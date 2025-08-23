using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Product_Capstone_Own
{
    internal class Product
    {

        public int Id { get; set; }         // Unique number
        public string Name { get; set; }    // Product name
        public string Category { get; set; } // Electronics, Grocery etc.
        public int Quantity { get; set; }   // Stock
        public decimal Price { get; set; }  // Price per item

        public decimal GetTotalValue()
        {
            return Quantity * Price;
        }
    
     }
}
