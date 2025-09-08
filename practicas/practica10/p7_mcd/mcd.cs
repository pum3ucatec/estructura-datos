	public class CalculadoraMCD
	{
		private int a, b;

		public CalculadoraMCD(int a, int b)
		{
			this.a = a;
			this.b = b;
		}

		public int Calcular()
		{
			return MCDRecursivo(a, b);
		}

		private int MCDRecursivo(int x, int y)
		{
			if (y == 0)
				return x;
			return MCDRecursivo(y, x % y);
		}
	}