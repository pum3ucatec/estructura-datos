using System;
class Program
{
    public static string DecimalABinarioRecursivo(int n)
    {
        if (n == 0) return "";
        return DecimalABinarioRecursivo(n / 2) + (n % 2);
    }
    static void Main()
    {
        Console.WriteLine(DecimalABinarioRecursivo(10));
        Console.WriteLine(DecimalABinarioRecursivo(7));
        Console.WriteLine(DecimalABinarioRecursivo(2));
        Console.WriteLine(DecimalABinarioRecursivo(0));
    }
}