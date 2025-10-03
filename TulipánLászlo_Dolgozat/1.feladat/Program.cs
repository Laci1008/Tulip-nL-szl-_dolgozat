using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Egy kg alma ara: ");
            int ar = int.Parse(Console.ReadLine());
            Console.Write("Hany kg almat veszel: ");
            int kg= int.Parse(Console.ReadLine());
            Console.Write($"Ennyi alma ara: {ar*kg} korona");



            Console.ReadKey();
        }
    }
}
