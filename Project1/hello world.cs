using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project1
{
     class FileName
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");

            sas objeto = new sas();
            objeto.Execute();

          
            Console.Write("Write a number: ");
            int what_is_x = int.Parse(Console.ReadLine());
            Console.WriteLine($"Number: {what_is_x}" );



        }
    }
}
