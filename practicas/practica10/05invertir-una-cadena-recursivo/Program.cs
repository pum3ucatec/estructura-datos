using System;
class Program
{
    public static string InvertirCadenaRecursiva(string cadena)
    {
        if (cadena.Length <= 1)
            return cadena;
        return cadena[cadena.Length - 1] + InvertirCadenaRecursiva(cadena.Substring(0, cadena.Length - 1));
    }
    static void Main(string[] args)
    {
        string texto = "Practica Diez Recursivo";
        string invertida = InvertirCadenaRecursiva(texto);
        Console.WriteLine($"Original: {texto}");
        Console.WriteLine($"Invertida: {invertida}");
    }
}