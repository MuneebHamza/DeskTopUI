using Layered_BP.Model;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_BP.Repository
{
    internal class UserRepository
    {
        private readonly string DbConnection = "Server=DESKTOP-NFMQT8S\\SQLEXPRESS;Database=ToyShop;Trusted_Connection=True;TrustServerCertificate=True;";
        private UserModel ReaderToUser(SqlDataReader reader)
        {
            int userId = int.Parse(reader["userID"].ToString());
            string userName = reader["userName"].ToString();

            string role = "Customer";
            if (reader["role"] != DBNull.Value)
            {
                role = reader["role"].ToString();
            }

            if (role == "Admin")
            {
                return new AdminModel(userId, userName);
            }

            string membership = "None";
            if (reader["membership"] != DBNull.Value)
            {
                membership = reader["membership"].ToString();
            }

            float totalSpent = 0;
            if (reader["totalSpent"] != DBNull.Value)
            {
                totalSpent = float.Parse(reader["totalSpent"].ToString());
            }

            return new CustomerModel(userId, userName, membership, totalSpent);
        }
        
        public List<UserModel> GetAll()
        {
            List<UserModel> users = new List<UserModel>();

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT userID, userName, role, membership, totalSpent FROM newUsers";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {

                    
                    users.Add(ReaderToUser(reader));
                }
                reader.Close();
            }

            return users;
        }

        public bool Create(UserModel user)
        {
            if (user == null)
                return false;

            string role = user.GetRole() ?? "Customer";
            object membership = DBNull.Value;
            object totalSpent = DBNull.Value;
            object department = DBNull.Value;

            if (user is CustomerModel customer)
            {
                role = "Customer";
                membership = customer.GetMembership();
                totalSpent = customer.GetTotalSpent();
            }
            else if (user is AdminModel admin)
            {
                role = "Admin";
            }

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = @"INSERT INTO newUsers (userID, userName, role, membership, totalSpent)
                                 VALUES (@userID, @userName, @role, @membership, @totalSpent)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@userID", user.GetUserID());
                cmd.Parameters.AddWithValue("@userName", user.GetUserName());
                cmd.Parameters.AddWithValue("@role", role);
                cmd.Parameters.AddWithValue("@membership", membership);
                cmd.Parameters.AddWithValue("@totalSpent", totalSpent);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public bool Update(UserModel user)
        {
            if (user == null)
                return false;

            string role = user.GetRole() ?? "Customer";
            object membership = DBNull.Value;
            object totalSpent = DBNull.Value;
            object department = DBNull.Value;

            if (user is CustomerModel customer)
            {
                role = "Customer";
                membership = customer.GetMembership();
                totalSpent = customer.GetTotalSpent();
            }
            else if (user is AdminModel admin)
            {
                role = "Admin";
            }
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = @"UPDATE newUsers
                                 SET userName = @userName, role=@role, membership = @membership, totalSpent = @totalSpent
                                 WHERE userID = @userID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@userID", user.GetUserID());
                cmd.Parameters.AddWithValue("@userName", user.GetUserName());
                cmd.Parameters.AddWithValue("@role", role);
                cmd.Parameters.AddWithValue("@membership", membership);
                cmd.Parameters.AddWithValue("@totalSpent", totalSpent);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public UserModel GetByName(string name)
        {
            UserModel user = null;

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = @"SELECT userID, userName, role, membership, totalSpent
                                 FROM newUsers
                                 WHERE userName = @userName";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userName", name);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    user = ReaderToUser(reader);
                    
                }
                reader.Close();
            }

            return user;
        }

        public bool ClearAll()
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM newUsers";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
        }
    }
}