namespace HotelProyecto
{
    partial class FrmInventario
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlIzquierdo = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblSubtitulo = new MaterialSkin.Controls.MaterialLabel();
            this.pnlCampos = new System.Windows.Forms.Panel();
            this.txtCodigo = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtNombre = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtDescripcion = new MaterialSkin.Controls.MaterialTextBox2();
            this.cmbCategoria = new MaterialSkin.Controls.MaterialComboBox();
            this.txtPrecioCompra = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtPrecioVenta = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtStock = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtStockMinimo = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtUnidad = new MaterialSkin.Controls.MaterialTextBox2();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnGuardar = new MaterialSkin.Controls.MaterialButton();
            this.btnLimpiar = new MaterialSkin.Controls.MaterialButton();
            this.btnEliminar = new MaterialSkin.Controls.MaterialButton();
            this.pnlDerecho = new System.Windows.Forms.Panel();
            this.pnlGridHeader = new System.Windows.Forms.Panel();
            this.lblGridTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.txtBuscar = new MaterialSkin.Controls.MaterialTextBox2();
            this.btnBuscar = new MaterialSkin.Controls.MaterialButton();
            this.lblTotal = new MaterialSkin.Controls.MaterialLabel();
            this.dgvProductos = new System.Windows.Forms.DataGridView();
            this.pnlIzquierdo.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlCampos.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.pnlDerecho.SuspendLayout();
            this.pnlGridHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.SuspendLayout();

            // pnlIzquierdo
            this.pnlIzquierdo.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.pnlIzquierdo.Controls.Add(this.pnlHeader);
            this.pnlIzquierdo.Controls.Add(this.pnlCampos);
            this.pnlIzquierdo.Controls.Add(this.pnlBotones);
            this.pnlIzquierdo.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlIzquierdo.Location = new System.Drawing.Point(0, 64);
            this.pnlIzquierdo.Name = "pnlIzquierdo";
            this.pnlIzquierdo.Size = new System.Drawing.Size(330, 636);

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(330, 70);

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Depth = 0;
            this.lblTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.H6;
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 12);
            this.lblTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Inventario de Suministros";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Depth = 0;
            this.lblSubtitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblSubtitulo.Location = new System.Drawing.Point(20, 42);
            this.lblSubtitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Text = "CRUD de productos del hotel";

            // pnlCampos
            this.pnlCampos.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.pnlCampos.Controls.Add(this.txtCodigo);
            this.pnlCampos.Controls.Add(this.txtNombre);
            this.pnlCampos.Controls.Add(this.txtDescripcion);
            this.pnlCampos.Controls.Add(this.cmbCategoria);
            this.pnlCampos.Controls.Add(this.txtPrecioCompra);
            this.pnlCampos.Controls.Add(this.txtPrecioVenta);
            this.pnlCampos.Controls.Add(this.txtStock);
            this.pnlCampos.Controls.Add(this.txtStockMinimo);
            this.pnlCampos.Controls.Add(this.txtUnidad);
            this.pnlCampos.Location = new System.Drawing.Point(0, 70);
            this.pnlCampos.Name = "pnlCampos";
            this.pnlCampos.Size = new System.Drawing.Size(330, 496);

            this.txtCodigo.AnimateReadOnly = false;
            this.txtCodigo.Depth = 0;
            this.txtCodigo.Hint = "Código";
            this.txtCodigo.Location = new System.Drawing.Point(20, 10);
            this.txtCodigo.MouseState = MaterialSkin.MouseState.OUT;
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(290, 48);

            this.txtNombre.AnimateReadOnly = false;
            this.txtNombre.Depth = 0;
            this.txtNombre.Hint = "Nombre del producto";
            this.txtNombre.Location = new System.Drawing.Point(20, 62);
            this.txtNombre.MouseState = MaterialSkin.MouseState.OUT;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(290, 48);

            this.txtDescripcion.AnimateReadOnly = false;
            this.txtDescripcion.Depth = 0;
            this.txtDescripcion.Hint = "Descripción";
            this.txtDescripcion.Location = new System.Drawing.Point(20, 114);
            this.txtDescripcion.MouseState = MaterialSkin.MouseState.OUT;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(290, 48);

            this.cmbCategoria.Depth = 0;
            this.cmbCategoria.Hint = "Categoría";
            this.cmbCategoria.Location = new System.Drawing.Point(20, 166);
            this.cmbCategoria.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(290, 48);

            this.txtPrecioCompra.AnimateReadOnly = false;
            this.txtPrecioCompra.Depth = 0;
            this.txtPrecioCompra.Hint = "Precio de Compra (RD$)";
            this.txtPrecioCompra.Location = new System.Drawing.Point(20, 218);
            this.txtPrecioCompra.MouseState = MaterialSkin.MouseState.OUT;
            this.txtPrecioCompra.Name = "txtPrecioCompra";
            this.txtPrecioCompra.Size = new System.Drawing.Size(140, 48);

            this.txtPrecioVenta.AnimateReadOnly = false;
            this.txtPrecioVenta.Depth = 0;
            this.txtPrecioVenta.Hint = "Precio de Venta (RD$)";
            this.txtPrecioVenta.Location = new System.Drawing.Point(170, 218);
            this.txtPrecioVenta.MouseState = MaterialSkin.MouseState.OUT;
            this.txtPrecioVenta.Name = "txtPrecioVenta";
            this.txtPrecioVenta.Size = new System.Drawing.Size(140, 48);

            this.txtStock.AnimateReadOnly = false;
            this.txtStock.Depth = 0;
            this.txtStock.Hint = "Stock Actual";
            this.txtStock.Location = new System.Drawing.Point(20, 270);
            this.txtStock.MouseState = MaterialSkin.MouseState.OUT;
            this.txtStock.Name = "txtStock";
            this.txtStock.Size = new System.Drawing.Size(140, 48);

            this.txtStockMinimo.AnimateReadOnly = false;
            this.txtStockMinimo.Depth = 0;
            this.txtStockMinimo.Hint = "Stock Mínimo";
            this.txtStockMinimo.Location = new System.Drawing.Point(170, 270);
            this.txtStockMinimo.MouseState = MaterialSkin.MouseState.OUT;
            this.txtStockMinimo.Name = "txtStockMinimo";
            this.txtStockMinimo.Size = new System.Drawing.Size(140, 48);

            this.txtUnidad.AnimateReadOnly = false;
            this.txtUnidad.Depth = 0;
            this.txtUnidad.Hint = "Unidad (Ej: Unidad, Litro, Par)";
            this.txtUnidad.Location = new System.Drawing.Point(20, 322);
            this.txtUnidad.MouseState = MaterialSkin.MouseState.OUT;
            this.txtUnidad.Name = "txtUnidad";
            this.txtUnidad.Size = new System.Drawing.Size(290, 48);

            // pnlBotones
            this.pnlBotones.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlBotones.Controls.Add(this.btnGuardar);
            this.pnlBotones.Controls.Add(this.btnLimpiar);
            this.pnlBotones.Controls.Add(this.btnEliminar);
            this.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotones.Size = new System.Drawing.Size(330, 70);

            this.btnGuardar.AutoSize = false;
            this.btnGuardar.Depth = 0;
            this.btnGuardar.HighEmphasis = true;
            this.btnGuardar.Icon = null;
            this.btnGuardar.Location = new System.Drawing.Point(20, 17);
            this.btnGuardar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(88, 36);
            this.btnGuardar.Text = "GUARDAR";
            this.btnGuardar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnLimpiar.AutoSize = false;
            this.btnLimpiar.Depth = 0;
            this.btnLimpiar.HighEmphasis = false;
            this.btnLimpiar.Icon = null;
            this.btnLimpiar.Location = new System.Drawing.Point(115, 17);
            this.btnLimpiar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(88, 36);
            this.btnLimpiar.Text = "LIMPIAR";
            this.btnLimpiar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            this.btnEliminar.AutoSize = false;
            this.btnEliminar.Depth = 0;
            this.btnEliminar.HighEmphasis = false;
            this.btnEliminar.Icon = null;
            this.btnEliminar.Location = new System.Drawing.Point(210, 17);
            this.btnEliminar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(88, 36);
            this.btnEliminar.Text = "ELIMINAR";
            this.btnEliminar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            // pnlDerecho
            this.pnlDerecho.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlDerecho.Controls.Add(this.pnlGridHeader);
            this.pnlDerecho.Controls.Add(this.dgvProductos);
            this.pnlDerecho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDerecho.Name = "pnlDerecho";

            // pnlGridHeader
            this.pnlGridHeader.BackColor = System.Drawing.Color.FromArgb(18, 18, 18);
            this.pnlGridHeader.Controls.Add(this.lblGridTitulo);
            this.pnlGridHeader.Controls.Add(this.txtBuscar);
            this.pnlGridHeader.Controls.Add(this.btnBuscar);
            this.pnlGridHeader.Controls.Add(this.lblTotal);
            this.pnlGridHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGridHeader.Size = new System.Drawing.Size(818, 60);

            this.lblGridTitulo.AutoSize = true;
            this.lblGridTitulo.Depth = 0;
            this.lblGridTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblGridTitulo.ForeColor = System.Drawing.Color.White;
            this.lblGridTitulo.Location = new System.Drawing.Point(15, 18);
            this.lblGridTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblGridTitulo.Name = "lblGridTitulo";
            this.lblGridTitulo.Text = "Productos";

            this.txtBuscar.AnimateReadOnly = false;
            this.txtBuscar.Depth = 0;
            this.txtBuscar.Hint = "Buscar por código o nombre...";
            this.txtBuscar.Location = new System.Drawing.Point(130, 8);
            this.txtBuscar.MouseState = MaterialSkin.MouseState.OUT;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(280, 48);

            this.btnBuscar.AutoSize = false;
            this.btnBuscar.Depth = 0;
            this.btnBuscar.HighEmphasis = false;
            this.btnBuscar.Icon = null;
            this.btnBuscar.Location = new System.Drawing.Point(420, 18);
            this.btnBuscar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(88, 30);
            this.btnBuscar.Text = "BUSCAR";
            this.btnBuscar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            this.lblTotal.AutoSize = true;
            this.lblTotal.Depth = 0;
            this.lblTotal.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblTotal.Location = new System.Drawing.Point(700, 22);
            this.lblTotal.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "0 productos";

            // dgvProductos
            this.dgvProductos.AllowUserToAddRows = false;
            this.dgvProductos.AllowUserToDeleteRows = false;
            this.dgvProductos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProductos.MultiSelect = false;
            this.dgvProductos.Name = "dgvProductos";
            this.dgvProductos.ReadOnly = true;
            this.dgvProductos.RowHeadersVisible = false;
            this.dgvProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 700);
            this.Controls.Add(this.pnlDerecho);
            this.Controls.Add(this.pnlIzquierdo);
            this.Name = "FrmInventario";
            this.Text = "Inventario de Suministros";
            this.Load += new System.EventHandler(this.FrmInventario_Load);
            this.pnlIzquierdo.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCampos.ResumeLayout(false);
            this.pnlCampos.PerformLayout();
            this.pnlBotones.ResumeLayout(false);
            this.pnlDerecho.ResumeLayout(false);
            this.pnlGridHeader.ResumeLayout(false);
            this.pnlGridHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlIzquierdo;
        private System.Windows.Forms.Panel pnlHeader;
        private MaterialSkin.Controls.MaterialLabel lblTitulo;
        private MaterialSkin.Controls.MaterialLabel lblSubtitulo;
        private System.Windows.Forms.Panel pnlCampos;
        private MaterialSkin.Controls.MaterialTextBox2 txtCodigo;
        private MaterialSkin.Controls.MaterialTextBox2 txtNombre;
        private MaterialSkin.Controls.MaterialTextBox2 txtDescripcion;
        private MaterialSkin.Controls.MaterialComboBox cmbCategoria;
        private MaterialSkin.Controls.MaterialTextBox2 txtPrecioCompra;
        private MaterialSkin.Controls.MaterialTextBox2 txtPrecioVenta;
        private MaterialSkin.Controls.MaterialTextBox2 txtStock;
        private MaterialSkin.Controls.MaterialTextBox2 txtStockMinimo;
        private MaterialSkin.Controls.MaterialTextBox2 txtUnidad;
        private System.Windows.Forms.Panel pnlBotones;
        private MaterialSkin.Controls.MaterialButton btnGuardar;
        private MaterialSkin.Controls.MaterialButton btnLimpiar;
        private MaterialSkin.Controls.MaterialButton btnEliminar;
        private System.Windows.Forms.Panel pnlDerecho;
        private System.Windows.Forms.Panel pnlGridHeader;
        private MaterialSkin.Controls.MaterialLabel lblGridTitulo;
        private MaterialSkin.Controls.MaterialTextBox2 txtBuscar;
        private MaterialSkin.Controls.MaterialButton btnBuscar;
        private MaterialSkin.Controls.MaterialLabel lblTotal;
        private System.Windows.Forms.DataGridView dgvProductos;
    }
}