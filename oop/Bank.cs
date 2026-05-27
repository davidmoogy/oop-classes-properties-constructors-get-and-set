using System;
using System.Collections.Generic;
using System.Text;

namespace oop
{
    internal class Bank
    {
        private int balance;

        public Bank(int balance)
        {
            this.balance = balance;
        }

        public int Shetana(int amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("araswori tanxa");
                return balance;
            }
            else
            {
                balance += amount;
                Console.WriteLine("shen sheitane balansze " + amount + " minidan, axali balansi aris " + balance);
            }

            return balance;
        }

        public int gatana(int amount)
        {
            if(amount > balance)
            {
                Console.WriteLine("araswori tanxa");
                return balance;
            }
            else
            {
                balance -= amount;
                Console.WriteLine("shen gaitane  " + amount + "  axali balansi aris " + balance);
            }

            return balance;
        }

    }

    }

