namespace HotelProyecto
{
    partial class FrmCheckIn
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
            this.pnlBuscar = new System.Windows.Forms.Panel();
            this.txtBuscar = new MaterialSkin.Controls.MaterialTextBox2();
            this.btnBuscar = new MaterialSkin.Controls.MaterialButton();
            this.pnlInfo = new System.Windows.Forms.Panel();
            this.pnlInfoHeader = new System.Windows.Forms.Panel();
            this.lblInfoTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.pnlInfoBody = new System.Windows.Forms.Panel();
            this.lblCliente = new MaterialSkin.Controls.MaterialLabel();
            this.lblHabitacion = new MaterialSkin.Controls.MaterialLabel();
            this.lblFechas = new MaterialSkin.Controls.MaterialLabel();
            this.lblNoches = new MaterialSkin.Controls.MaterialLabel();
            this.lblTotal = new MaterialSkin.Controls.MaterialLabel();
            this.pnlInfoFooter = new System.Windows.Forms.Panel();
            this.cmbEmpleado = new MaterialSkin.Controls.MaterialComboBox();
            this.btnConfirmar = new MaterialSkin.Controls.MaterialButton();
            this.pnlHeader.SuspendLayout();
            this.pnlBuscar.SuspendLayout();
            this.pnlInfo.SuspendLayout();
            this.pnlInfoHeader.SuspendLayout();
            this.pnlInfoBody.SuspendLayout();
            this.pnlInfoFooter.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 64);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(800, 65);

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Depth = 0;
            this.lblTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.H6;
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 10);
            this.lblTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Check-In";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Depth = 0;
            this.lblSubtitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblSubtitulo.Location = new System.Drawing.Point(20, 38);
            this.lblSubtitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Text = "Busca la reserva confirmada e ingresa al huésped";

            // pnlBuscar
            this.pnlBuscar.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.pnlBuscar.Controls.Add(this.txtBuscar);
            this.pnlBuscar.Controls.Add(this.btnBuscar);
            this.pnlBuscar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBuscar.Location = new System.Drawing.Point(0, 129);
            this.pnlBuscar.Name = "pnlBuscar";
            this.pnlBuscar.Size = new System.Drawing.Size(800, 75);

            this.txtBuscar.AnimateReadOnly = false;
            this.txtBuscar.Depth = 0;
            this.txtBuscar.Hint = "ID de Reserva o Cédula del Cliente";
            this.txtBuscar.Location = new System.Drawing.Point(20, 15);
            this.txtBuscar.MouseState = MaterialSkin.MouseState.OUT;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(420, 48);

            this.btnBuscar.AutoSize = false;
            this.btnBuscar.Depth = 0;
            this.btnBuscar.HighEmphasis = true;
            this.btnBuscar.Icon = null;
            this.btnBuscar.Location = new System.Drawing.Point(455, 25);
            this.btnBuscar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(120, 36);
            this.btnBuscar.Text = "BUSCAR";
            this.btnBuscar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            // pnlInfo (oculto hasta buscar)
            this.pnlInfo.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.pnlInfo.Controls.Add(this.pnlInfoHeader);
            this.pnlInfo.Controls.Add(this.pnlInfoBody);
            this.pnlInfo.Controls.Add(this.pnlInfoFooter);
            this.pnlInfo.Location = new System.Drawing.Point(20, 220);
            this.pnlInfo.Name = "pnlInfo";
            this.pnlInfo.Size = new System.Drawing.Size(740, 360);
            this.pnlInfo.Visible = false;

            this.pnlInfoHeader.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
            this.pnlInfoHeader.Controls.Add(this.lblInfoTitulo);
            this.pnlInfoHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInfoHeader.Size = new System.Drawing.Size(740, 45);

            this.lblInfoTitulo.AutoSize = true;
            this.lblInfoTitulo.Depth = 0;
            this.lblInfoTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblInfoTitulo.ForeColor = System.Drawing.Color.FromArgb(76, 175, 138);
            this.lblInfoTitulo.Location = new System.Drawing.Point(15, 12);
            this.lblInfoTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblInfoTitulo.Name = "lblInfoTitulo";
            this.lblInfoTitulo.Text = "✓ Reserva encontrada";

            this.pnlInfoBody.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.pnlInfoBody.Controls.Add(this.lblCliente);
            this.pnlInfoBody.Controls.Add(this.lblHabitacion);
            this.pnlInfoBody.Controls.Add(this.lblFechas);
            this.pnlInfoBody.Controls.Add(this.lblNoches);
            this.pnlInfoBody.Controls.Add(this.lblTotal);
            this.pnlInfoBody.Location = new System.Drawing.Point(0, 45);
            this.pnlInfoBody.Name = "pnlInfoBody";
            this.pnlInfoBody.Size = new System.Drawing.Size(740, 230);

            this.lblCliente.AutoSize = true;
            this.lblCliente.Depth = 0;
            this.lblCliente.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblCliente.ForeColor = System.Drawing.Color.White;
            this.lblCliente.Location = new System.Drawing.Point(20, 20);
            this.lblCliente.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Text = "Cliente: ---";

            this.lblHabitacion.AutoSize = true;
            this.lblHabitacion.Depth = 0;
            this.lblHabitacion.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblHabitacion.ForeColor = System.Drawing.Color.White;
            this.lblHabitacion.Location = new System.Drawing.Point(20, 60);
            this.lblHabitacion.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblHabitacion.Name = "lblHabitacion";
            this.lblHabitacion.Text = "Habitación: ---";

            this.lblFechas.AutoSize = true;
            this.lblFechas.Depth = 0;
            this.lblFechas.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblFechas.ForeColor = System.Drawing.Color.White;
            this.lblFechas.Location = new System.Drawing.Point(20, 100);
            this.lblFechas.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblFechas.Name = "lblFechas";
            this.lblFechas.Text = "Fechas: ---";

            this.lblNoches.AutoSize = true;
            this.lblNoches.Depth = 0;
            this.lblNoches.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblNoches.ForeColor = System.Drawing.Color.White;
            this.lblNoches.Location = new System.Drawing.Point(20, 140);
            this.lblNoches.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblNoches.Name = "lblNoches";
            this.lblNoches.Text = "Noches: ---";

            this.lblTotal.AutoSize = true;
            this.lblTotal.Depth = 0;
            this.lblTotal.FontType = MaterialSkin.MaterialSkinManager.fontType.H6;
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(76, 175, 138);
            this.lblTotal.Location = new System.Drawing.Point(20, 180);
            this.lblTotal.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "Total estimado: ---";

            this.pnlInfoFooter.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlInfoFooter.Controls.Add(this.cmbEmpleado);
            this.pnlInfoFooter.Controls.Add(this.btnConfirmar);
            this.pnlInfoFooter.Location = new System.Drawing.Point(0, 275);
            this.pnlInfoFooter.Name = "pnlInfoFooter";
            this.pnlInfoFooter.Size = new System.Drawing.Size(740, 85);

            this.cmbEmpleado.Depth = 0;
            this.cmbEmpleado.Hint = "Recepcionista";
            this.cmbEmpleado.Location = new System.Drawing.Point(15, 18);
            this.cmbEmpleado.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbEmpleado.Name = "cmbEmpleado";
            this.cmbEmpleado.Size = new System.Drawing.Size(250, 48);

            this.btnConfirmar.AutoSize = false;
            this.btnConfirmar.Depth = 0;
            this.btnConfirmar.HighEmphasis = true;
            this.btnConfirmar.Icon = null;
            this.btnConfirmar.Location = new System.Drawing.Point(280, 30);
            this.btnConfirmar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(200, 36);
            this.btnConfirmar.Text = "CONFIRMAR CHECK-IN";
            this.btnConfirmar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnConfirmar.UseVisualStyleBackColor = true;
            this.btnConfirmar.Click += new System.EventHandler(this.btnConfirmar_Click);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 650);
            this.Controls.Add(this.pnlInfo);
            this.Controls.Add(this.pnlBuscar);
            this.Controls.Add(this.pnlHeader);
            this.Name = "FrmCheckIn";
            this.Text = "Check-In";
            this.Load += new System.EventHandler(this.FrmCheckIn_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBuscar.ResumeLayout(false);
            this.pnlBuscar.PerformLayout();
            this.pnlInfo.ResumeLayout(false);
            this.pnlInfoHeader.ResumeLayout(false);
            this.pnlInfoHeader.PerformLayout();
            this.pnlInfoBody.ResumeLayout(false);
            this.pnlInfoBody.PerformLayout();
            this.pnlInfoFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private MaterialSkin.Controls.MaterialLabel lblTitulo;
        private MaterialSkin.Controls.MaterialLabel lblSubtitulo;
        private System.Windows.Forms.Panel pnlBuscar;
        private MaterialSkin.Controls.MaterialTextBox2 txtBuscar;
        private MaterialSkin.Controls.MaterialButton btnBuscar;
        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.Panel pnlInfoHeader;
        private MaterialSkin.Controls.MaterialLabel lblInfoTitulo;
        private System.Windows.Forms.Panel pnlInfoBody;
        private MaterialSkin.Controls.MaterialLabel lblCliente;
        private MaterialSkin.Controls.MaterialLabel lblHabitacion;
        private MaterialSkin.Controls.MaterialLabel lblFechas;
        private MaterialSkin.Controls.MaterialLabel lblNoches;
        private MaterialSkin.Controls.MaterialLabel lblTotal;
        private System.Windows.Forms.Panel pnlInfoFooter;
        private MaterialSkin.Controls.MaterialComboBox cmbEmpleado;
        private MaterialSkin.Controls.MaterialButton btnConfirmar;
    }
}