using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clase1
{
    internal class Class1
    {
        public void ejecutar()
        {
            float Base, Altura, area, perimetro;

            Console.WriteLine("introdusca una base");
            Base = float.Parse(Console.ReadLine());
            Console.WriteLine("introdusca una altura");
            Altura = float.Parse(Console.ReadLine());

            area = Base * Altura;
            perimetro = (Base + Altura)*2;

            Console.WriteLine($"el area del rectangulo es {area} y el perimetro es {perimetro}");

        }
    }
}
