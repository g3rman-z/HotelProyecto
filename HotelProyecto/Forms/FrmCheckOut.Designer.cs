namespace HotelProyecto
{
    partial class FrmCheckOut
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
            this.pnlFactura = new System.Windows.Forms.Panel();
            this.pnlFactHeader = new System.Windows.Forms.Panel();
            this.lblFactTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.pnlFactBody = new System.Windows.Forms.Panel();
            this.lblCliente = new MaterialSkin.Controls.MaterialLabel();
            this.lblHab = new MaterialSkin.Controls.MaterialLabel();
            this.lblNoches = new MaterialSkin.Controls.MaterialLabel();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.lblSubHab = new MaterialSkin.Controls.MaterialLabel();
            this.lblSubServ = new MaterialSkin.Controls.MaterialLabel();
            this.lblSubVentas = new MaterialSkin.Controls.MaterialLabel();
            this.lblITBIS = new MaterialSkin.Controls.MaterialLabel();
            this.pnlTotalBar = new System.Windows.Forms.Panel();
            this.lblTotal = new MaterialSkin.Controls.MaterialLabel();
            this.pnlFactFooter = new System.Windows.Forms.Panel();
            this.cmbMetodoPago = new MaterialSkin.Controls.MaterialComboBox();
            this.cmbEmpleado = new MaterialSkin.Controls.MaterialComboBox();
            this.btnCheckOut = new MaterialSkin.Controls.MaterialButton();
            this.pnlHeader.SuspendLayout();
            this.pnlBuscar.SuspendLayout();
            this.pnlFactura.SuspendLayout();
            this.pnlFactHeader.SuspendLayout();
            this.pnlFactBody.SuspendLayout();
            this.pnlTotalBar.SuspendLayout();
            this.pnlFactFooter.SuspendLayout();
            this.SuspendLayout();

            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 64);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(860, 65);

            this.lblTitulo.AutoSize = true; this.lblTitulo.Depth = 0;
            this.lblTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.H6;
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 10);
            this.lblTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTitulo.Name = "lblTitulo"; this.lblTitulo.Text = "Check-Out";

            this.lblSubtitulo.AutoSize = true; this.lblSubtitulo.Depth = 0;
            this.lblSubtitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblSubtitulo.Location = new System.Drawing.Point(20, 38);
            this.lblSubtitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Text = "Busca la estancia activa y genera la factura final";

            this.pnlBuscar.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.pnlBuscar.Controls.Add(this.txtBuscar);
            this.pnlBuscar.Controls.Add(this.btnBuscar);
            this.pnlBuscar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBuscar.Location = new System.Drawing.Point(0, 129);
            this.pnlBuscar.Name = "pnlBuscar"; this.pnlBuscar.Size = new System.Drawing.Size(860, 75);

            this.txtBuscar.AnimateReadOnly = false; this.txtBuscar.Depth = 0;
            this.txtBuscar.Hint = "Número de habitación o nombre del cliente";
            this.txtBuscar.Location = new System.Drawing.Point(20, 15);
            this.txtBuscar.MouseState = MaterialSkin.MouseState.OUT;
            this.txtBuscar.Name = "txtBuscar"; this.txtBuscar.Size = new System.Drawing.Size(420, 48);

            this.btnBuscar.AutoSize = false; this.btnBuscar.Depth = 0;
            this.btnBuscar.HighEmphasis = true; this.btnBuscar.Icon = null;
            this.btnBuscar.Location = new System.Drawing.Point(455, 25);
            this.btnBuscar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnBuscar.Name = "btnBuscar"; this.btnBuscar.Size = new System.Drawing.Size(120, 36);
            this.btnBuscar.Text = "BUSCAR";
            this.btnBuscar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            this.pnlFactura.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.pnlFactura.Controls.Add(this.pnlFactHeader);
            this.pnlFactura.Controls.Add(this.pnlFactBody);
            this.pnlFactura.Controls.Add(this.pnlTotalBar);
            this.pnlFactura.Controls.Add(this.pnlFactFooter);
            this.pnlFactura.Location = new System.Drawing.Point(20, 220);
            this.pnlFactura.Name = "pnlFactura";
            this.pnlFactura.Size = new System.Drawing.Size(820, 460);
            this.pnlFactura.Visible = false;

            this.pnlFactHeader.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
            this.pnlFactHeader.Controls.Add(this.lblFactTitulo);
            this.pnlFactHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFactHeader.Size = new System.Drawing.Size(820, 45);

            this.lblFactTitulo.AutoSize = true; this.lblFactTitulo.Depth = 0;
            this.lblFactTitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblFactTitulo.ForeColor = System.Drawing.Color.FromArgb(201, 169, 110);
            this.lblFactTitulo.Location = new System.Drawing.Point(15, 12);
            this.lblFactTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblFactTitulo.Name = "lblFactTitulo";
            this.lblFactTitulo.Text = "UTESA-Hotel — Factura de Check-Out";

            this.pnlFactBody.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.pnlFactBody.Controls.Add(this.lblCliente);
            this.pnlFactBody.Controls.Add(this.lblHab);
            this.pnlFactBody.Controls.Add(this.lblNoches);
            this.pnlFactBody.Controls.Add(this.pnlDivider);
            this.pnlFactBody.Controls.Add(this.lblSubHab);
            this.pnlFactBody.Controls.Add(this.lblSubServ);
            this.pnlFactBody.Controls.Add(this.lblSubVentas);
            this.pnlFactBody.Controls.Add(this.lblITBIS);
            this.pnlFactBody.Location = new System.Drawing.Point(0, 45);
            this.pnlFactBody.Name = "pnlFactBody";
            this.pnlFactBody.Size = new System.Drawing.Size(820, 280);

            this.lblCliente.AutoSize = true; this.lblCliente.Depth = 0;
            this.lblCliente.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblCliente.ForeColor = System.Drawing.Color.White;
            this.lblCliente.Location = new System.Drawing.Point(20, 12);
            this.lblCliente.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCliente.Name = "lblCliente"; this.lblCliente.Text = "Cliente: ---";

            this.lblHab.AutoSize = true; this.lblHab.Depth = 0;
            this.lblHab.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblHab.ForeColor = System.Drawing.Color.White;
            this.lblHab.Location = new System.Drawing.Point(20, 40);
            this.lblHab.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblHab.Name = "lblHab"; this.lblHab.Text = "Habitación: ---";

            this.lblNoches.AutoSize = true; this.lblNoches.Depth = 0;
            this.lblNoches.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblNoches.ForeColor = System.Drawing.Color.White;
            this.lblNoches.Location = new System.Drawing.Point(20, 68);
            this.lblNoches.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblNoches.Name = "lblNoches"; this.lblNoches.Text = "Noches: ---";

            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.pnlDivider.Location = new System.Drawing.Point(20, 100);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(780, 1);

            this.lblSubHab.AutoSize = true; this.lblSubHab.Depth = 0;
            this.lblSubHab.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblSubHab.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.lblSubHab.Location = new System.Drawing.Point(20, 110);
            this.lblSubHab.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSubHab.Name = "lblSubHab"; this.lblSubHab.Text = "Subtotal habitacion: ---";

            this.lblSubServ.AutoSize = true; this.lblSubServ.Depth = 0;
            this.lblSubServ.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblSubServ.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.lblSubServ.Location = new System.Drawing.Point(20, 142);
            this.lblSubServ.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSubServ.Name = "lblSubServ"; this.lblSubServ.Text = "Servicios adicionales: ---";

            this.lblSubVentas.AutoSize = true; this.lblSubVentas.Depth = 0;
            this.lblSubVentas.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblSubVentas.ForeColor = System.Drawing.Color.FromArgb(201, 169, 110);
            this.lblSubVentas.Location = new System.Drawing.Point(20, 174);
            this.lblSubVentas.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSubVentas.Name = "lblSubVentas"; this.lblSubVentas.Text = "Productos consumidos: ---";

            this.lblITBIS.AutoSize = true; this.lblITBIS.Depth = 0;
            this.lblITBIS.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblITBIS.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.lblITBIS.Location = new System.Drawing.Point(20, 215);
            this.lblITBIS.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblITBIS.Name = "lblITBIS"; this.lblITBIS.Text = "ITBIS 18%: ---";

            this.pnlTotalBar.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.pnlTotalBar.Controls.Add(this.lblTotal);
            this.pnlTotalBar.Location = new System.Drawing.Point(0, 325);
            this.pnlTotalBar.Name = "pnlTotalBar";
            this.pnlTotalBar.Size = new System.Drawing.Size(820, 52);

            this.lblTotal.AutoSize = true; this.lblTotal.Depth = 0;
            this.lblTotal.FontType = MaterialSkin.MaterialSkinManager.fontType.H5;
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(201, 169, 110);
            this.lblTotal.Location = new System.Drawing.Point(20, 10);
            this.lblTotal.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTotal.Name = "lblTotal"; this.lblTotal.Text = "TOTAL: ---";

            this.pnlFactFooter.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
            this.pnlFactFooter.Controls.Add(this.cmbMetodoPago);
            this.pnlFactFooter.Controls.Add(this.cmbEmpleado);
            this.pnlFactFooter.Controls.Add(this.btnCheckOut);
            this.pnlFactFooter.Location = new System.Drawing.Point(0, 377);
            this.pnlFactFooter.Name = "pnlFactFooter";
            this.pnlFactFooter.Size = new System.Drawing.Size(820, 83);

            this.cmbMetodoPago.Depth = 0; this.cmbMetodoPago.Hint = "Método de Pago";
            this.cmbMetodoPago.Location = new System.Drawing.Point(15, 14);
            this.cmbMetodoPago.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbMetodoPago.Name = "cmbMetodoPago"; this.cmbMetodoPago.Size = new System.Drawing.Size(200, 48);

            this.cmbEmpleado.Depth = 0; this.cmbEmpleado.Hint = "Recepcionista";
            this.cmbEmpleado.Location = new System.Drawing.Point(230, 14);
            this.cmbEmpleado.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbEmpleado.Name = "cmbEmpleado"; this.cmbEmpleado.Size = new System.Drawing.Size(220, 48);

            this.btnCheckOut.AutoSize = false; this.btnCheckOut.Depth = 0;
            this.btnCheckOut.HighEmphasis = true; this.btnCheckOut.Icon = null;
            this.btnCheckOut.Location = new System.Drawing.Point(468, 24);
            this.btnCheckOut.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCheckOut.Name = "btnCheckOut"; this.btnCheckOut.Size = new System.Drawing.Size(200, 38);
            this.btnCheckOut.Text = "GENERAR FACTURA";
            this.btnCheckOut.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCheckOut.UseVisualStyleBackColor = true;
            this.btnCheckOut.Click += new System.EventHandler(this.btnCheckOut_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 700);
            this.Controls.Add(this.pnlFactura);
            this.Controls.Add(this.pnlBuscar);
            this.Controls.Add(this.pnlHeader);
            this.Name = "FrmCheckOut"; this.Text = "Check-Out";
            this.Load += new System.EventHandler(this.FrmCheckOut_Load);
            this.pnlHeader.ResumeLayout(false); this.pnlHeader.PerformLayout();
            this.pnlBuscar.ResumeLayout(false); this.pnlBuscar.PerformLayout();
            this.pnlFactura.ResumeLayout(false);
            this.pnlFactHeader.ResumeLayout(false); this.pnlFactHeader.PerformLayout();
            this.pnlFactBody.ResumeLayout(false); this.pnlFactBody.PerformLayout();
            this.pnlTotalBar.ResumeLayout(false); this.pnlTotalBar.PerformLayout();
            this.pnlFactFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private MaterialSkin.Controls.MaterialLabel lblTitulo;
        private MaterialSkin.Controls.MaterialLabel lblSubtitulo;
        private System.Windows.Forms.Panel pnlBuscar;
        private MaterialSkin.Controls.MaterialTextBox2 txtBuscar;
        private MaterialSkin.Controls.MaterialButton btnBuscar;
        private System.Windows.Forms.Panel pnlFactura;
        private System.Windows.Forms.Panel pnlFactHeader;
        private MaterialSkin.Controls.MaterialLabel lblFactTitulo;
        private System.Windows.Forms.Panel pnlFactBody;
        private MaterialSkin.Controls.MaterialLabel lblCliente;
        private MaterialSkin.Controls.MaterialLabel lblHab;
        private MaterialSkin.Controls.MaterialLabel lblNoches;
        private System.Windows.Forms.Panel pnlDivider;
        private MaterialSkin.Controls.MaterialLabel lblSubHab;
        private MaterialSkin.Controls.MaterialLabel lblSubServ;
        private MaterialSkin.Controls.MaterialLabel lblSubVentas;
        private MaterialSkin.Controls.MaterialLabel lblITBIS;
        private System.Windows.Forms.Panel pnlTotalBar;
        private MaterialSkin.Controls.MaterialLabel lblTotal;
        private System.Windows.Forms.Panel pnlFactFooter;
        private MaterialSkin.Controls.MaterialComboBox cmbMetodoPago;
        private MaterialSkin.Controls.MaterialComboBox cmbEmpleado;
        private MaterialSkin.Controls.MaterialButton btnCheckOut;
    }
}