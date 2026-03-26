using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clase1
{
    internal class calculadora
    {
        public void ejecutarCalculadora()
        {
            float numero1, numero2,resultado;
            int opcion;
            bool salir = false;
            string eleccion;

            while (salir == false)
            {
                Console.Clear();
                Console.WriteLine("pon el primer numero");
                numero1 = float.Parse(Console.ReadLine());
                Console.WriteLine("pon el segundo numero");
                numero2 = float.Parse(Console.ReadLine());
                Console.WriteLine("elige la operacion que quieres realizar: \n1.suma \n2.resta \n3.multiplicacion \n4.modulo \n5.division");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        resultado = numero1 + numero2;
                        break;
                    case 2:
                        resultado = numero1 - numero2;
                        break;
                    case 3:
                        resultado = numero1 * numero2;
                        break;
                    case 4:
                        resultado = numero1 % numero2;
                        break;
                    case 5:
                        resultado = numero1 / numero2;
                        break;
                    default:
                        resultado = 0;
                        break;

                }
                Console.WriteLine($"el resultado de la escuacion es {resultado}");
                Console.WriteLine($"quieres salir del programa?(si/no)");
                eleccion=Console.ReadLine().ToLower();
                if(eleccion =="si")
                {
                    salir=true;
                }
            }        
        }
    }
}
