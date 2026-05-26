using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace class_practice_2
{
    public class Student
    {
        public int id;
        public string name;
        public int age;

        public void DisplayInfo()
        {
            Console.WriteLine("Name: " + name + "\nAge: " + age + "\nID: " + id);
        }
    }
}
