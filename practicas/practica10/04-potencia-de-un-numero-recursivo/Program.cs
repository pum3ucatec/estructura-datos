using System;
class Program
{
    public static int PotenciaRecursiva(int baseNum, int exp)
    {
        if (exp == 0) return 1;
        return baseNum * PotenciaRecursiva(baseNum, exp - 1);
    }
    static void Main(string[] args)
    {
        Console.WriteLine(PotenciaRecursiva(2, 3));
        Console.WriteLine(PotenciaRecursiva(5, 0));
        Console.WriteLine(PotenciaRecursiva(3, 4));
    }
}