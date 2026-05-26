using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Number_Guessing_Game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("welcome to the number guessing game!");
            Console.WriteLine("you have to pick a number between 1 and 100, each attempt will lower your score.");

            int score = 100, attempts=0;
            Random num = new Random();
            int value = num.Next(score);
            Console.WriteLine("enter your guess: ");
            int guess = Convert.ToInt16(Console.ReadLine());
            while(guess != value)
            {
                if (guess > value)
                    Console.WriteLine("Lower");
                else
                    Console.WriteLine("higher");
                    score -= 2;
                Console.WriteLine("enter your guess: ");
                guess = Convert.ToInt16(Console.ReadLine());
                attempts++;
            }
            Console.WriteLine($"Totol attempts = {attempts} and you score is {score}");
        }
    }
}
