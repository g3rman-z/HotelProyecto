using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace HotelProyecto
{
    public partial class FrmReservas : MaterialForm
    {
        ReservaDAL dalRes = new ReservaDAL();
        ClienteDAL dalCli = new ClienteDAL();
        HabitacionDAL dalHab = new HabitacionDAL();
        EmpleadoDAL dalEmp = new EmpleadoDAL();

        public FrmReservas()
        {
            InitializeComponent();
        }

        private void FrmReservas_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarCombos();
            CargarReservas();

            dtpEntrada.ValueChanged += ActualizarTotal;
            dtpSalida.ValueChanged += ActualizarTotal;
            cmbHabitacion.SelectedIndexChanged += ActualizarTotal;

            dtpEntrada.Value = DateTime.Today;
            dtpSalida.Value = DateTime.Today.AddDays(1);
        }

        void ConfigurarGrid()
        {
            var dgv = dgvReservas;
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
            dgv.AutoGenerateColumns = false;

            // Definir columnas manualmente
            dgv.Columns.Clear();
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdReserva", HeaderText = "ID", Width = 50 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ClienteNombre", HeaderText = "Cliente", FillWeight = 180 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HabitacionNumero", HeaderText = "Hab.", Width = 60 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HabitacionTipo", HeaderText = "Tipo", FillWeight = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FechaEntrada", HeaderText = "Entrada", Width = 95 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FechaSalida", HeaderText = "Salida", Width = 95 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NumNoches", HeaderText = "Noches", Width = 65 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NumHuespedes", HeaderText = "Huéspedes", Width = 80 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PrecioNoche", HeaderText = "Precio/Noche", Width = 110 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Estado", HeaderText = "Estado", Width = 90 });

            foreach (DataGridViewColumn col in dgv.Columns)
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        void CargarCombos()
        {
            try
            {
                var clientes = dalCli.ObtenerTodos();
                cmbCliente.DataSource = clientes;
                cmbCliente.DisplayMember = "NombreCompleto";
                cmbCliente.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando clientes: " + ex.Message);
            }

            try
            {
                var habs = dalHab.ObtenerDisponibles();
                cmbHabitacion.DataSource = habs;
                cmbHabitacion.DisplayMember = "Numero";
                cmbHabitacion.ValueMember = "IdHabitacion";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando habitaciones: " + ex.Message);
            }

            try
            {
                var emps = dalEmp.ObtenerTodos();
                cmbEmpleado.DataSource = emps;
                cmbEmpleado.DisplayMember = "NombreCompleto";
                cmbEmpleado.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando empleados: " + ex.Message);
            }
        }

        void CargarReservas()
        {
            try
            {
                var lista = dalRes.ObtenerActivas();
                dgvReservas.DataSource = null;
                dgvReservas.DataSource = lista;
                lblTotalRes.Text = $"{lista.Count} reservas";

                // Colorear estado
                foreach (DataGridViewRow row in dgvReservas.Rows)
                {
                    DataGridViewCell celda = null;
                    foreach (DataGridViewColumn col in dgvReservas.Columns)
                    {
                        if (col.DataPropertyName == "Estado")
                        {
                            celda = row.Cells[col.Index];
                            break;
                        }
                    }
                    if (celda == null) continue;

                    string estado = celda.Value?.ToString();
                    if (estado == "CheckIn")
                    {
                        celda.Style.ForeColor = Color.FromArgb(76, 175, 138);
                        celda.Style.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                    }
                    else if (estado == "Confirmada")
                    {
                        celda.Style.ForeColor = Color.FromArgb(92, 158, 224);
                        celda.Style.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando reservas: " + ex.Message);
            }
        }

        void ActualizarTotal(object sender, EventArgs e)
        {
            if (cmbHabitacion.SelectedItem == null) return;
            var hab = (Habitacion)cmbHabitacion.SelectedItem;
            int noches = (dtpSalida.Value.Date - dtpEntrada.Value.Date).Days;
            if (noches <= 0)
            {
                lblTotal.Text = "⚠ La fecha de salida debe ser posterior a la entrada.";
                lblTotal.ForeColor = Color.FromArgb(224, 92, 92);
                return;
            }
            decimal sub = noches * hab.PrecioNoche;
            decimal itbis = sub * 0.18m;
            decimal total = sub + itbis;
            lblTotal.Text = $"Noches: {noches}   |   Subtotal: RD$ {sub:N2}   |   ITBIS 18%: RD$ {itbis:N2}   |   TOTAL: RD$ {total:N2}";
            lblTotal.ForeColor = Color.FromArgb(76, 175, 138);
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedItem == null || cmbHabitacion.SelectedItem == null)
            {
                MessageBox.Show("Selecciona cliente y habitación.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpSalida.Value.Date <= dtpEntrada.Value.Date)
            {
                MessageBox.Show("La fecha de salida debe ser posterior a la entrada.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var r = new Reserva
            {
                IdCliente = (int)cmbCliente.SelectedValue,
                IdHabitacion = (int)cmbHabitacion.SelectedValue,
                IdEmpleado = (int)cmbEmpleado.SelectedValue,
                FechaEntrada = dtpEntrada.Value.Date,
                FechaSalida = dtpSalida.Value.Date,
                NumHuespedes = (int)nudHuespedes.Value,
                Observaciones = txtObservaciones.Text.Trim()
            };

            bool ocupada = dalRes.ExisteSolapamiento(
                r.IdHabitacion,
                r.FechaEntrada,
                r.FechaSalida
            );

            if (ocupada)
            {
                MessageBox.Show("Esa habitación ya está reservada en ese rango de fechas.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                dalRes.Crear(r);
                MessageBox.Show("✓ Reserva creada correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtObservaciones.Text = "";
                nudHuespedes.Value = 1;
                lblTotal.Text = "Selecciona habitación y fechas para calcular el total";
                lblTotal.ForeColor = Color.FromArgb(76, 175, 138);

                CargarReservas();
                CargarCombos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear reserva: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (dgvReservas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una reserva de la tabla.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var reserva = (Reserva)dgvReservas.SelectedRows[0].DataBoundItem;

            if (reserva.Estado != "Confirmada")
            {
                MessageBox.Show("Solo se pueden cancelar reservas en estado Confirmada.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Cancelar esta reserva?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dalRes.Cancelar(reserva.IdReserva);
                CargarReservas();
            }
        }
    }
}