using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int Qunatity { get; set; }

    }

    public class Sale
    {
        public int SaleId { get; set; }

        public DateTime Date { get; set; }

        public List<Sale> SaleEntries { get; set; }

        public int SaleAmount { set
            {
                double sum = 0;
                foreach (SaleEntry sale in SaleEntries)
                {
                    Product product = 
                    sum += sale.Quantity * ;
                }
            } }

    }

    public class SaleEntry
    {
        public int EntryId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int Total { get; set; }

    }
    internal class Entity
    {
    }
}
