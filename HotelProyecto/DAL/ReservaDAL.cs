using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace HotelProyecto
{
    public class ReservaDAL
    {
        string cn = ConfigurationManager
            .ConnectionStrings["HotelUTESA"].ConnectionString;

        public List<Reserva> ObtenerActivas()
        {
            var lista = new List<Reserva>();
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(@"
        SELECT r.IdReserva, r.IdCliente, r.IdHabitacion, r.IdEmpleado,
               r.FechaEntrada, r.FechaSalida, r.Estado, r.NumHuespedes,
               r.Observaciones, r.FechaReserva, r.RowVersion,
               c.Nombres + ' ' + c.Apellidos AS ClienteNombre,
               c.Cedula AS ClienteCedula,
               h.Numero AS HabNumero,
               t.Nombre AS HabTipo,
               t.PrecioNoche
        FROM Reserva r
        JOIN Cliente c        ON r.IdCliente    = c.IdCliente
        JOIN Habitacion h     ON r.IdHabitacion = h.IdHabitacion
        JOIN TipoHabitacion t ON h.IdTipo       = t.IdTipo
        WHERE r.Estado IN ('Confirmada','CheckIn')
        ORDER BY r.FechaEntrada", con))
            {
                con.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Reserva
                    {
                        IdReserva = Convert.ToInt32(dr["IdReserva"]),
                        IdCliente = Convert.ToInt32(dr["IdCliente"]),
                        ClienteNombre = dr["ClienteNombre"].ToString(),
                        ClienteCedula = dr["ClienteCedula"].ToString(),
                        IdHabitacion = Convert.ToInt32(dr["IdHabitacion"]),
                        HabitacionNumero = dr["HabNumero"].ToString(),
                        HabitacionTipo = dr["HabTipo"].ToString(),
                        PrecioNoche = Convert.ToDecimal(dr["PrecioNoche"]),
                        FechaEntrada = Convert.ToDateTime(dr["FechaEntrada"]),
                        FechaSalida = Convert.ToDateTime(dr["FechaSalida"]),
                        Estado = dr["Estado"].ToString(),
                        NumHuespedes = Convert.ToInt32(dr["NumHuespedes"]),
                        Observaciones = dr["Observaciones"] == DBNull.Value
                                           ? "" : dr["Observaciones"].ToString(),
                        FechaReserva = Convert.ToDateTime(dr["FechaReserva"]),
                        RowVersion = dr["RowVersion"] as byte[]
                    });
                }
            }
            return lista;
        }

        public Reserva BuscarConfirmada(string busqueda)
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(@"
        SELECT r.IdReserva, r.IdCliente, r.IdHabitacion, r.IdEmpleado,
               r.FechaEntrada, r.FechaSalida, r.Estado, r.NumHuespedes,
               r.Observaciones, r.FechaReserva, r.RowVersion,
               c.Nombres + ' ' + c.Apellidos AS ClienteNombre,
               c.Cedula AS ClienteCedula,
               h.Numero AS HabNumero,
               t.Nombre AS HabTipo,
               t.PrecioNoche
        FROM Reserva r
        JOIN Cliente c        ON r.IdCliente    = c.IdCliente
        JOIN Habitacion h     ON r.IdHabitacion = h.IdHabitacion
        JOIN TipoHabitacion t ON h.IdTipo       = t.IdTipo
        WHERE r.Estado = 'Confirmada'
          AND (CAST(r.IdReserva AS NVARCHAR) = @Busqueda
               OR c.Cedula = @Busqueda)", con))
            {
                cmd.Parameters.AddWithValue("@Busqueda", busqueda.Trim());
                con.Open();
                var dr = cmd.ExecuteReader();
                if (dr.Read())
                    return new Reserva
                    {
                        IdReserva = Convert.ToInt32(dr["IdReserva"]),
                        IdCliente = Convert.ToInt32(dr["IdCliente"]),
                        ClienteNombre = dr["ClienteNombre"].ToString(),
                        ClienteCedula = dr["ClienteCedula"].ToString(),
                        IdHabitacion = Convert.ToInt32(dr["IdHabitacion"]),
                        HabitacionNumero = dr["HabNumero"].ToString(),
                        HabitacionTipo = dr["HabTipo"].ToString(),
                        PrecioNoche = Convert.ToDecimal(dr["PrecioNoche"]),
                        FechaEntrada = Convert.ToDateTime(dr["FechaEntrada"]),
                        FechaSalida = Convert.ToDateTime(dr["FechaSalida"]),
                        Estado = dr["Estado"].ToString(),
                        NumHuespedes = Convert.ToInt32(dr["NumHuespedes"]),
                        Observaciones = dr["Observaciones"] == DBNull.Value
                                           ? "" : dr["Observaciones"].ToString(),
                        FechaReserva = Convert.ToDateTime(dr["FechaReserva"]),
                        RowVersion = dr["RowVersion"] as byte[]
                    };
                return null;
            }
        }

        public bool ExisteSolapamiento(int idHabitacion, DateTime entrada, DateTime salida)
        {
            string cadenaConexion = "Data Source=ABEL;Initial Catalog=HotelUTESA;Integrated Security=True;";

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                con.Open();

                string query = @"
            SELECT COUNT(*) 
            FROM Reserva
            WHERE IdHabitacion = @idHabitacion 
            AND (@entrada < FechaSalida AND @salida > FechaEntrada)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@idHabitacion", idHabitacion);
                    cmd.Parameters.AddWithValue("@entrada", entrada);
                    cmd.Parameters.AddWithValue("@salida", salida);

                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        public Reserva BuscarCheckInActivo(string busqueda)
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(@"
        SELECT r.*,
               c.Nombres + ' ' + c.Apellidos AS ClienteNombre,
               c.Cedula AS ClienteCedula,
               h.Numero AS HabNumero,
               t.Nombre AS HabTipo,
               t.PrecioNoche
        FROM Reserva r
        JOIN Cliente c        ON r.IdCliente    = c.IdCliente
        JOIN Habitacion h     ON r.IdHabitacion = h.IdHabitacion
        JOIN TipoHabitacion t ON h.IdTipo       = t.IdTipo
        WHERE r.Estado = 'CheckIn'
          AND (
               h.Numero LIKE '%' + @Busqueda + '%'
            OR c.Nombres LIKE '%' + @Busqueda + '%'
            OR c.Apellidos LIKE '%' + @Busqueda + '%'
            OR CAST(r.IdReserva AS NVARCHAR) = @Busqueda
          )", con))
            {
                cmd.Parameters.AddWithValue("@Busqueda", busqueda.Trim());
                con.Open();
                var dr = cmd.ExecuteReader();
                if (dr.Read())
                    return new Reserva
                    {
                        IdReserva = Convert.ToInt32(dr["IdReserva"]),
                        IdCliente = Convert.ToInt32(dr["IdCliente"]),
                        ClienteNombre = dr["ClienteNombre"].ToString(),
                        ClienteCedula = dr["ClienteCedula"].ToString(),
                        IdHabitacion = Convert.ToInt32(dr["IdHabitacion"]),
                        HabitacionNumero = dr["HabNumero"].ToString(),
                        HabitacionTipo = dr["HabTipo"].ToString(),
                        PrecioNoche = Convert.ToDecimal(dr["PrecioNoche"]),
                        FechaEntrada = Convert.ToDateTime(dr["FechaEntrada"]),
                        FechaSalida = Convert.ToDateTime(dr["FechaSalida"]),
                        Estado = dr["Estado"].ToString(),
                        NumHuespedes = Convert.ToInt32(dr["NumHuespedes"]),
                        Observaciones = dr["Observaciones"] == DBNull.Value
                                           ? "" : dr["Observaciones"].ToString(),
                        FechaReserva = Convert.ToDateTime(dr["FechaReserva"]),
                        RowVersion = dr["RowVersion"] as byte[]
                    };
                return null;
            }
        }
        public int Crear(Reserva r)
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(@"
                INSERT INTO Reserva 
                    (IdCliente, IdHabitacion, IdEmpleado, FechaEntrada,
                     FechaSalida, Estado, NumHuespedes, Observaciones)
                VALUES 
                    (@IdCliente, @IdHabitacion, @IdEmpleado, @Entrada,
                     @Salida, 'Confirmada', @Huespedes, @Obs);
                SELECT SCOPE_IDENTITY();", con))
            {
                cmd.Parameters.AddWithValue("@IdCliente",    r.IdCliente);
                cmd.Parameters.AddWithValue("@IdHabitacion", r.IdHabitacion);
                cmd.Parameters.AddWithValue("@IdEmpleado",   (object)r.IdEmpleado ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Entrada",      r.FechaEntrada.Date);
                cmd.Parameters.AddWithValue("@Salida",       r.FechaSalida.Date);
                cmd.Parameters.AddWithValue("@Huespedes",    r.NumHuespedes);
                cmd.Parameters.AddWithValue("@Obs",          (object)r.Observaciones ?? DBNull.Value);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void Cancelar(int idReserva)
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(
                "UPDATE Reserva SET Estado='Cancelada' WHERE IdReserva=@Id", con))
            {
                cmd.Parameters.AddWithValue("@Id", idReserva);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public string CheckIn(int idReserva, int idEmpleado, byte[] rowVersion)
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand("sp_CheckIn", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdReserva",  idReserva);
                cmd.Parameters.AddWithValue("@IdEmpleado", idEmpleado);
                var p = cmd.Parameters.Add("@RowVersion", SqlDbType.Timestamp);
                p.Value = rowVersion;
                con.Open();
                return cmd.ExecuteScalar()?.ToString() ?? "OK";
            }
        }

        public (string NumFactura, decimal Total) CheckOut(
            int idReserva, int idEmpleado, string metodoPago)
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand("sp_CheckOut", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdReserva",  idReserva);
                cmd.Parameters.AddWithValue("@IdEmpleado", idEmpleado);
                cmd.Parameters.AddWithValue("@MetodoPago", metodoPago);
                con.Open();
                var dr = cmd.ExecuteReader();
                if (dr.Read())
                    return (dr["NumeroFactura"].ToString(),
                            Convert.ToDecimal(dr["TotalFactura"]));
                return (string.Empty, 0);
            }
        }

        Reserva Mapear(SqlDataReader dr) => new Reserva
        {
            IdReserva        = (int)dr["IdReserva"],
            IdCliente        = (int)dr["IdCliente"],
            ClienteNombre    = dr["ClienteNombre"].ToString(),
            ClienteCedula    = dr["ClienteCedula"].ToString(),
            IdHabitacion     = (int)dr["IdHabitacion"],
            HabitacionNumero = dr["HabNumero"].ToString(),
            HabitacionTipo   = dr["HabTipo"].ToString(),
            PrecioNoche      = Convert.ToDecimal(dr["PrecioNoche"]),
            FechaEntrada     = Convert.ToDateTime(dr["FechaEntrada"]),
            FechaSalida      = Convert.ToDateTime(dr["FechaSalida"]),
            Estado           = dr["Estado"].ToString(),
            NumHuespedes     = (int)dr["NumHuespedes"],
            Observaciones    = dr["Observaciones"]?.ToString(),
            FechaReserva     = Convert.ToDateTime(dr["FechaReserva"]),
            RowVersion       = dr["RowVersion"] as byte[]
        };
    }
}
