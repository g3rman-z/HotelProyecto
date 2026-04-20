using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace HotelProyecto
{
    public partial class FrmEmpleados : MaterialForm
    {
        EmpleadoDAL dal = new EmpleadoDAL();
        int idSeleccionado = 0;

        public FrmEmpleados()
        {
            InitializeComponent();
        }

        private void FrmEmpleados_Load(object sender, EventArgs e)
        {
            ConfigurarGrid(dgvEmpleados);

            cmbCargo.Items.AddRange(new string[]
                { "Recepcionista","Gerente","Limpieza","Mantenimiento","Seguridad" });
            cmbTurno.Items.AddRange(new string[]
                { "Mañana","Tarde","Noche" });

            CargarEmpleados();
            dgvEmpleados.CellClick += DgvEmpleados_CellClick;
        }

        void CargarEmpleados()
        {
            var lista = dal.ObtenerTodos();
            dgvEmpleados.DataSource = null;
            dgvEmpleados.DataSource = lista;

            OcultarColumna("Id");
            OcultarColumna("Activo");
            OcultarColumna("NombreCompleto");

            RenombrarColumna("Cedula", "Cédula");
            RenombrarColumna("Nombres", "Nombres");
            RenombrarColumna("Apellidos", "Apellidos");
            RenombrarColumna("Email", "Email");
            RenombrarColumna("Telefono", "Teléfono");
            RenombrarColumna("Cargo", "Cargo");
            RenombrarColumna("Turno", "Turno");
            RenombrarColumna("Salario", "Salario RD$");
            RenombrarColumna("FechaIngreso", "Fecha Ingreso");

            lblTotalEmp.Text = $"{lista.Count} registros";
        }

        void OcultarColumna(string n)
        {
            if (dgvEmpleados.Columns.Contains(n))
                dgvEmpleados.Columns[n].Visible = false;
        }
        void RenombrarColumna(string n, string h)
        {
            if (dgvEmpleados.Columns.Contains(n))
                dgvEmpleados.Columns[n].HeaderText = h;
        }

        void ConfigurarGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.FromArgb(22, 22, 22);
            dgv.ForeColor = Color.White;
            dgv.GridColor = Color.FromArgb(40, 40, 40);
            dgv.BorderStyle = BorderStyle.None;
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(28, 28, 28);
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 90, 130);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.Padding = new Padding(5, 8, 5, 8);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 18, 18);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(150, 150, 150);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 40;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 40;
            dgv.AllowUserToAddRows = false;
        }

        private void DgvEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvEmpleados.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(row.Cells["IdEmpleado"].Value);
            txtCedula.Text = row.Cells["Cedula"].Value?.ToString();
            txtNombres.Text = row.Cells["Nombres"].Value?.ToString();
            txtApellidos.Text = row.Cells["Apellidos"].Value?.ToString();
            txtEmail.Text = row.Cells["Email"].Value?.ToString();
            txtTelefono.Text = row.Cells["Telefono"].Value?.ToString();
            txtSalario.Text = row.Cells["Salario"].Value?.ToString();
            cmbCargo.SelectedItem = row.Cells["Cargo"].Value?.ToString();
            cmbTurno.SelectedItem = row.Cells["Turno"].Value?.ToString();
            if (row.Cells["FechaIngreso"].Value != null)
                dtpFechaIngreso.Value = Convert.ToDateTime(row.Cells["FechaIngreso"].Value);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombres.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            decimal salario = 0;
            decimal.TryParse(txtSalario.Text, out salario);

            var emp = new Empleado
            {
                Id = idSeleccionado,
                Cedula = txtCedula.Text.Trim(),
                Nombres = txtNombres.Text.Trim(),
                Apellidos = txtApellidos.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Cargo = cmbCargo.SelectedItem?.ToString() ?? "",
                Turno = cmbTurno.SelectedItem?.ToString() ?? "",
                Salario = salario,
                FechaIngreso = dtpFechaIngreso.Value
            };

            dal.Guardar(emp);
            MessageBox.Show("Empleado guardado.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCampos();
            CargarEmpleados();
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => LimpiarCampos();

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un empleado.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("¿Eliminar este empleado?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dal.Eliminar(idSeleccionado);
                LimpiarCampos();
                CargarEmpleados();
            }
        }

        void LimpiarCampos()
        {
            idSeleccionado = 0;
            txtCedula.Text = "";
            txtNombres.Text = "";
            txtApellidos.Text = "";
            txtEmail.Text = "";
            txtTelefono.Text = "";
            txtSalario.Text = "";
            cmbCargo.SelectedIndex = -1;
            cmbTurno.SelectedIndex = -1;
            dtpFechaIngreso.Value = DateTime.Today;
        }
    }
}