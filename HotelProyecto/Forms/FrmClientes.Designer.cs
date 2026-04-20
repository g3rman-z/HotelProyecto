namespace HotelProyecto
{
    partial class FrmClientes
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
            this.pnlFormHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblSubtitulo = new MaterialSkin.Controls.MaterialLabel();
            this.pnlCampos = new System.Windows.Forms.Panel();
            this.txtCedula = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtNombres = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtApellidos = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtEmail = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtTelefono = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtNacionalidad = new MaterialSkin.Controls.MaterialTextBox2();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnGuardar = new MaterialSkin.Controls.MaterialButton();
            this.btnLimpiar = new MaterialSkin.Controls.MaterialButton();
            this.btnEliminar = new MaterialSkin.Controls.MaterialButton();
            this.pnlDerecho = new System.Windows.Forms.Panel();
            this.pnlGridHeader = new System.Windows.Forms.Panel();
            this.lblGridTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblTotal = new MaterialSkin.Controls.MaterialLabel();
            this.dgvClientes = new System.Windows.Forms.DataGridView();
            this.pnlIzquierdo.SuspendLayout();
            this.pnlFormHeader.SuspendLayout();
            this.pnlCampos.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.pnlDerecho.SuspendLayout();
            this.pnlGridHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).BeginInit();
            this.SuspendLayout();

            // pnlIzquierdo
            this.pnlIzquierdo.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.pnlIzquierdo.Controls.Add(this.pnlFormHeader);
            this.pnlIzquierdo.Controls.Add(this.pnlCampos);
            this.pnlIzquierdo.Controls.Add(this.pnlBotones);
            this.pnlIzquierdo.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlIzquierdo.Location = new System.Drawing.Point(0, 64);
            this.pnlIzquierdo.Name = "pnlIzquierdo";
            this.pnlIzquierdo.Size = new System.Drawing.Size(320, 636);
            this.pnlIzquierdo.TabIndex = 0;

            // pnlFormHeader
            this.pnlFormHeader.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlFormHeader.Controls.Add(this.lblTitulo);
            this.pnlFormHeader.Controls.Add(this.lblSubtitulo);
            this.pnlFormHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFormHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlFormHeader.Name = "pnlFormHeader";
            this.pnlFormHeader.Size = new System.Drawing.Size(320, 70);
            this.pnlFormHeader.TabIndex = 0;

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Depth = 0;
            this.lblTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.H6;
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 12);
            this.lblTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Registro de Cliente";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Depth = 0;
            this.lblSubtitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblSubtitulo.Location = new System.Drawing.Point(20, 42);
            this.lblSubtitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Completa los campos y guarda";

            // pnlCampos
            this.pnlCampos.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.pnlCampos.Controls.Add(this.txtCedula);
            this.pnlCampos.Controls.Add(this.txtNombres);
            this.pnlCampos.Controls.Add(this.txtApellidos);
            this.pnlCampos.Controls.Add(this.txtEmail);
            this.pnlCampos.Controls.Add(this.txtTelefono);
            this.pnlCampos.Controls.Add(this.txtNacionalidad);
            this.pnlCampos.Location = new System.Drawing.Point(0, 70);
            this.pnlCampos.Name = "pnlCampos";
            this.pnlCampos.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.pnlCampos.Size = new System.Drawing.Size(320, 460);
            this.pnlCampos.TabIndex = 1;

            this.txtCedula.AnimateReadOnly = false;
            this.txtCedula.Depth = 0;
            this.txtCedula.Hint = "Cédula / Pasaporte";
            this.txtCedula.Location = new System.Drawing.Point(20, 15);
            this.txtCedula.MouseState = MaterialSkin.MouseState.OUT;
            this.txtCedula.Name = "txtCedula";
            this.txtCedula.Size = new System.Drawing.Size(280, 48);
            this.txtCedula.TabIndex = 0;

            this.txtNombres.AnimateReadOnly = false;
            this.txtNombres.Depth = 0;
            this.txtNombres.Hint = "Nombres";
            this.txtNombres.Location = new System.Drawing.Point(20, 70);
            this.txtNombres.MouseState = MaterialSkin.MouseState.OUT;
            this.txtNombres.Name = "txtNombres";
            this.txtNombres.Size = new System.Drawing.Size(280, 48);
            this.txtNombres.TabIndex = 1;

            this.txtApellidos.AnimateReadOnly = false;
            this.txtApellidos.Depth = 0;
            this.txtApellidos.Hint = "Apellidos";
            this.txtApellidos.Location = new System.Drawing.Point(20, 125);
            this.txtApellidos.MouseState = MaterialSkin.MouseState.OUT;
            this.txtApellidos.Name = "txtApellidos";
            this.txtApellidos.Size = new System.Drawing.Size(280, 48);
            this.txtApellidos.TabIndex = 2;

            this.txtEmail.AnimateReadOnly = false;
            this.txtEmail.Depth = 0;
            this.txtEmail.Hint = "Email";
            this.txtEmail.Location = new System.Drawing.Point(20, 180);
            this.txtEmail.MouseState = MaterialSkin.MouseState.OUT;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(280, 48);
            this.txtEmail.TabIndex = 3;

            this.txtTelefono.AnimateReadOnly = false;
            this.txtTelefono.Depth = 0;
            this.txtTelefono.Hint = "Teléfono";
            this.txtTelefono.Location = new System.Drawing.Point(20, 235);
            this.txtTelefono.MouseState = MaterialSkin.MouseState.OUT;
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(280, 48);
            this.txtTelefono.TabIndex = 4;

            this.txtNacionalidad.AnimateReadOnly = false;
            this.txtNacionalidad.Depth = 0;
            this.txtNacionalidad.Hint = "Nacionalidad";
            this.txtNacionalidad.Location = new System.Drawing.Point(20, 290);
            this.txtNacionalidad.MouseState = MaterialSkin.MouseState.OUT;
            this.txtNacionalidad.Name = "txtNacionalidad";
            this.txtNacionalidad.Size = new System.Drawing.Size(280, 48);
            this.txtNacionalidad.TabIndex = 5;

            // pnlBotones
            this.pnlBotones.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlBotones.Controls.Add(this.btnGuardar);
            this.pnlBotones.Controls.Add(this.btnLimpiar);
            this.pnlBotones.Controls.Add(this.btnEliminar);
            this.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotones.Location = new System.Drawing.Point(0, 566);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(320, 70);
            this.pnlBotones.TabIndex = 2;

            this.btnGuardar.AutoSize = false;
            this.btnGuardar.Depth = 0;
            this.btnGuardar.HighEmphasis = true;
            this.btnGuardar.Icon = null;
            this.btnGuardar.Location = new System.Drawing.Point(20, 17);
            this.btnGuardar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(88, 36);
            this.btnGuardar.TabIndex = 0;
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
            this.btnLimpiar.TabIndex = 1;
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
            this.btnEliminar.TabIndex = 2;
            this.btnEliminar.Text = "ELIMINAR";
            this.btnEliminar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            // pnlDerecho
            this.pnlDerecho.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlDerecho.Controls.Add(this.pnlGridHeader);
            this.pnlDerecho.Controls.Add(this.dgvClientes);
            this.pnlDerecho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDerecho.Location = new System.Drawing.Point(320, 64);
            this.pnlDerecho.Name = "pnlDerecho";
            this.pnlDerecho.Padding = new System.Windows.Forms.Padding(0);
            this.pnlDerecho.TabIndex = 1;

            // pnlGridHeader
            this.pnlGridHeader.BackColor = System.Drawing.Color.FromArgb(18, 18, 18);
            this.pnlGridHeader.Controls.Add(this.lblGridTitulo);
            this.pnlGridHeader.Controls.Add(this.lblTotal);
            this.pnlGridHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGridHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlGridHeader.Name = "pnlGridHeader";
            this.pnlGridHeader.Size = new System.Drawing.Size(828, 50);
            this.pnlGridHeader.TabIndex = 0;

            this.lblGridTitulo.AutoSize = true;
            this.lblGridTitulo.Depth = 0;
            this.lblGridTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblGridTitulo.ForeColor = System.Drawing.Color.White;
            this.lblGridTitulo.Location = new System.Drawing.Point(20, 14);
            this.lblGridTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblGridTitulo.Name = "lblGridTitulo";
            this.lblGridTitulo.TabIndex = 0;
            this.lblGridTitulo.Text = "Lista de Clientes";

            this.lblTotal.AutoSize = true;
            this.lblTotal.Depth = 0;
            this.lblTotal.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblTotal.Location = new System.Drawing.Point(700, 17);
            this.lblTotal.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.TabIndex = 1;
            this.lblTotal.Text = "0 registros";

            // dgvClientes
            this.dgvClientes.AllowUserToAddRows = false;
            this.dgvClientes.AllowUserToDeleteRows = false;
            this.dgvClientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClientes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClientes.MultiSelect = false;
            this.dgvClientes.Name = "dgvClientes";
            this.dgvClientes.ReadOnly = true;
            this.dgvClientes.RowHeadersVisible = false;
            this.dgvClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClientes.TabIndex = 1;

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 700);
            this.Controls.Add(this.pnlDerecho);
            this.Controls.Add(this.pnlIzquierdo);
            this.Name = "FrmClientes";
            this.Text = "Clientes";
            this.Load += new System.EventHandler(this.FrmClientes_Load);
            this.pnlIzquierdo.ResumeLayout(false);
            this.pnlFormHeader.ResumeLayout(false);
            this.pnlFormHeader.PerformLayout();
            this.pnlCampos.ResumeLayout(false);
            this.pnlCampos.PerformLayout();
            this.pnlBotones.ResumeLayout(false);
            this.pnlDerecho.ResumeLayout(false);
            this.pnlGridHeader.ResumeLayout(false);
            this.pnlGridHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlIzquierdo;
        private System.Windows.Forms.Panel pnlFormHeader;
        private MaterialSkin.Controls.MaterialLabel lblTitulo;
        private MaterialSkin.Controls.MaterialLabel lblSubtitulo;
        private System.Windows.Forms.Panel pnlCampos;
        private MaterialSkin.Controls.MaterialTextBox2 txtCedula;
        private MaterialSkin.Controls.MaterialTextBox2 txtNombres;
        private MaterialSkin.Controls.MaterialTextBox2 txtApellidos;
        private MaterialSkin.Controls.MaterialTextBox2 txtEmail;
        private MaterialSkin.Controls.MaterialTextBox2 txtTelefono;
        private MaterialSkin.Controls.MaterialTextBox2 txtNacionalidad;
        private System.Windows.Forms.Panel pnlBotones;
        private MaterialSkin.Controls.MaterialButton btnGuardar;
        private MaterialSkin.Controls.MaterialButton btnLimpiar;
        private MaterialSkin.Controls.MaterialButton btnEliminar;
        private System.Windows.Forms.Panel pnlDerecho;
        private System.Windows.Forms.Panel pnlGridHeader;
        private MaterialSkin.Controls.MaterialLabel lblGridTitulo;
        private MaterialSkin.Controls.MaterialLabel lblTotal;
        private System.Windows.Forms.DataGridView dgvClientes;
    }
}