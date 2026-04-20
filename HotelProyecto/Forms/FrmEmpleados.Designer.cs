namespace HotelProyecto
{
    partial class FrmEmpleados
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
            this.txtCedula = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtNombres = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtApellidos = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtEmail = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtTelefono = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtSalario = new MaterialSkin.Controls.MaterialTextBox2();
            this.cmbCargo = new MaterialSkin.Controls.MaterialComboBox();
            this.cmbTurno = new MaterialSkin.Controls.MaterialComboBox();
            this.dtpFechaIngreso = new System.Windows.Forms.DateTimePicker();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnGuardar = new MaterialSkin.Controls.MaterialButton();
            this.btnLimpiar = new MaterialSkin.Controls.MaterialButton();
            this.btnEliminar = new MaterialSkin.Controls.MaterialButton();
            this.pnlDerecho = new System.Windows.Forms.Panel();
            this.pnlGridHeader = new System.Windows.Forms.Panel();
            this.lblGridTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblTotalEmp = new MaterialSkin.Controls.MaterialLabel();
            this.dgvEmpleados = new System.Windows.Forms.DataGridView();
            this.pnlIzquierdo.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlCampos.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.pnlDerecho.SuspendLayout();
            this.pnlGridHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleados)).BeginInit();
            this.SuspendLayout();

            // pnlIzquierdo
            this.pnlIzquierdo.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.pnlIzquierdo.Controls.Add(this.pnlHeader);
            this.pnlIzquierdo.Controls.Add(this.pnlCampos);
            this.pnlIzquierdo.Controls.Add(this.pnlBotones);
            this.pnlIzquierdo.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlIzquierdo.Location = new System.Drawing.Point(0, 64);
            this.pnlIzquierdo.Name = "pnlIzquierdo";
            this.pnlIzquierdo.Size = new System.Drawing.Size(320, 636);

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(320, 70);

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Depth = 0;
            this.lblTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.H6;
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 12);
            this.lblTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Registro de Empleado";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Depth = 0;
            this.lblSubtitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblSubtitulo.Location = new System.Drawing.Point(20, 42);
            this.lblSubtitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Text = "Personal del hotel";

            // pnlCampos
            this.pnlCampos.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.pnlCampos.Controls.Add(this.txtCedula);
            this.pnlCampos.Controls.Add(this.txtNombres);
            this.pnlCampos.Controls.Add(this.txtApellidos);
            this.pnlCampos.Controls.Add(this.txtEmail);
            this.pnlCampos.Controls.Add(this.txtTelefono);
            this.pnlCampos.Controls.Add(this.txtSalario);
            this.pnlCampos.Controls.Add(this.cmbCargo);
            this.pnlCampos.Controls.Add(this.cmbTurno);
            this.pnlCampos.Controls.Add(this.dtpFechaIngreso);
            this.pnlCampos.Location = new System.Drawing.Point(0, 70);
            this.pnlCampos.Name = "pnlCampos";
            this.pnlCampos.Size = new System.Drawing.Size(320, 496);

            this.txtCedula.AnimateReadOnly = false;
            this.txtCedula.Depth = 0;
            this.txtCedula.Hint = "Cédula / Pasaporte";
            this.txtCedula.Location = new System.Drawing.Point(20, 10);
            this.txtCedula.MouseState = MaterialSkin.MouseState.OUT;
            this.txtCedula.Name = "txtCedula";
            this.txtCedula.Size = new System.Drawing.Size(280, 48);

            this.txtNombres.AnimateReadOnly = false;
            this.txtNombres.Depth = 0;
            this.txtNombres.Hint = "Nombres";
            this.txtNombres.Location = new System.Drawing.Point(20, 62);
            this.txtNombres.MouseState = MaterialSkin.MouseState.OUT;
            this.txtNombres.Name = "txtNombres";
            this.txtNombres.Size = new System.Drawing.Size(280, 48);

            this.txtApellidos.AnimateReadOnly = false;
            this.txtApellidos.Depth = 0;
            this.txtApellidos.Hint = "Apellidos";
            this.txtApellidos.Location = new System.Drawing.Point(20, 114);
            this.txtApellidos.MouseState = MaterialSkin.MouseState.OUT;
            this.txtApellidos.Name = "txtApellidos";
            this.txtApellidos.Size = new System.Drawing.Size(280, 48);

            this.txtEmail.AnimateReadOnly = false;
            this.txtEmail.Depth = 0;
            this.txtEmail.Hint = "Email";
            this.txtEmail.Location = new System.Drawing.Point(20, 166);
            this.txtEmail.MouseState = MaterialSkin.MouseState.OUT;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(280, 48);

            this.txtTelefono.AnimateReadOnly = false;
            this.txtTelefono.Depth = 0;
            this.txtTelefono.Hint = "Teléfono";
            this.txtTelefono.Location = new System.Drawing.Point(20, 218);
            this.txtTelefono.MouseState = MaterialSkin.MouseState.OUT;
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(280, 48);

            this.txtSalario.AnimateReadOnly = false;
            this.txtSalario.Depth = 0;
            this.txtSalario.Hint = "Salario (RD$)";
            this.txtSalario.Location = new System.Drawing.Point(20, 270);
            this.txtSalario.MouseState = MaterialSkin.MouseState.OUT;
            this.txtSalario.Name = "txtSalario";
            this.txtSalario.Size = new System.Drawing.Size(280, 48);

            this.cmbCargo.Depth = 0;
            this.cmbCargo.Hint = "Cargo";
            this.cmbCargo.Location = new System.Drawing.Point(20, 322);
            this.cmbCargo.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbCargo.Name = "cmbCargo";
            this.cmbCargo.Size = new System.Drawing.Size(280, 48);

            this.cmbTurno.Depth = 0;
            this.cmbTurno.Hint = "Turno";
            this.cmbTurno.Location = new System.Drawing.Point(20, 374);
            this.cmbTurno.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbTurno.Name = "cmbTurno";
            this.cmbTurno.Size = new System.Drawing.Size(280, 48);

            this.dtpFechaIngreso.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaIngreso.Location = new System.Drawing.Point(20, 430);
            this.dtpFechaIngreso.Name = "dtpFechaIngreso";
            this.dtpFechaIngreso.Size = new System.Drawing.Size(280, 20);

            // pnlBotones
            this.pnlBotones.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlBotones.Controls.Add(this.btnGuardar);
            this.pnlBotones.Controls.Add(this.btnLimpiar);
            this.pnlBotones.Controls.Add(this.btnEliminar);
            this.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotones.Size = new System.Drawing.Size(320, 70);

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
            this.pnlDerecho.Controls.Add(this.dgvEmpleados);
            this.pnlDerecho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDerecho.Name = "pnlDerecho";

            this.pnlGridHeader.BackColor = System.Drawing.Color.FromArgb(18, 18, 18);
            this.pnlGridHeader.Controls.Add(this.lblGridTitulo);
            this.pnlGridHeader.Controls.Add(this.lblTotalEmp);
            this.pnlGridHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGridHeader.Size = new System.Drawing.Size(828, 50);

            this.lblGridTitulo.AutoSize = true;
            this.lblGridTitulo.Depth = 0;
            this.lblGridTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblGridTitulo.ForeColor = System.Drawing.Color.White;
            this.lblGridTitulo.Location = new System.Drawing.Point(20, 14);
            this.lblGridTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblGridTitulo.Name = "lblGridTitulo";
            this.lblGridTitulo.Text = "Lista de Empleados";

            this.lblTotalEmp.AutoSize = true;
            this.lblTotalEmp.Depth = 0;
            this.lblTotalEmp.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblTotalEmp.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblTotalEmp.Location = new System.Drawing.Point(700, 17);
            this.lblTotalEmp.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTotalEmp.Name = "lblTotalEmp";
            this.lblTotalEmp.Text = "0 registros";

            this.dgvEmpleados.AllowUserToAddRows = false;
            this.dgvEmpleados.AllowUserToDeleteRows = false;
            this.dgvEmpleados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmpleados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEmpleados.MultiSelect = false;
            this.dgvEmpleados.Name = "dgvEmpleados";
            this.dgvEmpleados.ReadOnly = true;
            this.dgvEmpleados.RowHeadersVisible = false;
            this.dgvEmpleados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 700);
            this.Controls.Add(this.pnlDerecho);
            this.Controls.Add(this.pnlIzquierdo);
            this.Name = "FrmEmpleados";
            this.Text = "Empleados";
            this.Load += new System.EventHandler(this.FrmEmpleados_Load);
            this.pnlIzquierdo.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCampos.ResumeLayout(false);
            this.pnlCampos.PerformLayout();
            this.pnlBotones.ResumeLayout(false);
            this.pnlDerecho.ResumeLayout(false);
            this.pnlGridHeader.ResumeLayout(false);
            this.pnlGridHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleados)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlIzquierdo;
        private System.Windows.Forms.Panel pnlHeader;
        private MaterialSkin.Controls.MaterialLabel lblTitulo;
        private MaterialSkin.Controls.MaterialLabel lblSubtitulo;
        private System.Windows.Forms.Panel pnlCampos;
        private MaterialSkin.Controls.MaterialTextBox2 txtCedula;
        private MaterialSkin.Controls.MaterialTextBox2 txtNombres;
        private MaterialSkin.Controls.MaterialTextBox2 txtApellidos;
        private MaterialSkin.Controls.MaterialTextBox2 txtEmail;
        private MaterialSkin.Controls.MaterialTextBox2 txtTelefono;
        private MaterialSkin.Controls.MaterialTextBox2 txtSalario;
        private MaterialSkin.Controls.MaterialComboBox cmbCargo;
        private MaterialSkin.Controls.MaterialComboBox cmbTurno;
        private System.Windows.Forms.DateTimePicker dtpFechaIngreso;
        private System.Windows.Forms.Panel pnlBotones;
        private MaterialSkin.Controls.MaterialButton btnGuardar;
        private MaterialSkin.Controls.MaterialButton btnLimpiar;
        private MaterialSkin.Controls.MaterialButton btnEliminar;
        private System.Windows.Forms.Panel pnlDerecho;
        private System.Windows.Forms.Panel pnlGridHeader;
        private MaterialSkin.Controls.MaterialLabel lblGridTitulo;
        private MaterialSkin.Controls.MaterialLabel lblTotalEmp;
        private System.Windows.Forms.DataGridView dgvEmpleados;
    }
}