using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace class_practice_2

{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();

            Console.WriteLine("Enter name: ");
            student.name = Console.ReadLine();
            Console.WriteLine("Enter age: ");
            student.age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter ID: ");
            student.id = Convert.ToInt32(Console.ReadLine());

            student.DisplayInfo();

            
        }
    }
}
