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
    internal class HistoryRepository
    {
        private readonly string DbConnection = "Server=DESKTOP-NFMQT8S\\SQLEXPRESS;Database=ToyShop;Trusted_Connection=True;TrustServerCertificate=True;";
        public List<HistoryModel> GetAll()
        {
            List<HistoryModel> histories = new List<HistoryModel>();

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT userID, toyName, price, quantity, saledate FROM History";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    HistoryModel h = new HistoryModel(0, "", 0, 0, "");
                    h.SetUserID(int.Parse(reader["userID"].ToString()));
                    h.SetToyName(reader["toyName"].ToString());
                    h.SetPrice(float.Parse(reader["price"].ToString()));
                    h.SetQuantity(int.Parse(reader["quantity"].ToString()));
                    h.SetDate(reader["saledate"].ToString());

                    histories.Add(h);
                }
                reader.Close();
            }

            return histories;
        }

        public bool Create(HistoryModel record)
        {
            if (record == null)
                return false;

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = @"INSERT INTO History (userID, toyName, price, quantity, saledate)
                                 VALUES (@userID, @toyName, @price, @quantity, @saledate)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@userID", record.GetUserID());
                cmd.Parameters.AddWithValue("@toyName", record.GetToyName());
                cmd.Parameters.AddWithValue("@price", record.GetPrice());
                cmd.Parameters.AddWithValue("@quantity", record.GetQuantity());
                cmd.Parameters.AddWithValue("@saledate", record.GetDate());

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

        public List<HistoryModel> GetByUser(int userID)
        {
            List<HistoryModel> result = new List<HistoryModel>();

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = @"SELECT userID, toyName, price, quantity, saledate
                                 FROM History
                                 WHERE userID = @userID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userID", userID);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    HistoryModel h = new HistoryModel(0, "", 0, 0, "");
                    h.SetUserID(int.Parse(reader["userID"].ToString()));
                    h.SetToyName(reader["toyName"].ToString());
                    h.SetPrice(float.Parse(reader["price"].ToString()));
                    h.SetQuantity(int.Parse(reader["quantity"].ToString()));
                    h.SetDate(reader["saledate"].ToString());

                    result.Add(h);
                }
                reader.Close();
            }

            return result;
        }

        public bool ClearAll()
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM History";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
        }
    }
}