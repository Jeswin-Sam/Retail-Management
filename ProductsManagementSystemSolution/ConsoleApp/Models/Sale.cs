using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp.Services;

namespace ConsoleApp.Models
{
    internal class Sale
    {
        public int Id { get; set; }
        public DateTime DateTime { get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public float TotalAmount { get; set; }

        public Sale(int productId, int quantity)
        {
            DateTime = DateTime.Now;
             
        }
    }
}
