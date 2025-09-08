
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
			SumadorArreglo sumador = new SumadorArreglo(arreglo);
			int suma = sumador.Sumar();
			Console.WriteLine($"La suma de los elementos del arreglo es: {suma}");
		}
	}
