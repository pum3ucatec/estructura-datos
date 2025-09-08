	public class BuscadorArreglo
	{
		private int[] arreglo;

		public BuscadorArreglo(int[] arreglo)
		{
			this.arreglo = arreglo;
		}

		public bool Existe(int valor)
		{
			return BuscarRecursivo(arreglo, valor, arreglo.Length - 1);
		}

		private bool BuscarRecursivo(int[] arr, int valor, int index)
		{
			if (index < 0)
				return false;
			if (arr[index] == valor)
				return true;
			return BuscarRecursivo(arr, valor, index - 1);
		}
	}