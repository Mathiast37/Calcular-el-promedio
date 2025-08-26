using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calcular_el_promedio
{
    class Program
    {
        static void Main(string[] args)
        {
            Decimal n1, n2, n3, r;
            Console.WriteLine("Ingrese 3 números para calcular el promedio ");
            n1 = Convert.ToDecimal(Console.ReadLine());
            n2 = Convert.ToDecimal(Console.ReadLine());
            n3 = Convert.ToDecimal(Console.ReadLine());
            r = (n1 + n2 + n3) / 3;
            Console.WriteLine("El resultado del promedio de estos 3 números es: " + r);
        }
    }
}
