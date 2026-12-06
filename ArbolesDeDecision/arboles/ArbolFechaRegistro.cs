namespace ArbolesDeDecision.arboles
{
    internal class ArbolFechaRegistro
    {
        private Nodo<int> raiz;

        public ArbolFechaRegistro()
        {
            raiz = new Nodo<int>(MenorIgual, 202508);
            raiz.si = new Nodo<int>(1);
            raiz.no = new Nodo<int>(MenorIgual, 202509);

            raiz.no.si = new Nodo<int>(0);
            raiz.no.no = new Nodo<int>(1);
        }

        private static bool MenorIgual(int a, int b)
        {
            return a <= b;
        }

        public int Evaluar(int mesRegistro)
        {
            Nodo<int> temp = raiz;

            while (temp.isHoja == false)
            {
                if (temp.Pregunta(mesRegistro, temp.corte) == true)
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