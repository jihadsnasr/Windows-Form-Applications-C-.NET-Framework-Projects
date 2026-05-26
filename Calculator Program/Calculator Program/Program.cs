using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator_Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double a;
            double b;
            double result=0;
            char operation;
            bool calculating = true;
            String choice;

            while (calculating)
            {
                Console.WriteLine("----------------------------\n     calculator program\n----------------------------");
                Console.Write("enter a: ");
                a = Convert.ToDouble(Console.ReadLine());
                Console.Write("enter b: ");
                b = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("enter operation: ");
                Console.WriteLine("          add = +\n          subract = -\n         divide = /\n          multiply = *");
                operation = Convert.ToChar(Console.ReadLine());
                if (operation != '+' && operation != '-' && operation != '/' && operation != '*')
                {
                    Console.WriteLine("invalid input try again.");
                    Console.WriteLine("          add = +\n          subract = -\n         divide = /\n          multiply = *");
                    operation = Convert.ToChar(Console.ReadLine());
                }
                switch (operation)
                {
                    case '+':
                        result = a + b;
                        break;
                    case '-':
                        result = a - b;
                        break;
                    case '*':
                        result = a * b;
                        break;
                    case '/':
                        result = a / b;
                        break;
                    default:
                        Console.WriteLine("error");
                        break;
                }
                Console.WriteLine($"{a} {operation} {b} = {result}");
                Console.WriteLine("wanna play again? (Y/N): ");
                choice = Console.ReadLine();
                while (choice.ToUpper() != "N" && choice.ToUpper() != "Y")
                {
                    Console.WriteLine("wanna play again? (Y/N): ");
                    choice = Console.ReadLine();
                }

                if (choice.ToUpper() == "N")
                    calculating = false;

            }

            Console.WriteLine("thanks for trusting my calculator program");
            Console.ReadKey();
        }
    }
}
