using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clase2
{
    internal class Class2
    {
        public void ejecutarTriangulo()
        {
            float Base, Altura, area;

            Console.WriteLine("introdusca una base");
            Base = float.Parse(Console.ReadLine());
            Console.WriteLine("introdusca una altura");
            Altura = float.Parse(Console.ReadLine());

            area = (Base * Altura)/2;

            Console.WriteLine($"el area del rectangulo es {area}");

        }

    }
}
