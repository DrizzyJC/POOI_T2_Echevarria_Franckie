using System;

namespace TuProyecto.Models
{
    public class Trabajador
    {
        public string Dni { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public double Sueldo { get; set; }
        public DateTime FechaIngreso { get; set; }

        public Trabajador() { }

        public Trabajador(string dni, string nombre, string apellido, double sueldo, DateTime fechaIngreso)
        {
            Dni = dni;
            Nombre = nombre;
            Apellido = apellido;
            Sueldo = sueldo;
            FechaIngreso = fechaIngreso;
        }
    }
}
