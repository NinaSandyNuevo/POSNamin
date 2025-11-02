using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HotelReservationSystem.Domain.Model.Service.Shared;

namespace HotelReservationSystem.Data.Repositories.Service
{
    public class OrderProductRepository
    {
        private readonly string connectionString =
            "Server=DESKTOP-CBB37JM\\SQLEXPRESS;Initial Catalog=POS101;Trusted_Connection=True;TrustServerCertificate=True;";

        public void AddOrUpdate(OrderProduct order)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Check if product already exists
                string checkQuery = "SELECT COUNT(*) FROM OrderProduct WHERE ProductName = @ProductName";
                using (var checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@ProductName", order.ItemName);
                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        // Update quantity
                        string updateQuery = @"UPDATE OrderProduct
                                               SET Quantity = Quantity + @Quantity
                                               WHERE ProductName = @ProductName";
                        using (var updateCmd = new SqlCommand(updateQuery, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@Quantity", order.Quantity);
                            updateCmd.Parameters.AddWithValue("@ProductName", order.ItemName);
                            updateCmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Insert new product
                        string insertQuery = @"INSERT INTO OrderProduct (ProductName, Quantity, UnitPrice)
                                               VALUES (@ProductName, @Quantity, @UnitPrice)";
                        using (var insertCmd = new SqlCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@ProductName", order.ItemName);
                            insertCmd.Parameters.AddWithValue("@Quantity", order.Quantity);
                            insertCmd.Parameters.AddWithValue("@UnitPrice", order.Price);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        public List<OrderProduct> GetAll()
        {
            var orders = new List<OrderProduct>();

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT ProductName, Quantity, UnitPrice FROM OrderProduct ORDER BY OrderId DESC";
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new OrderProduct
                        {
                            ItemName = reader["ProductName"].ToString(),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            Price = Convert.ToDecimal(reader["UnitPrice"])
                        });
                    }
                }
            }

            return orders;
        }

        public void Delete(string productName)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM OrderProduct WHERE ProductName = @ProductName";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductName", productName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ClearAll()
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM OrderProduct";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
