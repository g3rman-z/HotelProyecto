using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelProyecto.Models
{
    public class Reserva
    {
        public int IdReserva { get; set; }
        public int IdCliente { get; set; }
        public int IdHabitacion { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
        public string Estado { get; set; }
        public int NumHuespedes { get; set; }
        public byte[] RowVersion { get; set; } // Para concurrencia

        // Calculado
        public int NumNoches => (FechaSalida - FechaEntrada).Days;
    }
}
