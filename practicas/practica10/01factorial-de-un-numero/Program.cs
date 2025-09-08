using System;
class Program
{
    public static int FactorialIterativo(int n)
    {
        int resultado = 1;
        for (int i = 1; i <= n; i++)
        {
            resultado *= i;
        }
        return resultado;
    }
    static void Main(string[] args)
    {
        Console.WriteLine(FactorialIterativo(5));
    }
}