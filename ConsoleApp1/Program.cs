using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const double phi = 3.14;
            double r, l;
            Console.Write("Jari-jari ;");
            r = double.Parse(Console.ReadLine());
            l = phi * r * r;
            Console.Write("Luas Lingkaran :{0}", l);
            Console.ReadKey();
        }
    }
}
