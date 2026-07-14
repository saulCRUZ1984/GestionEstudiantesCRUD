using GestionEstudiantesCRUD.Clases;

namespace GestionEstudiantesCRUD
{
    public partial class FrmListaEstudiantes : Form
    {
        // Cédula del estudiante elegido con doble clic; el formulario principal
        // la lee después de cerrar esta ventana para cargarlo en pantalla.
        public string? CedulaSeleccionada { get; private set; }

        public FrmListaEstudiantes()
        {
            InitializeComponent();
            cargarGrid(Database.estudiantes);
        }

        private void cargarGrid(List<Estudiante> lista)
        {
            dgvEstudiantes.DataSource = null;
            dgvEstudiantes.DataSource = lista.Select(x => new
            {
                x.Cedula,
                x.Nombres,
                x.Apellidos,
                Nacimiento = x.FechaNacimiento.ToShortDateString(),
                x.Sexo,
                Carrera = x.Carrera,
                Semestre = x.Semestre,
                Pension = x.Costo_pension.ToString("0.00"),
                Becado = x.Es_becado ? "Sí" : "No"
            }).ToList();

            lblResultados.Text = $"Estudiantes encontrados: {lista.Count}";
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            List<Estudiante> resultado = Database.Buscar(txtBuscar.Text);
            cargarGrid(resultado);
        }

        private void btnLimpiarBusqueda_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = "";
            cargarGrid(Database.estudiantes);
        }

        private void dgvEstudiantes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            seleccionarFilaActual(e.RowIndex);
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            if (dgvEstudiantes.CurrentRow == null)
            {
                MessageBox.Show("Debe seleccionar un estudiante de la lista", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            seleccionarFilaActual(dgvEstudiantes.CurrentRow.Index);
        }

        private void seleccionarFilaActual(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvEstudiantes.Rows.Count)
            {
                return;
            }

            object? valorCedula = dgvEstudiantes.Rows[rowIndex].Cells["Cedula"].Value;
            if (valorCedula == null)
            {
                return;
            }

            CedulaSeleccionada = valorCedula.ToString();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
