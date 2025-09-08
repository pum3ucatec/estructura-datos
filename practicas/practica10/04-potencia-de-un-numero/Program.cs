using System;
class Program
{
    public static int PotenciaIterativa(int baseNum, int exp)
    {
        int resultado = 1;
        for (int i = 1; i <= exp; i++)
        {
            resultado *= baseNum;
        }
        return resultado;
    }
    static void Main(string[] args)
    {
        Console.WriteLine(PotenciaIterativa(2, 3));
        Console.WriteLine(PotenciaIterativa(5, 0));
        Console.WriteLine(PotenciaIterativa(3, 4));
    }
}