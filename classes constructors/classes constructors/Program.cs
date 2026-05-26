using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace classes_constructors
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("bmw", 300, 4000);
            car.displayCar();
            
        }
    }

    class Car
    {
        String name;
        int power;
        int price;

        public Car(String Name, int Power, int Price)
        {
            this.name = Name;
            this.power = Power;
            this.price = Price;
        }

        public void displayCar()
        {
            Console.WriteLine($"this car is the {name} with {power} horses costs ${price} USD.");
        }
    }
   
}
