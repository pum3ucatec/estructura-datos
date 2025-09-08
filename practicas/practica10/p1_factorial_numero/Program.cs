using System;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("Ingrese un número para calcular su factorial: ");
        if (int.TryParse(Console.ReadLine(), out int numero))
        {
            FactorialCalculator calculadora = new FactorialCalculator();
            int resultado = calculadora.CalcularFactorial(numero);
            if(resultado != -1)
            {
                Console.WriteLine($"El factorial de {numero} es: {resultado}");
            }
        }
        else
        {
            Console.WriteLine("Por favor ingrese un número entero.");
        }
    }
}
