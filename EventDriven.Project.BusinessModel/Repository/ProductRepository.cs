using System.Data;
using System.Data.SqlClient;
using EventDriven.Project.Model;

namespace EventDriven.Project.BusinessModel.Repository
{
    public class ProductRepository
    {
        private string CONNECTIONSTRING = "Server=LAPTOP-8AGGO0OC;Initial Catalog=SalesDatabase;Trusted_Connection=True;TrustServerCertificate=True;";

        
        public int AddProductReturnId(ProductDetailModel product)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTIONSTRING))
            {
                string query = @"
                    INSERT INTO Product (ProductName, Quantity, Amount) 
                    VALUES (@ProductName, @Quantity, @Amount); 
                    SELECT CAST(SCOPE_IDENTITY() AS int)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                cmd.Parameters.AddWithValue("@Amount", product.Amount);

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

      
        public DataTable GetTop50Products()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(CONNECTIONSTRING))
            {
                string query = "SELECT TOP 50 ProductId, ProductName, Quantity, Amount FROM Product ORDER BY ProductId ASC";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(dt);
            }

            return dt;
        }
    }
}
