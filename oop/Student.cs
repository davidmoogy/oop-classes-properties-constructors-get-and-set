using System;
using System.Collections.Generic;
using System.Text;

namespace oop
{
    internal class Student
    {
        private  string name;

        public string Name
        {
            get
            {
                return name;
            }
        }

        public Student(string name)
        {
            this.name = name;
        }

        public void Read()
        {
            Console.WriteLine(Name);
        }
    }
}
