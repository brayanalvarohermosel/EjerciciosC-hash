using System;

namespace Ejercicio
{
    class Ejercicio11
    {
        public static void Ejercicio()
        {

            int positive = 0;

            Console.Write("Introduce un numero: ");
            int number = Convert.ToInt32(Console.ReadLine());

            while (number >= 0)
            {
                Console.Write("Introduce otro numero: ");
                number = Convert.ToInt32(Console.ReadLine());

                if (number >= 0) { positive++; }
            }

            Console.WriteLine("Numeros positivos itroducidos: " + positive);
        }
    }
}