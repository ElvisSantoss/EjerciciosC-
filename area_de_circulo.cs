using System;

class Program
{
    static void Main(string[] args)
    {

        double radio, area;

        Console.WriteLine("Ingrese el radio del circulo: ");
        radio = double.Parse(Console.ReadLine());

        area = Math.PI*radio*radio;

        Console.WriteLine("El radio de el circulo es: "+ radio);
        Console.WriteLine("");
        Console.WriteLine("El area del circulo es: "+ area);
    }
}