using System;
using System.Collections.Generic;
using System.Text;

namespace oop
{
    internal class Phone
    {
        private string phonemodel { get; set; }
        private string phonecolor { get; set; }

        public Phone(string phonemodel, string phonecole)
        {
            this.phonemodel = phonemodel;
            this.phonecolor = phonecole;
        }
        public void Call()
        {
            Console.WriteLine($"model is  {phonemodel} feri aris {phonecolor} color.");
        }
    }
}
