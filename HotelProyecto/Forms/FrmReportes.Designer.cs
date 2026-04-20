namespace HotelProyecto
{
    partial class FrmReportes
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblSubtitulo = new MaterialSkin.Controls.MaterialLabel();
            this.pnlFiltros = new System.Windows.Forms.Panel();
            this.lblDesde = new MaterialSkin.Controls.MaterialLabel();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new MaterialSkin.Controls.MaterialLabel();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.btnGenerar = new MaterialSkin.Controls.MaterialButton();
            this.pnlGridArea = new System.Windows.Forms.Panel();
            this.pnlGridHeader = new System.Windows.Forms.Panel();
            this.lblGridTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblTotalRep = new MaterialSkin.Controls.MaterialLabel();
            this.dgvTopClientes = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlFiltros.SuspendLayout();
            this.pnlGridArea.SuspendLayout();
            this.pnlGridHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopClientes)).BeginInit();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 64);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1148, 65);

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Depth = 0;
            this.lblTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.H6;
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 10);
            this.lblTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Reportes e Inteligencia de Negocios";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Depth = 0;
            this.lblSubtitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblSubtitulo.Location = new System.Drawing.Point(20, 38);
            this.lblSubtitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Text = "Estadísticas y análisis del hotel";

            // pnlFiltros
            this.pnlFiltros.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.pnlFiltros.Controls.Add(this.lblDesde);
            this.pnlFiltros.Controls.Add(this.dtpDesde);
            this.pnlFiltros.Controls.Add(this.lblHasta);
            this.pnlFiltros.Controls.Add(this.dtpHasta);
            this.pnlFiltros.Controls.Add(this.btnGenerar);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Location = new System.Drawing.Point(0, 129);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(1148, 65);

            this.lblDesde.AutoSize = true;
            this.lblDesde.Depth = 0;
            this.lblDesde.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblDesde.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblDesde.Location = new System.Drawing.Point(20, 8);
            this.lblDesde.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Text = "Desde";

            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(20, 28);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(140, 20);

            this.lblHasta.AutoSize = true;
            this.lblHasta.Depth = 0;
            this.lblHasta.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblHasta.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblHasta.Location = new System.Drawing.Point(180, 8);
            this.lblHasta.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Text = "Hasta";

            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(180, 28);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(140, 20);

            this.btnGenerar.AutoSize = false;
            this.btnGenerar.Depth = 0;
            this.btnGenerar.HighEmphasis = true;
            this.btnGenerar.Icon = null;
            this.btnGenerar.Location = new System.Drawing.Point(340, 18);
            this.btnGenerar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(150, 36);
            this.btnGenerar.Text = "GENERAR";
            this.btnGenerar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnGenerar.UseVisualStyleBackColor = true;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);

            // pnlGridArea
            this.pnlGridArea.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlGridArea.Controls.Add(this.pnlGridHeader);
            this.pnlGridArea.Controls.Add(this.dgvTopClientes);
            this.pnlGridArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridArea.Name = "pnlGridArea";

            this.pnlGridHeader.BackColor = System.Drawing.Color.FromArgb(18, 18, 18);
            this.pnlGridHeader.Controls.Add(this.lblGridTitulo);
            this.pnlGridHeader.Controls.Add(this.lblTotalRep);
            this.pnlGridHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGridHeader.Size = new System.Drawing.Size(1148, 50);

            this.lblGridTitulo.AutoSize = true;
            this.lblGridTitulo.Depth = 0;
            this.lblGridTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblGridTitulo.ForeColor = System.Drawing.Color.White;
            this.lblGridTitulo.Location = new System.Drawing.Point(20, 14);
            this.lblGridTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblGridTitulo.Name = "lblGridTitulo";
            this.lblGridTitulo.Text = "Top Clientes por Gasto";

            this.lblTotalRep.AutoSize = true;
            this.lblTotalRep.Depth = 0;
            this.lblTotalRep.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblTotalRep.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblTotalRep.Location = new System.Drawing.Point(1000, 17);
            this.lblTotalRep.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTotalRep.Name = "lblTotalRep";
            this.lblTotalRep.Text = "";

            this.dgvTopClientes.AllowUserToAddRows = false;
            this.dgvTopClientes.AllowUserToDeleteRows = false;
            this.dgvTopClientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopClientes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopClientes.MultiSelect = false;
            this.dgvTopClientes.Name = "dgvTopClientes";
            this.dgvTopClientes.ReadOnly = true;
            this.dgvTopClientes.RowHeadersVisible = false;
            this.dgvTopClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 700);
            this.Controls.Add(this.pnlGridArea);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.pnlHeader);
            this.Name = "FrmReportes";
            this.Text = "Reportes";
            this.Load += new System.EventHandler(this.FrmReportes_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.pnlGridArea.ResumeLayout(false);
            this.pnlGridHeader.ResumeLayout(false);
            this.pnlGridHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopClientes)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private MaterialSkin.Controls.MaterialLabel lblTitulo;
        private MaterialSkin.Controls.MaterialLabel lblSubtitulo;
        private System.Windows.Forms.Panel pnlFiltros;
        private MaterialSkin.Controls.MaterialLabel lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private MaterialSkin.Controls.MaterialLabel lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private MaterialSkin.Controls.MaterialButton btnGenerar;
        private System.Windows.Forms.Panel pnlGridArea;
        private System.Windows.Forms.Panel pnlGridHeader;
        private MaterialSkin.Controls.MaterialLabel lblGridTitulo;
        private MaterialSkin.Controls.MaterialLabel lblTotalRep;
        private System.Windows.Forms.DataGridView dgvTopClientes;
    }
}