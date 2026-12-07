using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ArbolesDeDecision.BaseDeDatos;
using MySqlConnector;

namespace ArbolesDeDecision
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            MostrarEstadoDeConexion();
            Application.Run(new Form1());
        }

        private static void MostrarEstadoDeConexion()
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(BD.Cadena()))
                {
                    conexion.Open();
                    MessageBox.Show(
                        "La conexión con la base de datos fue exitosa.",
                        "Conexión",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo conectar con la base de datos.\n\nDetalle: " + ex.Message,
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
