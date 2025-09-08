using System;

class HeapSortMini
{
    public static void HeapSort(int[] arr)
    {
        int n = arr.Length;

        // Construir Max-Heap
        for (int i = n / 2 - 1; i >= 0; i--)
            Heapify(arr, n, i);

        Console.WriteLine("Max-Heap construido:");
        PrintArray(arr);

        // Extraer elementos del heap
        for (int i = n - 1; i >= 0; i--)
        {
            // Intercambiar raíz con último
            int temp = arr[0];
            arr[0] = arr[i];
            arr[i] = temp;

            Console.WriteLine($"Intercambiamos {temp} con {arr[0]}:");
            PrintArray(arr, 0, i);

            Heapify(arr, i, 0);
        }
    }

    static void Heapify(int[] arr, int n, int i)
    {
        int largest = i;
        int left = 2 * i + 1;
        int right = 2 * i + 2;

        if (left < n && arr[left] > arr[largest])
            largest = left;
        if (right < n && arr[right] > arr[largest])
            largest = right;

        if (largest != i)
        {
            int swap = arr[i];
            arr[i] = arr[largest];
            arr[largest] = swap;
            Heapify(arr, n, largest);
        }
    }

    static void PrintArray(int[] arr, int i1 = -1, int i2 = -1)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (i == i1 || i == i2)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write(arr[i] + " ");
                Console.ResetColor();
            }
            else
            {
                Console.Write(arr[i] + " ");
            }
        }
        Console.WriteLine();
    }

    static void Main()
    {
        int[] arr = { 4, 10, 3, 5, 1 };
        Console.WriteLine("Arreglo original:");
        PrintArray(arr);

        HeapSort(arr);

        Console.WriteLine("Arreglo ordenado:");
        PrintArray(arr);
    }
}