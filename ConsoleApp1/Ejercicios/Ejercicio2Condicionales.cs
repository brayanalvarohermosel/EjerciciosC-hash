using System;

namespace Ejercicio
{
    class Ejercicio07
    {
        public static void Ejercicio()
        {
            Console.Write("Introduce una nota: ");
            int note = Convert.ToInt32(Console.ReadLine());

            if (note < 5) { Console.WriteLine("Suspendido"); }
            else if (note >= 5 && note < 7) { Console.WriteLine("Aprobado"); }
            else if (note >= 7 && note < 9) { Console.WriteLine("Notable"); }
            else if (note >= 9 && note <= 10) { Console.WriteLine("Sobresaliente"); }
            else { Console.WriteLine("No es una nota valida"); }
        }
    }
}