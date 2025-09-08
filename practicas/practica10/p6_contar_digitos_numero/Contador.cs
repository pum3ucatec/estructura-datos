 public class ContadorDigitos
    {
        private int numero;

        public ContadorDigitos(int numero)
        {
            this.numero = numero;
        }
        public int Contar()
        {
            return ContarRecursivo(numero);
        }

        private int ContarRecursivo(int n)
        {
            if (n < 10)
                return 1;
            return 1 + ContarRecursivo(n / 10);
        }
    }