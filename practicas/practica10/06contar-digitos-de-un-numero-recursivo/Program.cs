using System;
class Program
{
    public static int ContarDigitosRecursivo(int n)
    {
        if (n == 0)
            return 0;
        return 1 + ContarDigitosRecursivo(n / 10);
    }
    static void Main()
    {
        Console.WriteLine(ContarDigitosRecursivo(0));
        Console.WriteLine(ContarDigitosRecursivo(12345));
        Console.WriteLine(ContarDigitosRecursivo(1234560789));
    }
}