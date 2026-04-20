using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Configuration;

namespace HotelProyecto
{
    public class EmpleadoDAL
    {
        string cn = ConfigurationManager
            .ConnectionStrings["HotelUTESA"].ConnectionString;

        public List<Empleado> ObtenerTodos()
        {
            var lista = new List<Empleado>();
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(
                "SELECT * FROM Empleado WHERE Activo=1 ORDER BY Apellidos", con))
            {
                con.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                    lista.Add(Mapear(dr));
            }
            return lista;
        }

        public void Guardar(Empleado e)
        {
            using (var con = new SqlConnection(cn))
            {
                string sql = e.Id == 0
                    ? @"INSERT INTO Empleado 
                        (Cedula,Nombres,Apellidos,Email,Telefono,Cargo,Turno,Salario,FechaIngreso)
                        VALUES
                        (@Cedula,@Nombres,@Apellidos,@Email,@Telefono,@Cargo,@Turno,@Salario,@Fecha)"
                    : @"UPDATE Empleado SET
                        Cedula=@Cedula, Nombres=@Nombres, Apellidos=@Apellidos,
                        Email=@Email, Telefono=@Telefono, Cargo=@Cargo,
                        Turno=@Turno, Salario=@Salario, FechaIngreso=@Fecha
                        WHERE IdEmpleado=@Id";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Cedula",   e.Cedula);
                    cmd.Parameters.AddWithValue("@Nombres",  e.Nombres);
                    cmd.Parameters.AddWithValue("@Apellidos",e.Apellidos);
                    cmd.Parameters.AddWithValue("@Email",    (object)e.Email    ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Telefono", (object)e.Telefono ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Cargo",    e.Cargo);
                    cmd.Parameters.AddWithValue("@Turno",    e.Turno);
                    cmd.Parameters.AddWithValue("@Salario",  e.Salario);
                    cmd.Parameters.AddWithValue("@Fecha",    e.FechaIngreso);
                    cmd.Parameters.AddWithValue("@Id",       e.Id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(
                "UPDATE Empleado SET Activo=0 WHERE IdEmpleado=@Id", con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        Empleado Mapear(SqlDataReader dr) => new Empleado
        {
            Id           = (int)dr["IdEmpleado"],
            Cedula       = dr["Cedula"].ToString(),
            Nombres      = dr["Nombres"].ToString(),
            Apellidos    = dr["Apellidos"].ToString(),
            Email        = dr["Email"]?.ToString(),
            Telefono     = dr["Telefono"]?.ToString(),
            Cargo        = dr["Cargo"].ToString(),
            Turno        = dr["Turno"].ToString(),
            Salario      = Convert.ToDecimal(dr["Salario"]),
            FechaIngreso = Convert.ToDateTime(dr["FechaIngreso"])
        };
    }
}
