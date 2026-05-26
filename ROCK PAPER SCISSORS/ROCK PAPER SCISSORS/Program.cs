using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ROCK_PAPER_SCISSORS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            String choice;
            String player="";
            String comp="";
            int computer;
            bool playing = true;
            int computer_score = 0;
            int player_score = 0;
            
            while (playing)
            {

                computer = random.Next(1,4);
                switch (computer)
                {
                    case 1:
                        comp = "rock";
                        break;
                    case 2:
                        comp = "paper";
                        break;
                    case 3:
                        comp = "scissors";
                        break;
                }
                Console.Write("enter your choice: (rock, paper, scissors): ");
                player = Console.ReadLine();

                while (player != "rock" && player != "paper" && player != "scissors")   
                {
                    Console.Write("Enter a valid input (rock, paper, scissors): ");
                    player = Console.ReadLine();
                }

                if ((player == "rock" && comp == "paper") || (player == "paper" && comp == "rock") || (player == "scissors" && comp == "rock"))
                {
                    Console.WriteLine("Player chose: " + player);
                    Console.WriteLine("Computer chose: " + comp);

                    Console.WriteLine("computer won");
                    computer_score++;
                }
                else if ((player == "rock" && comp == "scissors") || (player == "paper" && comp == "rock") || (player == "scissors" && comp == "paper"))
                {
                    Console.WriteLine("Player chose: " + player);
                    Console.WriteLine("Computer chose: " + comp);
                    Console.WriteLine("player won");
                    player_score++;
                }
                else
                {
                    Console.WriteLine("Player chose: " + player);
                    Console.WriteLine("Computer chose: " + comp);
                    Console.WriteLine("draw");
                }
                Console.WriteLine("Scores PLAYER = " + player_score + " COMPUTER = " +  computer_score);
                Console.WriteLine("wanna play again? (Y/N): ");
                choice = Console.ReadLine();
                while (choice.ToUpper()!="N" && choice.ToUpper() != "Y")
                {
                    Console.WriteLine("wanna play again? (Y/N): ");
                    choice = Console.ReadLine();
                }

                if (choice.ToUpper() == "N")
                    playing = false;

            }
            Console.WriteLine("THANKS FOR PLAYING");
            Console.ReadKey();
        }
    }
}
