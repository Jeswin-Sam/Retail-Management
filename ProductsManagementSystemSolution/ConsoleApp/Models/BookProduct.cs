//For Category enum
using ConsoleApp.Utilities;


namespace ConsoleApp.Models
{
    internal class BookProduct : Product
    {


        public string Author { get; set; }


        public BookProduct(string name, int quantity, float price, string author) : base(Category.Book, name, quantity, price)
        {
            Author = author;

        }

        public override string ProductDetailString()
        {
            return $"Author: {Author}";
        }
    }
}
