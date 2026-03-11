using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_1._6
{
    internal class Program
    {
        static double Area(double x, double y)
        {
              return x * y;
        }
        static double Perimeter(double x,double y)
        {
            return 2 * (x + y);
        }
        static void Main(string[] args)
        {
            double a = 5.6, b = 8.5;
            Console.WriteLine("Area:"+Area(a, b));
            Console.WriteLine("Perimeter:"+Perimeter(a,b));
        }
    }
}
