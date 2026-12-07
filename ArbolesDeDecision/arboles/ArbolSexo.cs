using System;

namespace ArbolesDeDecision.arboles
{
    internal class ArbolSexo
    {
        private Nodo<string> raiz;

        public ArbolSexo()
        {
            raiz = new Nodo<string>(Igual, "H");
            raiz.si = new Nodo<string>(1);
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

        public int Evaluar(string sexo)
        {
            Nodo<string> temp = raiz;

            while (temp.isHoja == false)
            {
                if (temp.Pregunta(sexo, temp.corte) == true)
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
