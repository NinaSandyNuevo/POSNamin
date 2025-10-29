using System;
using System.Data;
using System.Data.SqlClient;

namespace EventDriven.Project.BusinessModel.Repository
{
    public class StockRepository
    {
        private readonly string connectionString =
            "Server=DESKTOP-VKRMBR2\\SQLEXPRESS;Initial Catalog=SalesDatabase;Trusted_Connection=True;TrustServerCertificate=True;";

        public DataTable GetTopProducts()
        {
            var dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetTop50Products", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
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

        public int GetLowStockCount(int threshold = 10)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Product WHERE Quantity <= @Threshold", conn))
            {
                cmd.Parameters.AddWithValue("@Threshold", threshold);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public DataTable GetSalesByDate(DateTime salesDate)
        {
            var dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetSalesByDate", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SalesDate", salesDate);
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        public decimal GetTotalSalesByDate(DateTime salesDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT ISNULL(SUM(sd.TotalPrice), 0)
                FROM Sales s
                INNER JOIN SalesDetail sd ON s.SalesId = sd.SalesId
                WHERE s.SalesDate = @SalesDate", conn))
            {
                cmd.Parameters.AddWithValue("@SalesDate", salesDate);
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }
    }
}
