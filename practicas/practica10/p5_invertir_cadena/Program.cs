using System;
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese una cadena: ");
            string entrada = Console.ReadLine();
            InversorCadena inversor = new InversorCadena(entrada);
            string invertida = inversor.Invertir();
            Console.WriteLine($"Cadena invertida: {invertida}");
        }
    }
