namespace ConsoleApp.Models
{
    public class BookProduct : Product
    {
        public string Author { get; set; }

        public override string ProductDetailString()
            => $"Author: {Author}";

        public override object GetSpecialTextOrNull()
            => Author;
    }
}
