namespace ConsoleApp.Models
{
    public class ClothingProduct : Product
    {
        public string Size { get; set; }

        public override string ProductDetailString()
            => $"Size: {Size}";

        public override object GetSpecialTextOrNull()
            => Size;
    }
}
