using System;

namespace test104
{
    class Program
    {
        static void Main(string[] args)
        {
            // constants = imutable values which are known at compile
            // time and do not change for the life of the program

            const double pi = 3.14159;
            const int weeks = 52;
            const string greeting = "Hello World";
            Console.WriteLine($"{greeting}, there are {weeks} weeks in a year and pi is roughly {pi}");

            // pi = 3.14; // error: cannot change a constant
            // greeting = "Hello"; // error: cannot change a constant
            // weeks = 50; // error: cannot change a constant
            Console.ReadLine();

        }
    }
}
