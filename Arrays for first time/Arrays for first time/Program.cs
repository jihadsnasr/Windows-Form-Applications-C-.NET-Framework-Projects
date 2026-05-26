using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrays_for_first_time
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String[] cars = { "bmw", "mercedis", "jaguar", "jeep" };
            String choice="";

            String[] cubes = new string[5];
            int limit = 0;
            Console.Write("enter a cube: ");
            cubes[limit] = Console.ReadLine();
            while (true && limit < cubes.Length)
            {
                limit++;
                Console.WriteLine("wanna add more? (Y/N)");
                choice = Console.ReadLine();
                if (choice.ToUpper() == "N")
                    break;
                Console.Write("enter a cube: ");
                cubes[limit] = Console.ReadLine();
            }
            for (int i = 0; i < cubes.Length; i++)
            {
                if (cubes[i] == null)
                    break;
                Console.WriteLine(cubes[i]);
            }
            int size = cars.Length;

            for (int i = 0; i<size; i++)
            {
                Console.WriteLine(cars[i]);
            }
        }
    }
}
