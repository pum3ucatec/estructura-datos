using System;
class Program
{
    public static string DecimalABinarioIterativo(int n)
    {
        string binario = "";
        while (n > 0)
        {
            binario = (n % 2) + binario;
            n /= 2;
        }
        return binario;
    }
    static void Main()
    {
        Console.WriteLine(DecimalABinarioIterativo(10));
        Console.WriteLine(DecimalABinarioIterativo(7));
        Console.WriteLine(DecimalABinarioIterativo(2));
        Console.WriteLine(DecimalABinarioIterativo(1));
    }
}