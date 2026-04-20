using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace HotelProyecto
{
    public partial class FrmVentas : MaterialForm
    {
        InventarioDAL dalInv = new InventarioDAL();
        ReservaDAL dalRes = new ReservaDAL();
        List<ItemCarrito> carrito = new List<ItemCarrito>();
        int idReservaSeleccionada = 0;

        public FrmVentas()
        {
            InitializeComponent();
        }

        private void FrmVentas_Load(object sender, EventArgs e)
        {
            ConfigurarGridProductos();
            ConfigurarGridCarrito();
            CargarCuentas();
            CargarTodosProductos();

            txtBuscar.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter) btnBuscar_Click(null, null);
            };
        }

        void CargarCuentas()
        {
            try
            {
                var reservas = dalRes.ObtenerActivas();
                cmbCuenta.Items.Clear();
                cmbCuenta.Items.Add("-- Venta general (sin habitación) --");

                foreach (var r in reservas)
                {
                    if (r.Estado == "CheckIn")
                        cmbCuenta.Items.Add(
                            $"Hab. {r.HabitacionNumero} — {r.ClienteNombre}  [ID:{r.IdReserva}]");
                }

                cmbCuenta.SelectedIndex = 0;
            }
            catch { cmbCuenta.Items.Add("-- Venta general --"); cmbCuenta.SelectedIndex = 0; }
        }

        void CargarTodosProductos()
        {
            MostrarProductos(dalInv.ObtenerTodos());
        }

        void MostrarProductos(List<Producto> lista)
        {
            dgvProductos.DataSource = null;
            dgvProductos.Columns.Clear();
            dgvProductos.AutoGenerateColumns = false;

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Codigo", HeaderText = "Código", Width = 80 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Nombre", HeaderText = "Nombre", FillWeight = 200 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "PrecioVenta", HeaderText = "Precio", Width = 90 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "StockActual", HeaderText = "Stock", Width = 60 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Unidad", HeaderText = "Unidad", Width = 70 });

            foreach (DataGridViewColumn col in dgvProductos.Columns)
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvProductos.DataSource = lista;

            foreach (DataGridViewRow row in dgvProductos.Rows)
            {
                var p = (Producto)row.DataBoundItem;
                if (p != null && p.BajoStock)
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(224, 92, 92);
            }
        }

        void ConfigurarGridProductos()
        {
            var dgv = dgvProductos;
            dgv.BackgroundColor = Color.FromArgb(22, 22, 22);
            dgv.ForeColor = Color.White;
            dgv.GridColor = Color.FromArgb(40, 40, 40);
            dgv.BorderStyle = BorderStyle.None;
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(28, 28, 28);
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 90, 130);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.Padding = new Padding(5, 6, 5, 6);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 18, 18);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(150, 150, 150);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 38;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 36;
            dgv.AllowUserToAddRows = false;
        }

        void ConfigurarGridCarrito()
        {
            var dgv = dgvCarrito;
            dgv.BackgroundColor = Color.FromArgb(22, 22, 22);
            dgv.ForeColor = Color.White;
            dgv.GridColor = Color.FromArgb(40, 40, 40);
            dgv.BorderStyle = BorderStyle.None;
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(32, 32, 32);
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 90, 130);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.Padding = new Padding(5, 6, 5, 6);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 18, 18);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(150, 150, 150);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 38;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 36;
            dgv.AllowUserToAddRows = false;
            dgv.AutoGenerateColumns = false;

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Codigo", HeaderText = "Código", Width = 80 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Nombre", HeaderText = "Producto", FillWeight = 200 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Cantidad", HeaderText = "Cant.", Width = 55 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "PrecioUnitario", HeaderText = "Precio", Width = 80 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Subtotal", HeaderText = "Subtotal", Width = 90 });

            foreach (DataGridViewColumn col in dgv.Columns)
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        void RefrescarCarrito()
        {
            dgvCarrito.DataSource = null;
            dgvCarrito.DataSource = new System.ComponentModel.BindingList<ItemCarrito>(carrito);

            decimal subtotal = 0;
            foreach (var item in carrito) subtotal += item.Subtotal;
            decimal itbis = subtotal * 0.18m;
            decimal total = subtotal + itbis;

            lblSubtotal.Text = $"Subtotal:    RD$ {subtotal:N2}";
            lblITBIS.Text = $"ITBIS 18%:   RD$ {itbis:N2}";
            lblTotal.Text = $"TOTAL:       RD$ {total:N2}";

           
            string cuenta = cmbCuenta.SelectedItem?.ToString() ?? "";
            lblCarritoTit.Text = cuenta.StartsWith("--")
                ? "Carrito — Venta General"
                : $"Carrito — {cuenta.Split('—')[0].Trim()}";
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.Trim();
            MostrarProductos(string.IsNullOrEmpty(texto)
                ? dalInv.ObtenerTodos()
                : dalInv.BuscarProductos(texto));
        }

        private void dgvProductos_CellDoubleClick(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var p = (Producto)dgvProductos.Rows[e.RowIndex].DataBoundItem;
            if (p == null) return;

            if (p.StockActual <= 0)
            {
                MessageBox.Show($"'{p.Nombre}' no tiene stock disponible.",
                    "Sin Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existente = carrito.Find(x => x.IdProducto == p.IdProducto);
            if (existente != null)
            {
                if (existente.Cantidad >= p.StockActual)
                {
                    MessageBox.Show($"No puedes agregar más de {p.StockActual} unidades.",
                        "Stock Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                existente.Cantidad++;
            }
            else
            {
                carrito.Add(new ItemCarrito
                {
                    IdProducto = p.IdProducto,
                    Codigo = p.Codigo,
                    Nombre = p.Nombre,
                    PrecioUnitario = p.PrecioVenta,
                    Cantidad = 1
                });
            }
            RefrescarCarrito();
        }

        private void btnVaciar_Click(object sender, EventArgs e)
        {
            carrito.Clear();
            RefrescarCarrito();
        }

        private void btnProcesar_Click(object sender, EventArgs e)
        {
            if (carrito.Count == 0)
            {
                MessageBox.Show("El carrito está vacío.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idReserva = 0;
            string cuentaTexto = "Venta General";
            string cuenta = cmbCuenta.SelectedItem?.ToString() ?? "";

            if (!cuenta.StartsWith("--"))
            {
                int ini = cuenta.IndexOf("[ID:") + 4;
                int fin = cuenta.IndexOf("]", ini);
                if (ini > 3 && fin > ini)
                    int.TryParse(cuenta.Substring(ini, fin - ini), out idReserva);
                cuentaTexto = cuenta;
            }

            decimal subtotal = 0;
            foreach (var item in carrito) subtotal += item.Subtotal;
            decimal total = subtotal * 1.18m;

            var confirm = MessageBox.Show(
                $"Cuenta: {cuentaTexto}\n\nTotal: RD$ {total:N2}\n\n¿Confirmar venta?",
                "Confirmar Venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                int idUsuario = UsuarioSesion.Actual?.IdUsuario ?? 0;
                string obs = txtObservaciones.Text.Trim();

                if (idReserva > 0)
                    obs = $"[Reserva #{idReserva}] {obs}".Trim();

                var (numFac, totalFac) = dalInv.ProcesarVenta(carrito, idUsuario, obs);

                MessageBox.Show(
                    $"Venta procesada.\n\nFactura: {numFac}\nTotal: RD$ {totalFac:N2}",
                    "Venta Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                carrito.Clear();
                txtObservaciones.Text = "";
                RefrescarCarrito();
                CargarTodosProductos();
                CargarCuentas(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}