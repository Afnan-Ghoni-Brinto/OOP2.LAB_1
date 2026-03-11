using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_1._4
{
    internal class Program
    {
        static double sum(double x, double y) { 
        return x + y;
        }
        static double sub(double x, double y)
        {
            return x - y;
        }
        static double div(double x, double y)
        {
            return x / y;
        }
        static double mul(double x, double y)
        {
            return x * y;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("SUM:" + sum(2, 3));
            Console.WriteLine("SUB:" + sub(4, 3));
            Console.WriteLine("DIV:" + div(5, 3));
            Console.WriteLine("MUL:" + mul(2, 3));
        }
    }
}
