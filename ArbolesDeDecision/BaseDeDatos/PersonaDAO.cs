using ArbolesDeDecision.Modelos;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArbolesDeDecision.BaseDeDatos
{
    internal class PersonaDAO
    {
        public static int Agregar(Personas.Persona persona)
        {
            MySqlConnection c;
            int id = -1;

            using (c = new MySqlConnection(BD.Cadena()))
            {
                try
                {
                    c.Open();
                    MySqlCommand cmd = c.CreateCommand();
                    cmd.CommandText = "INSERT INTO personas (nombre, apellido, email, telefono, fecha_nacimiento, ciudad, activo, sexo) " +
                                      "VALUES (@nombre, @apellido, @email, @telefono, @fecha_nacimiento, @ciudad, @activo, @sexo)";
                    cmd.Parameters.AddWithValue("@nombre", persona.nombre);
                    cmd.Parameters.AddWithValue("@apellido", persona.apellido);
                    cmd.Parameters.AddWithValue("@email", persona.email);
                    cmd.Parameters.AddWithValue("@telefono", persona.telefono);
                    cmd.Parameters.AddWithValue("@fecha_nacimiento", persona.fecha_nacimiento);
                    cmd.Parameters.AddWithValue("@ciudad", persona.ciudad);
                    cmd.Parameters.AddWithValue("@activo", persona.activo);
                    cmd.Parameters.AddWithValue("@sexo", persona.sexo);
                    cmd.ExecuteNonQuery();
                    id = (int)cmd.LastInsertedId;
                    c.Close();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                return id;
            }
        }
    }
}