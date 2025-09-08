using System;
class Program
{
    public static int FibonacciIterativo(int n)
    {
        if (n == 0) return 0;
        if (n == 1) return 1;

        int a = 0, b = 1, temp;

        for (int i = 2; i <= n; i++)
        {
            temp = a + b;
            a = b;
            b = temp;
        }
        return b;
    }
    static void Main(string[] args)
    {
        for (int i = 0; i <= 20; i++)
        {
            Console.WriteLine($"Fibonacci ({i}) = {FibonacciIterativo(i)}");
        }
    }
}