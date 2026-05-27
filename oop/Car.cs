using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace oop
{
    internal class Car
    {
        private int speed;

        public int Speed
        {
            set
            {
                if(value < 0)
                {
                    Console.WriteLine("uaryofiti speed ar unda iyos");
                }
                else
                {
                    value = speed;
                }
            }
            get
            {
                return speed;
            }
        }
    }
}
