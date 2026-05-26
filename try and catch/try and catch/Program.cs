using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace try_and_catch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("enter your name: ");
                double name = Convert.ToDouble(Console.ReadLine());

            }
            catch(Exception ex)
            {
                Console.WriteLine("error");
            }
        }
    }
}
