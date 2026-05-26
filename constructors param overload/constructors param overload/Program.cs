using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace constructors_param_overload
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pizza pizza = new Pizza("peperoni", true, 50);
            pizza.pizza_details();
        }
    }

    class Pizza
    {
        String type;
        bool with_pinapple;
        int price;

        public Pizza(String Type, bool With_Pinapple, int Price)
        {
            this.type = Type;
            this.with_pinapple = With_Pinapple;
            this.price = Price;
        }

        public void pizza_details()
        {
            if (with_pinapple)
                Console.WriteLine($"this is a {type} pizza with pinapple costing {price} bucks.");
            else
                Console.WriteLine($"this is a {type} pizza WITHOUT pinapple costing {price} bucks.");

        }

    }
}
