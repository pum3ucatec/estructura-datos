
using System;
	class Program
	{
		static void Main(string[] args)
		{
			Console.Write("Ingrese el primer número: ");
			int num1 = int.Parse(Console.ReadLine());
			Console.Write("Ingrese el segundo número: ");
			int num2 = int.Parse(Console.ReadLine());
			CalculadoraMCD calculadora = new CalculadoraMCD(num1, num2);
			int mcd = calculadora.Calcular();
			Console.WriteLine($"El MCD de {num1} y {num2} es: {mcd}");
		}
	}

