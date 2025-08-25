namespace ConsoleApp.Models
{
    internal class Sale
    {
        public int Id { get; set; }
        public DateTime DateTime { get; set; }
        public int ProductId { get; set; }   // Foreign key to Products
        public Product Product { get; set; } // optional, can be loaded later
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }


    }
}
