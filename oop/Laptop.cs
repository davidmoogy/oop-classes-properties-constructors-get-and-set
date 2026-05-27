using System;
using System.Collections.Generic;
using System.Text;

namespace oop
{
    internal class Laptop
    {
        public string model;
        public int ramGB;

        public Laptop(string model, int ramGB)
        {
            this.model = model;
            this.ramGB = ramGB;
        }
    }
}
