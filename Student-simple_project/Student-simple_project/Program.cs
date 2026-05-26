using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_simple_project
{

    class Student
    {
        private string _name;
        private double _gpa;
        private int _grade;

        public Student(string name, int grade)
        {
            _name = name;
            _grade = grade;
        }
        public string Name
        {
            get { return _name; }
        }
        public int Grade
        {
            get { return _grade; }
        }

        public double Gpa
        {
            get { return _gpa; }
        }

        public void Promote()
        {
            if (_grade < 12)
                _grade++;
            else
            {
                Console.WriteLine("You should go to college, no more promotion.");
            }
        }

        public void UpdateGPA(double value)
        {
            if (value <= 4 && value > 0)
                _gpa = value;
            else
                Console.WriteLine("enter a valid value.");

        }
    }



    internal class Program
    {
        static void Main(string[] args)
        {

            Student jihad = new Student("Jihad Nasr", 11);

            jihad.Promote();

            jihad.UpdateGPA(3.5);

            Console.Write($"The following student details: \nName = {jihad.Name}\nGrade = {jihad.Grade}\nGPA = {jihad.Gpa}\n");
        }
    }
}
