class Fibonacci
    {
        public int CalcularFibonacci(int n)
        {
            if (n <= 1)
                return n;
            return CalcularFibonacci(n - 1) + CalcularFibonacci(n - 2);
        }
    }