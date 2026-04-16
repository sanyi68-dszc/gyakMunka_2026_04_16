using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace feladat1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Melyik a nagyobb?");
            Console.Write("a = ");
            int.TryParse(Console.ReadLine(), out int a);
            Console.Write("b = ");
            int.TryParse(Console.ReadLine(), out int b);
            nagyobbKeres(a, b);
            Console.ReadKey();
        }

        static void nagyobbKeres(int szam1, int szam2)
        {
            if (szam1 >= szam2)
            {
                Console.WriteLine($"A(z) {szam1} a nagyobb!");
            }
            else
            {
                Console.WriteLine($"A(z) {szam2} a nagyobb!");
            }
        }
    }
}
