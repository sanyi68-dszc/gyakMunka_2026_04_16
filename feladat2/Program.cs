using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace feladat2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Kérek egy számot: ");
            int.TryParse(Console.ReadLine(), out int n);
            Console.WriteLine($"{n}! = {faktorialisSzamit(n)}");
            Console.ReadKey();
        }

        static int faktorialisSzamit(int szam)
        {
            int faktorialis = 1;
            do
            {
                faktorialis *= szam;
                szam--;
            } while (szam != 0);
            return faktorialis;
        }
    }
}
