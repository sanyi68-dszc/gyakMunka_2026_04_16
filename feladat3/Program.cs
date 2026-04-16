using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace feladat3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Hány prímszámot kérsz? ");//
            int.TryParse(Console.ReadLine(), out int n);
            primszamKiiras(n);
            Console.ReadKey();
        }

        static void primszamKiiras(int szam)
        {
            int aktualisSzam = 1;
            int osztokSzama = 0;
            int[] primszamok = new int[szam];
            int index = 0;
            do
            {
                for (int i = 1; i <= aktualisSzam; i++)
                {
                    if (aktualisSzam % i == 0)
                    {
                        osztokSzama++;
                    }
                }
                if (osztokSzama == 2)
                {
                    primszamok[index] = aktualisSzam;
                    index++;
                }
                osztokSzama = 0;
                aktualisSzam++;
            } while (index != szam);
            Console.WriteLine($"Az első {szam} prímszám: {String.Join(", ",primszamok)}");
        }
    }
}
