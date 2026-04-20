using HotelProyecto.Models;
using MaterialSkin.Controls;
using System;
using System.Windows.Forms;

namespace HotelProyecto
{
    public partial class FrmCheckIn : MaterialForm
    {
        ReservaDAL dalRes = new ReservaDAL();
        EmpleadoDAL dalEmp = new EmpleadoDAL();
        Reserva reservaActual;

        public FrmCheckIn()
        {
            InitializeComponent();
        }

        private void FrmCheckIn_Load(object sender, EventArgs e)
        {
            // Cargar empleados en el combo
            var empleados = dalEmp.ObtenerTodos();
            cmbEmpleado.DataSource = empleados;
            cmbEmpleado.DisplayMember = "NombreCompleto";
            cmbEmpleado.ValueMember = "Id";

            // Ocultar el panel de info hasta que se busque
            pnlInfo.Visible = false;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string busqueda = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(busqueda))
            {
                MessageBox.Show("Escribe el ID de la reserva o la cédula del cliente.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            reservaActual = dalRes.BuscarConfirmada(busqueda);

            if (reservaActual == null)
            {
                MessageBox.Show("No se encontró ninguna reserva confirmada con ese dato.",
                    "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                pnlInfo.Visible = false;
                return;
            }

            // Mostrar datos de la reserva en el panel
            lblCliente.Text = "Cliente:     " + reservaActual.ClienteNombre;
            lblHabitacion.Text = "Habitación:  " + reservaActual.HabitacionNumero +
                                 " — " + reservaActual.HabitacionTipo;
            lblFechas.Text = $"Entrada: {reservaActual.FechaEntrada:dd/MM/yyyy}   " +
                                 $"→   Salida: {reservaActual.FechaSalida:dd/MM/yyyy}";
            lblNoches.Text = $"Noches: {reservaActual.NumNoches}";

            decimal total = reservaActual.SubtotalHab * 1.18m;
            lblTotal.Text = $"Total estimado: RD$ {total:N2}";

            pnlInfo.Visible = true;
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (reservaActual == null)
            {
                MessageBox.Show("Primero busca una reserva.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbEmpleado.SelectedItem == null)
            {
                MessageBox.Show("Selecciona el recepcionista que realiza el Check-In.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idEmpleado = (int)cmbEmpleado.SelectedValue;

            var service = new ReservaService();
            var (exito, mensaje) = service.RealizarCheckIn(
                reservaActual.IdReserva,
                idEmpleado,
                reservaActual.RowVersion);

            if (exito)
            {
                MessageBox.Show("✓ " + mensaje, "Check-In Exitoso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                pnlInfo.Visible = false;
                txtBuscar.Text = "";
                reservaActual = null;
            }
            else
            {
                MessageBox.Show("⚠ " + mensaje, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmCheckIn_Load_1(object sender, EventArgs e)
        {

        }
    }
}