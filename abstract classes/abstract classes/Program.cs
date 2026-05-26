using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace abstract_classes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car("ferarri");

        }
    }



    class Car
    {
        public string Name;
        public  Car(String name)
        {
            this.Name = name;
        }
    }































































































    abstract class Vehicle //this indicated missing components or incomplete implementation
    {
        public int x = 342;

        public void go()
        {
            Console.WriteLine("this car is moving");
        }
    }
}
