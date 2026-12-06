using ArbolesDeDecision.Modelos;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArbolesDeDecision.BaseDeDatos
{
    internal class PrestamoDAO
    {
        public static void Agregar(int id_persona, int id_libro, int dias_solicitados)
        {
            MySqlConnection c;

            using (c = new MySqlConnection(BD.Cadena()))
            {
                try
                {
                    c.Open();
                    MySqlCommand cmd = c.CreateCommand();
                    cmd.CommandText = "INSERT INTO prestamos (id_persona, id_libro, fecha_prestamo, estado, dias_solicitados) " +
                                      "VALUES (@id_persona, @id_libro, CURDATE(), 'Prestado', @dias_solicitados)";
                    cmd.Parameters.AddWithValue("@id_persona", id_persona);
                    cmd.Parameters.AddWithValue("@id_libro", id_libro);
                    cmd.Parameters.AddWithValue("@dias_solicitados", dias_solicitados);
                    cmd.ExecuteNonQuery();
                    c.Close();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
    }
}