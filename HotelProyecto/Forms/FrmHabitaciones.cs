using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace HotelProyecto
{
    public partial class FrmHabitaciones : MaterialForm
    {
        HabitacionDAL dal = new HabitacionDAL();

        public FrmHabitaciones()
        {
            InitializeComponent();
        }

        private void FrmHabitaciones_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();

            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("Disponible");
            cmbEstado.Items.Add("Ocupada");
            cmbEstado.Items.Add("Limpieza");
            cmbEstado.Items.Add("Mantenimiento");

            CargarHabitaciones();
        }

        void ConfigurarGrid()
        {
            var dgv = dgvHabitaciones;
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
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 8, 5, 8);
            dgv.ColumnHeadersHeight = 40;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 40;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        void CargarHabitaciones()
        {
            var lista = dal.ObtenerTodas();
            dgvHabitaciones.DataSource = null;
            dgvHabitaciones.DataSource = lista;

            // Ocultar columnas que no necesitamos mostrar
            OcultarColumna("IdTipo");
            OcultarColumna("Descripcion");
            OcultarColumna("EstaDisponible");

            // Renombrar columnas
            RenombrarColumna("IdHabitacion", "ID");
            RenombrarColumna("Numero", "Habitación");
            RenombrarColumna("Piso", "Piso");
            RenombrarColumna("TipoNombre", "Tipo");
            RenombrarColumna("PrecioNoche", "Precio/Noche");
            RenombrarColumna("Estado", "Estado");

            // Actualizar contadores
            lblDisponibles.Text = lista.FindAll(h => h.Estado == "Disponible").Count.ToString();
            lblOcupadas.Text = lista.FindAll(h => h.Estado == "Ocupada").Count.ToString();
            lblLimpieza.Text = lista.FindAll(h => h.Estado == "Limpieza").Count.ToString();
            lblMantenimiento.Text = lista.FindAll(h => h.Estado == "Mantenimiento").Count.ToString();
        }

        void OcultarColumna(string nombre)
        {
            if (dgvHabitaciones.Columns.Contains(nombre))
                dgvHabitaciones.Columns[nombre].Visible = false;
        }

        void RenombrarColumna(string nombre, string header)
        {
            if (dgvHabitaciones.Columns.Contains(nombre))
                dgvHabitaciones.Columns[nombre].HeaderText = header;
        }

        // Colorear filas según el estado
        private void dgvHabitaciones_RowPrePaint(object sender,
            DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvHabitaciones.Rows[e.RowIndex];
            var estado = row.Cells["Estado"]?.Value?.ToString();

            Color fondo;
            Color texto;

            switch (estado)
            {
                case "Disponible":
                    fondo = Color.FromArgb(30, 60, 45);
                    texto = Color.FromArgb(76, 175, 138);
                    break;
                case "Ocupada":
                    fondo = Color.FromArgb(60, 28, 28);
                    texto = Color.FromArgb(224, 92, 92);
                    break;
                case "Limpieza":
                    fondo = Color.FromArgb(60, 50, 20);
                    texto = Color.FromArgb(224, 168, 92);
                    break;
                case "Mantenimiento":
                    fondo = Color.FromArgb(20, 40, 65);
                    texto = Color.FromArgb(92, 158, 224);
                    break;
                default:
                    fondo = Color.FromArgb(28, 28, 28);
                    texto = Color.White;
                    break;
            }

            row.DefaultCellStyle.BackColor = fondo;
            row.DefaultCellStyle.ForeColor = Color.White;

            // Colorear solo la celda Estado
            if (row.Cells.Contains(row.Cells["Estado"]))
            {
                row.Cells["Estado"].Style.ForeColor = texto;
                row.Cells["Estado"].Style.Font =
                    new Font("Segoe UI", 9f, FontStyle.Bold);
            }
        }

        private void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            if (dgvHabitaciones.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una habitación de la tabla.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbEstado.SelectedItem == null)
            {
                MessageBox.Show("Selecciona el nuevo estado.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(
                dgvHabitaciones.SelectedRows[0].Cells["IdHabitacion"].Value);

            string nuevoEstado = cmbEstado.SelectedItem.ToString();
            string habitacion = dgvHabitaciones.SelectedRows[0]
                .Cells["Numero"].Value?.ToString();

            dal.CambiarEstado(id, nuevoEstado);

            MessageBox.Show(
                $"Habitación {habitacion} actualizada a: {nuevoEstado}",
                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            CargarHabitaciones();
        }
    }
}