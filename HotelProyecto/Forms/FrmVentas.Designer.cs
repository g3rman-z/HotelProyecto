namespace HotelProyecto
{
    partial class FrmVentas
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblSubtitulo = new MaterialSkin.Controls.MaterialLabel();
            this.pnlBuscar = new System.Windows.Forms.Panel();
            this.lblCuenta = new MaterialSkin.Controls.MaterialLabel();
            this.cmbCuenta = new MaterialSkin.Controls.MaterialComboBox();
            this.txtBuscar = new MaterialSkin.Controls.MaterialTextBox2();
            this.btnBuscar = new MaterialSkin.Controls.MaterialButton();
            this.dgvProductos = new System.Windows.Forms.DataGridView();
            this.pnlCarrito = new System.Windows.Forms.Panel();
            this.pnlCarritoHead = new System.Windows.Forms.Panel();
            this.lblCarritoTit = new MaterialSkin.Controls.MaterialLabel();
            this.btnVaciar = new MaterialSkin.Controls.MaterialButton();
            this.dgvCarrito = new System.Windows.Forms.DataGridView();
            this.pnlTotales = new System.Windows.Forms.Panel();
            this.lblSubtotal = new MaterialSkin.Controls.MaterialLabel();
            this.lblITBIS = new MaterialSkin.Controls.MaterialLabel();
            this.lblTotal = new MaterialSkin.Controls.MaterialLabel();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.txtObservaciones = new MaterialSkin.Controls.MaterialTextBox2();
            this.btnProcesar = new MaterialSkin.Controls.MaterialButton();
            this.pnlTop.SuspendLayout();
            this.pnlBuscar.SuspendLayout();
            this.pnlCarrito.SuspendLayout();
            this.pnlCarritoHead.SuspendLayout();
            this.pnlTotales.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarrito)).BeginInit();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Controls.Add(this.lblSubtitulo);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 64);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1148, 50);

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Depth = 0;
            this.lblTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.H6;
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 10);
            this.lblTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Punto de Venta";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Depth = 0;
            this.lblSubtitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblSubtitulo.Location = new System.Drawing.Point(220, 15);
            this.lblSubtitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Text = "Selecciona la cuenta y agrega productos al carrito con doble clic";

            // pnlBuscar — incluye combo de cuenta
            this.pnlBuscar.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.pnlBuscar.Controls.Add(this.lblCuenta);
            this.pnlBuscar.Controls.Add(this.cmbCuenta);
            this.pnlBuscar.Controls.Add(this.txtBuscar);
            this.pnlBuscar.Controls.Add(this.btnBuscar);
            this.pnlBuscar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBuscar.Location = new System.Drawing.Point(0, 114);
            this.pnlBuscar.Name = "pnlBuscar";
            this.pnlBuscar.Size = new System.Drawing.Size(660, 80);

            this.lblCuenta.AutoSize = true;
            this.lblCuenta.Depth = 0;
            this.lblCuenta.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblCuenta.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblCuenta.Location = new System.Drawing.Point(15, 5);
            this.lblCuenta.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCuenta.Name = "lblCuenta";
            this.lblCuenta.Text = "Cargar a cuenta de:";

            this.cmbCuenta.Depth = 0;
            this.cmbCuenta.Hint = "Seleccionar habitación / cliente";
            this.cmbCuenta.Location = new System.Drawing.Point(15, 20);
            this.cmbCuenta.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbCuenta.Name = "cmbCuenta";
            this.cmbCuenta.Size = new System.Drawing.Size(240, 48);

            this.txtBuscar.AnimateReadOnly = false;
            this.txtBuscar.Depth = 0;
            this.txtBuscar.Hint = "Buscar producto por código o nombre...";
            this.txtBuscar.Location = new System.Drawing.Point(270, 20);
            this.txtBuscar.MouseState = MaterialSkin.MouseState.OUT;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(250, 48);

            this.btnBuscar.AutoSize = false;
            this.btnBuscar.Depth = 0;
            this.btnBuscar.HighEmphasis = true;
            this.btnBuscar.Icon = null;
            this.btnBuscar.Location = new System.Drawing.Point(530, 30);
            this.btnBuscar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(110, 36);
            this.btnBuscar.Text = "BUSCAR";
            this.btnBuscar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            // dgvProductos
            this.dgvProductos.AllowUserToAddRows = false;
            this.dgvProductos.AllowUserToDeleteRows = false;
            this.dgvProductos.Location = new System.Drawing.Point(0, 194);
            this.dgvProductos.MultiSelect = false;
            this.dgvProductos.Name = "dgvProductos";
            this.dgvProductos.ReadOnly = true;
            this.dgvProductos.RowHeadersVisible = false;
            this.dgvProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductos.Size = new System.Drawing.Size(660, 470);
            this.dgvProductos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductos_CellDoubleClick);

            // pnlCarrito
            this.pnlCarrito.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.pnlCarrito.Controls.Add(this.pnlCarritoHead);
            this.pnlCarrito.Controls.Add(this.dgvCarrito);
            this.pnlCarrito.Controls.Add(this.pnlTotales);
            this.pnlCarrito.Controls.Add(this.pnlFooter);
            this.pnlCarrito.Location = new System.Drawing.Point(670, 114);
            this.pnlCarrito.Name = "pnlCarrito";
            this.pnlCarrito.Size = new System.Drawing.Size(478, 550);

            this.pnlCarritoHead.BackColor = System.Drawing.Color.FromArgb(18, 18, 18);
            this.pnlCarritoHead.Controls.Add(this.lblCarritoTit);
            this.pnlCarritoHead.Controls.Add(this.btnVaciar);
            this.pnlCarritoHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCarritoHead.Size = new System.Drawing.Size(478, 45);

            this.lblCarritoTit.AutoSize = true;
            this.lblCarritoTit.Depth = 0;
            this.lblCarritoTit.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblCarritoTit.ForeColor = System.Drawing.Color.White;
            this.lblCarritoTit.Location = new System.Drawing.Point(15, 12);
            this.lblCarritoTit.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCarritoTit.Name = "lblCarritoTit";
            this.lblCarritoTit.Text = "Carrito";

            this.btnVaciar.AutoSize = false;
            this.btnVaciar.Depth = 0;
            this.btnVaciar.HighEmphasis = false;
            this.btnVaciar.Icon = null;
            this.btnVaciar.Location = new System.Drawing.Point(355, 8);
            this.btnVaciar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnVaciar.Name = "btnVaciar";
            this.btnVaciar.Size = new System.Drawing.Size(110, 28);
            this.btnVaciar.Text = "VACIAR";
            this.btnVaciar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnVaciar.UseVisualStyleBackColor = true;
            this.btnVaciar.Click += new System.EventHandler(this.btnVaciar_Click);

            this.dgvCarrito.AllowUserToAddRows = false;
            this.dgvCarrito.AllowUserToDeleteRows = false;
            this.dgvCarrito.Location = new System.Drawing.Point(0, 45);
            this.dgvCarrito.Name = "dgvCarrito";
            this.dgvCarrito.ReadOnly = true;
            this.dgvCarrito.RowHeadersVisible = false;
            this.dgvCarrito.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCarrito.Size = new System.Drawing.Size(478, 290);

            this.pnlTotales.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
            this.pnlTotales.Controls.Add(this.lblSubtotal);
            this.pnlTotales.Controls.Add(this.lblITBIS);
            this.pnlTotales.Controls.Add(this.lblTotal);
            this.pnlTotales.Location = new System.Drawing.Point(0, 335);
            this.pnlTotales.Name = "pnlTotales";
            this.pnlTotales.Size = new System.Drawing.Size(478, 110);

            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Depth = 0;
            this.lblSubtotal.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.lblSubtotal.Location = new System.Drawing.Point(20, 12);
            this.lblSubtotal.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Text = "Subtotal:    RD$ 0.00";

            this.lblITBIS.AutoSize = true;
            this.lblITBIS.Depth = 0;
            this.lblITBIS.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblITBIS.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.lblITBIS.Location = new System.Drawing.Point(20, 42);
            this.lblITBIS.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblITBIS.Name = "lblITBIS";
            this.lblITBIS.Text = "ITBIS 18%:   RD$ 0.00";

            this.lblTotal.AutoSize = true;
            this.lblTotal.Depth = 0;
            this.lblTotal.FontType = MaterialSkin.MaterialSkinManager.fontType.H5;
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(201, 169, 110);
            this.lblTotal.Location = new System.Drawing.Point(20, 72);
            this.lblTotal.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "TOTAL:       RD$ 0.00";

            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlFooter.Controls.Add(this.txtObservaciones);
            this.pnlFooter.Controls.Add(this.btnProcesar);
            this.pnlFooter.Location = new System.Drawing.Point(0, 445);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(478, 105);

            this.txtObservaciones.AnimateReadOnly = false;
            this.txtObservaciones.Depth = 0;
            this.txtObservaciones.Hint = "Observaciones (opcional)";
            this.txtObservaciones.Location = new System.Drawing.Point(15, 12);
            this.txtObservaciones.MouseState = MaterialSkin.MouseState.OUT;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(260, 48);

            this.btnProcesar.AutoSize = false;
            this.btnProcesar.Depth = 0;
            this.btnProcesar.HighEmphasis = true;
            this.btnProcesar.Icon = null;
            this.btnProcesar.Location = new System.Drawing.Point(288, 22);
            this.btnProcesar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnProcesar.Name = "btnProcesar";
            this.btnProcesar.Size = new System.Drawing.Size(175, 42);
            this.btnProcesar.Text = "PROCESAR VENTA";
            this.btnProcesar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnProcesar.UseVisualStyleBackColor = true;
            this.btnProcesar.Click += new System.EventHandler(this.btnProcesar_Click);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 700);
            this.Controls.Add(this.pnlCarrito);
            this.Controls.Add(this.dgvProductos);
            this.Controls.Add(this.pnlBuscar);
            this.Controls.Add(this.pnlTop);
            this.Name = "FrmVentas";
            this.Text = "Punto de Venta";
            this.Load += new System.EventHandler(this.FrmVentas_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlBuscar.ResumeLayout(false);
            this.pnlBuscar.PerformLayout();
            this.pnlCarrito.ResumeLayout(false);
            this.pnlCarritoHead.ResumeLayout(false);
            this.pnlCarritoHead.PerformLayout();
            this.pnlTotales.ResumeLayout(false);
            this.pnlTotales.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarrito)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop;
        private MaterialSkin.Controls.MaterialLabel lblTitulo;
        private MaterialSkin.Controls.MaterialLabel lblSubtitulo;
        private System.Windows.Forms.Panel pnlBuscar;
        private MaterialSkin.Controls.MaterialLabel lblCuenta;
        private MaterialSkin.Controls.MaterialComboBox cmbCuenta;
        private MaterialSkin.Controls.MaterialTextBox2 txtBuscar;
        private MaterialSkin.Controls.MaterialButton btnBuscar;
        private System.Windows.Forms.DataGridView dgvProductos;
        private System.Windows.Forms.Panel pnlCarrito;
        private System.Windows.Forms.Panel pnlCarritoHead;
        private MaterialSkin.Controls.MaterialLabel lblCarritoTit;
        private MaterialSkin.Controls.MaterialButton btnVaciar;
        private System.Windows.Forms.DataGridView dgvCarrito;
        private System.Windows.Forms.Panel pnlTotales;
        private MaterialSkin.Controls.MaterialLabel lblSubtotal;
        private MaterialSkin.Controls.MaterialLabel lblITBIS;
        private MaterialSkin.Controls.MaterialLabel lblTotal;
        private System.Windows.Forms.Panel pnlFooter;
        private MaterialSkin.Controls.MaterialTextBox2 txtObservaciones;
        private MaterialSkin.Controls.MaterialButton btnProcesar;
    }
}