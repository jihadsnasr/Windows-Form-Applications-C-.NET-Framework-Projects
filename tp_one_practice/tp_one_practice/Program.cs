using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tp_one_practice
{
    class Point
    {
        private double x;
        private double y;

        public Point()
        {
            x = 0;
            y = 0;
        }

        public double X
        {
            get { return x; }
            set { x = value; }
        }

        public double Y
        {
            get { return y; }
            set { y = value; }
        }

        public void SetPoint()
        {
            Console.WriteLine("enter x: ");
            x = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("enter y: ");
            y = Convert.ToDouble(Console.ReadLine());

        }

        public void Display()
        {
            Console.WriteLine($"The current coordinates: ({x}, {y})");
        }

        public void Translate(double x, double y)
        {
            this.x += x;
            this.y += y;
        }

        public double Distance(Point point)
        {
            return Math.Sqrt(Math.Pow(point.X - x, 2) + Math.Pow(point.Y - y, 2));
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Point p = new Point();
            p.X = 10;
            p.Y = 10;
            p.Display();
            p.Translate(1, 3);
            p.Display();

            Point p2 = new Point();

            p2.X = 15;
            p2.Y = 19;

            p2.Display();
            Console.WriteLine(p2.Distance(p));
        }
    }
}