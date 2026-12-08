using Layered_BP.Model;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Layered_BP.Repository
{
    internal class ToyRepository
    {
        private readonly string DbConnection = "Server=DESKTOP-NFMQT8S\\SQLEXPRESS;Database=ToyShop;Trusted_Connection=True;TrustServerCertificate=True;";

        /* public void SaveAll(List<ToyModel> toys)
         {
             using (StreamWriter writer = new StreamWriter(_filepath, false))
             {
                 foreach (var toy in toys)
                 {
                     writer.WriteLine(toy.ToString());
                 }
             }
         }*/


        public List<ToyModel> GetAll()
        {
            List<ToyModel> t = new List<ToyModel>();
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT toyID, toyName, category, ageGroup, price, stock From Toys";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string toyID = reader["toyID"].ToString();
                    string toyName = reader["toyName"].ToString();
                    string category = reader["category"].ToString();
                    string ageGroup = reader["ageGroup"].ToString();
                    float price = float.Parse(reader["price"].ToString());
                    int stock = int.Parse(reader["stock"].ToString());

                    ToyModel toy = new ToyModel(toyID, toyName, category, ageGroup, price, stock);

                    t.Add(toy);
                }
                reader.Close();

            }
            return t;
        }

        public bool ClearAll()
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM Toys";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                cmd.ExecuteNonQuery();
                return true;

            }
        }



        //==========================================database

        public bool Create(ToyModel toy)
        {
            if (toy == null)
                return false;

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = @"INSERT INTO Toys (toyID, toyName, category, ageGroup, price, stock)
                         VALUES (@toyID, @toyName, @category, @ageGroup, @price, @stock)";

                SqlCommand cmd = new SqlCommand(query, conn);


                cmd.Parameters.AddWithValue("@toyID", toy.GetToyID());
                cmd.Parameters.AddWithValue("@toyName", toy.GetToyName());
                cmd.Parameters.AddWithValue("@category", toy.GetCategory());
                cmd.Parameters.AddWithValue("@ageGroup", toy.GetAgeGroup());
                cmd.Parameters.AddWithValue("@price", toy.GetPrice());
                cmd.Parameters.AddWithValue("@stock", toy.GetStock());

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





        public bool Delete(string toyId)
        {

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM Toys WHERE toyID = @toyID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@toyID", toyId);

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

        public bool Update(ToyModel toy)
        {
            if (toy == null)
                return false;

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = @"UPDATE Toys SET toyName = @toyName, category = @category,ageGroup = @ageGroup, price = @price,stock = @stock
                         WHERE toyID = @toyID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@toyID", toy.GetToyID());
                cmd.Parameters.AddWithValue("@toyName", toy.GetToyName());
                cmd.Parameters.AddWithValue("@category", toy.GetCategory());
                cmd.Parameters.AddWithValue("@ageGroup", toy.GetAgeGroup());
                cmd.Parameters.AddWithValue("@price", toy.GetPrice());
                cmd.Parameters.AddWithValue("@stock", toy.GetStock());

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

        public ToyModel GetByName(string name)
        {

            ToyModel toy = null;

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = @"SELECT toyID, toyName, category, ageGroup, price, stock
                         FROM Toys
                         WHERE toyName = @toyName";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@toyName", name);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string toyId = reader["toyID"].ToString();
                    string toyName = reader["toyName"].ToString();
                    string category = reader["category"].ToString();
                    string ageGroup = reader["ageGroup"].ToString();
                    float price = Convert.ToSingle(reader["price"]);
                    int stock = Convert.ToInt32(reader["stock"]);

                    toy = new ToyModel(toyId, toyName, category, ageGroup, price, stock);
                }


            }
            return toy;
        }

        public List<ToyModel> GetByCategory(string cate)
        {
            List<ToyModel> matchingToys = new List<ToyModel>();
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = @"SELECT toyID, toyName, category, ageGroup, price, stock
                         FROM Toys
                         WHERE category = @category";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@category", cate);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string toyId = reader["toyID"].ToString();
                    string toyName = reader["toyName"].ToString();
                    string category = reader["category"].ToString();
                    string ageGroup = reader["ageGroup"].ToString();
                    float price = Convert.ToSingle(reader["price"]);
                    int stock = Convert.ToInt32(reader["stock"]);

                    ToyModel toy = new ToyModel(toyId, toyName, category, ageGroup, price, stock);
                    matchingToys.Add(toy);
                }


            }
            return matchingToys;
        }

        public bool UpdateStock(string toyId, int newStock)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = @"UPDATE Toys SET stock = stock + @newStock
                         WHERE toyID = @toyID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@toyID", toyId);
                cmd.Parameters.AddWithValue("@newStock", newStock);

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
    }
}
