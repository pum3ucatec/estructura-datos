using System;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("Ingrese la base: ");
        int b = int.Parse(Console.ReadLine());
        Console.Write("Ingrese el exponente: ");
        int e = int.Parse(Console.ReadLine());

        Potencia potencia = new Potencia();
        int resultado = potencia.Calcular(b,e);
        Console.WriteLine($"{b}^{e} = {resultado}");
    }
}