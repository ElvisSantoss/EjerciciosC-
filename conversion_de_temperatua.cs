using System;

class Program
{
    public static void Main(string[] args)
    {
        float F, C, T;

        Console.WriteLine("Igrese la temperatura: ");
        T = float.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese la conversion que quiere realizar: ");

        Console.WriteLine("1. Conversion de Fahrenheit a Celsius.");
        Console.WriteLine("2. Conversion de Celsius a fahrenheit.");
        int opcion = int.Parse(Console.ReadLine());

        if (opcion == 1)
        {
            C = (T - 32) * 5 / 9;
            Console.WriteLine("La temperatura en grados Celsius es: " + C + "°");
        }
        else if (opcion == 2)
        {
            F = (T * 9 / 5) + 32;
            Console.WriteLine("La temperatura en grados Fahrenheit es: " + F + "°");
        }
        else
        {
            Console.WriteLine("Opcion no disponible");
        }
    }
}