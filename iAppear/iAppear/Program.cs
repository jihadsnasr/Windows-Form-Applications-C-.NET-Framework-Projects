using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iAppear
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] A = new int[8];
            A[0] = 7;
            A[1] = 8;
            A[2] = 3;
            A[3] = 7;
            A[4] = 8;
            A[5] = 3;
            A[6] = 5;
            A[7] = 8;
            
            int [] B =  Program.iAppear(A);

            for (int i = 0; i < A.Length; i++) 
                Console.Write(A[i] + " ");
            Console.WriteLine();
            for (int i = 0; i < A.Length; i++)
                Console.Write(B[i] + " ");

        }

        public static int[] iAppear(int[] Iarray)
        {
            int[] B = new int[Iarray.Length];
            int count = 1;

            for (int i = 0; i < Iarray.Length; i++)
            {

                for (int j = 0; j < Iarray.Length; j++)
                {
                    if (Iarray[i] == Iarray[j] && i!=j)
                        count++;
                }

                B[i] = count;
                count = 1;
            }
            return B;
        }
    }
}
