using System;

namespace Ejercicio
{
    class Ejercicio14
    {
        public static void Ejercicio()
        {
            int max = 0;

            int[] numbers = [4, 2, 6, 8, 1];

            foreach (var num in numbers)
            {
                if (num > max)
                {
                max = num;
                }
            }

            Console.WriteLine("El numero mayor de la array es: " + max);
        }
    }
}