using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace HotelProyecto
{
    public partial class FrmInventario : MaterialForm
    {
        InventarioDAL dal = new InventarioDAL();
        int idSeleccionado = 0;

        public FrmInventario()
        {
            InitializeComponent();
        }

        private void FrmInventario_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarCategorias();
            CargarProductos();
            dgvProductos.CellClick += DgvProductos_CellClick;
        }

        void CargarCategorias()
        {
            var cats = dal.ObtenerCategorias();
            cmbCategoria.DataSource = cats;
            cmbCategoria.DisplayMember = "Nombre";
            cmbCategoria.ValueMember = "IdCategoria";
        }

        void CargarProductos()
        {
            var lista = dal.ObtenerTodos();
            dgvProductos.DataSource = null;
            dgvProductos.Columns.Clear();
            dgvProductos.AutoGenerateColumns = false;

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Codigo", HeaderText = "Código", Width = 80 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Nombre", HeaderText = "Nombre", FillWeight = 180 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "CategoriaNombre", HeaderText = "Categoría", FillWeight = 100 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "PrecioVenta", HeaderText = "Precio Venta", Width = 100 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "StockActual", HeaderText = "Stock", Width = 65 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "StockMinimo", HeaderText = "Stock Mín.", Width = 80 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Unidad", HeaderText = "Unidad", Width = 70 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "EstadoStock", HeaderText = "Estado", Width = 100 });

            foreach (DataGridViewColumn col in dgvProductos.Columns)
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvProductos.DataSource = lista;
            lblTotal.Text = $"{lista.Count} productos";

            // Colorear filas con bajo stock
            foreach (DataGridViewRow row in dgvProductos.Rows)
            {
                var prod = (Producto)row.DataBoundItem;
                if (prod != null && prod.BajoStock)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(60, 28, 28);
                    foreach (DataGridViewColumn col in dgvProductos.Columns)
                    {
                        if (col.DataPropertyName == "EstadoStock")
                        {
                            row.Cells[col.Index].Style.ForeColor =
                                Color.FromArgb(224, 92, 92);
                            row.Cells[col.Index].Style.Font =
                                new Font("Segoe UI", 9f, FontStyle.Bold);
                        }
                    }
                }
            }
        }

        void ConfigurarGrid()
        {
            var dgv = dgvProductos;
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

        private void DgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var p = (Producto)dgvProductos.Rows[e.RowIndex].DataBoundItem;
            if (p == null) return;

            idSeleccionado = p.IdProducto;
            txtCodigo.Text = p.Codigo;
            txtNombre.Text = p.Nombre;
            txtDescripcion.Text = p.Descripcion ?? "";
            txtPrecioCompra.Text = p.PrecioCompra.ToString("N2");
            txtPrecioVenta.Text = p.PrecioVenta.ToString("N2");
            txtStock.Text = p.StockActual.ToString();
            txtStockMinimo.Text = p.StockMinimo.ToString();
            txtUnidad.Text = p.Unidad;
            cmbCategoria.SelectedValue = p.IdCategoria;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(texto))
            {
                CargarProductos();
                return;
            }
            var lista = dal.BuscarProductos(texto);
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = lista;
            lblTotal.Text = $"{lista.Count} productos";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Código y Nombre son obligatorios.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal pCompra = 0, pVenta = 0;
            int stock = 0, stockMin = 0;
            decimal.TryParse(txtPrecioCompra.Text, out pCompra);
            decimal.TryParse(txtPrecioVenta.Text, out pVenta);
            int.TryParse(txtStock.Text, out stock);
            int.TryParse(txtStockMinimo.Text, out stockMin);

            var p = new Producto
            {
                IdProducto = idSeleccionado,
                Codigo = txtCodigo.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                IdCategoria = (int)(cmbCategoria.SelectedValue ?? 1),
                PrecioCompra = pCompra,
                PrecioVenta = pVenta,
                StockActual = stock,
                StockMinimo = stockMin,
                Unidad = string.IsNullOrWhiteSpace(txtUnidad.Text)
                               ? "Unidad" : txtUnidad.Text.Trim()
            };

            try
            {
                dal.Guardar(p);
                MessageBox.Show("✓ Producto guardado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => LimpiarCampos();

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un producto de la tabla.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("¿Eliminar este producto?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dal.Eliminar(idSeleccionado);
                LimpiarCampos();
                CargarProductos();
            }
        }

        void LimpiarCampos()
        {
            idSeleccionado = 0;
            txtCodigo.Text = "";
            txtNombre.Text = "";
            txtDescripcion.Text = "";
            txtPrecioCompra.Text = "";
            txtPrecioVenta.Text = "";
            txtStock.Text = "";
            txtStockMinimo.Text = "";
            txtUnidad.Text = "";
            cmbCategoria.SelectedIndex = 0;
        }
    }
}