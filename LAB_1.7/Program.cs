using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_1._7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Give me TWO Integer:");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            if (a != b)
            {
                Console.WriteLine(a + ", " + b + " Not equal");
            }
            else if (a < b)
            {
                Console.WriteLine(a + " Is smaller Than " + b);
            }
            else if (a <= b)
            {
                Console.WriteLine(a + "Is smaller or equal to " + b);
            }
        }
    }
}
