using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace HotelProyecto
{
    public partial class FrmPrincipal : MaterialForm
    {
        public FrmPrincipal()
        {
            InitializeComponent();

            var manager = MaterialSkinManager.Instance;
            manager.AddFormToManage(this);
            manager.Theme = MaterialSkinManager.Themes.DARK;
            manager.ColorScheme = new ColorScheme(
                Primary.BlueGrey800,
                Primary.BlueGrey900,
                Primary.BlueGrey500,
                Accent.LightBlue200,
                TextShade.WHITE
            );
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            new FrmInventario().ShowDialog();
            CargarEstadisticas();
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            new FrmVentas().ShowDialog();
            CargarEstadisticas();
        }
        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            // Fecha
            lblFecha.Text = DateTime.Now.ToString(
                "dddd, dd 'de' MMMM 'de' yyyy",
                new System.Globalization.CultureInfo("es-DO"));

            // Hora con timer
            lblHora.Text = DateTime.Now.ToString("hh:mm tt");
            var timer = new Timer { Interval = 1000 };
            timer.Tick += (s, ev) =>
                lblHora.Text = DateTime.Now.ToString("hh:mm tt");
            timer.Start();

            // Cargar estadísticas del dashboard
            CargarEstadisticas();

            // Redondear esquinas de las cards
            foreach (var pnl in new[] { pnlCard1, pnlCard2, pnlCard3, pnlCard4 })
            {
                pnl.Paint += (s, ev) =>
                {
                    var panel = (Panel)s;
                    ev.Graphics.Clear(panel.BackColor);
                };
            }
        }

        void CargarEstadisticas()
        {
            try
            {
                var dalHab = new HabitacionDAL();
                var habs = dalHab.ObtenerTodas();

                int disponibles = habs.FindAll(h => h.Estado == "Disponible").Count;
                int ocupadas = habs.FindAll(h => h.Estado == "Ocupada").Count;

                lblCard1Valor.Text = disponibles.ToString();
                lblCard2Valor.Text = ocupadas.ToString();

                var dalCli = new ClienteDAL();
                var clientes = dalCli.ObtenerTodos();
                lblCard4Valor.Text = clientes.Count.ToString();

                var dalRes = new ReservaDAL();
                var reservas = dalRes.ObtenerActivas();
                lblCard3Valor.Text = reservas.Count.ToString();
            }
            catch
            {
                // Si no hay conexión muestra valores por defecto
                lblCard1Valor.Text = "--";
                lblCard2Valor.Text = "--";
                lblCard3Valor.Text = "--";
                lblCard4Valor.Text = "--";
            }
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            new FrmClientes().ShowDialog();
            CargarEstadisticas();
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            new FrmEmpleados().ShowDialog();
        }

        private void btnHabitaciones_Click(object sender, EventArgs e)
        {
            new FrmHabitaciones().ShowDialog();
            CargarEstadisticas();
        }

        private void btnReservas_Click(object sender, EventArgs e)
        {
            new FrmReservas().ShowDialog();
            CargarEstadisticas();
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            new FrmCheckIn().ShowDialog();
            CargarEstadisticas();
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            new FrmCheckOut().ShowDialog();
            CargarEstadisticas();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            new FrmReportes().ShowDialog();
        }
    }
}