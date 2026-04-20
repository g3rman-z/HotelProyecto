namespace HotelProyecto
{
    partial class FrmReservas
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
            this.lblCliente = new MaterialSkin.Controls.MaterialLabel();
            this.cmbCliente = new MaterialSkin.Controls.MaterialComboBox();
            this.lblHabitacion = new MaterialSkin.Controls.MaterialLabel();
            this.cmbHabitacion = new MaterialSkin.Controls.MaterialComboBox();
            this.lblEntrada = new MaterialSkin.Controls.MaterialLabel();
            this.dtpEntrada = new System.Windows.Forms.DateTimePicker();
            this.lblSalida = new MaterialSkin.Controls.MaterialLabel();
            this.dtpSalida = new System.Windows.Forms.DateTimePicker();
            this.lblHuespedes = new MaterialSkin.Controls.MaterialLabel();
            this.nudHuespedes = new System.Windows.Forms.NumericUpDown();
            this.lblEmpleado = new MaterialSkin.Controls.MaterialLabel();
            this.cmbEmpleado = new MaterialSkin.Controls.MaterialComboBox();
            this.txtObservaciones = new MaterialSkin.Controls.MaterialTextBox2();
            this.lblTotal = new MaterialSkin.Controls.MaterialLabel();
            this.btnCrear = new MaterialSkin.Controls.MaterialButton();
            this.btnCancelar = new MaterialSkin.Controls.MaterialButton();
            this.pnlGridHeader = new System.Windows.Forms.Panel();
            this.lblGridTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblTotalRes = new MaterialSkin.Controls.MaterialLabel();
            this.dgvReservas = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            this.pnlGridHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHuespedes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservas)).BeginInit();
            this.SuspendLayout();

            // ── pnlTop ────────────────────────────────────
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Controls.Add(this.lblCliente);
            this.pnlTop.Controls.Add(this.cmbCliente);
            this.pnlTop.Controls.Add(this.lblHabitacion);
            this.pnlTop.Controls.Add(this.cmbHabitacion);
            this.pnlTop.Controls.Add(this.lblEntrada);
            this.pnlTop.Controls.Add(this.dtpEntrada);
            this.pnlTop.Controls.Add(this.lblSalida);
            this.pnlTop.Controls.Add(this.dtpSalida);
            this.pnlTop.Controls.Add(this.lblHuespedes);
            this.pnlTop.Controls.Add(this.nudHuespedes);
            this.pnlTop.Controls.Add(this.lblEmpleado);
            this.pnlTop.Controls.Add(this.cmbEmpleado);
            this.pnlTop.Controls.Add(this.txtObservaciones);
            this.pnlTop.Controls.Add(this.lblTotal);
            this.pnlTop.Controls.Add(this.btnCrear);
            this.pnlTop.Controls.Add(this.btnCancelar);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 64);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1148, 320);
            this.pnlTop.TabIndex = 0;

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Depth = 0;
            this.lblTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.H6;
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 12);
            this.lblTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Nueva Reserva";

            // lblCliente
            this.lblCliente.AutoSize = true;
            this.lblCliente.Depth = 0;
            this.lblCliente.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblCliente.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblCliente.Location = new System.Drawing.Point(20, 52);
            this.lblCliente.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.TabIndex = 1;
            this.lblCliente.Text = "Cliente";

            // cmbCliente
            this.cmbCliente.Depth = 0;
            this.cmbCliente.Hint = "Seleccionar cliente";
            this.cmbCliente.Location = new System.Drawing.Point(20, 68);
            this.cmbCliente.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbCliente.Name = "cmbCliente";
            this.cmbCliente.Size = new System.Drawing.Size(240, 48);
            this.cmbCliente.TabIndex = 2;

            // lblHabitacion
            this.lblHabitacion.AutoSize = true;
            this.lblHabitacion.Depth = 0;
            this.lblHabitacion.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblHabitacion.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblHabitacion.Location = new System.Drawing.Point(275, 52);
            this.lblHabitacion.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblHabitacion.Name = "lblHabitacion";
            this.lblHabitacion.TabIndex = 3;
            this.lblHabitacion.Text = "Habitación disponible";

            // cmbHabitacion
            this.cmbHabitacion.Depth = 0;
            this.cmbHabitacion.Hint = "Seleccionar habitación";
            this.cmbHabitacion.Location = new System.Drawing.Point(275, 68);
            this.cmbHabitacion.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbHabitacion.Name = "cmbHabitacion";
            this.cmbHabitacion.Size = new System.Drawing.Size(240, 48);
            this.cmbHabitacion.TabIndex = 4;

            // lblEntrada
            this.lblEntrada.AutoSize = true;
            this.lblEntrada.Depth = 0;
            this.lblEntrada.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblEntrada.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblEntrada.Location = new System.Drawing.Point(530, 52);
            this.lblEntrada.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblEntrada.Name = "lblEntrada";
            this.lblEntrada.TabIndex = 5;
            this.lblEntrada.Text = "Fecha de Entrada";

            // dtpEntrada
            this.dtpEntrada.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEntrada.Location = new System.Drawing.Point(530, 75);
            this.dtpEntrada.Name = "dtpEntrada";
            this.dtpEntrada.Size = new System.Drawing.Size(130, 20);
            this.dtpEntrada.TabIndex = 6;

            // lblSalida
            this.lblSalida.AutoSize = true;
            this.lblSalida.Depth = 0;
            this.lblSalida.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblSalida.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblSalida.Location = new System.Drawing.Point(675, 52);
            this.lblSalida.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSalida.Name = "lblSalida";
            this.lblSalida.TabIndex = 7;
            this.lblSalida.Text = "Fecha de Salida";

            // dtpSalida
            this.dtpSalida.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSalida.Location = new System.Drawing.Point(675, 75);
            this.dtpSalida.Name = "dtpSalida";
            this.dtpSalida.Size = new System.Drawing.Size(130, 20);
            this.dtpSalida.TabIndex = 8;

            // lblHuespedes
            this.lblHuespedes.AutoSize = true;
            this.lblHuespedes.Depth = 0;
            this.lblHuespedes.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblHuespedes.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblHuespedes.Location = new System.Drawing.Point(820, 52);
            this.lblHuespedes.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblHuespedes.Name = "lblHuespedes";
            this.lblHuespedes.TabIndex = 9;
            this.lblHuespedes.Text = "Huéspedes";

            // nudHuespedes
            this.nudHuespedes.Location = new System.Drawing.Point(820, 75);
            this.nudHuespedes.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            this.nudHuespedes.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudHuespedes.Name = "nudHuespedes";
            this.nudHuespedes.Size = new System.Drawing.Size(55, 20);
            this.nudHuespedes.TabIndex = 10;
            this.nudHuespedes.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // lblEmpleado
            this.lblEmpleado.AutoSize = true;
            this.lblEmpleado.Depth = 0;
            this.lblEmpleado.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblEmpleado.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblEmpleado.Location = new System.Drawing.Point(890, 52);
            this.lblEmpleado.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblEmpleado.Name = "lblEmpleado";
            this.lblEmpleado.TabIndex = 11;
            this.lblEmpleado.Text = "Empleado";

            // cmbEmpleado
            this.cmbEmpleado.Depth = 0;
            this.cmbEmpleado.Hint = "Empleado";
            this.cmbEmpleado.Location = new System.Drawing.Point(890, 68);
            this.cmbEmpleado.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbEmpleado.Name = "cmbEmpleado";
            this.cmbEmpleado.Size = new System.Drawing.Size(230, 48);
            this.cmbEmpleado.TabIndex = 12;

            // txtObservaciones
            this.txtObservaciones.AnimateReadOnly = false;
            this.txtObservaciones.Depth = 0;
            this.txtObservaciones.Hint = "Observaciones (opcional)";
            this.txtObservaciones.Location = new System.Drawing.Point(20, 130);
            this.txtObservaciones.MouseState = MaterialSkin.MouseState.OUT;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(500, 48);
            this.txtObservaciones.TabIndex = 13;

            // lblTotal
            this.lblTotal.AutoSize = true;
            this.lblTotal.Depth = 0;
            this.lblTotal.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(76, 175, 138);
            this.lblTotal.Location = new System.Drawing.Point(20, 200);
            this.lblTotal.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.TabIndex = 14;
            this.lblTotal.Text = "Selecciona habitación y fechas para calcular el total";

            // btnCrear
            this.btnCrear.AutoSize = false;
            this.btnCrear.Depth = 0;
            this.btnCrear.HighEmphasis = true;
            this.btnCrear.Icon = null;
            this.btnCrear.Location = new System.Drawing.Point(20, 250);
            this.btnCrear.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCrear.Name = "btnCrear";
            this.btnCrear.Size = new System.Drawing.Size(160, 36);
            this.btnCrear.TabIndex = 15;
            this.btnCrear.Text = "CREAR RESERVA";
            this.btnCrear.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCrear.UseVisualStyleBackColor = true;
            this.btnCrear.Click += new System.EventHandler(this.btnCrear_Click);

            // btnCancelar
            this.btnCancelar.AutoSize = false;
            this.btnCancelar.Depth = 0;
            this.btnCancelar.HighEmphasis = false;
            this.btnCancelar.Icon = null;
            this.btnCancelar.Location = new System.Drawing.Point(190, 250);
            this.btnCancelar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(180, 36);
            this.btnCancelar.TabIndex = 16;
            this.btnCancelar.Text = "CANCELAR RESERVA";
            this.btnCancelar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            // ── pnlGridHeader ─────────────────────────────
            this.pnlGridHeader.BackColor = System.Drawing.Color.FromArgb(18, 18, 18);
            this.pnlGridHeader.Controls.Add(this.lblGridTitulo);
            this.pnlGridHeader.Controls.Add(this.lblTotalRes);
            this.pnlGridHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGridHeader.Location = new System.Drawing.Point(0, 384);
            this.pnlGridHeader.Name = "pnlGridHeader";
            this.pnlGridHeader.Size = new System.Drawing.Size(1148, 45);
            this.pnlGridHeader.TabIndex = 1;

            this.lblGridTitulo.AutoSize = true;
            this.lblGridTitulo.Depth = 0;
            this.lblGridTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblGridTitulo.ForeColor = System.Drawing.Color.White;
            this.lblGridTitulo.Location = new System.Drawing.Point(20, 12);
            this.lblGridTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblGridTitulo.Name = "lblGridTitulo";
            this.lblGridTitulo.TabIndex = 0;
            this.lblGridTitulo.Text = "Reservas Activas";

            this.lblTotalRes.AutoSize = true;
            this.lblTotalRes.Depth = 0;
            this.lblTotalRes.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblTotalRes.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblTotalRes.Location = new System.Drawing.Point(1050, 15);
            this.lblTotalRes.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTotalRes.Name = "lblTotalRes";
            this.lblTotalRes.TabIndex = 1;
            this.lblTotalRes.Text = "0 reservas";

            // ── dgvReservas ───────────────────────────────
            this.dgvReservas.AllowUserToAddRows = false;
            this.dgvReservas.AllowUserToDeleteRows = false;
            this.dgvReservas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReservas.MultiSelect = false;
            this.dgvReservas.Name = "dgvReservas";
            this.dgvReservas.ReadOnly = true;
            this.dgvReservas.RowHeadersVisible = false;
            this.dgvReservas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReservas.TabIndex = 2;

            // ── Form ──────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 700);
            this.Controls.Add(this.dgvReservas);
            this.Controls.Add(this.pnlGridHeader);
            this.Controls.Add(this.pnlTop);
            this.Name = "FrmReservas";
            this.Text = "Reservas";
            this.Load += new System.EventHandler(this.FrmReservas_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlGridHeader.ResumeLayout(false);
            this.pnlGridHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHuespedes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservas)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop;
        private MaterialSkin.Controls.MaterialLabel lblTitulo;
        private MaterialSkin.Controls.MaterialLabel lblCliente;
        private MaterialSkin.Controls.MaterialComboBox cmbCliente;
        private MaterialSkin.Controls.MaterialLabel lblHabitacion;
        private MaterialSkin.Controls.MaterialComboBox cmbHabitacion;
        private MaterialSkin.Controls.MaterialLabel lblEntrada;
        private System.Windows.Forms.DateTimePicker dtpEntrada;
        private MaterialSkin.Controls.MaterialLabel lblSalida;
        private System.Windows.Forms.DateTimePicker dtpSalida;
        private MaterialSkin.Controls.MaterialLabel lblHuespedes;
        private System.Windows.Forms.NumericUpDown nudHuespedes;
        private MaterialSkin.Controls.MaterialLabel lblEmpleado;
        private MaterialSkin.Controls.MaterialComboBox cmbEmpleado;
        private MaterialSkin.Controls.MaterialTextBox2 txtObservaciones;
        private MaterialSkin.Controls.MaterialLabel lblTotal;
        private MaterialSkin.Controls.MaterialButton btnCrear;
        private MaterialSkin.Controls.MaterialButton btnCancelar;
        private System.Windows.Forms.Panel pnlGridHeader;
        private MaterialSkin.Controls.MaterialLabel lblGridTitulo;
        private MaterialSkin.Controls.MaterialLabel lblTotalRes;
        private System.Windows.Forms.DataGridView dgvReservas;
    }
}