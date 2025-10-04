using EventDriven.Project.Model;
using System.Data;
using System.Data.SqlClient;

namespace EventDriven.Project.BusinessModel.Repository
{
    public class ProductRepository
    {
        private readonly string connectionString = "Server=DESKTOP-VKRMBR2\\SQLEXPRESS;Initial Catalog=SalesDatabase;Trusted_Connection=True;TrustServerCertificate=True;";

        public void AddProduct(ProductDetailModel product)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("AddProduct", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                cmd.Parameters.AddWithValue("@Amount", product.Amount);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void UpdateProduct(ProductDetailModel product)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("UpdateProduct", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@ProductId", product.ProductId);
                cmd.Parameters.AddWithValue("@ProductName", (object)product.ProductName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Quantity", (object)product.Quantity ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount", (object)product.Amount ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteProduct(int productId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("DeleteProduct", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@ProductId", productId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<ProductDetailModel> GetAll()
        {
            var products = new List<ProductDetailModel>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("GetTop50Products", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new ProductDetailModel
                        {
                            ProductId = reader.GetInt32(0),
                            ProductName = reader.GetString(1),
                            Quantity = reader.GetInt32(2),
                            Amount = reader.GetDecimal(3)
                        });
                    }
                }
            }
            return products;
        }

        // TOTAL INVENTORY
        public int GetTotalInventory()
        {
            int total = 0;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ISNULL(SUM(Quantity),0) FROM Product";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                total = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return total;
        }

        public List<ProductDetailModel> GetLowStockProducts(int threshold = 10)
        {
            var products = new List<ProductDetailModel>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT ProductId, ProductName, Quantity, Amount
                                 FROM Product
                                 WHERE Quantity <= @Threshold
                                 ORDER BY Quantity ASC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Threshold", threshold);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new ProductDetailModel
                        {
                            ProductId = reader.GetInt32(0),
                            ProductName = reader.GetString(1),
                            Quantity = reader.GetInt32(2),
                            Amount = reader.GetDecimal(3)
                        });
                    }
                }
            }
            return products;
        }
    }
}
