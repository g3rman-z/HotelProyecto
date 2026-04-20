using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace HotelProyecto
{
    public class ReporteDAL
    {
        string cn = ConfigurationManager
            .ConnectionStrings["HotelUTESA"].ConnectionString;

        public DataTable OcupacionMensual(int anio)
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(
                "SELECT * FROM vw_OcupacionMensual WHERE Anio=@Anio ORDER BY Mes", con))
            {
                cmd.Parameters.AddWithValue("@Anio", anio);
                con.Open();
                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public DataTable IngresosPorTipo()
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(
                "SELECT * FROM vw_IngresosPorTipo", con))
            {
                con.Open();
                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public DataTable TopClientes(int top = 10)
        {
            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand(
                $"SELECT TOP {top} * FROM vw_TopClientes", con))
            {
                con.Open();
                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }
    }
}
