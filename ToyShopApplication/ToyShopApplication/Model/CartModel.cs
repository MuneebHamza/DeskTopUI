using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_BP.Model
{
    internal class CartModel
    {
        public ToyModel t;
        private int quantity;

        public CartModel() { }

        public CartModel(ToyModel toy, int quantity)
        {
            this.t = toy;
            this.quantity = quantity;
        }

       

        public int GetQuantity() { return quantity; }
        public void SetQuantity(int quantity) { this.quantity = quantity; }

        public override string ToString()
        {
            return $"{t},{quantity}";
        }
    }
}
