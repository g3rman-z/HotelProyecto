namespace HotelProyecto
{
    partial class FrmHabitaciones
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.pnlCardDisp = new System.Windows.Forms.Panel();
            this.lblCardDispTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblDisponibles = new MaterialSkin.Controls.MaterialLabel();
            this.pnlCardOcup = new System.Windows.Forms.Panel();
            this.lblCardOcupTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblOcupadas = new MaterialSkin.Controls.MaterialLabel();
            this.pnlCardLimp = new System.Windows.Forms.Panel();
            this.lblCardLimpTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblLimpieza = new MaterialSkin.Controls.MaterialLabel();
            this.pnlCardMant = new System.Windows.Forms.Panel();
            this.lblCardMantTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblMantenimiento = new MaterialSkin.Controls.MaterialLabel();
            this.pnlAcciones = new System.Windows.Forms.Panel();
            this.lblCambiarEstado = new MaterialSkin.Controls.MaterialLabel();
            this.cmbEstado = new MaterialSkin.Controls.MaterialComboBox();
            this.btnCambiarEstado = new MaterialSkin.Controls.MaterialButton();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.dgvHabitaciones = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            this.pnlCardDisp.SuspendLayout();
            this.pnlCardOcup.SuspendLayout();
            this.pnlCardLimp.SuspendLayout();
            this.pnlCardMant.SuspendLayout();
            this.pnlAcciones.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHabitaciones)).BeginInit();
            this.SuspendLayout();

            // ── pnlTop (contiene las 4 cards + acciones) ─
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.pnlTop.Controls.Add(this.pnlCardDisp);
            this.pnlTop.Controls.Add(this.pnlCardOcup);
            this.pnlTop.Controls.Add(this.pnlCardLimp);
            this.pnlTop.Controls.Add(this.pnlCardMant);
            this.pnlTop.Controls.Add(this.pnlAcciones);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 64);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1148, 130);
            this.pnlTop.TabIndex = 0;

            // ── Card Disponibles ──────────────────────────
            this.pnlCardDisp.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
            this.pnlCardDisp.Controls.Add(this.lblCardDispTitulo);
            this.pnlCardDisp.Controls.Add(this.lblDisponibles);
            this.pnlCardDisp.Location = new System.Drawing.Point(20, 15);
            this.pnlCardDisp.Name = "pnlCardDisp";
            this.pnlCardDisp.Size = new System.Drawing.Size(180, 100);
            this.pnlCardDisp.TabIndex = 0;

            this.lblCardDispTitulo.AutoSize = true;
            this.lblCardDispTitulo.Depth = 0;
            this.lblCardDispTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblCardDispTitulo.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblCardDispTitulo.Location = new System.Drawing.Point(12, 12);
            this.lblCardDispTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCardDispTitulo.Name = "lblCardDispTitulo";
            this.lblCardDispTitulo.TabIndex = 0;
            this.lblCardDispTitulo.Text = "DISPONIBLES";

            this.lblDisponibles.AutoSize = true;
            this.lblDisponibles.Depth = 0;
            this.lblDisponibles.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.lblDisponibles.ForeColor = System.Drawing.Color.FromArgb(76, 175, 138);
            this.lblDisponibles.Location = new System.Drawing.Point(12, 40);
            this.lblDisponibles.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblDisponibles.Name = "lblDisponibles";
            this.lblDisponibles.TabIndex = 1;
            this.lblDisponibles.Text = "0";

            // ── Card Ocupadas ─────────────────────────────
            this.pnlCardOcup.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
            this.pnlCardOcup.Controls.Add(this.lblCardOcupTitulo);
            this.pnlCardOcup.Controls.Add(this.lblOcupadas);
            this.pnlCardOcup.Location = new System.Drawing.Point(220, 15);
            this.pnlCardOcup.Name = "pnlCardOcup";
            this.pnlCardOcup.Size = new System.Drawing.Size(180, 100);
            this.pnlCardOcup.TabIndex = 1;

            this.lblCardOcupTitulo.AutoSize = true;
            this.lblCardOcupTitulo.Depth = 0;
            this.lblCardOcupTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblCardOcupTitulo.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblCardOcupTitulo.Location = new System.Drawing.Point(12, 12);
            this.lblCardOcupTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCardOcupTitulo.Name = "lblCardOcupTitulo";
            this.lblCardOcupTitulo.TabIndex = 0;
            this.lblCardOcupTitulo.Text = "OCUPADAS";

            this.lblOcupadas.AutoSize = true;
            this.lblOcupadas.Depth = 0;
            this.lblOcupadas.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.lblOcupadas.ForeColor = System.Drawing.Color.FromArgb(224, 92, 92);
            this.lblOcupadas.Location = new System.Drawing.Point(12, 40);
            this.lblOcupadas.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblOcupadas.Name = "lblOcupadas";
            this.lblOcupadas.TabIndex = 1;
            this.lblOcupadas.Text = "0";

            // ── Card Limpieza ─────────────────────────────
            this.pnlCardLimp.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
            this.pnlCardLimp.Controls.Add(this.lblCardLimpTitulo);
            this.pnlCardLimp.Controls.Add(this.lblLimpieza);
            this.pnlCardLimp.Location = new System.Drawing.Point(420, 15);
            this.pnlCardLimp.Name = "pnlCardLimp";
            this.pnlCardLimp.Size = new System.Drawing.Size(180, 100);
            this.pnlCardLimp.TabIndex = 2;

            this.lblCardLimpTitulo.AutoSize = true;
            this.lblCardLimpTitulo.Depth = 0;
            this.lblCardLimpTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblCardLimpTitulo.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblCardLimpTitulo.Location = new System.Drawing.Point(12, 12);
            this.lblCardLimpTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCardLimpTitulo.Name = "lblCardLimpTitulo";
            this.lblCardLimpTitulo.TabIndex = 0;
            this.lblCardLimpTitulo.Text = "EN LIMPIEZA";

            this.lblLimpieza.AutoSize = true;
            this.lblLimpieza.Depth = 0;
            this.lblLimpieza.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.lblLimpieza.ForeColor = System.Drawing.Color.FromArgb(224, 168, 92);
            this.lblLimpieza.Location = new System.Drawing.Point(12, 40);
            this.lblLimpieza.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblLimpieza.Name = "lblLimpieza";
            this.lblLimpieza.TabIndex = 1;
            this.lblLimpieza.Text = "0";

            // ── Card Mantenimiento ────────────────────────
            this.pnlCardMant.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
            this.pnlCardMant.Controls.Add(this.lblCardMantTitulo);
            this.pnlCardMant.Controls.Add(this.lblMantenimiento);
            this.pnlCardMant.Location = new System.Drawing.Point(620, 15);
            this.pnlCardMant.Name = "pnlCardMant";
            this.pnlCardMant.Size = new System.Drawing.Size(180, 100);
            this.pnlCardMant.TabIndex = 3;

            this.lblCardMantTitulo.AutoSize = true;
            this.lblCardMantTitulo.Depth = 0;
            this.lblCardMantTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblCardMantTitulo.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblCardMantTitulo.Location = new System.Drawing.Point(12, 12);
            this.lblCardMantTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCardMantTitulo.Name = "lblCardMantTitulo";
            this.lblCardMantTitulo.TabIndex = 0;
            this.lblCardMantTitulo.Text = "MANTENIMIENTO";

            this.lblMantenimiento.AutoSize = true;
            this.lblMantenimiento.Depth = 0;
            this.lblMantenimiento.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.lblMantenimiento.ForeColor = System.Drawing.Color.FromArgb(92, 158, 224);
            this.lblMantenimiento.Location = new System.Drawing.Point(12, 40);
            this.lblMantenimiento.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblMantenimiento.Name = "lblMantenimiento";
            this.lblMantenimiento.TabIndex = 1;
            this.lblMantenimiento.Text = "0";

            // ── Panel Acciones ────────────────────────────
            this.pnlAcciones.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
            this.pnlAcciones.Controls.Add(this.lblCambiarEstado);
            this.pnlAcciones.Controls.Add(this.cmbEstado);
            this.pnlAcciones.Controls.Add(this.btnCambiarEstado);
            this.pnlAcciones.Location = new System.Drawing.Point(830, 15);
            this.pnlAcciones.Name = "pnlAcciones";
            this.pnlAcciones.Size = new System.Drawing.Size(290, 100);
            this.pnlAcciones.TabIndex = 4;

            this.lblCambiarEstado.AutoSize = true;
            this.lblCambiarEstado.Depth = 0;
            this.lblCambiarEstado.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblCambiarEstado.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblCambiarEstado.Location = new System.Drawing.Point(12, 8);
            this.lblCambiarEstado.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCambiarEstado.Name = "lblCambiarEstado";
            this.lblCambiarEstado.TabIndex = 0;
            this.lblCambiarEstado.Text = "CAMBIAR ESTADO DE HABITACIÓN";

            this.cmbEstado.Depth = 0;
            this.cmbEstado.Hint = "Seleccionar estado";
            this.cmbEstado.Location = new System.Drawing.Point(8, 28);
            this.cmbEstado.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(170, 48);
            this.cmbEstado.TabIndex = 1;

            this.btnCambiarEstado.AutoSize = false;
            this.btnCambiarEstado.Depth = 0;
            this.btnCambiarEstado.HighEmphasis = true;
            this.btnCambiarEstado.Icon = null;
            this.btnCambiarEstado.Location = new System.Drawing.Point(185, 40);
            this.btnCambiarEstado.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCambiarEstado.Name = "btnCambiarEstado";
            this.btnCambiarEstado.Size = new System.Drawing.Size(95, 36);
            this.btnCambiarEstado.TabIndex = 2;
            this.btnCambiarEstado.Text = "APLICAR";
            this.btnCambiarEstado.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCambiarEstado.UseVisualStyleBackColor = true;
            this.btnCambiarEstado.Click += new System.EventHandler(this.btnCambiarEstado_Click);

            // ── pnlGrid ───────────────────────────────────
            this.pnlGrid.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlGrid.Controls.Add(this.dgvHabitaciones);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Location = new System.Drawing.Point(0, 194);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(20, 15, 20, 20);
            this.pnlGrid.TabIndex = 1;

            // ── dgvHabitaciones ───────────────────────────
            this.dgvHabitaciones.AllowUserToAddRows = false;
            this.dgvHabitaciones.AllowUserToDeleteRows = false;
            this.dgvHabitaciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHabitaciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHabitaciones.MultiSelect = false;
            this.dgvHabitaciones.Name = "dgvHabitaciones";
            this.dgvHabitaciones.ReadOnly = true;
            this.dgvHabitaciones.RowHeadersVisible = false;
            this.dgvHabitaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHabitaciones.TabIndex = 0;

            // ── Form ──────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 700);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlTop);
            this.Name = "FrmHabitaciones";
            this.Text = "Habitaciones";
            this.Load += new System.EventHandler(this.FrmHabitaciones_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlCardDisp.ResumeLayout(false);
            this.pnlCardDisp.PerformLayout();
            this.pnlCardOcup.ResumeLayout(false);
            this.pnlCardOcup.PerformLayout();
            this.pnlCardLimp.ResumeLayout(false);
            this.pnlCardLimp.PerformLayout();
            this.pnlCardMant.ResumeLayout(false);
            this.pnlCardMant.PerformLayout();
            this.pnlAcciones.ResumeLayout(false);
            this.pnlAcciones.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHabitaciones)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlCardDisp;
        private MaterialSkin.Controls.MaterialLabel lblCardDispTitulo;
        private MaterialSkin.Controls.MaterialLabel lblDisponibles;
        private System.Windows.Forms.Panel pnlCardOcup;
        private MaterialSkin.Controls.MaterialLabel lblCardOcupTitulo;
        private MaterialSkin.Controls.MaterialLabel lblOcupadas;
        private System.Windows.Forms.Panel pnlCardLimp;
        private MaterialSkin.Controls.MaterialLabel lblCardLimpTitulo;
        private MaterialSkin.Controls.MaterialLabel lblLimpieza;
        private System.Windows.Forms.Panel pnlCardMant;
        private MaterialSkin.Controls.MaterialLabel lblCardMantTitulo;
        private MaterialSkin.Controls.MaterialLabel lblMantenimiento;
        private System.Windows.Forms.Panel pnlAcciones;
        private MaterialSkin.Controls.MaterialLabel lblCambiarEstado;
        private MaterialSkin.Controls.MaterialComboBox cmbEstado;
        private MaterialSkin.Controls.MaterialButton btnCambiarEstado;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.DataGridView dgvHabitaciones;
    }
}