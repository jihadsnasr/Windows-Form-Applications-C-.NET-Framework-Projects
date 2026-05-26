using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methods_AKA_functions_for_first_time
{
    internal class Program
    {
        static void Main(string[] args)
        {
            happybirthday("jihad", 19);
            happybirthday("jawad", 20);
            happybirthday("daniel", 19);
            happybirthday("sharif", 16);
            happybirthday("naram", 19);
            Console.WriteLine(divide(2.3, 1.0));
            Console.WriteLine(Addition(1,2,3)); //method overload, it will automatically know which method to use depending on the number of args

        }
        static void happybirthday(String name, int age)
        {
            Console.WriteLine("Happy " + age + "th birthday " + name);
        }
        static double divide(double a, double b)
        {
            return a / b;
        }
        static int Addition(int a, int b)
        {
            return a + b;
        }
        static int Addition(int a, int b, int c)
        {
            return a + b + c;
        }
        static int Addition(int a, int b, int c, int d)
        {
            return a + b + c + d;
        }
    }
}
