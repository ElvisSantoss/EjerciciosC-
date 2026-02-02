using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        double a, b, c, prom;

        Console.WriteLine("Ingrese un valor: ");
        a = double.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese otro valor: ");
        b = double.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese otro valor: ");
        c = double.Parse(Console.ReadLine());

        prom = (a+b+c)/3;

        Console.WriteLine("El promedio de los valores es: "+prom);
    }
}