using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simple_Combat_Game
{
    class Player
    {
        public int HP=10;       
        public string name;
        public Random num = new Random();
        public Player(string name)
        {
            this.name = name;
        }

        public string Decision()
        {
            Console.WriteLine("wanna attack or heal: (a/h)");
            string x = Console.ReadLine();
            //do
            //{
                //Console.WriteLine("wanna attack or heal: (a/h)");
                //x = Console.ReadLine();
            //}while (x != "a" || x!="h");
            return x;

        }
       
        
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Random num = new Random();
            Player jihad = new Player("jihad");
            Player jawad = new Player("jawad");
            int count = 1;
            string choice1, choice2;
            while (jihad.HP > 0 && jawad.HP > 0)
            {
                Console.WriteLine($"{jihad.name}'s decision:");
                choice1 = jihad.Decision();
                Console.WriteLine($"{jawad.name}'s decision:");
                choice2 = jawad.Decision();
                Console.WriteLine($"round {count++}, Fight");

                if (choice1 == "a")
                    jawad.HP -= num.Next(1,30);
                else if(choice1 == "h")
                    jihad.HP += num.Next(1, 30);
                if (choice2 == "a")
                    jihad.HP -= num.Next(1, 30);
                else if(choice2 == "h")
                    jawad.HP += num.Next(1, 30);
                Console.WriteLine($"{jihad.name} HP is {jihad.HP}");
                Console.WriteLine($"{jawad.name} HP is {jawad.HP}");

            }
            if (jihad.HP < jawad.HP)
                Console.WriteLine($"{jawad.name} has won!");
            else
                Console.WriteLine($"{jihad.name} had won!");
        }
    }
}
