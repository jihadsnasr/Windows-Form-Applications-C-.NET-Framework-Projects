
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace ma3_ahmad
{
    class saf
    {
        private int _number_of_students;
        private double _Average_gpa;
        static int total_number_of_students = 0;

        public int NumberOfStudents
        {
            get { return _number_of_students; }
        }
        public double Average_gpa
        {
            get { return _Average_gpa; }
        }
        public saf(int number_of_students, double Average_gpa)
        {
            _number_of_students = number_of_students;
            _Average_gpa = Average_gpa;
            total_number_of_students += number_of_students;
        }

        public int Total_Number_of_Students
        {
            get{return total_number_of_students;}
        }
      
        public void DisplayInfo()
        {
            Console.WriteLine($"Heda l saf 3adad tlemeezo {_number_of_students}  wl average gpa {_Average_gpa}");
        }

        public void ModifyNumberOfStudents(int value)
        {
            if (value > 10000 || value < 1)
                Console.WriteLine($"can't have {value} much students.");
            else
            {
                Console.WriteLine($"the new number of students is {value}");
                _number_of_students = value;
            }
        }

        public void ModifyGPA(double value)
        {
            if (value > 4 || value <= 0)
                Console.WriteLine($"can't have {value} gpa.");
            else
            {
                Console.WriteLine($"the new GPA for this class is {value}");
                _Average_gpa = value;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            saf GS = new saf(11, 2.3);

            GS.ModifyNumberOfStudents(12);
            GS.DisplayInfo();
            GS.ModifyGPA(3.9);

            saf LS = new saf(22, 3);

            
        }
    }
}
