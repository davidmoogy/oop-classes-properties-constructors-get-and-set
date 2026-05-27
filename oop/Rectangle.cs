using System;
using System.Collections.Generic;
using System.Text;

namespace oop
{
    internal class Rectangle
    {
        private double width;
        private double height;

        public double Width
        {
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Width must be greater than zero.");
                }
                else
                {
                    width = value;
                }
            }
            get
            {
                return width;
            }
        }

        public double Height
        {
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("height must be grate than ero");
                }
                else
                {
                    height = value;
                }
            }
        }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public double Area()
        {
            return width * height;
        }


    }
}

