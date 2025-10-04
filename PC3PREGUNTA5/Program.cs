using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PC3_PREGUNTA_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese nota 1: ");
            double n1 = double.Parse(Console.ReadLine());
            Console.Write("Ingrese nota 2: ");
            double n2 = double.Parse(Console.ReadLine());
            Console.Write("Ingrese nota 3: ");
            double n3 = double.Parse(Console.ReadLine());

            double promedio = (n1 + n2 + n3) / 3;
            Console.WriteLine($"Promedio: {promedio}");

            if (promedio >= 17)
                Console.WriteLine("Excelente");
            else if (promedio >= 13)
                Console.WriteLine("Bueno");
            else if (promedio >= 10)
                Console.WriteLine("Regular");
            else
                Console.WriteLine("Deficiente");
        }
    }
}
