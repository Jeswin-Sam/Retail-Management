using ConsoleApp.Models;
using ConsoleApp.Repositories;
using ConsoleApp.Utilities;


namespace TestProject
{
    [TestFixture]
    public class UnitTest1
    {

        [Test]
        [TestCase(Category.Grocery, "Milk", typeof(GroceryProduct))]
        [TestCase(Category.Clothing, "T-Shirt", typeof(ClothingProduct))]
        [TestCase(Category.Book, "Novel", typeof(BookProduct))]
        [TestCase(Category.Furniture, "Chair", typeof(FurnitureProduct))]
        public void ProductFactory_CreateProduct_ShouldReturnCorrectProductType(Category category, string name, Type expectedType)
        {
            // Arrange
            int productId = 1;
            decimal price = 25.00m;
            int quantity = 10;
            DateTime? specialDate = category == Category.Electronics || category == Category.Grocery ? DateTime.Now.AddDays(30) : null;
            string specialText = category == Category.Clothing ? "Medium" :
                                category == Category.Book ? "Test Author" :
                                category == Category.Furniture ? "Wood" : null;

            // Act
            Product product = ProductFactory.Create(category, productId, name, price, quantity, specialDate, specialText);

            // Assert
            Assert.That(product, Is.Not.Null, "Product should not be null");
            Assert.That(product.GetType(), Is.EqualTo(expectedType), $"Should create {expectedType.Name}");
            Assert.That(product.ProductId, Is.EqualTo(productId), "Product ID should match");
            Assert.That(product.Name, Is.EqualTo(name), "Product name should match");
            Assert.That(product.Category, Is.EqualTo(category), "Product category should match");
            Assert.That(product.Price, Is.EqualTo(price), "Product price should match");
            Assert.That(product.Quantity, Is.EqualTo(quantity), "Product quantity should match");
        }



        [Test]
        public void ProductFactory_CreateElectronicsProduct_ShouldReturnCorrectType()
        {
            // Arrange
            int productId = 1;
            string name = "Laptop";
            decimal price = 999.99m;
            int quantity = 5;
            Category category = Category.Electronics;
            DateTime warrantyDate = DateTime.Now.AddYears(1);

            // Act
            Product product = ProductFactory.Create(category, productId, name, price, quantity, warrantyDate, null);

            // Assert
            Assert.That(product, Is.Not.Null, "Product should not be null");
            Assert.That(product, Is.TypeOf<ElectronicsProduct>(), "Should create ElectronicsProduct");
            Assert.That(product.ProductId, Is.EqualTo(productId), "Product ID should match");
            Assert.That(product.Name, Is.EqualTo(name), "Product name should match");
            Assert.That(product.Category, Is.EqualTo(category), "Product category should match");
            Assert.That(product.Price, Is.EqualTo(price), "Product price should match");
            Assert.That(product.Quantity, Is.EqualTo(quantity), "Product quantity should match");

            // Test specific to ElectronicsProduct
            ElectronicsProduct electronicsProduct = (ElectronicsProduct)product;
            Assert.That(electronicsProduct.WarrantyDate, Is.EqualTo(warrantyDate), "Warranty date should match");
        }


       
    }
}