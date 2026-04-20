namespace HotelProyecto
{
    partial class FrmPrincipal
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.lblNombreHotel = new MaterialSkin.Controls.MaterialLabel();
            this.lblSubtitulo = new MaterialSkin.Controls.MaterialLabel();
            this.pnlDivider1 = new System.Windows.Forms.Panel();
            this.lblSeccion1 = new MaterialSkin.Controls.MaterialLabel();
            this.btnClientes = new MaterialSkin.Controls.MaterialButton();
            this.btnEmpleados = new MaterialSkin.Controls.MaterialButton();
            this.btnHabitaciones = new MaterialSkin.Controls.MaterialButton();
            this.pnlDivider2 = new System.Windows.Forms.Panel();
            this.lblSeccion2 = new MaterialSkin.Controls.MaterialLabel();
            this.btnReservas = new MaterialSkin.Controls.MaterialButton();
            this.btnCheckIn = new MaterialSkin.Controls.MaterialButton();
            this.btnCheckOut = new MaterialSkin.Controls.MaterialButton();
            this.pnlDivider3 = new System.Windows.Forms.Panel();
            this.pnlDivider4 = new System.Windows.Forms.Panel();
            this.lblSeccion4 = new MaterialSkin.Controls.MaterialLabel();
            this.lblSeccion3 = new MaterialSkin.Controls.MaterialLabel();
            this.btnReportes = new MaterialSkin.Controls.MaterialButton();
            this.pnlUsuario = new System.Windows.Forms.Panel();
            this.lblUsuario = new MaterialSkin.Controls.MaterialLabel();
            this.lblRol = new MaterialSkin.Controls.MaterialLabel();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.lblBienvenida = new MaterialSkin.Controls.MaterialLabel();
            this.lblFecha = new MaterialSkin.Controls.MaterialLabel();
            this.lblHora = new MaterialSkin.Controls.MaterialLabel();
            this.pnlStats = new System.Windows.Forms.Panel();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.lblCard1Titulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblCard1Valor = new MaterialSkin.Controls.MaterialLabel();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.lblCard2Titulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblCard2Valor = new MaterialSkin.Controls.MaterialLabel();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.lblCard3Titulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblCard3Valor = new MaterialSkin.Controls.MaterialLabel();
            this.pnlCard4 = new System.Windows.Forms.Panel();
            this.lblCard4Titulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblCard4Valor = new MaterialSkin.Controls.MaterialLabel();
            this.pnlSidebar.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlUsuario.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.pnlCard1.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard4.SuspendLayout();
            this.SuspendLayout();
            this.btnInventario = new MaterialSkin.Controls.MaterialButton();
            this.btnVentas = new MaterialSkin.Controls.MaterialButton();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.pnlSidebar.Controls.Add(this.pnlDivider1);
            this.pnlSidebar.Controls.Add(this.lblSeccion1);
            this.pnlSidebar.Controls.Add(this.btnClientes);
            this.pnlSidebar.Controls.Add(this.btnEmpleados);
            this.pnlSidebar.Controls.Add(this.btnHabitaciones);
            this.pnlSidebar.Controls.Add(this.pnlDivider2);
            this.pnlSidebar.Controls.Add(this.lblSeccion2);
            this.pnlSidebar.Controls.Add(this.btnReservas);
            this.pnlSidebar.Controls.Add(this.btnCheckIn);
            this.pnlSidebar.Controls.Add(this.btnCheckOut);
            this.pnlSidebar.Controls.Add(this.pnlDivider3);
            this.pnlSidebar.Controls.Add(this.lblSeccion3);
            this.pnlSidebar.Controls.Add(this.btnReportes);
            this.pnlSidebar.Controls.Add(this.btnInventario);
            this.pnlSidebar.Controls.Add(this.btnVentas);
            this.pnlSidebar.Controls.Add(this.pnlUsuario);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(3, 64);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 633);
            this.pnlSidebar.TabIndex = 0;
            // 
            // pnlLogo
            // 
            this.pnlLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.pnlLogo.Controls.Add(this.lblNombreHotel);
            this.pnlLogo.Controls.Add(this.lblSubtitulo);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(220, 75);
            this.pnlLogo.TabIndex = 0;
            // 
            // lblNombreHotel
            // 
            this.lblNombreHotel.AutoSize = true;
            this.lblNombreHotel.Depth = 0;
            this.lblNombreHotel.Font = new System.Drawing.Font("Roboto Medium", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblNombreHotel.FontType = MaterialSkin.MaterialSkinManager.fontType.H6;
            this.lblNombreHotel.ForeColor = System.Drawing.Color.White;
            this.lblNombreHotel.Location = new System.Drawing.Point(15, 15);
            this.lblNombreHotel.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblNombreHotel.Name = "lblNombreHotel";
            this.lblNombreHotel.Size = new System.Drawing.Size(117, 24);
            this.lblNombreHotel.TabIndex = 0;
            this.lblNombreHotel.Text = "UTESA-Hotel";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Depth = 0;
            this.lblSubtitulo.Font = new System.Drawing.Font("Roboto", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSubtitulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(15, 45);
            this.lblSubtitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(105, 14);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Sistema de Gestión";
            // 
            // pnlDivider1
            // 
            this.pnlDivider1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.pnlDivider1.Location = new System.Drawing.Point(15, 85);
            this.pnlDivider1.Name = "pnlDivider1";
            this.pnlDivider1.Size = new System.Drawing.Size(190, 1);
            this.pnlDivider1.TabIndex = 1;
            // 
            // lblSeccion1
            // 
            this.lblSeccion1.AutoSize = true;
            this.lblSeccion1.Depth = 0;
            this.lblSeccion1.Font = new System.Drawing.Font("Roboto", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSeccion1.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblSeccion1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblSeccion1.Location = new System.Drawing.Point(15, 96);
            this.lblSeccion1.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSeccion1.Name = "lblSeccion1";
            this.lblSeccion1.Size = new System.Drawing.Size(62, 14);
            this.lblSeccion1.TabIndex = 2;
            this.lblSeccion1.Text = "REGISTROS";
            // 
            // btnClientes
            // 
            this.btnClientes.AutoSize = false;
            this.btnClientes.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnClientes.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnClientes.Depth = 0;
            this.btnClientes.HighEmphasis = false;
            this.btnClientes.Icon = null;
            this.btnClientes.Location = new System.Drawing.Point(5, 115);
            this.btnClientes.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnClientes.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnClientes.Size = new System.Drawing.Size(210, 38);
            this.btnClientes.TabIndex = 3;
            this.btnClientes.Text = "  Clientes";
            this.btnClientes.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Text;
            this.btnClientes.UseAccentColor = false;
            this.btnClientes.UseVisualStyleBackColor = true;
            this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);
            // 
            // btnEmpleados
            // 
            this.btnEmpleados.AutoSize = false;
            this.btnEmpleados.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEmpleados.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnEmpleados.Depth = 0;
            this.btnEmpleados.HighEmphasis = false;
            this.btnEmpleados.Icon = null;
            this.btnEmpleados.Location = new System.Drawing.Point(5, 158);
            this.btnEmpleados.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnEmpleados.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEmpleados.Name = "btnEmpleados";
            this.btnEmpleados.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEmpleados.Size = new System.Drawing.Size(210, 38);
            this.btnEmpleados.TabIndex = 4;
            this.btnEmpleados.Text = "  Empleados";
            this.btnEmpleados.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Text;
            this.btnEmpleados.UseAccentColor = false;
            this.btnEmpleados.UseVisualStyleBackColor = true;
            this.btnEmpleados.Click += new System.EventHandler(this.btnEmpleados_Click);
            // 
            // btnHabitaciones
            // 
            this.btnHabitaciones.AutoSize = false;
            this.btnHabitaciones.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnHabitaciones.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnHabitaciones.Depth = 0;
            this.btnHabitaciones.HighEmphasis = false;
            this.btnHabitaciones.Icon = null;
            this.btnHabitaciones.Location = new System.Drawing.Point(5, 201);
            this.btnHabitaciones.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnHabitaciones.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnHabitaciones.Name = "btnHabitaciones";
            this.btnHabitaciones.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnHabitaciones.Size = new System.Drawing.Size(210, 38);
            this.btnHabitaciones.TabIndex = 5;
            this.btnHabitaciones.Text = "  Habitaciones";
            this.btnHabitaciones.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Text;
            this.btnHabitaciones.UseAccentColor = false;
            this.btnHabitaciones.UseVisualStyleBackColor = true;
            this.btnHabitaciones.Click += new System.EventHandler(this.btnHabitaciones_Click);
            // 
            // pnlDivider2
            // 
            this.pnlDivider2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.pnlDivider2.Location = new System.Drawing.Point(15, 248);
            this.pnlDivider2.Name = "pnlDivider2";
            this.pnlDivider2.Size = new System.Drawing.Size(190, 1);
            this.pnlDivider2.TabIndex = 6;
            // 
            // lblSeccion2
            // 
            this.lblSeccion2.AutoSize = true;
            this.lblSeccion2.Depth = 0;
            this.lblSeccion2.Font = new System.Drawing.Font("Roboto", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSeccion2.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblSeccion2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblSeccion2.Location = new System.Drawing.Point(15, 258);
            this.lblSeccion2.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSeccion2.Name = "lblSeccion2";
            this.lblSeccion2.Size = new System.Drawing.Size(67, 14);
            this.lblSeccion2.TabIndex = 7;
            this.lblSeccion2.Text = "OPERACIÓN";
            // 
            // btnReservas
            // 
            this.btnReservas.AutoSize = false;
            this.btnReservas.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnReservas.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnReservas.Depth = 0;
            this.btnReservas.HighEmphasis = false;
            this.btnReservas.Icon = null;
            this.btnReservas.Location = new System.Drawing.Point(5, 276);
            this.btnReservas.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnReservas.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnReservas.Name = "btnReservas";
            this.btnReservas.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnReservas.Size = new System.Drawing.Size(210, 38);
            this.btnReservas.TabIndex = 8;
            this.btnReservas.Text = "  Reservas";
            this.btnReservas.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Text;
            this.btnReservas.UseAccentColor = false;
            this.btnReservas.UseVisualStyleBackColor = true;
            this.btnReservas.Click += new System.EventHandler(this.btnReservas_Click);
            // 
            // btnCheckIn
            // 
            this.btnCheckIn.AutoSize = false;
            this.btnCheckIn.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCheckIn.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCheckIn.Depth = 0;
            this.btnCheckIn.HighEmphasis = false;
            this.btnCheckIn.Icon = null;
            this.btnCheckIn.Location = new System.Drawing.Point(5, 319);
            this.btnCheckIn.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCheckIn.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCheckIn.Name = "btnCheckIn";
            this.btnCheckIn.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCheckIn.Size = new System.Drawing.Size(210, 38);
            this.btnCheckIn.TabIndex = 9;
            this.btnCheckIn.Text = "  Check-In";
            this.btnCheckIn.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Text;
            this.btnCheckIn.UseAccentColor = false;
            this.btnCheckIn.UseVisualStyleBackColor = true;
            this.btnCheckIn.Click += new System.EventHandler(this.btnCheckIn_Click);
            // 
            // btnCheckOut
            // 
            this.btnCheckOut.AutoSize = false;
            this.btnCheckOut.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCheckOut.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCheckOut.Depth = 0;
            this.btnCheckOut.HighEmphasis = false;
            this.btnCheckOut.Icon = null;
            this.btnCheckOut.Location = new System.Drawing.Point(5, 362);
            this.btnCheckOut.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCheckOut.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCheckOut.Name = "btnCheckOut";
            this.btnCheckOut.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCheckOut.Size = new System.Drawing.Size(210, 38);
            this.btnCheckOut.TabIndex = 10;
            this.btnCheckOut.Text = "  Check-Out";
            this.btnCheckOut.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Text;
            this.btnCheckOut.UseAccentColor = false;
            this.btnCheckOut.UseVisualStyleBackColor = true;
            this.btnCheckOut.Click += new System.EventHandler(this.btnCheckOut_Click);
            // 
            // pnlDivider3
            // 
            this.pnlDivider3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.pnlDivider3.Location = new System.Drawing.Point(15, 408);
            this.pnlDivider3.Name = "pnlDivider3";
            this.pnlDivider3.Size = new System.Drawing.Size(190, 1);
            this.pnlDivider3.TabIndex = 11;
            // 
            // lblSeccion3
            // 

            this.pnlDivider4.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.pnlDivider4.Location = new System.Drawing.Point(15, 468);
            this.pnlDivider4.Name = "pnlDivider4";
            this.pnlDivider4.Size = new System.Drawing.Size(190, 1);

            this.lblSeccion4.AutoSize = true;
            this.lblSeccion4.Depth = 0;
            this.lblSeccion4.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblSeccion4.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.lblSeccion4.Location = new System.Drawing.Point(15, 472);
            this.lblSeccion4.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSeccion4.Name = "lblSeccion4";
            this.lblSeccion4.Text = "INVENTARIO";


            this.lblSeccion3.AutoSize = true;
            this.lblSeccion3.Depth = 0;
            this.lblSeccion3.Font = new System.Drawing.Font("Roboto", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSeccion3.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblSeccion3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblSeccion3.Location = new System.Drawing.Point(15, 418);
            this.lblSeccion3.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSeccion3.Name = "lblSeccion3";
            this.lblSeccion3.Size = new System.Drawing.Size(59, 14);
            this.lblSeccion3.TabIndex = 12;
            this.lblSeccion3.Text = "REPORTES";
            // 
            // btnReportes
            // 
            this.btnReportes.AutoSize = false;
            this.btnReportes.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnReportes.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnReportes.Depth = 0;
            this.btnReportes.HighEmphasis = false;
            this.btnReportes.Icon = null;
            this.btnReportes.Location = new System.Drawing.Point(5, 436);
            this.btnReportes.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnReportes.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnReportes.Size = new System.Drawing.Size(210, 38);
            this.btnReportes.TabIndex = 13;
            this.btnReportes.Text = "  Reportes";
            this.btnReportes.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Text;
            this.btnReportes.UseAccentColor = false;
            this.btnReportes.UseVisualStyleBackColor = true;
            this.btnReportes.Click += new System.EventHandler(this.btnReportes_Click);

            // btnInventario
            this.btnInventario.AutoSize = false;
            this.btnInventario.Depth = 0;
            this.btnInventario.HighEmphasis = false;
            this.btnInventario.Icon = null;
            this.btnInventario.Location = new System.Drawing.Point(5, 490);
            this.btnInventario.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnInventario.Name = "btnInventario";
            this.btnInventario.Size = new System.Drawing.Size(210, 38);
            this.btnInventario.Text = "  Inventario";
            this.btnInventario.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Text;
            this.btnInventario.UseVisualStyleBackColor = true;
            this.btnInventario.Click += new System.EventHandler(this.btnInventario_Click);

            // btnVentas
            this.btnVentas.AutoSize = false;
            this.btnVentas.Depth = 0;
            this.btnVentas.HighEmphasis = false;
            this.btnVentas.Icon = null;
            this.btnVentas.Location = new System.Drawing.Point(5, 533);
            this.btnVentas.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnVentas.Name = "btnVentas";
            this.btnVentas.Size = new System.Drawing.Size(210, 38);
            this.btnVentas.Text = "  Punto de Venta";
            this.btnVentas.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Text;
            this.btnVentas.UseVisualStyleBackColor = true;
            this.btnVentas.Click += new System.EventHandler(this.btnVentas_Click);
            // 
            // pnlUsuario
            // 
            this.pnlUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.pnlUsuario.Controls.Add(this.lblUsuario);
            this.pnlUsuario.Controls.Add(this.lblRol);
            this.pnlUsuario.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlUsuario.Location = new System.Drawing.Point(0, 573);
            this.pnlUsuario.Name = "pnlUsuario";
            this.pnlUsuario.Size = new System.Drawing.Size(220, 60);
            this.pnlUsuario.TabIndex = 14;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Depth = 0;
            this.lblUsuario.Font = new System.Drawing.Font("Roboto Medium", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblUsuario.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle2;
            this.lblUsuario.ForeColor = System.Drawing.Color.White;
            this.lblUsuario.Location = new System.Drawing.Point(15, 10);
            this.lblUsuario.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(82, 17);
            this.lblUsuario.TabIndex = 0;
            this.lblUsuario.Text = "Carlos Pérez";
            // 
            // lblRol
            // 
            this.lblRol.AutoSize = true;
            this.lblRol.Depth = 0;
            this.lblRol.Font = new System.Drawing.Font("Roboto", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblRol.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblRol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblRol.Location = new System.Drawing.Point(15, 35);
            this.lblRol.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(165, 14);
            this.lblRol.TabIndex = 1;
            this.lblRol.Text = "Recepcionista · Turno Mañana";
            // 
            // pnlContenido
            // 
            this.pnlContenido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.pnlContenido.Controls.Add(this.lblBienvenida);
            this.pnlContenido.Controls.Add(this.lblFecha);
            this.pnlContenido.Controls.Add(this.lblHora);
            this.pnlContenido.Controls.Add(this.pnlStats);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(223, 64);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Size = new System.Drawing.Size(922, 633);
            this.pnlContenido.TabIndex = 1;
            // 
            // lblBienvenida
            // 
            this.lblBienvenida.AutoSize = true;
            this.lblBienvenida.Depth = 0;
            this.lblBienvenida.Font = new System.Drawing.Font("Roboto", 34F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblBienvenida.FontType = MaterialSkin.MaterialSkinManager.fontType.H4;
            this.lblBienvenida.ForeColor = System.Drawing.Color.White;
            this.lblBienvenida.Location = new System.Drawing.Point(40, 40);
            this.lblBienvenida.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(279, 41);
            this.lblBienvenida.TabIndex = 0;
            this.lblBienvenida.Text = "Bienvenido, Carlos";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Depth = 0;
            this.lblFecha.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.lblFecha.Location = new System.Drawing.Point(40, 90);
            this.lblFecha.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(126, 19);
            this.lblFecha.TabIndex = 1;
            this.lblFecha.Text = "Cargando fecha...";
            // 
            // lblHora
            // 
            this.lblHora.AutoSize = true;
            this.lblHora.Depth = 0;
            this.lblHora.Font = new System.Drawing.Font("Roboto", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblHora.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.lblHora.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.lblHora.Location = new System.Drawing.Point(700, 50);
            this.lblHora.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(206, 58);
            this.lblHora.TabIndex = 2;
            this.lblHora.Text = "00:00 AM";
            // 
            // pnlStats
            // 
            this.pnlStats.BackColor = System.Drawing.Color.Transparent;
            this.pnlStats.Controls.Add(this.pnlCard1);
            this.pnlStats.Controls.Add(this.pnlCard2);
            this.pnlStats.Controls.Add(this.pnlCard3);
            this.pnlStats.Controls.Add(this.pnlCard4);
            this.pnlStats.Location = new System.Drawing.Point(40, 140);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Size = new System.Drawing.Size(860, 140);
            this.pnlStats.TabIndex = 3;
            // 
            // pnlCard1
            // 
            this.pnlCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.pnlCard1.Controls.Add(this.lblCard1Titulo);
            this.pnlCard1.Controls.Add(this.lblCard1Valor);
            this.pnlCard1.Location = new System.Drawing.Point(0, 0);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(200, 120);
            this.pnlCard1.TabIndex = 0;
            // 
            // lblCard1Titulo
            // 
            this.lblCard1Titulo.AutoSize = true;
            this.lblCard1Titulo.Depth = 0;
            this.lblCard1Titulo.Font = new System.Drawing.Font("Roboto", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCard1Titulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblCard1Titulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblCard1Titulo.Location = new System.Drawing.Point(15, 15);
            this.lblCard1Titulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCard1Titulo.Name = "lblCard1Titulo";
            this.lblCard1Titulo.Size = new System.Drawing.Size(161, 14);
            this.lblCard1Titulo.TabIndex = 0;
            this.lblCard1Titulo.Text = "HABITACIONES DISPONIBLES";
            // 
            // lblCard1Valor
            // 
            this.lblCard1Valor.AutoSize = true;
            this.lblCard1Valor.Depth = 0;
            this.lblCard1Valor.Font = new System.Drawing.Font("Roboto", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCard1Valor.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.lblCard1Valor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(138)))));
            this.lblCard1Valor.Location = new System.Drawing.Point(15, 45);
            this.lblCard1Valor.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCard1Valor.Name = "lblCard1Valor";
            this.lblCard1Valor.Size = new System.Drawing.Size(28, 58);
            this.lblCard1Valor.TabIndex = 1;
            this.lblCard1Valor.Text = "8";
            // 
            // pnlCard2
            // 
            this.pnlCard2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.pnlCard2.Controls.Add(this.lblCard2Titulo);
            this.pnlCard2.Controls.Add(this.lblCard2Valor);
            this.pnlCard2.Location = new System.Drawing.Point(220, 0);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Size = new System.Drawing.Size(200, 120);
            this.pnlCard2.TabIndex = 1;
            // 
            // lblCard2Titulo
            // 
            this.lblCard2Titulo.AutoSize = true;
            this.lblCard2Titulo.Depth = 0;
            this.lblCard2Titulo.Font = new System.Drawing.Font("Roboto", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCard2Titulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblCard2Titulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblCard2Titulo.Location = new System.Drawing.Point(15, 15);
            this.lblCard2Titulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCard2Titulo.Name = "lblCard2Titulo";
            this.lblCard2Titulo.Size = new System.Drawing.Size(151, 14);
            this.lblCard2Titulo.TabIndex = 0;
            this.lblCard2Titulo.Text = "HABITACIONES OCUPADAS";
            // 
            // lblCard2Valor
            // 
            this.lblCard2Valor.AutoSize = true;
            this.lblCard2Valor.Depth = 0;
            this.lblCard2Valor.Font = new System.Drawing.Font("Roboto", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCard2Valor.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.lblCard2Valor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.lblCard2Valor.Location = new System.Drawing.Point(15, 45);
            this.lblCard2Valor.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCard2Valor.Name = "lblCard2Valor";
            this.lblCard2Valor.Size = new System.Drawing.Size(28, 58);
            this.lblCard2Valor.TabIndex = 1;
            this.lblCard2Valor.Text = "3";
            // 
            // pnlCard3
            // 
            this.pnlCard3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.pnlCard3.Controls.Add(this.lblCard3Titulo);
            this.pnlCard3.Controls.Add(this.lblCard3Valor);
            this.pnlCard3.Location = new System.Drawing.Point(440, 0);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Size = new System.Drawing.Size(200, 120);
            this.pnlCard3.TabIndex = 2;
            // 
            // lblCard3Titulo
            // 
            this.lblCard3Titulo.AutoSize = true;
            this.lblCard3Titulo.Depth = 0;
            this.lblCard3Titulo.Font = new System.Drawing.Font("Roboto", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCard3Titulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblCard3Titulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblCard3Titulo.Location = new System.Drawing.Point(15, 15);
            this.lblCard3Titulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCard3Titulo.Name = "lblCard3Titulo";
            this.lblCard3Titulo.Size = new System.Drawing.Size(111, 14);
            this.lblCard3Titulo.TabIndex = 0;
            this.lblCard3Titulo.Text = "RESERVAS ACTIVAS";
            // 
            // lblCard3Valor
            // 
            this.lblCard3Valor.AutoSize = true;
            this.lblCard3Valor.Depth = 0;
            this.lblCard3Valor.Font = new System.Drawing.Font("Roboto", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCard3Valor.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.lblCard3Valor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(158)))), ((int)(((byte)(224)))));
            this.lblCard3Valor.Location = new System.Drawing.Point(15, 45);
            this.lblCard3Valor.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCard3Valor.Name = "lblCard3Valor";
            this.lblCard3Valor.Size = new System.Drawing.Size(28, 58);
            this.lblCard3Valor.TabIndex = 1;
            this.lblCard3Valor.Text = "5";
            // 
            // pnlCard4
            // 
            this.pnlCard4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.pnlCard4.Controls.Add(this.lblCard4Titulo);
            this.pnlCard4.Controls.Add(this.lblCard4Valor);
            this.pnlCard4.Location = new System.Drawing.Point(660, 0);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Size = new System.Drawing.Size(200, 120);
            this.pnlCard4.TabIndex = 3;
            // 
            // lblCard4Titulo
            // 
            this.lblCard4Titulo.AutoSize = true;
            this.lblCard4Titulo.Depth = 0;
            this.lblCard4Titulo.Font = new System.Drawing.Font("Roboto", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCard4Titulo.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            this.lblCard4Titulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblCard4Titulo.Location = new System.Drawing.Point(15, 15);
            this.lblCard4Titulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCard4Titulo.Name = "lblCard4Titulo";
            this.lblCard4Titulo.Size = new System.Drawing.Size(94, 14);
            this.lblCard4Titulo.TabIndex = 0;
            this.lblCard4Titulo.Text = "TOTAL CLIENTES";
            // 
            // lblCard4Valor
            // 
            this.lblCard4Valor.AutoSize = true;
            this.lblCard4Valor.Depth = 0;
            this.lblCard4Valor.Font = new System.Drawing.Font("Roboto", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCard4Valor.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.lblCard4Valor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(169)))), ((int)(((byte)(110)))));
            this.lblCard4Valor.Location = new System.Drawing.Point(15, 45);
            this.lblCard4Valor.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCard4Valor.Name = "lblCard4Valor";
            this.lblCard4Valor.Size = new System.Drawing.Size(28, 58);
            this.lblCard4Valor.TabIndex = 1;
            this.lblCard4Valor.Text = "3";
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 700);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "FrmPrincipal";
            this.Text = "UTESA-Hotel";
            this.Load += new System.EventHandler(this.FrmPrincipal_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlLogo.ResumeLayout(false);
            this.pnlLogo.PerformLayout();
            this.pnlUsuario.ResumeLayout(false);
            this.pnlUsuario.PerformLayout();
            this.pnlContenido.ResumeLayout(false);
            this.pnlContenido.PerformLayout();
            this.pnlStats.ResumeLayout(false);
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlLogo;
        private MaterialSkin.Controls.MaterialLabel lblNombreHotel;
        private MaterialSkin.Controls.MaterialLabel lblSubtitulo;
        private System.Windows.Forms.Panel pnlDivider1;
        private MaterialSkin.Controls.MaterialLabel lblSeccion1;
        private MaterialSkin.Controls.MaterialButton btnClientes;
        private MaterialSkin.Controls.MaterialButton btnEmpleados;
        private MaterialSkin.Controls.MaterialButton btnHabitaciones;
        private System.Windows.Forms.Panel pnlDivider2;
        private MaterialSkin.Controls.MaterialLabel lblSeccion2;
        private MaterialSkin.Controls.MaterialButton btnReservas;
        private MaterialSkin.Controls.MaterialButton btnCheckIn;
        private MaterialSkin.Controls.MaterialButton btnCheckOut;
        private System.Windows.Forms.Panel pnlDivider3;
        private MaterialSkin.Controls.MaterialLabel lblSeccion3;
        private MaterialSkin.Controls.MaterialButton btnReportes;
        private System.Windows.Forms.Panel pnlUsuario;
        private MaterialSkin.Controls.MaterialLabel lblUsuario;
        private MaterialSkin.Controls.MaterialLabel lblRol;
        private System.Windows.Forms.Panel pnlContenido;
        private MaterialSkin.Controls.MaterialLabel lblBienvenida;
        private MaterialSkin.Controls.MaterialLabel lblFecha;
        private MaterialSkin.Controls.MaterialLabel lblHora;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Panel pnlCard1;
        private MaterialSkin.Controls.MaterialLabel lblCard1Titulo;
        private MaterialSkin.Controls.MaterialLabel lblCard1Valor;
        private System.Windows.Forms.Panel pnlCard2;
        private MaterialSkin.Controls.MaterialLabel lblCard2Titulo;
        private MaterialSkin.Controls.MaterialLabel lblCard2Valor;
        private System.Windows.Forms.Panel pnlCard3;
        private MaterialSkin.Controls.MaterialLabel lblCard3Titulo;
        private MaterialSkin.Controls.MaterialLabel lblCard3Valor;
        private System.Windows.Forms.Panel pnlCard4;
        private MaterialSkin.Controls.MaterialLabel lblCard4Titulo;
        private MaterialSkin.Controls.MaterialLabel lblCard4Valor;
        private MaterialSkin.Controls.MaterialButton btnInventario;
        private MaterialSkin.Controls.MaterialButton btnVentas;
        private System.Windows.Forms.Panel pnlDivider4;
        private MaterialSkin.Controls.MaterialLabel lblSeccion4;
    }
}