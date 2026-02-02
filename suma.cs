using System;

class Program
{
    static void Main(string[] args)
    {
        int num1, num2, num3, num4, num5;

        Console.WriteLine("Ingrese un numero: ");
        num1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese otro numero: ");
        num2 = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese un numero: ");
        num3 = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese un numero: ");
        num4 = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese un numero: ");
        num5 = int.Parse(Console.ReadLine());

        int suma = num1 + num2 + num3 + num4 + num5;

        Console.WriteLine("El resultado de la suma es: " + suma);
    }
}