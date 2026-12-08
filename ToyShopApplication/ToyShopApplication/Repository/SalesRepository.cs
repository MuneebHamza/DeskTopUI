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
    internal class SalesRepository
    {
        private readonly string DbConnection = "Server=DESKTOP-NFMQT8S\\SQLEXPRESS;Database=ToyShop;Trusted_Connection=True;TrustServerCertificate=True;";
        public List<SalesModel> GetAll()
        {
            List<SalesModel> sales = new List<SalesModel>();

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT saleDate, toyName, quantity, amount FROM Sales";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    SalesModel s = new SalesModel("", "", 0, 0);
                    s.SetSaleDate(reader["saleDate"].ToString());
                    s.SetToyName(reader["toyName"].ToString());
                    s.SetQuantity(int.Parse(reader["quantity"].ToString()));
                    s.SetAmount(float.Parse(reader["amount"].ToString()));

                    sales.Add(s);
                }
                reader.Close();
            }

            return sales;
        }

        public bool Create(SalesModel sale)
        {
            if (sale == null)
                return false;

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = @"INSERT INTO Sales (saleDate, toyName, quantity, amount)
                                 VALUES (@saleDate, @toyName, @quantity, @amount)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@saleDate", sale.GetSaleDate());
                cmd.Parameters.AddWithValue("@toyName", sale.GetToyName());
                cmd.Parameters.AddWithValue("@quantity", sale.GetQuantity());
                cmd.Parameters.AddWithValue("@amount", sale.GetAmount());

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

        public bool ClearAll()
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM Sales";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
        }
    }
}