using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_1._8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string a = "Afnan";
            Console.Write("Reversed: ");
            for(int i = a.Length-1; i >= 0; i--)
            {
                Console.Write(a[i]);
            }
        }
    }
}
