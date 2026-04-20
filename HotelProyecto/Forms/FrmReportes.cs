using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace HotelProyecto
{
    public partial class FrmReportes : MaterialForm
    {
        ReporteDAL dalRep = new ReporteDAL();
        InventarioDAL dalInv = new InventarioDAL();

        public FrmReportes()
        {
            InitializeComponent();
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            ConfigurarGrid(dgvTopClientes);
            dtpDesde.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dtpHasta.Value = DateTime.Now;
            CargarTopClientes();
        }

        void CargarTopClientes()
        {
            try
            {
                var dt = dalRep.TopClientes(20);
                dgvTopClientes.DataSource = null;
                dgvTopClientes.Columns.Clear();
                dgvTopClientes.AutoGenerateColumns = false;

                dgvTopClientes.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "NombreCompleto", HeaderText = "Cliente", FillWeight = 200 });
                dgvTopClientes.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "Email", HeaderText = "Email", FillWeight = 160 });
                dgvTopClientes.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "TotalEstancias", HeaderText = "Estancias", Width = 80 });
                dgvTopClientes.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "TotalGastado", HeaderText = "Total Gastado RD$", Width = 130 });
                dgvTopClientes.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "UltimaVisita", HeaderText = "Última Visita", Width = 100 });

                foreach (DataGridViewColumn col in dgvTopClientes.Columns)
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                dgvTopClientes.DataSource = dt;
                lblTotalRep.Text = dt.Rows.Count > 0
                    ? $"{dt.Rows.Count} clientes"
                    : "Sin datos aún";

                // Colorear top 3
                for (int i = 0; i < dgvTopClientes.Rows.Count && i < 3; i++)
                {
                    Color color = i == 0 ? Color.FromArgb(201, 169, 110)
                                : i == 1 ? Color.FromArgb(180, 180, 180)
                                         : Color.FromArgb(180, 120, 80);
                    dgvTopClientes.Rows[i].DefaultCellStyle.ForeColor = color;
                    dgvTopClientes.Rows[i].DefaultCellStyle.Font =
                        new Font("Segoe UI", 9.5f, FontStyle.Bold);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        void ConfigurarGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.FromArgb(22, 22, 22);
            dgv.ForeColor = Color.White;
            dgv.GridColor = Color.FromArgb(40, 40, 40);
            dgv.BorderStyle = BorderStyle.None;
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(28, 28, 28);
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 90, 130);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.Padding = new Padding(5, 8, 5, 8);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 18, 18);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(150, 150, 150);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 40;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 44;
            dgv.AllowUserToAddRows = false;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            CargarTopClientes();
            GenerarPDF();
        }

        void GenerarPDF()
        {
            try
            {
                string escritorio = Environment.GetFolderPath(
                    Environment.SpecialFolder.Desktop);
                string carpeta = Path.Combine(escritorio, "PALEDOHReportes");
                Directory.CreateDirectory(carpeta);

                string fechaStr = DateTime.Now.ToString("yyyy-MM-dd_HHmmss");
                string pdfPath = Path.Combine(carpeta,
                    $"Reporte_TopClientes_{fechaStr}.pdf");

                string script = GenerarScriptPython(pdfPath);
                string scriptPath = Path.Combine(
                    Path.GetTempPath(), "gen_reporte.py");
                File.WriteAllText(scriptPath, script);

                var psi = new ProcessStartInfo
                {
                    FileName = "python",
                    Arguments = $"\"{scriptPath}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                var proc = Process.Start(psi);
                string err = proc.StandardError.ReadToEnd();
                proc.WaitForExit();

                if (proc.ExitCode != 0)
                {
                    psi.FileName = "python3";
                    proc = Process.Start(psi);
                    err = proc.StandardError.ReadToEnd();
                    proc.WaitForExit();
                }

                if (File.Exists(pdfPath))
                {
                    var result = MessageBox.Show(
                    $"PDF guardado en:\n{pdfPath}\n\n¿Deseas abrirlo?",
                    "Reporte Generado",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information
 );

                    if (result == DialogResult.Yes)
                    {
                        Process.Start(pdfPath);
                    }
                }
                else
                {
                    MessageBox.Show(
                        "No se pudo generar el PDF.\n" +
                        "Asegúrate de tener Python instalado con reportlab.\n\n" +
                        "Instala con: pip install reportlab",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generando PDF: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        string GenerarScriptPython(string pdfPath)
        {
            var dt = dalRep.TopClientes(20);
            var dtVentas = dalInv.ObtenerVentasDiarias();
            var dtStock = dalInv.ObtenerBajoStock();

            string filasClientes = "";
            int rank = 1;
            foreach (DataRow row in dt.Rows)
            {
                string medal = rank == 1 ? "🥇" : rank == 2 ? "🥈" : rank == 3 ? "🥉" : $"#{rank}";
                string nombre = row["NombreCompleto"]?.ToString()?.Replace("'", "\\'") ?? "";
                string estancias = row["TotalEstancias"]?.ToString() ?? "0";
                string gasto = "RD$ " + Convert.ToDecimal(row["TotalGastado"]).ToString("N2");
                string visita = row["UltimaVisita"] != DBNull.Value
                    ? Convert.ToDateTime(row["UltimaVisita"]).ToString("dd/MM/yyyy") : "—";
                filasClientes += $"        ['{medal}', '{nombre}', '{estancias}', '{gasto}', '{visita}'],\n";
                rank++;
            }
            if (string.IsNullOrEmpty(filasClientes))
                filasClientes = "        ['—', 'Sin datos disponibles', '—', '—', '—'],\n";

            string filasBajoStock = "";
            foreach (DataRow row in dtStock.Rows)
            {
                string cod = row["Codigo"]?.ToString()?.Replace("'", "\\'") ?? "";
                string nombre = row["Nombre"]?.ToString()?.Replace("'", "\\'") ?? "";
                string cat = row["Categoria"]?.ToString()?.Replace("'", "\\'") ?? "";
                string actual = row["StockActual"]?.ToString() ?? "0";
                string minimo = row["StockMinimo"]?.ToString() ?? "0";
                filasBajoStock += $"        ['{cod}', '{nombre}', '{cat}', '{actual}', '{minimo}'],\n";
            }
            if (string.IsNullOrEmpty(filasBajoStock))
                filasBajoStock = "        ['—', 'Todos los productos tienen stock suficiente', '—', '—', '—'],\n";

            string filasVentas = "";
            int maxVentas = 0;
            foreach (DataRow row in dtVentas.Rows)
            {
                if (maxVentas++ >= 7) break;
                string fecha = row["Fecha"] != DBNull.Value
                    ? Convert.ToDateTime(row["Fecha"]).ToString("dd/MM/yyyy") : "—";
                string facturas = row["TotalFacturas"]?.ToString() ?? "0";
                string total = "RD$ " + Convert.ToDecimal(row["TotalVentas"]).ToString("N2");
                filasVentas += $"        ['{fecha}', '{facturas}', '{total}'],\n";
            }
            if (string.IsNullOrEmpty(filasVentas))
                filasVentas = "        ['—', '—', 'Sin ventas registradas'],\n";

            string fecha_reporte = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            string pdfPathEscaped = pdfPath.Replace("\\", "\\\\");

            return $@"
# -*- coding: utf-8 -*-
from reportlab.lib.pagesizes import letter
from reportlab.lib import colors
from reportlab.lib.units import inch
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, HRFlowable
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib.enums import TA_CENTER, TA_LEFT, TA_RIGHT

# ── PALETA DE COLORES MODERNA ──
PRIMARY = colors.HexColor('#1E293B')      # Azul Pizarra oscuro (Texto principal)
SECONDARY = colors.HexColor('#64748B')    # Gris Pizarra (Textos secundarios)
DORADO = colors.HexColor('#D97706')       # Ámbar
BG_HEADER = colors.HexColor('#F8FAFC')    # Gris muy claro para cabeceras
BG_ALT = colors.HexColor('#F1F5F9')       # Fondo alterno filas
LINE_COLOR = colors.HexColor('#E2E8F0')   # Color de líneas tenues
BLANCO = colors.white

ROJO_FUERTE = colors.HexColor('#DC2626')
ROJO_CLARO = colors.HexColor('#FEF2F2')
VERDE_FUERTE = colors.HexColor('#059669')
VERDE_CLARO = colors.HexColor('#ECFDF5')

pdf_path = '{pdfPathEscaped}'
doc = SimpleDocTemplate(pdf_path, pagesize=letter,
    leftMargin=0.6*inch, rightMargin=0.6*inch,
    topMargin=0.5*inch, bottomMargin=0.5*inch)

styles = getSampleStyleSheet()
story = []

# ── ESTILOS DE TEXTO ─────────────────────────
titulo_style = ParagraphStyle('titulo',
    fontName='Helvetica-Bold', fontSize=22,
    textColor=PRIMARY, alignment=TA_LEFT, spaceAfter=2)

sub_titulo_style = ParagraphStyle('sub_titulo',
    fontName='Helvetica', fontSize=11,
    textColor=SECONDARY, alignment=TA_LEFT)

fecha_style = ParagraphStyle('fecha',
    fontName='Helvetica', fontSize=9,
    textColor=SECONDARY, alignment=TA_RIGHT)

seccion_style = ParagraphStyle('seccion',
    fontName='Helvetica-Bold', fontSize=14,
    textColor=PRIMARY, spaceAfter=10, spaceBefore=20)

# ── HEADER LIMPIO ────────────────────────────
header_data = [
    [Paragraph('<b>PALEDOH</b>', titulo_style), Paragraph(f'Reporte generado:<br/><b>{fecha_reporte}</b>', fecha_style)],
    [Paragraph('Sistema de Gestión Hotelera', sub_titulo_style), '']
]
header_tbl = Table(header_data, colWidths=[4.5*inch, 2.8*inch])
header_tbl.setStyle(TableStyle([
    ('VALIGN', (0,0), (-1,-1), 'TOP'),
    ('ALIGN', (1,0), (1,-1), 'RIGHT'),
    ('BOTTOMPADDING', (0,0), (-1,-1), 0),
]))
story.append(header_tbl)
story.append(Spacer(1, 10))
story.append(HRFlowable(width='100%', thickness=1.5, color=PRIMARY, spaceAfter=15))

# ── SECCIÓN 1: Top Clientes ─────────────────
story.append(Paragraph('Top Clientes por Gasto', seccion_style))

clientes_data = [['Rango', 'Cliente', 'Estancias', 'Total Gastado', 'Última Visita']]
clientes_data += [
{filasClientes}]

clientes_tbl = Table(clientes_data, colWidths=[0.8*inch, 2.7*inch, 0.9*inch, 1.5*inch, 1.4*inch])
clientes_tbl.setStyle(TableStyle([
    ('BACKGROUND', (0,0), (-1,0), BG_HEADER),
    ('TEXTCOLOR', (0,0), (-1,0), PRIMARY),
    ('FONTNAME', (0,0), (-1,0), 'Helvetica-Bold'),
    ('FONTSIZE', (0,0), (-1,0), 9),
    ('BOTTOMPADDING', (0,0), (-1,-1), 8),
    ('TOPPADDING', (0,0), (-1,-1), 8),
    ('LINEBELOW', (0,0), (-1,0), 1.5, PRIMARY), 
    
    ('FONTNAME', (0,1), (-1,-1), 'Helvetica'),
    ('FONTSIZE', (0,1), (-1,-1), 9),
    ('ALIGN', (0,0), (-1,-1), 'CENTER'),
    ('ALIGN', (1,1), (1,-1), 'LEFT'), 
    ('TEXTCOLOR', (0,1), (-1,-1), PRIMARY),
    ('ROWBACKGROUNDS', (0,1), (-1,-1), [BLANCO, BG_ALT]),
    ('LINEBELOW', (0,1), (-1,-1), 0.5, LINE_COLOR),
    
    ('FONTNAME', (3,1), (3,-1), 'Helvetica-Bold'),
    ('TEXTCOLOR', (3,1), (3,-1), DORADO),
]))
story.append(clientes_tbl)
story.append(Spacer(1, 10))

# ── SECCIÓN 2: Bajo Stock ───────────────────
story.append(Paragraph('Productos con Bajo Stock', seccion_style))

stock_data = [['Código', 'Producto', 'Categoría', 'Stock Actual', 'Mínimo']]
stock_data += [
{filasBajoStock}]

stock_tbl = Table(stock_data, colWidths=[1.0*inch, 2.8*inch, 1.3*inch, 1.2*inch, 1.0*inch])
stock_tbl.setStyle(TableStyle([
    ('BACKGROUND', (0,0), (-1,0), ROJO_CLARO),
    ('TEXTCOLOR', (0,0), (-1,0), ROJO_FUERTE),
    ('FONTNAME', (0,0), (-1,0), 'Helvetica-Bold'),
    ('FONTSIZE', (0,0), (-1,0), 9),
    ('LINEBELOW', (0,0), (-1,0), 1.5, ROJO_FUERTE),
    
    ('FONTNAME', (0,1), (-1,-1), 'Helvetica'),
    ('FONTSIZE', (0,1), (-1,-1), 9),
    ('ALIGN', (0,0), (-1,-1), 'CENTER'),
    ('ALIGN', (1,1), (2,-1), 'LEFT'),
    ('ROWBACKGROUNDS', (0,1), (-1,-1), [BLANCO, BG_ALT]),
    ('TOPPADDING', (0,0), (-1,-1), 8),
    ('BOTTOMPADDING', (0,0), (-1,-1), 8),
    ('LINEBELOW', (0,1), (-1,-1), 0.5, LINE_COLOR),
    
    ('TEXTCOLOR', (3,1), (3,-1), ROJO_FUERTE),
    ('FONTNAME', (3,1), (3,-1), 'Helvetica-Bold'),
]))
story.append(stock_tbl)
story.append(Spacer(1, 10))

# ── SECCIÓN 3: Ventas Diarias ───────────────
story.append(Paragraph('Historial de Ventas Diarias (Últimos 7 días)', seccion_style))

ventas_data = [['Fecha', 'Facturas Emitidas', 'Total Vendido']]
ventas_data += [
{filasVentas}]

ventas_tbl = Table(ventas_data, colWidths=[2.5*inch, 1.8*inch, 3.0*inch])
ventas_tbl.setStyle(TableStyle([
    ('BACKGROUND', (0,0), (-1,0), VERDE_CLARO),
    ('TEXTCOLOR', (0,0), (-1,0), VERDE_FUERTE),
    ('FONTNAME', (0,0), (-1,0), 'Helvetica-Bold'),
    ('FONTSIZE', (0,0), (-1,0), 9),
    ('LINEBELOW', (0,0), (-1,0), 1.5, VERDE_FUERTE),
    
    ('FONTNAME', (0,1), (-1,-1), 'Helvetica'),
    ('FONTSIZE', (0,1), (-1,-1), 9),
    ('ALIGN', (0,0), (-1,-1), 'CENTER'),
    ('ROWBACKGROUNDS', (0,1), (-1,-1), [BLANCO, BG_ALT]),
    ('TOPPADDING', (0,0), (-1,-1), 8),
    ('BOTTOMPADDING', (0,0), (-1,-1), 8),
    ('LINEBELOW', (0,1), (-1,-1), 0.5, LINE_COLOR),
    
    ('TEXTCOLOR', (2,1), (2,-1), VERDE_FUERTE),
    ('FONTNAME', (2,1), (2,-1), 'Helvetica-Bold'),
]))
story.append(ventas_tbl)
story.append(Spacer(1, 30))

# ── FOOTER LIMPISIMO ────────────────────────
story.append(HRFlowable(width='100%', thickness=0.5, color=SECONDARY, spaceAfter=10))
story.append(Paragraph('PALEDOH | INF-173-006 Lab. de Programacion III', ParagraphStyle(
    'footer', fontName='Helvetica', fontSize=8, textColor=SECONDARY, alignment=TA_CENTER)))

doc.build(story)
print('PDF generado:', pdf_path)
";
        }
    }
}