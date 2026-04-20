using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace HotelProyecto
{
    public class UsuarioSesion
    {
        public int IdUsuario { get; set; }
        public string NombreCompleto { get; set; }
        public string Rol { get; set; }
        public static UsuarioSesion Actual { get; set; }
    }

    public class UsuarioDAL
    {
        string cn = ConfigurationManager
            .ConnectionStrings["HotelUTESA"].ConnectionString;

        public UsuarioSesion Login(string usuario, string password)
        {
            string hash = HashSHA256(password);

            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand("sp_Login", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Usuario", usuario.Trim());
                cmd.Parameters.AddWithValue("@Password", hash);
                con.Open();
                var dr = cmd.ExecuteReader();
                if (dr.Read() && Convert.ToInt32(dr["Exito"]) == 1)
                {
                    return new UsuarioSesion
                    {
                        IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                        NombreCompleto = dr["NombreCompleto"].ToString(),
                        Rol = dr["Rol"].ToString()
                    };
                }
                return null;
            }
        }

        public static string HashSHA256(string texto)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                var sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}