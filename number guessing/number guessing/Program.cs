using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace number_guessing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Number Guessing Game!");
            Console.WriteLine("I'm thinking of a number between 1 and 100.");
            Random number = new Random();
            int x = number.Next(0, 100);
            Console.WriteLine("enter a guess: ");

            int guess = Convert.ToInt32(Console.ReadLine());
            int count = 0;
            while (guess != x)
            {
                if (guess < x)
                    Console.WriteLine("Higher");
                else
                    Console.WriteLine("Lower");
                count++;
                guess = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("Congrats! you guessed after " +  count + " attempts.");
        }
    }
}
