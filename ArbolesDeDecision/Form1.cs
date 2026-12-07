using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ArbolesDeDecision.BaseDeDatos;
using ArbolesDeDecision.Modelos;

namespace ArbolesDeDecision
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            LimpiarDatos();

            Libros.Libro libro = LibroDAO.Buscar((int)nudId.Value);

            if (libro == null)
            {
                MessageBox.Show(
                    "No se encontró un libro con ese ID.",
                    "Búsqueda",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            txtTitulo.Text = libro.Titulo;
        }

        private void LimpiarDatos()
        {
            txtTitulo.Clear();
        }

        /*
        private void btnAgregarPersona_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtCiudad.Text) ||
                cmbSexo.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Completa todos los datos de la persona.",
                    "Datos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (dtpFechaNacimiento.Value.Date > DateTime.Today)
            {
                MessageBox.Show(
                    "La fecha de nacimiento no puede ser futura.",
                    "Fecha inválida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Personas.Persona persona = new Personas.Persona(
                txtNombre.Text.Trim(),
                txtApellido.Text.Trim(),
                txtEmail.Text.Trim(),
                txtTelefono.Text.Trim(),
                dtpFechaNacimiento.Value.Date,
                txtCiudad.Text.Trim(),
                cmbSexo.SelectedItem.ToString());

            int id = PersonaDAO.Agregar(persona);

            if (id > 0)
            {
                MessageBox.Show(
                    "La persona se agregó correctamente. ID: " + id,
                    "Persona agregada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LimpiarPersona();
            }
            else
            {
                MessageBox.Show(
                    "No se pudo agregar la persona.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        */
        private void btnAgregarPrestamo_Click(object sender, EventArgs e)
        {
            if (nudIdPersona.Value <= 0 || nudIdLibroPrestamo.Value <= 0)
            {
                MessageBox.Show(
                    "Indica un ID válido para la persona y el libro.",
                    "Datos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            PrestamoDAO.Agregar(
                (int)nudIdPersona.Value,
                (int)nudIdLibroPrestamo.Value,
                (int)nudDiasSolicitados.Value);

            MessageBox.Show(
                "El préstamo se agregó correctamente.",
                "Préstamo agregado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            nudIdPersona.Value = 0;
            nudIdLibroPrestamo.Value = 0;
            nudDiasSolicitados.Value = 7;
        }

        /*
        private void LimpiarPersona()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtEmail.Clear();
            txtTelefono.Clear();
            txtCiudad.Clear();
            cmbSexo.SelectedIndex = -1;
            dtpFechaNacimiento.Value = DateTime.Today;
        }
        */
    }
}
