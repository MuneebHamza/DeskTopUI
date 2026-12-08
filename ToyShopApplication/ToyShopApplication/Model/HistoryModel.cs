using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_BP.Model
{
    internal class HistoryModel
    {
        private int userID;
        private string toyName;
        private float price;
        private int quantity;
        private string date;

        public HistoryModel() { }

        public HistoryModel(int userID, string toyName, float price, int quantity, string date)
        {
            this.userID = userID;
            this.toyName = toyName;
            this.price = price;
            this.quantity = quantity;
            this.date = date;
        }

        public int GetUserID() { return userID; }
        public void SetUserID(int userID) { this.userID = userID; }

        public string GetToyName() { return toyName; }
        public void SetToyName(string toyName) { this.toyName = toyName; }

        public float GetPrice() { return price; }
        public void SetPrice(float price) { this.price = price; }

        public int GetQuantity() { return quantity; }
        public void SetQuantity(int quantity) { this.quantity = quantity; }

        public string GetDate() { return date; }
        public void SetDate(string date) { this.date = date; }

        public override string ToString()
        {
            return $"{userID},{toyName},{price},{quantity},{date}";
        }
    }
}

