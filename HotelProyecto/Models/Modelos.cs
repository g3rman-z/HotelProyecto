using System;

namespace HotelProyecto
{
    // ══════════════════════════════════════════════
    // CLASE BASE
    // ══════════════════════════════════════════════
    public abstract class Persona
    {
        public int    Id       { get; set; }
        public string Cedula   { get; set; }
        public string Nombres  { get; set; }
        public string Apellidos{ get; set; }
        public string Email    { get; set; }
        public string Telefono { get; set; }
        public bool   Activo   { get; set; } = true;
        public string NombreCompleto => $"{Nombres} {Apellidos}";
    }

    // ══════════════════════════════════════════════
    // CLIENTE
    // ══════════════════════════════════════════════
    public class Cliente : Persona
    {
        public string    Nacionalidad    { get; set; }
        public string    Direccion       { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public DateTime  FechaRegistro   { get; set; } = DateTime.Now;
    }

    // ══════════════════════════════════════════════
    // EMPLEADO
    // ══════════════════════════════════════════════
    public class Empleado : Persona
    {
        public string   Cargo        { get; set; }
        public string   Turno        { get; set; }
        public decimal  Salario      { get; set; }
        public DateTime FechaIngreso { get; set; }
    }

    // ══════════════════════════════════════════════
    // TIPO HABITACION
    // ══════════════════════════════════════════════
    public class TipoHabitacion
    {
        public int     IdTipo      { get; set; }
        public string  Nombre      { get; set; }
        public decimal PrecioNoche { get; set; }
        public int     Capacidad   { get; set; }
    }

    // ══════════════════════════════════════════════
    // HABITACION
    // ══════════════════════════════════════════════
    public class Habitacion
    {
        public int     IdHabitacion { get; set; }
        public string  Numero       { get; set; }
        public int     Piso         { get; set; }
        public int     IdTipo       { get; set; }
        public string  TipoNombre   { get; set; }
        public decimal PrecioNoche  { get; set; }
        public string  Estado       { get; set; }
        public string  Descripcion  { get; set; }
        public bool    EstaDisponible => Estado == "Disponible";
        public override string ToString() => $"{Numero} — {TipoNombre} (RD$ {PrecioNoche:N2}/noche)";
    }

    // ══════════════════════════════════════════════
    // RESERVA
    // ══════════════════════════════════════════════
    public class Reserva
    {
        public int      IdReserva        { get; set; }
        public int      IdCliente        { get; set; }
        public string   ClienteNombre    { get; set; }
        public string   ClienteCedula    { get; set; }
        public int      IdHabitacion     { get; set; }
        public string   HabitacionNumero { get; set; }
        public string   HabitacionTipo   { get; set; }
        public decimal  PrecioNoche      { get; set; }
        public int?     IdEmpleado       { get; set; }
        public DateTime FechaEntrada     { get; set; }
        public DateTime FechaSalida      { get; set; }
        public string   Estado           { get; set; }
        public int      NumHuespedes     { get; set; } = 1;
        public string   Observaciones    { get; set; }
        public DateTime FechaReserva     { get; set; } = DateTime.Now;
        public byte[]   RowVersion       { get; set; }
        public int      NumNoches        => (FechaSalida - FechaEntrada).Days;
        public decimal  SubtotalHab      => NumNoches * PrecioNoche;
    }

    // ══════════════════════════════════════════════
    // SERVICIO
    // ══════════════════════════════════════════════
    public class Servicio
    {
        public int     IdServicio  { get; set; }
        public string  Nombre      { get; set; }
        public decimal Precio      { get; set; }
        public string  Descripcion { get; set; }
        public bool    Activo      { get; set; } = true;
    }

    // ══════════════════════════════════════════════
    // FACTURA
    // ══════════════════════════════════════════════
    public class Factura
    {
        public int      IdFactura           { get; set; }
        public string   NumeroFactura       { get; set; }
        public int      IdReserva           { get; set; }
        public int      IdCliente           { get; set; }
        public string   ClienteNombre       { get; set; }
        public DateTime FechaEmision        { get; set; }
        public decimal  SubtotalHabitacion  { get; set; }
        public decimal  SubtotalServicios   { get; set; }
        public decimal  Impuesto            { get; set; }
        public decimal  Total               { get; set; }
        public string   MetodoPago          { get; set; }
        public string   Estado              { get; set; }
    }
}
