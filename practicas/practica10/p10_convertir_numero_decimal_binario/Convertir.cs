public class ConvertidorBinario
	{
		private int numero;

		public ConvertidorBinario(int numero)
		{
			this.numero = numero;
		}

		public string DecimalABinario()
		{
			if (numero == 0) return "0";
			return DecimalABinarioRecursivo(numero);
		}

		private string DecimalABinarioRecursivo(int n)
		{
			if (n == 0)
				return "";
			return DecimalABinarioRecursivo(n / 2) + (n % 2).ToString();
		}
	}
