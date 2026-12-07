using System;
using System.Collections.Generic;
using System.Text;

namespace ArbolesDeDecision.BaseDeDatos
{
    internal class BD
    {
        private const string connectionString =
            "Server=localhost;" +
            "Database=Libreria;" +
            "Uid=Luis;" +
            "Pwd=luigi.11";

        public static string Cadena()
        {
            return connectionString;
        }
    }
}
