using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> szamok = new List<int>();
            Random r = new Random();
            for (int i = 0; i < 20; i++)
            {
                int vSzamok = r.Next(1, 21);
                szamok.Add(vSzamok);
            }
            Console.Write("Generalt szamok: ");
            Console.WriteLine($"{string.Join(" ", szamok)}");

            int szamlalo0 = 0;
            for (int i = 0; i < szamok.Count; i++)
            {
                if (i%2==0)
                {
                    szamlalo0++;
                }
            }
            Console.WriteLine($"Paros szamok: {szamlalo0}");
            int szamlalo1 = 0;
            for (int i = 0; i < szamok.Count; i++)
            {
                if (i % 2 == 1)
                {
                    szamlalo1++;
                }
            }
            Console.Write($"Paratlan szamok: {szamlalo1}");




            Console.ReadKey();
        }
    }
}
