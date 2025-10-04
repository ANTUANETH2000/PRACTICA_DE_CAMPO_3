using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PC3_Ejercicio_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese el inicio del rango: ");
            int inicio = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el fin del rango: ");
            int fin = int.Parse(Console.ReadLine());

            Console.WriteLine("Números pares en el rango:");
            for (int i = inicio; i <= fin; i++)
            {
                if (i % 2 == 0)
                    Console.Write(i + " ");
            }
            
        }
    }
}
