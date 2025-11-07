using System;

namespace Ejercicio
{
    public class Ejercicio15
    {
        public static void Ejercicio()
        {
            string[] fruits = ["dragon fruit", "cocaine", "banana", "watermelon"];
            bool exist = false;

            Console.Write("Introduce una fruta: ");
            string word = Console.ReadLine();

            foreach (var fruit in fruits)
            {
                if (fruit.Contains(word))
                {
                    Console.WriteLine("Esta");
                    exist = true;
                    break;
                }
            }

            if (!exist)
            {
                Console.WriteLine("No Esta");
            }

        }
    }
}