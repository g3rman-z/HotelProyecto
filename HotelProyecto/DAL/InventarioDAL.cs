using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;

namespace HotelProyecto
{
    // ══════════════════════════════════════════════
    // MODELOS
    // ══════════════════════════════════════════════

    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; } = true;
        public override string ToString() => Nombre;
    }

    public class Producto
    {
        public int IdProducto { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int IdCategoria { get; set; }
        public string CategoriaNombre { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public string Unidad { get; set; }
        public bool Activo { get; set; } = true;

        // Propiedades calculadas
        public bool BajoStock => StockActual <= StockMinimo;
        public string EstadoStock => BajoStock ? "⚠ Bajo Stock" : "OK";
        public override string ToString() => $"{Codigo} — {Nombre}";
    }

    public class ItemCarrito
    {
        public int IdProducto { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }

    public class FacturaVenta
    {
        public int IdFacturaVenta { get; set; }
        public string NumeroFactura { get; set; }
        public DateTime FechaEmision { get; set; }
        public decimal Subtotal { get; set; }
        public decimal ITBIS { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; }
    }

    // ══════════════════════════════════════════════
    // DAL — INVENTARIO
    // ══════════════════════════════════════════════

    public class InventarioDAL
    {
        string cn = ConfigurationManager
            .ConnectionStrings["HotelUTESA"].ConnectionString;

        // ── CATEGORIAS ────────────────────────────
        public List<Categoria> ObtenerCategorias()
        {
            var lista = new List<Categoria>();
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(
                "SELECT * FROM Categoria WHERE Activo=1 ORDER BY Nombre", con))
            {
                con.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                    lista.Add(new Categoria
                    {
                        IdCategoria = (int)dr["IdCategoria"],
                        Nombre = dr["Nombre"].ToString()
                    });
            }
            return lista;
        }

        // ── PRODUCTOS ─────────────────────────────
        public List<Producto> ObtenerTodos()
        {
            var lista = new List<Producto>();
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(@"
                SELECT p.*, c.Nombre AS CategoriaNombre
                FROM Producto p
                JOIN Categoria c ON p.IdCategoria = c.IdCategoria
                WHERE p.Activo = 1
                ORDER BY p.Nombre", con))
            {
                con.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                    lista.Add(Mapear(dr));
            }
            return lista;
        }

        public List<Producto> BuscarProductos(string texto)
        {
            var lista = new List<Producto>();
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(@"
                SELECT p.*, c.Nombre AS CategoriaNombre
                FROM Producto p
                JOIN Categoria c ON p.IdCategoria = c.IdCategoria
                WHERE p.Activo = 1
                  AND (p.Nombre LIKE @Texto OR p.Codigo LIKE @Texto)
                ORDER BY p.Nombre", con))
            {
                cmd.Parameters.AddWithValue("@Texto", "%" + texto + "%");
                con.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                    lista.Add(Mapear(dr));
            }
            return lista;
        }

        public DataTable ObtenerBajoStock()
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(
                "SELECT * FROM vw_ProductosBajoStock ORDER BY Diferencia", con))
            {
                con.Open();
                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public DataTable ObtenerVentasDiarias()
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(
                "SELECT * FROM vw_VentasDiarias ORDER BY Fecha DESC", con))
            {
                con.Open();
                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public void Guardar(Producto p)
        {
            using (var con = new SqlConnection(cn))
            {
                string sql = p.IdProducto == 0
                    ? @"INSERT INTO Producto 
                        (Codigo,Nombre,Descripcion,IdCategoria,PrecioCompra,
                         PrecioVenta,StockActual,StockMinimo,Unidad)
                        VALUES
                        (@Codigo,@Nombre,@Desc,@IdCat,@PCompra,
                         @PVenta,@Stock,@StockMin,@Unidad)"
                    : @"UPDATE Producto SET
                        Codigo=@Codigo, Nombre=@Nombre, Descripcion=@Desc,
                        IdCategoria=@IdCat, PrecioCompra=@PCompra,
                        PrecioVenta=@PVenta, StockActual=@Stock,
                        StockMinimo=@StockMin, Unidad=@Unidad
                        WHERE IdProducto=@Id";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Codigo", p.Codigo);
                    cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                    cmd.Parameters.AddWithValue("@Desc", (object)p.Descripcion ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdCat", p.IdCategoria);
                    cmd.Parameters.AddWithValue("@PCompra", p.PrecioCompra);
                    cmd.Parameters.AddWithValue("@PVenta", p.PrecioVenta);
                    cmd.Parameters.AddWithValue("@Stock", p.StockActual);
                    cmd.Parameters.AddWithValue("@StockMin", p.StockMinimo);
                    cmd.Parameters.AddWithValue("@Unidad", p.Unidad);
                    cmd.Parameters.AddWithValue("@Id", p.IdProducto);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(
                "UPDATE Producto SET Activo=0 WHERE IdProducto=@Id", con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ── FACTURACIÓN ───────────────────────────
        public (string NumFactura, decimal Total) ProcesarVenta(
            List<ItemCarrito> items, int idUsuario, string observaciones = "")
        {
            // Construir JSON para el SP
            var sb = new StringBuilder("[");
            for (int i = 0; i < items.Count; i++)
            {
                sb.Append($"{{\"IdProducto\":{items[i].IdProducto},\"Cantidad\":{items[i].Cantidad}}}");
                if (i < items.Count - 1) sb.Append(",");
            }
            sb.Append("]");

            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand("sp_ProcesarVenta", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                cmd.Parameters.AddWithValue("@Items", sb.ToString());
                cmd.Parameters.AddWithValue("@Observaciones", (object)observaciones ?? DBNull.Value);
                con.Open();
                var dr = cmd.ExecuteReader();
                if (dr.Read())
                    return (dr["NumeroFactura"].ToString(),
                            Convert.ToDecimal(dr["Total"]));
                return ("", 0);
            }
        }

        public DataTable ObtenerFacturas()
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(@"
                SELECT f.NumeroFactura, f.FechaEmision,
                       f.Subtotal, f.ITBIS, f.Total, f.Estado
                FROM FacturaVenta f
                ORDER BY f.FechaEmision DESC", con))
            {
                con.Open();
                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        Producto Mapear(SqlDataReader dr) => new Producto
        {
            IdProducto = (int)dr["IdProducto"],
            Codigo = dr["Codigo"].ToString(),
            Nombre = dr["Nombre"].ToString(),
            Descripcion = dr["Descripcion"]?.ToString(),
            IdCategoria = (int)dr["IdCategoria"],
            CategoriaNombre = dr["CategoriaNombre"].ToString(),
            PrecioCompra = Convert.ToDecimal(dr["PrecioCompra"]),
            PrecioVenta = Convert.ToDecimal(dr["PrecioVenta"]),
            StockActual = (int)dr["StockActual"],
            StockMinimo = (int)dr["StockMinimo"],
            Unidad = dr["Unidad"].ToString(),
            Activo = Convert.ToBoolean(dr["Activo"])
        };
    }
}