using System;
using System.Collections.Generic;
using System.Text;

namespace oop
{
    internal class Cat
    {
        public string name;
        public string age;


        public Cat(string name, string age)
        {
            this.name = name;
            this.age = age;
        }
        public void Speak()
        {
            Console.WriteLine("Meow");
        }
    }
}
