using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_1._9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("GIVE ME TWO VALUES:");
            double a = double.Parse(Console.ReadLine());
            double b = double.Parse(Console.ReadLine());
            if (a > 0 && a < 1 && b > 0 && b < 1)
            {
                Console.WriteLine("true");
            }
            else
            {
                Console.WriteLine("false");
            }
        }
    }
}
