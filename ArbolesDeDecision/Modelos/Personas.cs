using System;
using System.Collections.Generic;
using System.Text;

namespace ArbolesDeDecision.Modelos
{
    internal class Personas
    {
        public class Persona
        {
            public int id { get; set; }
            public string nombre { get; set; }
            public string apellido { get; set; }
            public string email { get; set; }
            public string telefono { get; set; }
            public DateTime fecha_nacimiento { get; set; }
            public string ciudad { get; set; }
            public DateTime fecha_registro { get; set; }
            public bool activo { get; set; }
            public string sexo { get; set; }

            public Persona()
            {

            }
            public Persona(string nombre, string apellido, string email, string telefono, DateTime fecha_nacimiento, string ciudad, string sexo)
            {
                this.nombre = nombre;
                this.apellido = apellido;
                this.email = email;
                this.telefono = telefono;
                this.fecha_nacimiento = fecha_nacimiento;
                this.ciudad = ciudad;
                this.sexo = sexo;
                this.activo = true;
            }
        }
    }
}