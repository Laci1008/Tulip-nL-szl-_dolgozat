using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Add meg az elso szamot: ");
            int elso = int.Parse(Console.ReadLine());
            Console.Write("Add meg a masodik szamot: ");
            int masodik = int.Parse(Console.ReadLine());
            Console.WriteLine();
            Console.WriteLine($"{elso} : {masodik}= {elso/masodik}, maradek={elso%masodik}");




            Console.ReadKey();
        }
    }
}
