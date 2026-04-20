using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace HotelProyecto
{
    public partial class FrmClientes : MaterialForm
    {
        ClienteDAL dal = new ClienteDAL();
        int idSeleccionado = 0;

        public FrmClientes()
        {
            InitializeComponent();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            ConfigurarGrid(dgvClientes);
            CargarClientes();
            dgvClientes.CellClick += DgvClientes_CellClick;
        }

        void CargarClientes()
        {
            var lista = dal.ObtenerTodos();
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = lista;

            OcultarColumna("Id");
            OcultarColumna("Activo");
            OcultarColumna("FechaNacimiento");
            OcultarColumna("FechaRegistro");
            OcultarColumna("NombreCompleto");
            OcultarColumna("Direccion");

            RenombrarColumna("Cedula", "Cédula");
            RenombrarColumna("Nombres", "Nombres");
            RenombrarColumna("Apellidos", "Apellidos");
            RenombrarColumna("Email", "Email");
            RenombrarColumna("Telefono", "Teléfono");
            RenombrarColumna("Nacionalidad", "Nacionalidad");

            lblTotal.Text = $"{lista.Count} registros";
        }

        void OcultarColumna(string nombre)
        {
            if (dgvClientes.Columns.Contains(nombre))
                dgvClientes.Columns[nombre].Visible = false;
        }

        void RenombrarColumna(string nombre, string header)
        {
            if (dgvClientes.Columns.Contains(nombre))
                dgvClientes.Columns[nombre].HeaderText = header;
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

        private void DgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var cliente = (Cliente)dgvClientes.Rows[e.RowIndex].DataBoundItem;

            idSeleccionado = cliente.Id;
            txtCedula.Text = cliente.Cedula ?? "";
            txtNombres.Text = cliente.Nombres ?? "";
            txtApellidos.Text = cliente.Apellidos ?? "";
            txtEmail.Text = cliente.Email ?? "";
            txtTelefono.Text = cliente.Telefono ?? "";
            txtNacionalidad.Text = cliente.Nacionalidad ?? "";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCedula.Text) ||
                string.IsNullOrWhiteSpace(txtNombres.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text))
            {
                MessageBox.Show("Cédula, Nombres y Apellidos son obligatorios.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var c = new Cliente
            {
                Id = idSeleccionado,
                Cedula = txtCedula.Text.Trim(),
                Nombres = txtNombres.Text.Trim(),
                Apellidos = txtApellidos.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Nacionalidad = txtNacionalidad.Text.Trim()
            };

            dal.Guardar(c);
            MessageBox.Show("Cliente guardado correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCampos();
            CargarClientes();
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => LimpiarCampos();

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un cliente de la tabla.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("¿Eliminar este cliente?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dal.Eliminar(idSeleccionado);
                LimpiarCampos();
                CargarClientes();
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
            txtNacionalidad.Text = "";
        }
    }
}