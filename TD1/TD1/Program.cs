using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TD1
{
    internal class Program
    {
        class Triangle
        {
            Point _a = new Point();
            Point _b = new Point();
            Point _c = new Point();

            public Triangle()
            {
                
            }

            public void SetTriangle(Point a, Point b, Point c)
            {
                _a.SetPoint(a.X, a.Y);
                _b.SetPoint(b.X, b.Y);
                _c.SetPoint(c.X, c.Y);
            }

            public void Display()
            {
                _a.Display();
                _b.Display();
                _c.Display();
            }

            public void Translate(double x, double y)
            {
                _a.Translate(x, y);
                _b.Translate(x, y);
                _c.Translate(x, y);
            }

            public double SideAB()
            {
                return _a.Distance(_b);
            }
            public double SideBC()
            {
                return _b.Distance(_c);
            }

            public double SideAC()
            {
                return _c.Distance(_a);
            }

            public bool Isosceles()
            {
                if(SideAB() == SideAC() || SideAC() == SideBC() || SideAB() == SideBC())
                    return true;
                return false;
            }

            public bool Equilateral()
            {
                if (SideAB() == SideAC() && SideAB() == SideBC())
                    return true;
                return false;
            }

            public double Perimeter()
            {
                return (SideAB() +  SideBC() + SideAC());
            }
        }
        class Point
        {
            private double _x=0;
            private double _y=0;

            public Point()
            {
                _x = 0;
                _y = 0;
            }

            public double X
            {
                get { return _x; }
                set { _x = value; }
            }

            public double Y
            {
                get { return _y; }
                set { _y = value; }
            }
            public void SetPoint(double x, double y)
            {
                _x=x;
                _y=y;                
            }

            public void Display()
            {
                Console.WriteLine($"({_x}, {_y})");
            }

            public void Translate(double x, double y)
            {
                _x += x;
                _y += y;
            }

            public double Distance(Point point)
            {
                return Math.Sqrt(Math.Pow((point.X - _x), 2) + Math.Pow((point.Y - _y), 2));
            }
        }
        static void Main(string[] args)
        {
            
        }
    }
}
