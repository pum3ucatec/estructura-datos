using System;
class Program
{
    public static int SumaArregloRecursiva(int[] arr, int n)
    {
        if (n == 0)
            return 0;
        return arr[n - 1] + SumaArregloRecursiva(arr, n - 1);
    }
    static void Main()
    {
        int[] arreglo = { 10, 20, 30, 40, 50 };
        Console.WriteLine(SumaArregloRecursiva(arreglo, arreglo.Length));
    }
}