using System;
using System.Collections.Generic;
using System.Text;

namespace oop
{
    internal class Order
    {
        public string productname { get; set; }
        public int quantity { get; set; }

        public Order(string productname,  int quantity )
        {
            this.productname = productname;
            this.quantity = quantity;
        }
    }
}
