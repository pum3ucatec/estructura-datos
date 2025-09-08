using System;
class Program
{
    public static int MCDRecursivo(int a, int b)
    {
        if (b == 0)
            return a;
        return MCDRecursivo(b, a % b);
    }
    static void Main()
    {
        Console.WriteLine(MCDRecursivo(48, 18));
        Console.WriteLine(MCDRecursivo(100, 25));
        Console.WriteLine(MCDRecursivo(17, 13));
    }
}