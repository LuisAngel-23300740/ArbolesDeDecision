using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ArbolDeDecision.models
{
    public class Nodo<T>
    {
        public delegate bool DecisionPregunta(T a, T b);
        public DecisionPregunta Pregunta;
        public Nodo<T>? no;
        public Nodo<T>? si;

        public Nodo(DecisionPregunta Pregunta){
            this.Pregunta = Pregunta;
            no = null;
            si = null;
        }
    }
}