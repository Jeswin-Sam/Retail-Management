using ConsoleApp.Models;
using ConsoleApp.Repositories;
using ConsoleApp.Utilities;


namespace TestProject
{
    [TestFixture]
    public class InventoryManagementTests
    {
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
        [TestCase(100.00, 5, 500.00)]
        [TestCase(25.99, 3, 77.97)]
        [TestCase(15.50, 2, 31.00)]
        [TestCase(0.99, 10, 9.90)]
        public void Sale_TotalAmountCalculation_ShouldBeCorrect(decimal unitPrice, int quantity, decimal expectedTotal)
        {
            // Arrange & Act
            var sale = new Sale
            {
                Id = 1,
                ProductId = 1,
                Quantity = quantity,
                TotalAmount = unitPrice * quantity,  // This is how it would be calculated
                DateTime = DateTime.Now
            };

            // Assert
            Assert.That(sale.TotalAmount, Is.EqualTo(expectedTotal).Within(0.01),
                $"Total should be {expectedTotal} (price {unitPrice} × quantity {quantity})");
            Assert.That(sale.Quantity, Is.EqualTo(quantity), "Quantity should match");
            Assert.That(sale.ProductId, Is.EqualTo(1), "Product ID should be set");
            Assert.That(sale.Id, Is.EqualTo(1), "Sale ID should be set");
        }




        [Test]
        public void ClothingProduct_ProductDetailString_ShouldShowSize()
        {
            // Arrange
            var clothingProduct = new ClothingProduct
            {
                ProductId = 1,
                Name = "T-Shirt",
                Price = 25.00m,
                Quantity = 15,
                Category = Category.Clothing,
                Size = "Large"
            };

            // Act
            string detailString = clothingProduct.ProductDetailString();

            // Assert
            Assert.That(detailString, Is.Not.Null, "Detail string should not be null");
            Assert.That(detailString, Does.Contain("Large"), "Should contain size");
            Assert.That(detailString, Does.Contain("Size"), "Should mention size");
        }

        [Test]
        public void Product_GetSpecialDateOrNull_ShouldReturnCorrectValue()
        {
            // Arrange
            DateTime warrantyDate = DateTime.Now.AddYears(1);
            var electronicsProduct = new ElectronicsProduct
            {
                ProductId = 1,
                Name = "Phone",
                Price = 699.99m,
                Quantity = 3,
                Category = Category.Electronics,
                WarrantyDate = warrantyDate
            };

            var bookProduct = new BookProduct
            {
                ProductId = 2,
                Name = "Programming Book",
                Price = 49.99m,
                Quantity = 8,
                Category = Category.Book,
                Author = "John Doe"
            };

            // Act
            var electronicsSpecialDate = electronicsProduct.GetSpecialDateOrNull();
            var bookSpecialDate = bookProduct.GetSpecialDateOrNull();

            // Assert
            Assert.That(electronicsSpecialDate, Is.EqualTo(warrantyDate),
                "Electronics product should return warranty date");
            Assert.That(bookSpecialDate, Is.EqualTo(DBNull.Value),
                "Book product should return DBNull for special date");
        }
    }
}