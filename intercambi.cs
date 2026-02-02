using System;

class Program
{
    static void Main(string[] args)
    {
        int a = 20;
        int b = 10;

        Console.WriteLine("El valor de a es: " + a);
        Console.WriteLine("El valor de b es: " + b);

        a = a + b;
        b = a - b;
        a = a - b;

        Console.WriteLine("Despues del intercambio: ");
        Console.WriteLine("a es igual a: " + a);
        Console.WriteLine("b es igual a:  " + b);
    }
}