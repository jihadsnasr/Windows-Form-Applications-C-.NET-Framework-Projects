using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 
| 1 | 2 | 3 |
-------------
| 4 | 5 | 6 |
-------------
| 7 | 8 | 9 |
 
*/

namespace tic_tac_toe
{
    class XO
    {
        public XO() { }
        public void Background(string shape)
        {
            for (int i = 0; i < shape.Length; i++)
            {
                Console.Write(shape[i]);
            }
        }

        public string Change(int x,  string shape)
        {
            char [] new_shape = shape.ToCharArray();
            for (int i = 0; i < shape.Length; i++)
            {
                if (new_shape[i] == x)
                    new_shape[i] = 'X';
            }
            return new string(new_shape);
        }

        
        
        public bool SomeoneWon(string shape)
        {
            if (shape[2] == shape[6] && shape[6] == shape[10])
                return true;
            else if (shape[33] == shape[37] && shape[37] == shape[41])
                return true;
            else if(shape[63] == shape[67] && shape[67] == shape[71])
                return true;

            else if(shape[2] == shape[33] && shape[33] == shape[63])
                return true;
            else if(shape[6] == shape[37] && shape[37] == shape[67])
                return true;
            else if(shape[10] == shape[41] && shape[41] == shape[71])
                return true;
            else if (shape[2] == shape[37] && shape[37] == shape[71])
                return true;
            else if (shape[10] == shape[37] && shape[37] == shape[63])
                return true;
            else return false;
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            XO test = new XO();
             string shape = "| 1 | 2 | 3 |\r\n-------------\r\n| 4 | 5 | 6 |\r\n-------------\r\n| 7 | 8 | 9 |";

            test.Background(shape);            
            Console.WriteLine("\n");
            test.Change('1', shape);
            test.Change('2', shape);
            test.Background(test.Change('3', shape));
            Console.WriteLine("\n");
            string new_shape = test.Change('3', shape);
            if (test.SomeoneWon(new_shape))
                Console.WriteLine("player won!");
            



        }
    }
}
