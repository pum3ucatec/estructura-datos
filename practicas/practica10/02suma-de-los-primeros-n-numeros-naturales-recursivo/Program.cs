using System;
class Program
{
    public static int SumaRecursiva(int n)
    {
        if (n == 0)
        {
            return 0;
        }
        else
        {
            return n + SumaRecursiva(n - 1);
        }
    }
    static void Main(string[] args)
    {
        Console.WriteLine(SumaRecursiva(10));
    }
}