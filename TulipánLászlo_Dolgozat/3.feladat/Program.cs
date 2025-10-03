using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Add meg a neved: ");
            string nev = Console.ReadLine();
            Console.Write("Add meg a korod: ");
            int kor = int.Parse(Console.ReadLine());

            if (kor>=18)
            {
                Console.Write($"{nev} nagykoru");
            }
            else if (kor<18 && kor>0)
            {
                Console.Write($"{nev} kiskoru");
            }
            else
            {
                Console.Write("Hibás adat");
            }



            Console.ReadKey();
        }
    }
}
