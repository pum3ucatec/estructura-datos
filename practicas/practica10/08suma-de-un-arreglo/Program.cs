using System;
class Program
{
    public static int SumaArregloIterativa(int[] arr)
    {
        int suma = 0;
        foreach (int num in arr)
        {
            suma += num;
        }
        return suma;
    }
    static void Main()
    {
        int[] arreglo = { 5, 15, 7, 10, 9 };
        Console.WriteLine(SumaArregloIterativa(arreglo));
    }
}