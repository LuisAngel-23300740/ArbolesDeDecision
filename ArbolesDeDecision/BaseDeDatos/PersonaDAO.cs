using ArbolesDeDecision.Modelos;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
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

        public static Personas.Persona Buscar(int id)
        {
            MySqlConnection c;
            Personas.Persona persona = null;

            using (c = new MySqlConnection(BD.Cadena()))
            {
                try
                {
                    c.Open();
                    MySqlCommand cmd = c.CreateCommand();
                    cmd.CommandText = "SELECT * FROM personas WHERE id=@id";
                    cmd.Parameters.AddWithValue("@id", id);
                    MySqlDataReader tabla;
                    tabla = cmd.ExecuteReader();

                    if (tabla.Read())
                    {
                        persona = new Personas.Persona();
                        persona.id = tabla.GetInt32(0);
                        persona.nombre = tabla.GetString(1);
                        persona.apellido = tabla.GetString(2);
                        persona.email = tabla.GetString(3);
                        persona.telefono = tabla.GetString(4);
                        persona.fecha_nacimiento = tabla.GetDateTime(tabla.GetOrdinal("fecha_nacimiento"));
                        persona.ciudad = tabla.GetString(6);
                        persona.fecha_registro = tabla.GetDateTime(tabla.GetOrdinal("fecha_registro"));
                        persona.activo = tabla.GetInt32(8);
                        persona.sexo = tabla.GetString(9);
                    }
                    c.Close();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                return persona;
            }
        }
    }
}