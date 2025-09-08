using System;
class Program
{
    public static bool BuscarElementoRecursivo(int[] arr, int valor, int indice)
    {
        if (indice >= arr.Length)
            return false;
        if (arr[indice] == valor)
            return true;
        return BuscarElementoRecursivo(arr, valor, indice + 1);
    }
    static void Main()
    {
        int[] arreglo = { 10, 20, 30, 40, 50 };
        Console.WriteLine(BuscarElementoRecursivo(arreglo, 50, 0));
        Console.WriteLine(BuscarElementoRecursivo(arreglo, 100, 0));
    }
}