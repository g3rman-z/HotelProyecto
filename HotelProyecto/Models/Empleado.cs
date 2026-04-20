using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelProyecto.Models
{
    public class Empleado : Persona
    {
        public string Cargo { get; set; }
        public string Turno { get; set; }
        public decimal Salario { get; set; }
        public DateTime FechaIngreso { get; set; }
    }

}
