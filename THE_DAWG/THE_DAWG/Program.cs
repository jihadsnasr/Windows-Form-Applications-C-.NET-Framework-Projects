using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THE_DAWG
{

    class Dog
    {
        public string _name;
        public string _breed;

        public Dog(string name="Fido", string breed="Mongrel") 
        {
            _name=name;
            _breed=breed;
        }

        public void change()
        {
            Console.Write("enter the dog's name: ");
            _name = Console.ReadLine();
            Console.Write("enter the breed's name: ");
            _breed = Console.ReadLine();
            
        }

        public void view()
        {
            Console.WriteLine($"The dog's name is {_name} and it's breed is {_breed}");
        }
    }

    class DOG
    {
        private string _name = "pucky";
        public string _breed;

        public string Name
        {
            get { return _name; }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    _name = value;
                }
                else
                    Console.WriteLine("you didn't enter anything!");
            }
            
            
        }

        public string Breed
        {
            get { return _breed; }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    _breed = value;
                }
                else
                    Console.WriteLine("you didn't enter anything!");
            }

        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Dog kalb = new Dog();
            kalb.view();
            kalb.change();
            kalb.view();

            DOG kalbb = new DOG();

            kalbb.Name = "abbes";
            kalbb.Breed = "lmawlawe";

            Console.WriteLine(kalbb.Name);
            Console.WriteLine(kalbb.Breed);
        }
    }
}