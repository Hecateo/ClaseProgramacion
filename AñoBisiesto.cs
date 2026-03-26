using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clase1
{
    internal class AñoBisiesto
    {
        public void ejecutarAño()
        {
            int Año;

            Console.WriteLine("introdusca un año");
            Año = int.Parse(Console.ReadLine());

            if ((Año % 4 == 0)||(Año% 400)==0)
            {
                Console.WriteLine($"El año {Año} es bisiesto");

            }
            else
            {
                Console.WriteLine($"El año {Año} no es bisiesto");
            }
            
        }
    }
}
