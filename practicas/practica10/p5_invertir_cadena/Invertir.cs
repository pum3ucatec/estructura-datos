public class InversorCadena
    {
        private string cadena;

        public InversorCadena(string cadena)
        {
            this.cadena = cadena;
        }
        public string Invertir()
        {
            return InvertirString(cadena);
        }
        private string InvertirString(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length == 1)
                return s;
            return InvertirString(s.Substring(1)) + s[0];
        }
    }