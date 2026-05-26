using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace simple_dice_game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random x = new Random();
            int a, b;
            int A = 0, B = 0;

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("press any key to roll the dice: ");
                Console.ReadKey();
                a = x.Next(1, 7);
                b = x.Next(1, 7);
                Console.WriteLine($"Computer {a} vs You {b}");
                System.Threading.Thread.Sleep(1000);
                if (a > b)
                {
                    Console.WriteLine("\nCOMPUTER WON.");
                    A++;
                }
                else if (a < b)
                {
                    Console.WriteLine("\nYOU WON.");
                    B++;
                }
                else
                {
                    Console.WriteLine($"Computer {a} vs You {b}\nIT'S A TIE.");
                    A++;
                    B++;
                }
                

            }
            Console.WriteLine($"Computer: {B} vs You: {A}");

        }
    }
}
