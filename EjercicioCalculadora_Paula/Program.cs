using System;
using System.Text; //Importation for the recognition of special symbols

namespace EjercicioCalculadora_Paula
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.OutputEncoding = Encoding.UTF8; //It allows spatial symbols in the text, such as stars, to be seen and recognized.

            // All code must be INSIDE these curly braces
            Console.WriteLine("*☆*――*☆*――*☆* CALCULADORA *☆*――*☆*――*☆*");

            // 1. ask the user to enter a first number
            Console.WriteLine("Introduce el primer numero: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            // 2. ask the user to enter a second number
            Console.WriteLine("Introduce el segundo numero: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            // 3. ask operation
            Console.WriteLine("Seleccione la operación (+, -, *, /):");
            string operacion = Console.ReadLine();

            double resultado = 0;

            // 4. Operation Logic
            switch (operacion)
            {
                case "+":
                    resultado = num1 + num2;
                    break;
                case "-":
                    resultado = num1 - num2;
                    break;
                case "*":
                    resultado = num1 * num2;
                    break;
                case "/":
                    if (num2 != 0)
                    {
                        resultado = num1 / num2;
                    }
                    else
                    {
                        Console.WriteLine("Error: No se puede dividir por cero.");
                    }
                    break;
                default:
                    Console.WriteLine("Operación no válida.");
                    break;
            }

            // 5. show final result
            Console.WriteLine($"El resultado es: {resultado}");

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();

        } // close main
    } // close class
} // close Namespace