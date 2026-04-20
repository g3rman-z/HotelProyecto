using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Configuration;

namespace HotelProyecto
{
    public class HabitacionDAL
    {
        string cn = ConfigurationManager
            .ConnectionStrings["HotelUTESA"].ConnectionString;

        public List<Habitacion> ObtenerTodas()
        {
            var lista = new List<Habitacion>();
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(@"
                SELECT h.*, t.Nombre AS TipoNombre, t.PrecioNoche
                FROM Habitacion h
                JOIN TipoHabitacion t ON h.IdTipo = t.IdTipo
                ORDER BY h.Piso, h.Numero", con))
            {
                con.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                    lista.Add(Mapear(dr));
            }
            return lista;
        }

        public List<Habitacion> ObtenerDisponibles()
        {
            var lista = new List<Habitacion>();
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(@"
                SELECT h.*, t.Nombre AS TipoNombre, t.PrecioNoche
                FROM Habitacion h
                JOIN TipoHabitacion t ON h.IdTipo = t.IdTipo
                WHERE h.Estado = 'Disponible'
                ORDER BY h.Piso, h.Numero", con))
            {
                con.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                    lista.Add(Mapear(dr));
            }
            return lista;
        }

        public void CambiarEstado(int idHabitacion, string nuevoEstado)
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(
                "UPDATE Habitacion SET Estado=@Estado WHERE IdHabitacion=@Id", con))
            {
                cmd.Parameters.AddWithValue("@Estado", nuevoEstado);
                cmd.Parameters.AddWithValue("@Id",     idHabitacion);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        Habitacion Mapear(SqlDataReader dr) => new Habitacion
        {
            IdHabitacion = (int)dr["IdHabitacion"],
            Numero       = dr["Numero"].ToString(),
            Piso         = (int)dr["Piso"],
            IdTipo       = (int)dr["IdTipo"],
            TipoNombre   = dr["TipoNombre"].ToString(),
            PrecioNoche  = Convert.ToDecimal(dr["PrecioNoche"]),
            Estado       = dr["Estado"].ToString()
        };
    }
}
