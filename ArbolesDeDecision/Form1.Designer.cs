namespace ArbolesDeDecision
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblId = new System.Windows.Forms.Label();
            this.nudId = new System.Windows.Forms.NumericUpDown();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.lblAutor = new System.Windows.Forms.Label();
            this.txtAutor = new System.Windows.Forms.TextBox();
            this.lblAnio = new System.Windows.Forms.Label();
            this.txtAnio = new System.Windows.Forms.TextBox();
            this.lblPaginas = new System.Windows.Forms.Label();
            this.txtPaginas = new System.Windows.Forms.TextBox();
            this.lblGenero = new System.Windows.Forms.Label();
            this.txtGenero = new System.Windows.Forms.TextBox();
            /* Sección para agregar personas comentada temporalmente.
            this.grpPersona = new System.Windows.Forms.GroupBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblApellido = new System.Windows.Forms.Label();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblFechaNacimiento = new System.Windows.Forms.Label();
            this.dtpFechaNacimiento = new System.Windows.Forms.DateTimePicker();
            this.lblCiudad = new System.Windows.Forms.Label();
            this.txtCiudad = new System.Windows.Forms.TextBox();
            this.lblSexo = new System.Windows.Forms.Label();
            this.cmbSexo = new System.Windows.Forms.ComboBox();
            this.btnAgregarPersona = new System.Windows.Forms.Button();
            */
            this.grpPrestamo = new System.Windows.Forms.GroupBox();
            this.lblIdPersona = new System.Windows.Forms.Label();
            this.nudIdPersona = new System.Windows.Forms.NumericUpDown();
            this.lblIdLibroPrestamo = new System.Windows.Forms.Label();
            this.nudIdLibroPrestamo = new System.Windows.Forms.NumericUpDown();
            this.lblDiasSolicitados = new System.Windows.Forms.Label();
            this.nudDiasSolicitados = new System.Windows.Forms.NumericUpDown();
            this.btnAgregarPrestamo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdPersona)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdLibroPrestamo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDiasSolicitados)).BeginInit();
            this.grpDatos.SuspendLayout();
            this.grpPrestamo.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(32, 31);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(72, 15);
            this.lblId.TabIndex = 0;
            this.lblId.Text = "ID del libro:";
            // 
            // nudId
            // 
            this.nudId.Location = new System.Drawing.Point(110, 29);
            this.nudId.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            this.nudId.Name = "nudId";
            this.nudId.Size = new System.Drawing.Size(120, 23);
            this.nudId.TabIndex = 1;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(248, 28);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(94, 25);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // grpDatos
            // 
            this.grpDatos.Controls.Add(this.txtGenero);
            this.grpDatos.Controls.Add(this.lblGenero);
            this.grpDatos.Controls.Add(this.txtPaginas);
            this.grpDatos.Controls.Add(this.lblPaginas);
            this.grpDatos.Controls.Add(this.txtAnio);
            this.grpDatos.Controls.Add(this.lblAnio);
            this.grpDatos.Controls.Add(this.txtAutor);
            this.grpDatos.Controls.Add(this.lblAutor);
            this.grpDatos.Controls.Add(this.txtTitulo);
            this.grpDatos.Controls.Add(this.lblTitulo);
            this.grpDatos.Location = new System.Drawing.Point(32, 78);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(520, 100);
            this.grpDatos.TabIndex = 3;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos del libro";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(20, 35);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(42, 15);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Título:";
            // 
            // txtTitulo
            // 
            this.txtTitulo.Location = new System.Drawing.Point(115, 32);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.ReadOnly = true;
            this.txtTitulo.Size = new System.Drawing.Size(370, 23);
            this.txtTitulo.TabIndex = 1;
            // 
            // lblAutor
            // 
            this.lblAutor.AutoSize = true;
            this.lblAutor.Location = new System.Drawing.Point(20, 75);
            this.lblAutor.Name = "lblAutor";
            this.lblAutor.Size = new System.Drawing.Size(40, 15);
            this.lblAutor.TabIndex = 2;
            this.lblAutor.Text = "Autor:";
            this.lblAutor.Visible = false;
            // 
            // txtAutor
            // 
            this.txtAutor.Location = new System.Drawing.Point(115, 72);
            this.txtAutor.Name = "txtAutor";
            this.txtAutor.ReadOnly = true;
            this.txtAutor.Size = new System.Drawing.Size(370, 23);
            this.txtAutor.TabIndex = 3;
            this.txtAutor.Visible = false;
            // 
            // lblAnio
            // 
            this.lblAnio.AutoSize = true;
            this.lblAnio.Location = new System.Drawing.Point(20, 115);
            this.lblAnio.Name = "lblAnio";
            this.lblAnio.Size = new System.Drawing.Size(32, 15);
            this.lblAnio.TabIndex = 4;
            this.lblAnio.Text = "Año:";
            this.lblAnio.Visible = false;
            // 
            // txtAnio
            // 
            this.txtAnio.Location = new System.Drawing.Point(115, 112);
            this.txtAnio.Name = "txtAnio";
            this.txtAnio.ReadOnly = true;
            this.txtAnio.Size = new System.Drawing.Size(120, 23);
            this.txtAnio.TabIndex = 5;
            this.txtAnio.Visible = false;
            // 
            // lblPaginas
            // 
            this.lblPaginas.AutoSize = true;
            this.lblPaginas.Location = new System.Drawing.Point(20, 155);
            this.lblPaginas.Name = "lblPaginas";
            this.lblPaginas.Size = new System.Drawing.Size(55, 15);
            this.lblPaginas.TabIndex = 6;
            this.lblPaginas.Text = "Páginas:";
            this.lblPaginas.Visible = false;
            // 
            // txtPaginas
            // 
            this.txtPaginas.Location = new System.Drawing.Point(115, 152);
            this.txtPaginas.Name = "txtPaginas";
            this.txtPaginas.ReadOnly = true;
            this.txtPaginas.Size = new System.Drawing.Size(120, 23);
            this.txtPaginas.TabIndex = 7;
            this.txtPaginas.Visible = false;
            // 
            // lblGenero
            // 
            this.lblGenero.AutoSize = true;
            this.lblGenero.Location = new System.Drawing.Point(20, 195);
            this.lblGenero.Name = "lblGenero";
            this.lblGenero.Size = new System.Drawing.Size(48, 15);
            this.lblGenero.TabIndex = 8;
            this.lblGenero.Text = "Género:";
            this.lblGenero.Visible = false;
            // 
            // txtGenero
            // 
            this.txtGenero.Location = new System.Drawing.Point(115, 192);
            this.txtGenero.Name = "txtGenero";
            this.txtGenero.ReadOnly = true;
            this.txtGenero.Size = new System.Drawing.Size(240, 23);
            this.txtGenero.TabIndex = 9;
            this.txtGenero.Visible = false;
            /*
            // 
            // grpPersona
            // 
            this.grpPersona.Controls.Add(this.btnAgregarPersona);
            this.grpPersona.Controls.Add(this.cmbSexo);
            this.grpPersona.Controls.Add(this.lblSexo);
            this.grpPersona.Controls.Add(this.txtCiudad);
            this.grpPersona.Controls.Add(this.lblCiudad);
            this.grpPersona.Controls.Add(this.dtpFechaNacimiento);
            this.grpPersona.Controls.Add(this.lblFechaNacimiento);
            this.grpPersona.Controls.Add(this.txtTelefono);
            this.grpPersona.Controls.Add(this.lblTelefono);
            this.grpPersona.Controls.Add(this.txtEmail);
            this.grpPersona.Controls.Add(this.lblEmail);
            this.grpPersona.Controls.Add(this.txtApellido);
            this.grpPersona.Controls.Add(this.lblApellido);
            this.grpPersona.Controls.Add(this.txtNombre);
            this.grpPersona.Controls.Add(this.lblNombre);
            this.grpPersona.Location = new System.Drawing.Point(32, 195);
            this.grpPersona.Name = "grpPersona";
            this.grpPersona.Size = new System.Drawing.Size(520, 230);
            this.grpPersona.TabIndex = 4;
            this.grpPersona.TabStop = false;
            this.grpPersona.Text = "Agregar persona";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(20, 30);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(54, 15);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(115, 27);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(150, 23);
            this.txtNombre.TabIndex = 1;
            // 
            // lblApellido
            // 
            this.lblApellido.AutoSize = true;
            this.lblApellido.Location = new System.Drawing.Point(285, 30);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(56, 15);
            this.lblApellido.TabIndex = 2;
            this.lblApellido.Text = "Apellido:";
            // 
            // txtApellido
            // 
            this.txtApellido.Location = new System.Drawing.Point(350, 27);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(150, 23);
            this.txtApellido.TabIndex = 3;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(20, 65);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(39, 15);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(115, 62);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(150, 23);
            this.txtEmail.TabIndex = 5;
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(285, 65);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(55, 15);
            this.lblTelefono.TabIndex = 6;
            this.lblTelefono.Text = "Teléfono:";
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(350, 62);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(150, 23);
            this.txtTelefono.TabIndex = 7;
            // 
            // lblFechaNacimiento
            // 
            this.lblFechaNacimiento.AutoSize = true;
            this.lblFechaNacimiento.Location = new System.Drawing.Point(20, 100);
            this.lblFechaNacimiento.Name = "lblFechaNacimiento";
            this.lblFechaNacimiento.Size = new System.Drawing.Size(83, 15);
            this.lblFechaNacimiento.TabIndex = 8;
            this.lblFechaNacimiento.Text = "Fecha nac.:";
            // 
            // dtpFechaNacimiento
            // 
            this.dtpFechaNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaNacimiento.Location = new System.Drawing.Point(115, 97);
            this.dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            this.dtpFechaNacimiento.Size = new System.Drawing.Size(150, 23);
            this.dtpFechaNacimiento.TabIndex = 9;
            this.dtpFechaNacimiento.Value = System.DateTime.Today;
            // 
            // lblCiudad
            // 
            this.lblCiudad.AutoSize = true;
            this.lblCiudad.Location = new System.Drawing.Point(285, 100);
            this.lblCiudad.Name = "lblCiudad";
            this.lblCiudad.Size = new System.Drawing.Size(48, 15);
            this.lblCiudad.TabIndex = 10;
            this.lblCiudad.Text = "Ciudad:";
            // 
            // txtCiudad
            // 
            this.txtCiudad.Location = new System.Drawing.Point(350, 97);
            this.txtCiudad.Name = "txtCiudad";
            this.txtCiudad.Size = new System.Drawing.Size(150, 23);
            this.txtCiudad.TabIndex = 11;
            // 
            // lblSexo
            // 
            this.lblSexo.AutoSize = true;
            this.lblSexo.Location = new System.Drawing.Point(20, 135);
            this.lblSexo.Name = "lblSexo";
            this.lblSexo.Size = new System.Drawing.Size(34, 15);
            this.lblSexo.TabIndex = 12;
            this.lblSexo.Text = "Sexo:";
            // 
            // cmbSexo
            // 
            this.cmbSexo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSexo.FormattingEnabled = true;
            this.cmbSexo.Items.AddRange(new object[] { "H", "M" });
            this.cmbSexo.Location = new System.Drawing.Point(115, 132);
            this.cmbSexo.Name = "cmbSexo";
            this.cmbSexo.Size = new System.Drawing.Size(150, 23);
            this.cmbSexo.TabIndex = 13;
            // 
            // btnAgregarPersona
            // 
            this.btnAgregarPersona.Location = new System.Drawing.Point(350, 165);
            this.btnAgregarPersona.Name = "btnAgregarPersona";
            this.btnAgregarPersona.Size = new System.Drawing.Size(150, 30);
            this.btnAgregarPersona.TabIndex = 14;
            this.btnAgregarPersona.Text = "Agregar persona";
            this.btnAgregarPersona.UseVisualStyleBackColor = true;
            this.btnAgregarPersona.Click += new System.EventHandler(this.btnAgregarPersona_Click);
            */
            // 
            // grpPrestamo
            // 
            this.grpPrestamo.Controls.Add(this.btnAgregarPrestamo);
            this.grpPrestamo.Controls.Add(this.nudDiasSolicitados);
            this.grpPrestamo.Controls.Add(this.lblDiasSolicitados);
            this.grpPrestamo.Controls.Add(this.nudIdLibroPrestamo);
            this.grpPrestamo.Controls.Add(this.lblIdLibroPrestamo);
            this.grpPrestamo.Controls.Add(this.nudIdPersona);
            this.grpPrestamo.Controls.Add(this.lblIdPersona);
            this.grpPrestamo.Location = new System.Drawing.Point(32, 205);
            this.grpPrestamo.Name = "grpPrestamo";
            this.grpPrestamo.Size = new System.Drawing.Size(520, 90);
            this.grpPrestamo.TabIndex = 5;
            this.grpPrestamo.TabStop = false;
            this.grpPrestamo.Text = "Agregar préstamo";
            // 
            // lblIdPersona
            // 
            this.lblIdPersona.AutoSize = true;
            this.lblIdPersona.Location = new System.Drawing.Point(20, 35);
            this.lblIdPersona.Name = "lblIdPersona";
            this.lblIdPersona.Size = new System.Drawing.Size(70, 15);
            this.lblIdPersona.TabIndex = 0;
            this.lblIdPersona.Text = "ID persona:";
            // 
            // nudIdPersona
            // 
            this.nudIdPersona.Location = new System.Drawing.Point(95, 32);
            this.nudIdPersona.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            this.nudIdPersona.Name = "nudIdPersona";
            this.nudIdPersona.Size = new System.Drawing.Size(80, 23);
            this.nudIdPersona.TabIndex = 1;
            // 
            // lblIdLibroPrestamo
            // 
            this.lblIdLibroPrestamo.AutoSize = true;
            this.lblIdLibroPrestamo.Location = new System.Drawing.Point(190, 35);
            this.lblIdLibroPrestamo.Name = "lblIdLibroPrestamo";
            this.lblIdLibroPrestamo.Size = new System.Drawing.Size(54, 15);
            this.lblIdLibroPrestamo.TabIndex = 2;
            this.lblIdLibroPrestamo.Text = "ID libro:";
            // 
            // nudIdLibroPrestamo
            // 
            this.nudIdLibroPrestamo.Location = new System.Drawing.Point(250, 32);
            this.nudIdLibroPrestamo.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            this.nudIdLibroPrestamo.Name = "nudIdLibroPrestamo";
            this.nudIdLibroPrestamo.Size = new System.Drawing.Size(80, 23);
            this.nudIdLibroPrestamo.TabIndex = 3;
            // 
            // lblDiasSolicitados
            // 
            this.lblDiasSolicitados.AutoSize = true;
            this.lblDiasSolicitados.Location = new System.Drawing.Point(345, 35);
            this.lblDiasSolicitados.Name = "lblDiasSolicitados";
            this.lblDiasSolicitados.Size = new System.Drawing.Size(35, 15);
            this.lblDiasSolicitados.TabIndex = 4;
            this.lblDiasSolicitados.Text = "Días:";
            // 
            // nudDiasSolicitados
            // 
            this.nudDiasSolicitados.Location = new System.Drawing.Point(385, 32);
            this.nudDiasSolicitados.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            this.nudDiasSolicitados.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudDiasSolicitados.Name = "nudDiasSolicitados";
            this.nudDiasSolicitados.Size = new System.Drawing.Size(35, 23);
            this.nudDiasSolicitados.TabIndex = 5;
            this.nudDiasSolicitados.Value = new decimal(new int[] { 7, 0, 0, 0 });
            // 
            // btnAgregarPrestamo
            // 
            this.btnAgregarPrestamo.Location = new System.Drawing.Point(425, 30);
            this.btnAgregarPrestamo.Name = "btnAgregarPrestamo";
            this.btnAgregarPrestamo.Size = new System.Drawing.Size(75, 27);
            this.btnAgregarPrestamo.TabIndex = 6;
            this.btnAgregarPrestamo.Text = "Agregar";
            this.btnAgregarPrestamo.UseVisualStyleBackColor = true;
            this.btnAgregarPrestamo.Click += new System.EventHandler(this.btnAgregarPrestamo_Click);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 320);
            this.Controls.Add(this.grpPrestamo);
            this.Controls.Add(this.grpDatos);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.nudId);
            this.Controls.Add(this.lblId);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Biblioteca";
            ((System.ComponentModel.ISupportInitialize)(this.nudId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdPersona)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdLibroPrestamo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDiasSolicitados)).EndInit();
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.grpPrestamo.ResumeLayout(false);
            this.grpPrestamo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.NumericUpDown nudId;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Label lblAutor;
        private System.Windows.Forms.TextBox txtAutor;
        private System.Windows.Forms.Label lblAnio;
        private System.Windows.Forms.TextBox txtAnio;
        private System.Windows.Forms.Label lblPaginas;
        private System.Windows.Forms.TextBox txtPaginas;
        private System.Windows.Forms.Label lblGenero;
        private System.Windows.Forms.TextBox txtGenero;
        /* Controles de agregar personas comentados temporalmente.
        private System.Windows.Forms.GroupBox grpPersona;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblFechaNacimiento;
        private System.Windows.Forms.DateTimePicker dtpFechaNacimiento;
        private System.Windows.Forms.Label lblCiudad;
        private System.Windows.Forms.TextBox txtCiudad;
        private System.Windows.Forms.Label lblSexo;
        private System.Windows.Forms.ComboBox cmbSexo;
        private System.Windows.Forms.Button btnAgregarPersona;
        */
        private System.Windows.Forms.GroupBox grpPrestamo;
        private System.Windows.Forms.Label lblIdPersona;
        private System.Windows.Forms.NumericUpDown nudIdPersona;
        private System.Windows.Forms.Label lblIdLibroPrestamo;
        private System.Windows.Forms.NumericUpDown nudIdLibroPrestamo;
        private System.Windows.Forms.Label lblDiasSolicitados;
        private System.Windows.Forms.NumericUpDown nudDiasSolicitados;
        private System.Windows.Forms.Button btnAgregarPrestamo;

        #endregion
    }
}


