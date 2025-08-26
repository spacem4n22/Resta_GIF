using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resta_GIF
{
    class Program
    {
        static void Main(string[] args)
        {
            float al, u, cr;
            Console.Write("Ingrese 2 números: ");
            al = float.Parse(Console.ReadLine());
            u = float.Parse(Console.ReadLine());
            cr = al / u;
            Console.Write("El resultado de la divición es: " + cr);
        }
    }
}
