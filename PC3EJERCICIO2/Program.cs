using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PC3_EJERCICIO_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.WriteLine("\nMenú de Figuras:");
                Console.WriteLine("1. Área del cuadrado");
                Console.WriteLine("2. Área del triángulo");
                Console.WriteLine("3. Área del círculo");
                Console.WriteLine("4. Salir");
                Console.Write("Elija una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el lado del cuadrado: ");
                        double lado = double.Parse(Console.ReadLine());
                        Console.WriteLine("Área = " + (lado * lado));
                        break;
                    case 2:
                        Console.Write("Ingrese la base: ");
                        double b = double.Parse(Console.ReadLine());
                        Console.Write("Ingrese la altura: ");
                        double h = double.Parse(Console.ReadLine());
                        Console.WriteLine("Área = " + (b * h / 2));
                        break;
                    case 3:
                        Console.Write("Ingrese el radio: ");
                        double r = double.Parse(Console.ReadLine());
                        Console.WriteLine("Área = " + (Math.PI * r * r));
                        break;
                    case 4:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            } while (opcion != 4);
        }

        
    }
}
