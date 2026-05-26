using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace try_and_catch_exeptions_practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter a number x: ");
                int x = Convert.ToInt32(Console.ReadLine());
                Console.Write("Enter a number y: ");
                int y = Convert.ToInt32(Console.ReadLine());
                double z = x / y;
            }

           

            catch(DivideByZeroException e)
            {
                Console.WriteLine("Can't divide by 0.");
            }
            
             catch(Exception e) 
            {
                Console.WriteLine("Invalid input.");
            }
        }
    }
}
