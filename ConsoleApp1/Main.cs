using System;
using Ejercicio;

namespace Main
{
    class Ejercicios
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Introduce el ejercicio que quieres ejecutar:");
            int exercice = Convert.ToInt32(Console.ReadLine());

            switch (exercice)
            {
                case 1:
                    Ejercicio01.Ejercicio();
                    break;
                case 2:
                    Ejercicio02.Ejercicio();
                    break;
                case 3:
                    Ejercicio03.Ejercicio();
                    break;
                case 4:
                    Ejercicio04.Ejercicio();
                    break;
                case 5:
                    Ejercicio05.Ejercicio();
                    break;
                case 6:
                    Ejercicio06.Ejercicio();
                    break;
                case 7:
                    Ejercicio07.Ejercicio();
                    break;
                case 8:
                    Ejercicio08.Ejercicio();
                    break;
                case 9:
                    Ejercicio09.Ejercicio();
                    break;
                case 10:
                    Ejercicio10.Ejercicio();
                    break;
                case 11:
                    Ejercicio11.Ejercicio();
                    break;
                case 12:
                    Ejercicio12.Ejercicio();
                    break;
                case 13:
                    Ejercicio13.Ejercicio();
                    break;
                case 14:
                    Ejercicio14.Ejercicio();
                    break;
                case 15:
                    Ejercicio15.Ejercicio();
                    break;
                case 16:
                    Ejercicio16.Ejercicio();
                    break;
                case 17:
                    Ejercicio17.Greet();
                    break;
                case 18:
                    Ejercicio18.Sum(2, 5);
                    break;
                case 19:
                    Ejercicio19.IsEvent(2);
                    Ejercicio19.IsEvent(3);
                    break;
                case 20:
                    double[] notas = [4.5, 5.5];
                    Ejercicio20.Average(notas);
                    break;

                default:
                    Console.WriteLine("Ese ejercicio no estaba en el pdf Alberto");
                    break;
            }
        }
    }
}