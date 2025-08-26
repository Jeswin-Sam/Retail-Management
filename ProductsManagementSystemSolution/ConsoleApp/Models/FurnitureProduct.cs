namespace ConsoleApp.Models
{
    public class FurnitureProduct : Product
    {
        public string Material { get; set; }

        public override string ProductDetailString()
            => $"Material: {Material}";

        public override object GetSpecialTextOrNull()
            => Material;
    }
}
