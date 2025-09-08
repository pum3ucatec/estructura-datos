using System;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("Ingrese un número positivo: ");
        int numero = int.Parse(Console.ReadLine());
        ContadorDigitos contador = new ContadorDigitos(numero);
        int cantidad = contador.Contar();
        Console.WriteLine($"El número {numero} tiene {cantidad} dígitos.");
    }

}