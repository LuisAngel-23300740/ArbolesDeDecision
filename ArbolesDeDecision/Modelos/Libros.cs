using System;
using System.Collections.Generic;
using System.Text;

namespace ArbolesDeDecision.Modelos
{
    internal class Libros
    {
        public class Libro
        {
            public int id { get; set; }
            public string Titulo { get; set; }
            public string Autor { get; set; }
            public int Anio { get; set; }
            public int num_paginas { get; set; }
            public string genero { get; set; }

            public Libro()
            {

            }
            public Libro(string titulo, string autor)
            {
                this.Titulo = titulo;
                this.Autor = autor;
            }
        }
    }
}