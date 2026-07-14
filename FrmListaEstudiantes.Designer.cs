namespace GestionEstudiantesCRUD
{
    partial class FrmListaEstudiantes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            btnLimpiarBusqueda = new Button();
            dgvEstudiantes = new DataGridView();
            lblResultados = new Label();
            btnSeleccionar = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEstudiantes).BeginInit();
            SuspendLayout();
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(20, 20);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(148, 15);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar (nombre, apellido";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(180, 17);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(250, 23);
            txtBuscar.TabIndex = 1;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(440, 17);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(90, 23);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "BUSCAR";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnLimpiarBusqueda
            // 
            btnLimpiarBusqueda.Location = new Point(536, 17);
            btnLimpiarBusqueda.Name = "btnLimpiarBusqueda";
            btnLimpiarBusqueda.Size = new Size(90, 23);
            btnLimpiarBusqueda.TabIndex = 3;
            btnLimpiarBusqueda.Text = "LIMPIAR";
            btnLimpiarBusqueda.UseVisualStyleBackColor = true;
            btnLimpiarBusqueda.Click += btnLimpiarBusqueda_Click;
            // 
            // dgvEstudiantes
            // 
            dgvEstudiantes.AllowUserToAddRows = false;
            dgvEstudiantes.AllowUserToDeleteRows = false;
            dgvEstudiantes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstudiantes.Location = new Point(20, 60);
            dgvEstudiantes.MultiSelect = false;
            dgvEstudiantes.Name = "dgvEstudiantes";
            dgvEstudiantes.ReadOnly = true;
            dgvEstudiantes.RowHeadersWidth = 30;
            dgvEstudiantes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEstudiantes.Size = new Size(742, 340);
            dgvEstudiantes.TabIndex = 4;
            dgvEstudiantes.CellDoubleClick += dgvEstudiantes_CellDoubleClick;
            // 
            // lblResultados
            // 
            lblResultados.AutoSize = true;
            lblResultados.Location = new Point(20, 410);
            lblResultados.Name = "lblResultados";
            lblResultados.Size = new Size(150, 15);
            lblResultados.TabIndex = 5;
            lblResultados.Text = "Estudiantes encontrados: 0";
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.Location = new Point(536, 440);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Size = new Size(110, 26);
            btnSeleccionar.TabIndex = 6;
            btnSeleccionar.Text = "SELECCIONAR";
            btnSeleccionar.UseVisualStyleBackColor = true;
            btnSeleccionar.Click += btnSeleccionar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(652, 440);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(110, 26);
            btnCerrar.TabIndex = 7;
            btnCerrar.Text = "CERRAR";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FrmListaEstudiantes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 484);
            Controls.Add(btnCerrar);
            Controls.Add(btnSeleccionar);
            Controls.Add(lblResultados);
            Controls.Add(dgvEstudiantes);
            Controls.Add(btnLimpiarBusqueda);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Name = "FrmListaEstudiantes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Listado de Estudiantes";
            ((System.ComponentModel.ISupportInitialize)dgvEstudiantes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private Button btnLimpiarBusqueda;
        private DataGridView dgvEstudiantes;
        private Label lblResultados;
        private Button btnSeleccionar;
        private Button btnCerrar;
    }
}
