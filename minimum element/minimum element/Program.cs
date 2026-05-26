using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace minimum_element
{
    internal class Program
    {       
        static void Main(string[] args)
        {
            int[] arr = new int[5];
            
            for(int i=0; i<5; i++)
            {
                Console.WriteLine("ENTER: ");
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }

            Display(arr, 5, 0);
        }

        static void Display(int[] A, int size, int count)
        {
            if (count < size)
            {
                Console.Write(A[count] + " ");
                Display(A, size, ++count);
            }
           
        }
    }
}
