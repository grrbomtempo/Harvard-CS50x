using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project1
{
    internal class sas
    {
        int x = 3;
        int y = 5;

        public void Execute()
        {
            if (x < y)
            {
                Console.WriteLine("x is less than y");
            }
            else if (x > y)
            {
                Console.WriteLine("x is bigger than y");
            }
            else
            {
                Console.WriteLine("x is equal to y");
            }
        }
    }
}