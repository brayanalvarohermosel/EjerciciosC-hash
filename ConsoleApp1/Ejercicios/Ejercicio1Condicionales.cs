using System;

namespace Ejercicio
{
    class Ejercicio06
    {
        public static void Ejercicio()
        {
            Console.Write("Introduce tu edad: ");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age >= 18) { Console.WriteLine("Es mayor de edad"); }
            else { Console.WriteLine("Es menor de edad"); }
        }
    }
}