using System;

namespace Ejercicio
{
    class Ejercicio13
    {
        public static void Ejercicio()
        {
            int total = 0;

            int[] numbers = [4, 5, 6, 8, 1];

            foreach (var num in numbers)
            {
                total += num;
            }

            Console.WriteLine("Total: " + total);
        }
    }
}