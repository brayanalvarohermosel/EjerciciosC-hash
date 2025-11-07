using System;
namespace Ejercicio
{
    class Ejercicio20
    {
        public static void Average(double[] notas)
        {
            if (notas.Length == 0)
            {
                Console.Write(0);
            }

            double suma = 0;

            foreach (double nota in notas)
            {
                suma += nota;
            }

            System.Console.Write("Media: " + (suma / notas.Length));
        }
    }
}