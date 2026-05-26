using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2d_arrays_testing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] arr = new int[3,3];

            for (int i=0; i<3; i++)
            {
                for(int j=0; j<3; j++)
                {
                    Console.Write($"enter arr[{i}, {j}]: ");
                    arr[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            foreach(int num in arr)
            {
                Console.WriteLine(num);
            }


        }
    }
}
