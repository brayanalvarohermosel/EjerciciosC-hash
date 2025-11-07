using System;

namespace Ejercicio
{
    class Ejercicio10
    {
        public static void Ejercicio()
        {
            Console.Write("introduce un numero: ");
            int number = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(number + " x " + i + " = " + number * i);
            }
        }
    }
}