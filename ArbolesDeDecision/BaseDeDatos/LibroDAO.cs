using ArbolesDeDecision.Modelos;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArbolesDeDecision.BaseDeDatos
{
    internal class LibroDAO
    {
        // Busca un libro por su id. Si no existe regresa null
        public static Libros.Libro Buscar(int id)
        {
            MySqlConnection c;
            Libros.Libro libro = null;

            using (c = new MySqlConnection(BD.Cadena()))
            {
                try
                {
                    c.Open();
                    MySqlCommand cmd = c.CreateCommand();
                    cmd.CommandText = "SELECT * FROM libros WHERE id=@id";
                    cmd.Parameters.AddWithValue("@id", id);
                    MySqlDataReader tabla;
                    tabla = cmd.ExecuteReader();

                    if (tabla.Read())
                    {
                        libro = new Libros.Libro();
                        libro.id = tabla.GetInt32(0);
                        libro.Titulo = tabla.GetString(1);
                        libro.Autor = tabla.GetString(2);
                        libro.Anio = tabla.GetInt32(3);
                        libro.num_paginas = tabla.GetInt32(4);
                        libro.genero = tabla.GetString(5);
                    }
                    c.Close();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                return libro;
            }
        }
    }
}