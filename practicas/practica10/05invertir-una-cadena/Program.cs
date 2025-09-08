using System;
class Programm
{
    public static string InvertirCadenaIterativa(string cadena)
    {
        char[] array = cadena.ToCharArray();
        Array.Reverse(array);
        return new string(array);
    }
    static void Main(string[] args)
    {
        string texto = "Practica Diez";
        string invertida = InvertirCadenaIterativa(texto);
        Console.WriteLine($"Original: {texto}");
        Console.WriteLine($"Invertida: {invertida}");
    }
}