using System;

	class Program
	{
		static void Main(string[] args)
		{
			Console.Write("Ingrese el valor de n: ");
			int n = int.Parse(Console.ReadLine());
			Suma sumador = new Suma();
			int suma = sumador.SumarRecursivo(n);
			Console.WriteLine($"La suma de los primeros {n} números naturales es: {suma}");
		}
	}
