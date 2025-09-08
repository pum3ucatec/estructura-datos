public class SumadorArreglo
	{
		private int[] arreglo;

		public SumadorArreglo(int[] arreglo)
		{
			this.arreglo = arreglo;
		}
	public int Sumar()
		{
			return SumarRecursivo(arreglo, arreglo.Length - 1);
		}

		private int SumarRecursivo(int[] arr, int index)
		{
			if (index < 0)
				return 0;
			return arr[index] + SumarRecursivo(arr, index - 1);
		}
	}