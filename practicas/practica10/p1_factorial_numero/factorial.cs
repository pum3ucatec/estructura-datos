public class FactorialCalculator
{
    public int CalcularFactorial(int number)
    {
        if (number < 0)
        {
            Console.WriteLine("No puede ingresar números negativos.");
            return -1;
        }
        else if (number == 0 || number == 1)
        {
            return 1;
        }
        else
        {
            return number * CalcularFactorial(number - 1);
        }
    }
}
