using System;
class Program
{
    public static int FactorialRecursivo(int n)
    {
        if (n == 0 || n == 1)
        {
            return 1;
        }
        else
        {
            return n * FactorialRecursivo(n - 1);
        }
    }
    static void Main(string[] args)
    {
        Console.WriteLine(FactorialRecursivo(5));
    }
}