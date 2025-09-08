using System;
class Program
{
    public static int ContarDigitosIterativo(int n)
    {
        int contador = 0;
        while (n > 0)
        {
            contador++;
            n /= 10;
        }
        return contador;
    }
    static void Main()
    {
        Console.WriteLine(ContarDigitosIterativo(0));       // 1
        Console.WriteLine(ContarDigitosIterativo(12345));   // 5
        Console.WriteLine(ContarDigitosIterativo(1234567897));   // 10
    }
}