using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test106
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("enter your name: ");
            String name = Console.ReadLine();
            Console.WriteLine("hello " + name);
            Console.Write("enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("you are " + age + " years old");


        }
    }
}
