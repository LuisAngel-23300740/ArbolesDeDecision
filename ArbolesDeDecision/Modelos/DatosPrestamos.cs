using System;
using System.Collections.Generic;
using System.Text;

namespace ArbolesDeDecision.Modelos
{
    internal class DatosPrestamos
    {
        // Los datos de quien se está registrando, que van a revisar los 5 árboles
        public class DatosPrestamo
        {
            public int edad { get; set; }
            public string sexo { get; set; }            // "H" o "M"
            public int mesRegistro { get; set; }        // AAAAMM, por ejemplo 202503 = marzo 2025
            public int diasSolicitados { get; set; }    // 7, 14 o 21
            public string ciudad { get; set; }

            public DatosPrestamo()
            {

            }
            public DatosPrestamo(int edad, string sexo, int mesRegistro, int diasSolicitados, string ciudad)
            {
                this.edad = edad;
                this.sexo = sexo;
                this.mesRegistro = mesRegistro;
                this.diasSolicitados = diasSolicitados;
                this.ciudad = ciudad;
            }
        }
    }
}
