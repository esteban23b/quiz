// See
// https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main()
    {
        //numeros
        double numero1 = 0;
        double numero2 = 0;

        //resultado
        double resultado = 0;

        // (+ - * /)
        char operacion;

        Console.WriteLine("CALCULADORA\n");

        //segundo nombre
        Console.Write("Digite el primer numero: ");
        numero1 = double.Parse(Console.ReadLine());

        //operación
        Console.Write("Digite la operacion (+, -, *, /): ");
        operacion = char.Parse(Console.ReadLine());

        //segundo número
        Console.Write("Digite el segundo numero: ");
        numero2 = double.Parse(Console.ReadLine());

        //escoge la operacion
        if (operacion == '+')
        {
            resultado = numero1 + numero2;
        }
        else if (operacion == '-')
        {
            resultado = numero1 - numero2;
        }
        else if (operacion == '*')
        {
            resultado = numero1 * numero2;
        }
        else if (operacion == '/')
        {
            //no se divida entre cero
            if (numero2 != 0)
            {
                resultado = numero1 / numero2;
            }
            else
            {
                Console.WriteLine("No se puede dividir entre 0.");
                Console.ReadKey();
                return;
            }
        }
        else
        {
            Console.WriteLine("Operacion no válida.");
            Console.ReadKey();
            return;
        }

        // Mostramos el resultado
        Console.WriteLine("\nEl resultado es: " + resultado);

        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }
}

