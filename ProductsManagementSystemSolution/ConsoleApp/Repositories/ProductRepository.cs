using ConsoleApp.Database;
using ConsoleApp.Models;
using ConsoleApp.Utilities;
using MySql.Data.MySqlClient;

namespace ConsoleApp.Repositories
{
    internal class ProductRepository
    {
        private readonly DatabaseConnection databaseConnection;

        public ProductRepository()
        {
            databaseConnection = new DatabaseConnection();
        }

        internal Product MapReaderToProduct(MySqlDataReader reader)
        {
            var category = Enum.Parse<Category>(reader["Category"].ToString());
            int prodId = Convert.ToInt32(reader["ProdId"]);  
            string name = reader["Name"].ToString();
            decimal price = Convert.ToDecimal(reader["Price"]);
            int quantity = Convert.ToInt32(reader["Quantity"]);

            DateTime? specialDate = reader["SpecialDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["SpecialDate"]);
            string specialText = reader["SpecialText"] == DBNull.Value ? null : reader["SpecialText"].ToString();

            return ProductFactory.Create(category, prodId, name, price, quantity, specialDate, specialText);
        }

        public Product FindProductById(int id)
        {
            using var db = databaseConnection.GetConnection();
            db.Open();
            string query = "SELECT * FROM Products WHERE ProdId = @Id";  
            using var cmd = new MySqlCommand(query, db);
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapReaderToProduct(reader) : null;
        }

        public List<Product> GetAllProducts()
        {
            var products = new List<Product>();
            using var db = databaseConnection.GetConnection();
            db.Open();
            string query = "SELECT * FROM Products";
            using var cmd = new MySqlCommand(query, db);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                products.Add(MapReaderToProduct(reader));
            return products;
        }

        // For inserting by user (auto increment ProductId)
        public void InsertProduct(Product product)
        {
            using var db = databaseConnection.GetConnection();
            db.Open();
            string query = "INSERT INTO Products (Name, Price, Quantity, Category, SpecialDate, SpecialText) " +
                           "VALUES (@Name, @Price, @Quantity, @Category, @SpecialDate, @SpecialText)";
            using var cmd = new MySqlCommand(query, db);
            cmd.Parameters.AddWithValue("@Name", product.Name);
            cmd.Parameters.AddWithValue("@Price", product.Price);
            cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
            cmd.Parameters.AddWithValue("@Category", product.Category.ToString());
            cmd.Parameters.AddWithValue("@SpecialDate", product.GetSpecialDateOrNull());
            cmd.Parameters.AddWithValue("@SpecialText", product.GetSpecialTextOrNull());
            cmd.ExecuteNonQuery();
        }

        // For restoring from JSON (preserve ProductId)
        public void InsertProductFromFile(Product product, MySqlConnection? db = null, MySqlTransaction? tx = null)
        {
            var connection = db ?? databaseConnection.GetConnection();
            if (db == null) connection.Open();

            string query = @"
        INSERT INTO Products (ProdId, Name, Price, Quantity, Category, SpecialDate, SpecialText)
        VALUES (@ProdId, @Name, @Price, @Quantity, @Category, @SpecialDate, @SpecialText)";

            using var cmd = new MySqlCommand(query, connection, tx);
            cmd.Parameters.AddWithValue("@ProdId", product.ProductId);  // keep same ID
            cmd.Parameters.AddWithValue("@Name", product.Name);
            cmd.Parameters.AddWithValue("@Price", product.Price);
            cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
            cmd.Parameters.AddWithValue("@Category", product.Category.ToString());
            cmd.Parameters.AddWithValue("@SpecialDate", product.GetSpecialDateOrNull());
            cmd.Parameters.AddWithValue("@SpecialText", product.GetSpecialTextOrNull());

            cmd.ExecuteNonQuery();

            if (db == null) connection.Close();
        }

        public void UpdateProduct(Product product)
        {
            using var db = databaseConnection.GetConnection();
            db.Open();
            string query = "UPDATE Products SET Name=@Name, Price=@Price, Quantity=@Quantity WHERE ProdId=@Id";  // changed to ProdId
            using var cmd = new MySqlCommand(query, db);
            cmd.Parameters.AddWithValue("@Id", product.ProductId);
            cmd.Parameters.AddWithValue("@Name", product.Name);
            cmd.Parameters.AddWithValue("@Price", product.Price);
            cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
            cmd.ExecuteNonQuery();
        }

        public void DeleteProductById(int id)
        {
            using var db = databaseConnection.GetConnection();
            db.Open();
            string query = "DELETE FROM Products WHERE ProdId = @Id"; 
            using var cmd = new MySqlCommand(query, db);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }

        // For restoring data from JSON file
        internal void DeleteAllProducts()
        {
            using var db = databaseConnection.GetConnection();
            db.Open();
            string query = "DELETE FROM Products";
            using var cmd = new MySqlCommand(query, db);
            cmd.ExecuteNonQuery();
        }
    }
}
