using System;

namespace oop
{
    public class Person
    {
        public string name;
        public string surname;
        private int age;
        public string school;

        public int Age
        {
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("araswori asaki");

                }
                else
                {
                    age = value;
                }
            }
        }

        public Person(string name, string surname, int age, string school)
        {
            this.name = name;
            this.surname = surname;
            this.age = age;
            this.school = school;
        }

       
        public Person(string name, string surname, int age)
        {
            this.name = name;
            this.surname = surname;
            this.age = age;
            this.school = "algouni";
        }
    }
}
