using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace got_back
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] A = new int[5];


            OperationArray.fill(A);
            OperationArray.swap(A, 0, 1);
            OperationArray.sort(A);
            OperationArray.display(A);
            
           
        }
    }

    class OperationArray
    {
        // This method permits to swap the elements of the array at the index i and j
        public static void swap(int[] T, int i, int j)
        {
            int temp = T[i];
            T[i] = T[j];
            T[j] = temp;

        }




        //This method displays the content of the array T
        public static void display(int[] T)
        {
            foreach (int i in T)
            {
                Console.Write(i + " ");
            }

        }


        //This method sorts the array by ascending order
        public static void sort(int[] T)
        {

            int temp;

            for (int i = 0; i < T.Length; i++)
            {
                for (int j = i; j < T.Length; j++)
                {
                    if (T[i] >= T[j])
                    {
                        temp = T[i];
                        T[i] = T[j];
                        T[j] = temp;
                    }
                }
            }


        }

        //This method fills the array by integer numbers from the keyboard
        public static void fill(int[] T)
        {
            Console.Write("Enter the elements of your array: ");
            for (int i = 0;i < T.Length; i++)
            {
                T[i] = Convert.ToInt32(Console.ReadLine());
            }

        }

    }




}
