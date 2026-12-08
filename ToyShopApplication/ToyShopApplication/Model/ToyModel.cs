using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_BP.Model
{
    internal class ToyModel
    {
        private string toyID;
        private string toyName;
        private string category;
        private string ageGroup;
        private float price;
        private int stock;

        public ToyModel() { }

        public ToyModel(string toyID, string toyName, string category, string ageGroup, float price, int stock)
        {
            this.toyID = toyID;
            this.toyName = toyName;
            this.category = category;
            this.ageGroup = ageGroup;
            this.price = price;
            this.stock = stock;
        }

        public string GetToyID() { return toyID; }
        public void SetToyID(string toyID) { this.toyID = toyID; }

        public string GetToyName() { return toyName; }
        public void SetToyName(string toyName) { this.toyName = toyName; }

        public string GetCategory() { return category; }
        public void SetCategory(string category) { this.category = category; }

        public string GetAgeGroup() { return ageGroup; }
        public void SetAgeGroup(string ageGroup) { this.ageGroup = ageGroup; }

        public float GetPrice() { return price; }
        public void SetPrice(float price) { this.price = price; }

        public int GetStock() { return stock; }
        public void SetStock(int stock) { this.stock = stock; }

        public override string ToString()
        {
            return $"{toyID},{toyName},{category},{ageGroup},{price},{stock}";
        }
    }
}

