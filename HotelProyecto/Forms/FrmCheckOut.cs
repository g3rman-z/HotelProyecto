using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace HotelProyecto
{
    public partial class FrmCheckOut : MaterialForm
    {
        ReservaDAL dalRes = new ReservaDAL();
        EmpleadoDAL dalEmp = new EmpleadoDAL();
        Reserva reservaActual;

        public FrmCheckOut()
        {
            InitializeComponent();
        }

        private void FrmCheckOut_Load(object sender, EventArgs e)
        {
            cmbMetodoPago.Items.AddRange(new string[]
                { "Efectivo", "Tarjeta de Crédito", "Tarjeta de Débito", "Transferencia" });
            cmbMetodoPago.SelectedIndex = 0;

            var emps = dalEmp.ObtenerTodos();
            cmbEmpleado.DataSource = emps;
            cmbEmpleado.DisplayMember = "NombreCompleto";
            cmbEmpleado.ValueMember = "Id";

            pnlFactura.Visible = false;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string busqueda = txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(busqueda))
            {
                MessageBox.Show("Escribe el número de habitación o nombre del cliente.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            reservaActual = dalRes.BuscarCheckInActivo(busqueda);

            if (reservaActual == null)
            {
                MessageBox.Show("No se encontró ninguna estancia activa con ese dato.",
                    "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                pnlFactura.Visible = false;
                return;
            }

            // Calcular montos
            decimal subHab = reservaActual.SubtotalHab;
            decimal subServ = ObtenerServiciosReserva(reservaActual.IdReserva);
            decimal subVenta = ObtenerVentasReserva(reservaActual.IdReserva);
            decimal totalSub = subHab + subServ + subVenta;
            decimal itbis = totalSub * 0.18m;
            decimal total = totalSub + itbis;

            // Llenar datos
            lblCliente.Text = $"Cliente:               {reservaActual.ClienteNombre}";
            lblHab.Text = $"Habitación:            {reservaActual.HabitacionNumero} — {reservaActual.HabitacionTipo}";
            lblNoches.Text = $"Noches:                {reservaActual.NumNoches}  (RD$ {reservaActual.PrecioNoche:N2}/noche)";
            lblSubHab.Text = $"Subtotal habitación:   RD$ {subHab:N2}";
            lblSubServ.Text = $"Servicios adicionales: RD$ {subServ:N2}";
            lblSubVentas.Text = $"Productos consumidos:  RD$ {subVenta:N2}";
            lblITBIS.Text = $"ITBIS 18%:             RD$ {itbis:N2}";
            lblTotal.Text = $"TOTAL A PAGAR:         RD$ {total:N2}";

            // Colorear ventas si tiene productos
            lblSubVentas.ForeColor = subVenta > 0
                ? Color.FromArgb(201, 169, 110)
                : Color.FromArgb(100, 100, 100);

            pnlFactura.Visible = true;
        }

        decimal ObtenerServiciosReserva(int idReserva)
        {
            try
            {
                string cn = ConfigurationManager.ConnectionStrings["HotelUTESA"].ConnectionString;
                using (var con = new SqlConnection(cn))
                using (var cmd = new SqlCommand(@"
                    SELECT ISNULL(SUM(rs.Cantidad * s.Precio), 0)
                    FROM ReservaServicio rs
                    JOIN Servicio s ON rs.IdServicio = s.IdServicio
                    WHERE rs.IdReserva = @Id", con))
                {
                    cmd.Parameters.AddWithValue("@Id", idReserva);
                    con.Open();
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
            catch { return 0; }
        }

        decimal ObtenerVentasReserva(int idReserva)
        {
            try
            {
                // Busca facturas de venta asociadas a esta reserva via observaciones
                string cn = ConfigurationManager.ConnectionStrings["HotelUTESA"].ConnectionString;
                using (var con = new SqlConnection(cn))
                using (var cmd = new SqlCommand(@"
                    SELECT ISNULL(SUM(Total), 0)
                    FROM FacturaVenta
                    WHERE Observaciones LIKE '%[Reserva #' + CAST(@Id AS NVARCHAR) + ']%'
                      AND Estado = 'Pagada'", con))
                {
                    cmd.Parameters.AddWithValue("@Id", idReserva);
                    con.Open();
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
            catch { return 0; }
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (reservaActual == null)
            {
                MessageBox.Show("Busca una reserva primero.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string metodoPago = cmbMetodoPago.SelectedItem?.ToString() ?? "Efectivo";
            int idEmpleado = (int)(cmbEmpleado.SelectedValue ?? 0);

            decimal subHab = reservaActual.SubtotalHab;
            decimal subServ = ObtenerServiciosReserva(reservaActual.IdReserva);
            decimal subVenta = ObtenerVentasReserva(reservaActual.IdReserva);
            decimal totalSub = subHab + subServ + subVenta;
            decimal total = totalSub * 1.18m;

            if (MessageBox.Show(
                $"¿Confirmar Check-Out?\n\nTotal: RD$ {total:N2}\nMétodo de pago: {metodoPago}",
                "Confirmar Check-Out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                var service = new ReservaService();
                service.RealizarCheckOut(
                    reservaActual.IdReserva,
                    idEmpleado,
                    metodoPago);

                MessageBox.Show(
                    $"Check-Out completado.\n\nTotal cobrado: RD$ {total:N2}\nHabitación liberada.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                pnlFactura.Visible = false;
                txtBuscar.Text = "";
                reservaActual = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en Check-Out: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}