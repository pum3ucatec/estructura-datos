using System;
class Program
{
    public static int MCDIterativo(int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }
    static void Main()
    {
        Console.WriteLine(MCDIterativo(48, 18)); // 6
        Console.WriteLine(MCDIterativo(100, 25)); // 25
        Console.WriteLine(MCDIterativo(17, 13));  // 1
    }
}