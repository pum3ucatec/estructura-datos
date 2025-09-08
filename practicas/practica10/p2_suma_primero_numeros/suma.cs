class Suma
	{
		public int SumarRecursivo(int n)
		{
			if (n <= 0)
				return 0;
			return n + SumarRecursivo(n - 1);
		}
	}