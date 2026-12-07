using System;

namespace ArbolesDeDecision.arboles
{
    internal class ArbolCiudad
    {
        private Nodo<string> raiz;

        public ArbolCiudad()
        {
            raiz = new Nodo<string>(Igual, "Tlajomulco");
            raiz.si = new Nodo<string>(0);
            raiz.no = new Nodo<string>(1);
        }

        private static bool Igual(string a, string b)
        {
            if (a == null || b == null)
            {
                return false;
            }
            return string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public int Evaluar(string ciudad)
        {
            Nodo<string> temp = raiz;

            while (temp.isHoja == false)
            {
                if (temp.Pregunta(ciudad, temp.corte) == true)
                {
                    temp = temp.si;
                }
                else
                {
                    temp = temp.no;
                }
            }

            return temp.resultado;
        }
    }
}
