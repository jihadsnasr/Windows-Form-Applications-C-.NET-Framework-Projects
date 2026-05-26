using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test105
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char a = 'e';

            String b = Convert.ToString(a);

            Console.WriteLine(b.GetType());

            String x = "false";
            bool j = Convert.ToBoolean(x);
            Console.WriteLine(j);


            Console.WriteLine(b);
            Console.ReadKey();
        }
    }
}
