using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Configuration;

namespace HotelProyecto
{
    public class ClienteDAL
    {
        string cn = ConfigurationManager
            .ConnectionStrings["HotelUTESA"].ConnectionString;

        public List<Cliente> ObtenerTodos()
        {
            var lista = new List<Cliente>();
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(
                "SELECT * FROM Cliente WHERE Activo=1 ORDER BY Apellidos, Nombres", con))
            {
                con.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                    lista.Add(Mapear(dr));
            }
            return lista;
        }

        public Cliente BuscarPorCedula(string cedula)
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(
                "SELECT * FROM Cliente WHERE Cedula=@Cedula AND Activo=1", con))
            {
                cmd.Parameters.AddWithValue("@Cedula", cedula);
                con.Open();
                var dr = cmd.ExecuteReader();
                return dr.Read() ? Mapear(dr) : null;
            }
        }

        public void Guardar(Cliente c)
        {
            using (var con = new SqlConnection(cn))
            {
                string sql = c.Id == 0
                    ? @"INSERT INTO Cliente 
                        (Cedula,Nombres,Apellidos,Email,Telefono,Nacionalidad)
                        VALUES (@Cedula,@Nombres,@Apellidos,@Email,@Telefono,@Nacion)"
                    : @"UPDATE Cliente SET
                        Cedula=@Cedula, Nombres=@Nombres, Apellidos=@Apellidos,
                        Email=@Email, Telefono=@Telefono, Nacionalidad=@Nacion
                        WHERE IdCliente=@Id";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Cedula",   c.Cedula);
                    cmd.Parameters.AddWithValue("@Nombres",  c.Nombres);
                    cmd.Parameters.AddWithValue("@Apellidos",c.Apellidos);
                    cmd.Parameters.AddWithValue("@Email",    (object)c.Email    ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Telefono", (object)c.Telefono ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Nacion",   (object)c.Nacionalidad ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Id",       c.Id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(
                "UPDATE Cliente SET Activo=0 WHERE IdCliente=@Id", con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        Cliente Mapear(SqlDataReader dr) => new Cliente
        {
            Id           = (int)dr["IdCliente"],
            Cedula       = dr["Cedula"].ToString(),
            Nombres      = dr["Nombres"].ToString(),
            Apellidos    = dr["Apellidos"].ToString(),
            Email        = dr["Email"]?.ToString(),
            Telefono     = dr["Telefono"]?.ToString(),
            Nacionalidad = dr["Nacionalidad"]?.ToString(),
            Activo       = Convert.ToBoolean(dr["Activo"])
        };
    }
}
