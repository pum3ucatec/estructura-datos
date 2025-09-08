public class Potencia
{
    public int Calcular(int b, int e)
    {
        if (e == 0)
            return 1;
        if (e < 0)
            throw new ArgumentException("El exponente debe ser mayor o igual a cero.");
        return b * Calcular(b, e - 1);
    }
}
