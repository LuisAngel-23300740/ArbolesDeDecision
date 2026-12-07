namespace ArbolesDeDecision.arboles
{
    internal class ArbolEdad
    {
        private Nodo<int> raiz;

        public ArbolEdad()
        {
            raiz = new Nodo<int>(MenorIgual, 24);
            raiz.si = new Nodo<int>(0);
            raiz.no = new Nodo<int>(1);
        }

        private static bool MenorIgual(int a, int b)
        {
            return a <= b;
        }

        public int Evaluar(int edad)
        {
            Nodo<int> temp = raiz;

            while (temp.isHoja == false)
            {
                if (temp.Pregunta(edad, temp.corte) == true)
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