using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_1._2
{
    internal class Program
    {
        static double sub(double x,double y)
        {
            return x - y; 
        }
        static void Main(string[] args)
        {
            Console.WriteLine("sub:" + sub(10, 5));
        }
    }
}
