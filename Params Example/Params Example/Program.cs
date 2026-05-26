using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Params_Example
{
    internal class Program
    {
        static void Main(string[] args) 
            {
            Console.WriteLine(CheckOut(1.2, 2, 3, 4, 52));
            }

        static double CheckOut(params double[] prices)
        {
            double sum = 0;
            foreach (double price in prices)
            {
                sum += price;
            }
            return sum;
        }
    }

}
