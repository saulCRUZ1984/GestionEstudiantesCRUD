namespace GestionEstudiantesCRUD
{
    partial class FrmEstudiante
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCedula = new Label();
            lblNombres = new Label();
            lblApellidos = new Label();
            lblfecha_nacimiento = new Label();
            txtCedula = new TextBox();
            txtNombres = new TextBox();
            txtApellidos = new TextBox();
            txtDireccion = new TextBox();
            dtpFechaNacimiento = new DateTimePicker();
            lblSexo = new Label();
            rdbMasculino = new RadioButton();
            rdbFemenino = new RadioButton();
            lblEstado_civil = new Label();
            lblBecado = new Label();
            cbxBecado = new CheckBox();
            cbxEstado = new ComboBox();
            lblDireccion = new Label();
            lblCarrera = new Label();
            cbxCarrera = new ComboBox();
            lblPension = new Label();
            txtPension = new TextBox();
            btnNuevo = new Button();
            btnGrabar = new Button();
            btnEliminar = new Button();
            lblSemestre = new Label();
            cbxSemestre = new ComboBox();
            btnConsultar = new Button();
            btnSalir = new Button();
            btnListado = new Button();
            lblTotal = new Label();
            SuspendLayout();
            // 
            // lblCedula
            // 
            lblCedula.AutoSize = true;
            lblCedula.Location = new Point(100, 20);
            lblCedula.Name = "lblCedula";
            lblCedula.Size = new Size(44, 15);
            lblCedula.TabIndex = 0;
            lblCedula.Text = "Cédula";
            // 
            // lblNombres
            // 
            lblNombres.AutoSize = true;
            lblNombres.Location = new Point(87, 57);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(56, 15);
            lblNombres.TabIndex = 1;
            lblNombres.Text = "Nombres";
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(92, 90);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(56, 15);
            lblApellidos.TabIndex = 2;
            lblApellidos.Text = "Apellidos";
            // 
            // lblfecha_nacimiento
            // 
            lblfecha_nacimiento.AutoSize = true;
            lblfecha_nacimiento.Location = new Point(48, 127);
            lblfecha_nacimiento.Name = "lblfecha_nacimiento";
            lblfecha_nacimiento.Size = new Size(101, 15);
            lblfecha_nacimiento.TabIndex = 3;
            lblfecha_nacimiento.Text = "fecha_nacimiento";
            // 
            // txtCedula
            // 
            txtCedula.Location = new Point(174, 20);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(100, 23);
            txtCedula.TabIndex = 4;
            // 
            // txtNombres
            // 
            txtNombres.Location = new Point(174, 49);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(100, 23);
            txtNombres.TabIndex = 5;
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(174, 82);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(100, 23);
            txtApellidos.TabIndex = 6;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(174, 225);
            txtDireccion.Multiline = true;
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(181, 55);
            txtDireccion.TabIndex = 8;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Location = new Point(174, 121);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(234, 23);
            dtpFechaNacimiento.TabIndex = 9;
            // 
            // lblSexo
            // 
            lblSexo.AutoSize = true;
            lblSexo.Location = new Point(112, 151);
            lblSexo.Name = "lblSexo";
            lblSexo.Size = new Size(31, 15);
            lblSexo.TabIndex = 10;
            lblSexo.Text = "Sexo";
            // 
            // rdbMasculino
            // 
            rdbMasculino.AutoSize = true;
            rdbMasculino.Location = new Point(174, 151);
            rdbMasculino.Name = "rdbMasculino";
            rdbMasculino.Size = new Size(80, 19);
            rdbMasculino.TabIndex = 11;
            rdbMasculino.TabStop = true;
            rdbMasculino.Text = "Masculino";
            rdbMasculino.UseVisualStyleBackColor = true;
            // 
            // rdbFemenino
            // 
            rdbFemenino.AutoSize = true;
            rdbFemenino.Location = new Point(260, 151);
            rdbFemenino.Name = "rdbFemenino";
            rdbFemenino.Size = new Size(78, 19);
            rdbFemenino.TabIndex = 12;
            rdbFemenino.TabStop = true;
            rdbFemenino.Text = "Femenino";
            rdbFemenino.UseVisualStyleBackColor = true;
            // 
            // lblEstado_civil
            // 
            lblEstado_civil.AutoSize = true;
            lblEstado_civil.Location = new Point(81, 181);
            lblEstado_civil.Name = "lblEstado_civil";
            lblEstado_civil.Size = new Size(68, 15);
            lblEstado_civil.TabIndex = 13;
            lblEstado_civil.Text = "Estado_civil";
            // 
            // lblBecado
            // 
            lblBecado.AutoSize = true;
            lblBecado.Location = new Point(64, 258);
            lblBecado.Name = "lblBecado";
            lblBecado.Size = new Size(0, 15);
            lblBecado.TabIndex = 14;
            // 
            // cbxBecado
            // 
            cbxBecado.AutoSize = true;
            cbxBecado.Location = new Point(174, 200);
            cbxBecado.Name = "cbxBecado";
            cbxBecado.Size = new Size(65, 19);
            cbxBecado.TabIndex = 15;
            cbxBecado.Text = "Becado";
            cbxBecado.UseVisualStyleBackColor = true;
            // 
            // cbxEstado
            // 
            cbxEstado.FormattingEnabled = true;
            cbxEstado.Items.AddRange(new object[] { "Soltero/a", "Casado/a", "Divorciado/a", "Viudo/a" });
            cbxEstado.Location = new Point(174, 173);
            cbxEstado.Name = "cbxEstado";
            cbxEstado.Size = new Size(121, 23);
            cbxEstado.TabIndex = 16;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(92, 240);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(57, 15);
            lblDireccion.TabIndex = 17;
            lblDireccion.Text = "Dirección";
            // 
            // lblCarrera
            // 
            lblCarrera.AutoSize = true;
            lblCarrera.Location = new Point(104, 288);
            lblCarrera.Name = "lblCarrera";
            lblCarrera.Size = new Size(45, 15);
            lblCarrera.TabIndex = 18;
            lblCarrera.Text = "Carrera";
            // 
            // cbxCarrera
            // 
            cbxCarrera.FormattingEnabled = true;
            cbxCarrera.Items.AddRange(new object[] { "Desarrollo de software", "Accion pastoral", "Administración" });
            cbxCarrera.Location = new Point(174, 286);
            cbxCarrera.Name = "cbxCarrera";
            cbxCarrera.Size = new Size(121, 23);
            cbxCarrera.TabIndex = 19;
            // 
            // lblPension
            // 
            lblPension.AutoSize = true;
            lblPension.Location = new Point(100, 318);
            lblPension.Name = "lblPension";
            lblPension.Size = new Size(49, 15);
            lblPension.TabIndex = 20;
            lblPension.Text = "Pensión";
            // 
            // txtPension
            // 
            txtPension.Location = new Point(174, 315);
            txtPension.Name = "txtPension";
            txtPension.Size = new Size(100, 23);
            txtPension.TabIndex = 21;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(81, 387);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 22;
            btnNuevo.Text = "NUEVO";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGrabar
            // 
            btnGrabar.Location = new Point(179, 387);
            btnGrabar.Name = "btnGrabar";
            btnGrabar.Size = new Size(75, 23);
            btnGrabar.TabIndex = 23;
            btnGrabar.Text = "GRABAR";
            btnGrabar.UseVisualStyleBackColor = true;
            btnGrabar.Click += btnGrabar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(283, 387);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 24;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // lblSemestre
            // 
            lblSemestre.AutoSize = true;
            lblSemestre.Location = new Point(92, 351);
            lblSemestre.Name = "lblSemestre";
            lblSemestre.Size = new Size(55, 15);
            lblSemestre.TabIndex = 25;
            lblSemestre.Text = "Semestre";
            // 
            // cbxSemestre
            // 
            cbxSemestre.FormattingEnabled = true;
            cbxSemestre.Items.AddRange(new object[] { "1", "2", "3", "4", "5" });
            cbxSemestre.Location = new Point(174, 348);
            cbxSemestre.Name = "cbxSemestre";
            cbxSemestre.Size = new Size(121, 23);
            cbxSemestre.TabIndex = 26;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(319, 57);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(89, 23);
            btnConsultar.TabIndex = 27;
            btnConsultar.Text = "CONSULTAR";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(375, 387);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(86, 24);
            btnSalir.TabIndex = 28;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnListado
            // 
            btnListado.Location = new Point(319, 20);
            btnListado.Name = "btnListado";
            btnListado.Size = new Size(146, 24);
            btnListado.TabIndex = 29;
            btnListado.Text = "VER LISTADO";
            btnListado.UseVisualStyleBackColor = true;
            btnListado.Click += btnListado_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(81, 425);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(220, 15);
            lblTotal.TabIndex = 30;
            lblTotal.Text = "Total de estudiantes registrados: 0";
            // 
            // FrmEstudiante
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 460);
            Controls.Add(lblTotal);
            Controls.Add(btnListado);
            Controls.Add(btnSalir);
            Controls.Add(btnConsultar);
            Controls.Add(cbxSemestre);
            Controls.Add(lblSemestre);
            Controls.Add(btnEliminar);
            Controls.Add(btnGrabar);
            Controls.Add(btnNuevo);
            Controls.Add(txtPension);
            Controls.Add(lblPension);
            Controls.Add(cbxCarrera);
            Controls.Add(lblCarrera);
            Controls.Add(lblDireccion);
            Controls.Add(cbxEstado);
            Controls.Add(cbxBecado);
            Controls.Add(lblBecado);
            Controls.Add(lblEstado_civil);
            Controls.Add(rdbFemenino);
            Controls.Add(rdbMasculino);
            Controls.Add(lblSexo);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(txtDireccion);
            Controls.Add(txtApellidos);
            Controls.Add(txtNombres);
            Controls.Add(txtCedula);
            Controls.Add(lblfecha_nacimiento);
            Controls.Add(lblApellidos);
            Controls.Add(lblNombres);
            Controls.Add(lblCedula);
            Name = "FrmEstudiante";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mantenimiento de Estudiante";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCedula;
        private Label lblNombres;
        private Label lblApellidos;
        private Label lblfecha_nacimiento;
        private TextBox txtCedula;
        private TextBox txtNombres;
        private TextBox txtApellidos;
        private TextBox txtDireccion;
        private DateTimePicker dtpFechaNacimiento;
        private Label lblSexo;
        private RadioButton rdbMasculino;
        private RadioButton rdbFemenino;
        private Label lblEstado_civil;
        private Label lblBecado;
        private CheckBox cbxBecado;
        private ComboBox cbxEstado;
        private Label lblDireccion;
        private Label lblCarrera;
        private ComboBox cbxCarrera;
        private Label lblPension;
        private TextBox txtPension;
        private Button btnNuevo;
        private Button btnGrabar;
        private Button btnEliminar;
        private Label lblSemestre;
        private ComboBox cbxSemestre;
        private Button btnConsultar;
        private Button btnSalir;
        private Button btnListado;
        private Label lblTotal;
    }
}
