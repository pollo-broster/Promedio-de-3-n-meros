using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promedio_de_3_números
{
    class Program
    {
        static void Main(string[] args)
        {
            float num1, num2, num3,ttal;
            Console.Write("Ingrese 3 número: ");
            num1 = float.Parse(Console.ReadLine());
            num2 = float.Parse(Console.ReadLine());
            num3 = float.Parse(Console.ReadLine());
            ttal = (num1 + num2 + num3) / 3;
            Console.Write("El promedio de estos 3 números es: " + ttal);
        }
    }
}
