using System;
using System.Data.SqlClient;

namespace HotelProyecto
{
    public class ReservaService
    {
        ReservaDAL dal = new ReservaDAL();

        public (bool Exito, string Mensaje) RealizarCheckIn(
            int idReserva, int idEmpleado, byte[] rowVersion)
        {
            try
            {
                string resultado = dal.CheckIn(idReserva, idEmpleado, rowVersion);
                return (true, "CheckIn realizado correctamente.");
            }
            catch (SqlException ex)
            {
                return (false, "Conflicto de concurrencia: " + ex.Message);
            }
            catch (Exception ex)
            {
                return (false, "Error: " + ex.Message);
            }
        }

        public (bool Exito, string Mensaje, decimal Total) RealizarCheckOut(
            int idReserva, int idEmpleado, string metodoPago)
        {
            try
            {
                var (numFactura, total) = dal.CheckOut(idReserva, idEmpleado, metodoPago);
                return (true, $"CheckOut completado. Factura: {numFactura}", total);
            }
            catch (Exception ex)
            {
                return (false, "Error: " + ex.Message, 0);
            }
        }
    }
}
