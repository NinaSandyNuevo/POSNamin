using EventDriven.Project.Model;
using System;
using System.Data.SqlClient;

namespace EventDriven.Project.BusinessModel.Repository
{
    public class UserRepository
    {
        private string CONNECTIONSTRING = "Server=DESKTOP-VKRMBR2\\SQLEXPRESS;Initial Catalog=SalesDatabase;Trusted_Connection=True;TrustServerCertificate=True;";

        public UserModel ValidateUser(string username, string password)
        {
            UserModel user = null;

            using (SqlConnection connection = new SqlConnection(CONNECTIONSTRING))
            {
                string query = "SELECT Username, Password, Role FROM Users WHERE Username = @Username AND Password = @Password";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Password", password);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    user = new UserModel
                    {
                        Username = reader["Username"].ToString(),
                        Password = reader["Password"].ToString(),
                        Role = reader["Role"].ToString()
                    };
                }
            }

            return user;
        }
    }
}