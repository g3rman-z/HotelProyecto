using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelProyecto.Models
{
    public abstract class Persona
    {
        public int Id { get; set; }
        public string Cedula { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }

        // Propiedad calculada — no va en la BD
        public string NombreCompleto => $"{Nombres} {Apellidos}";
    }

}
