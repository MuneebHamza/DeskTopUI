using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_BP.Model
{
    internal class SalesModel
    {
        private string saleDate;
        private string toyName;
        private int quantity;
        private float amount;

        public SalesModel() { }

        public SalesModel(string saleDate, string toyName, int quantity, float amount)
        {
            this.saleDate = saleDate;
            this.toyName = toyName;
            this.quantity = quantity;
            this.amount = amount;
        }

        public string GetSaleDate() { return saleDate; }
        public void SetSaleDate(string saleDate) { this.saleDate = saleDate; }

        public string GetToyName() { return toyName; }
        public void SetToyName(string toyName) { this.toyName = toyName; }

        public int GetQuantity() { return quantity; }
        public void SetQuantity(int quantity) { this.quantity = quantity; }

        public float GetAmount() { return amount; }
        public void SetAmount(float amount) { this.amount = amount; }

        public override string ToString()
        {
            return $"{saleDate},{toyName},{quantity},{amount}";
        }
    }
}
