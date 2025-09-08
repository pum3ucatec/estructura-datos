using System;
class Program
{
    public static bool BuscarElementoIterativo(int[] arr, int valor)
    {
        foreach (int num in arr)
        {
            if (num == valor)
                return true;
        }
        return false;
    }
    static void Main()
    {
        int[] arreglo = { 10, 20, 30, 40, 50 };
        Console.WriteLine(BuscarElementoIterativo(arreglo, 30));
        Console.WriteLine(BuscarElementoIterativo(arreglo, 0));
    }
}