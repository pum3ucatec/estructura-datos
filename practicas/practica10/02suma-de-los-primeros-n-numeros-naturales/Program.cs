using System;
class Program
{
    public static int SumaIterativa(int n)
{
    int suma = 0;
    for (int i = 1; i <= n; i++)
    {
        suma += i;
    }
    return suma;
}
    static void Main(string[] args)
    {
        Console.WriteLine(SumaIterativa(10));
    }
}