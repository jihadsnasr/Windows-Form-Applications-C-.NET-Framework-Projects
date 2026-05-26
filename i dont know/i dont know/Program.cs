using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace i_dont_know
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Vehicle vehicle = new Vehicle();
            Car car = new Car();
            Boat boat = new Boat();

            
            vehicle.Go();

            car.Go();

        }
    }

    class Vehicle
    {
        public int speed=100;

        public void Go()
        {
            Console.WriteLine("The car is moving at speed " + speed + " km/hr!");
        }

        public void Pause()
        {
            Console.WriteLine("The car stopped moving.");
        }

    }

    class Car : Vehicle
    {
        public int number_of_wheels;
    }

    class Boat : Vehicle
    {
        public int number_of_wheels;
    }
        
}
