using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test111
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter a symbol: ");
            String symbol = Console.ReadLine();
            Console.WriteLine("you entered: " + symbol);

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Console.Write(symbol);
                }
                Console.WriteLine();
            }

        }
    }
}
