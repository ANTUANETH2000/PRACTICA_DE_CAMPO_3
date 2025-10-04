using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio_3_semana2
{
    internal class Program
    {
        static void Main(string[] args)
        {
           double salario;
          Console.WriteLine("Escribe el salario: ");
           salario = double.Parse(Console.ReadLine());
            if (salario < 1200)
            {
                Console.WriteLine("El salario es Bajo");

            }
            else if (salario <= 2500)
                 {
                Console.WriteLine("El salario es Medio");
            }
            else
            { Console.WriteLine("El salario es Alto");
                }
        

        }
    }
}
