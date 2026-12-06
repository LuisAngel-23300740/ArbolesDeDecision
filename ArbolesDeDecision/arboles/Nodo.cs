namespace ArbolesDeDecision.arboles
{
    public class Nodo<T>
    {
        public delegate bool DecisionPregunta(T a, T b);
        public DecisionPregunta Pregunta;
        public T corte;
        public bool isHoja;
        public int resultado;
        public Nodo<T> no;
        public Nodo<T> si;

        public Nodo(DecisionPregunta Pregunta, T corte)
        {
            this.Pregunta = Pregunta;
            this.corte = corte;
            isHoja = false;
            no = null;
            si = null;
        }

        // Nodo hoja: 1 = devuelve, 0 = no devuelve
        public Nodo(int resultado)
        {
            this.resultado = resultado;
            isHoja = true;
            Pregunta = null;
            no = null;
            si = null;
        }
    }
}