using System;
namespace Ejercicio
{
    class Ejercicio16
    {
        public static void Ejercicio()
        {
            Random random = new Random();
        int[] number = new int[10];

        for (int i = 0; i < number.Length; i++)
        {
            number[i] = random.Next(1, 101);
        }

        Console.WriteLine("Números generados:");
        foreach (int num in number)
        {
            Console.Write(num + " ");
        }

        Console.WriteLine("\n\nNúmeros pares:");
        foreach (int num in number)
        {
            if (num % 2 == 0)
            {
                Console.Write(num + " ");
            }
        }
        }
    }
}