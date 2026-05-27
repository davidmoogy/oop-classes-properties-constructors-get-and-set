using System;
using System.Collections.Generic;
using System.Text;

namespace oop
{
    internal class Book
    {

      private string title;

      public string Title
        {
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Title cannot be empty.");
                }
                else
                {
                    title = value;
                }
            }
            get
            {
                return title;
            }
        }
    }
}
