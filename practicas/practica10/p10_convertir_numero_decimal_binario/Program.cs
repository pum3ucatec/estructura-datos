using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Ingrese un número decimal: ");
        int numero = int.Parse(Console.ReadLine());
        ConvertidorBinario convertidor = new ConvertidorBinario(numero);
        string binario = convertidor.DecimalABinario();
        Console.WriteLine($"El número {numero} en binario es: {binario}");
    }
}

