using System;
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese el valor de n: ");
            int n = int.Parse(Console.ReadLine());
            Fibonacci serieFibonacci = new Fibonacci();
            int resultado = serieFibonacci.CalcularFibonacci(n);
            Console.WriteLine($"El {n}º número en la secuencia de Fibonacci es: {resultado}");
        }
    }