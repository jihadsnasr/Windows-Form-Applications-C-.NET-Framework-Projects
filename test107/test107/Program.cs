using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test107
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            switch (age)
            {
                case < 5:
                    Console.WriteLine("You are a baby.");
                    break;

            }
                 
            

        }
    }
}
