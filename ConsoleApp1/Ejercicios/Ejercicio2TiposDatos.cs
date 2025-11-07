using System;

namespace Ejercicio
{
    class Ejercicio04
    {
        public static void Ejercicio()
        {
            Console.Write("numero 1: ");
            int num1 = Convert.ToInt32(Console.ReadLine());
            
            Console.Write("numero 2: ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Suma: " + (num1 + num2));
            Console.WriteLine("Resta: " + (num1 - num2));
            Console.WriteLine("Multiplicación: " + (num1 * num2));
            Console.WriteLine("División: " + (num1 / num2));
            Console.WriteLine("Residuo: " + (num1 % num2));
        }
    }
}