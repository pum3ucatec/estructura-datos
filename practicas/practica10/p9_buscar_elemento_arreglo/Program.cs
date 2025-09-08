
using System;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("Ingrese la cantidad de elementos del arreglo: ");
        int n = int.Parse(Console.ReadLine());
        int[] arreglo = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Elemento [{i}]: ");
            arreglo[i] = int.Parse(Console.ReadLine());
        }
        Console.Write("Ingrese el número a buscar: ");
        int valor = int.Parse(Console.ReadLine());
        BuscadorArreglo buscador = new BuscadorArreglo(arreglo);
        bool existe = buscador.Existe(valor);
        if (existe)
            Console.WriteLine($"El número {valor} SÍ existe en el arreglo.");
        else
            Console.WriteLine($"El número {valor} NO existe en el arreglo.");
    }
}

