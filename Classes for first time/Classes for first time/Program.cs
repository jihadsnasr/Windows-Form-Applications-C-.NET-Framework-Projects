using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes_for_first_time
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // lets test how a class works
            car obj = new car();

            String[] cars = obj.carcollection();

            foreach(String carr in cars)
            {
                Console.WriteLine(carr);
            }
        }
    }

    class car
    {
        public String[] carcollection()
        {
            int Number_Of_Cars = 0;
            

            Console.Write("enter the number of cars that you have: ");
            Number_Of_Cars = Convert.ToInt32(Console.ReadLine());
            String[] cars = new String[Number_Of_Cars];
            for (int i = 0; i < Number_Of_Cars; i++)
            {
                Console.Write("enter a car name: ");
                cars[i] = Console.ReadLine();
            }

            return cars;
        }
    }
}
