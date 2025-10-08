using EventDriven.Project.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EventDriven.Project.BusinessModel.Repository
{
    public class ProductRepository
    {
        private readonly string connectionString =
            "Server=DESKTOP-VKRMBR2\\SQLEXPRESS;Initial Catalog=SalesDatabase;Trusted_Connection=True;TrustServerCertificate=True;";

        public void AddProduct(ProductDetailModel product)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("AddProduct", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@ProductId", product.ProductId);
                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                cmd.Parameters.AddWithValue("@Category", product.Category);
                cmd.Parameters.AddWithValue("@Supplier", product.Supplier);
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
                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                cmd.Parameters.AddWithValue("@Category", product.Category);
                cmd.Parameters.AddWithValue("@Supplier", product.Supplier);
                cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                cmd.Parameters.AddWithValue("@Amount", product.Amount);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteProduct(string productId)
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
            using (SqlCommand cmd = new SqlCommand("GetTop50Products", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var product = new ProductDetailModel
                        {
                            ProductId = reader["ProductId"].ToString(),
                            ProductName = reader["ProductName"].ToString(),
                            Category = reader["Category"]?.ToString(),
                            Supplier = reader["Supplier"]?.ToString(),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            Amount = Convert.ToDecimal(reader["Amount"])
                        };

                        products.Add(product);
                    }
                }
            }

            return products;
        }

        public int GetTotalInventory()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(Quantity), 0) FROM Product", conn))
            {
                conn.Open();
                object result = cmd.ExecuteScalar();
                return (result != DBNull.Value) ? Convert.ToInt32(result) : 0;
            }
        }

        public List<ProductDetailModel> GetLowStockProducts(int threshold = 10)
        {
            var products = new List<ProductDetailModel>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT ProductId, ProductName, Category, Supplier, Quantity, Amount
                FROM Product
                WHERE Quantity <= @Threshold
                ORDER BY Quantity ASC", conn))
            {
                cmd.Parameters.AddWithValue("@Threshold", threshold);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var product = new ProductDetailModel
                        {
                            ProductId = reader["ProductId"].ToString(),
                            ProductName = reader["ProductName"].ToString(),
                            Category = reader["Category"]?.ToString(),
                            Supplier = reader["Supplier"]?.ToString(),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            Amount = Convert.ToDecimal(reader["Amount"])
                        };

                        products.Add(product);
                    }
                }
            }

            return products;
        }
        public List<ProductDetailModel> SearchProducts(string keyword)
        {
            var products = new List<ProductDetailModel>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
        SELECT ProductId, ProductName, Category, Supplier, Quantity, Amount
        FROM Product
        WHERE ProductName LIKE @Keyword
           OR Category LIKE @Keyword
           OR Supplier LIKE @Keyword
        ORDER BY ProductName ASC", conn))
            {
                cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var product = new ProductDetailModel
                        {
                            ProductId = reader["ProductId"].ToString(),
                            ProductName = reader["ProductName"].ToString(),
                            Category = reader["Category"]?.ToString(),
                            Supplier = reader["Supplier"]?.ToString(),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            Amount = Convert.ToDecimal(reader["Amount"])
                        };

                        products.Add(product);
                    }
                }
            }

            return products;
        }

    }
}
