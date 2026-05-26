using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test103
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("this lets you print without enter.");
            Console.WriteLine("this lets you print with enter");
            

            int x; //declaration
            x = 0; //initialization

            Console.WriteLine("x is equal to " + x);

            double gpa = 3.2;

            String name = "Jihad";

            Console.WriteLine("Hi " + name + "\nyour gpa is: " + gpa);

            bool alive = true;

            Console.WriteLine("are you alive: " + alive);

            char symbol = '@';

            Console.WriteLine("your symbol char is " + symbol);

            String userName = symbol + name;

            Console.WriteLine("your username is " + userName);

            Console.ReadKey();
        }
    }
}
