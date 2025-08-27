using ConsoleApp.Utilities;
using System.Text.Json.Serialization;

namespace ConsoleApp.Models
{
    // For JSON Serializer
    [JsonDerivedType(typeof(ElectronicsProduct), "electronics")]
    [JsonDerivedType(typeof(GroceryProduct), "grocery")]
    [JsonDerivedType(typeof(ClothingProduct), "clothing")]
    [JsonDerivedType(typeof(BookProduct), "book")]
    [JsonDerivedType(typeof(FurnitureProduct), "furniture")]

    public abstract class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public Category Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public abstract string ProductDetailString();

        // DB Helpers
        public virtual object GetSpecialDateOrNull() => DBNull.Value;
        public virtual object GetSpecialTextOrNull() => DBNull.Value;
    }
}
