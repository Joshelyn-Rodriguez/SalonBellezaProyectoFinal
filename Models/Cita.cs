using System.ComponentModel.DataAnnotations;

namespace SalonBelleza.Models
{
    public class Cita
    {
        public int CitaId { get; set; }

        [Required]
        public int ClienteId { get; set; }

        [Required]
        public int ServicioId { get; set; }

        [Required]
        public int EmpleadoId { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public TimeSpan Hora { get; set; }

        [Required]
        public string Estado { get; set; } = string.Empty;

        public string? Observaciones { get; set; }

        public Cliente? Cliente { get; set; }

        public Servicio? Servicio { get; set; }

        public Empleado? Empleado { get; set; }

        public ICollection<Recordatorio> Recordatorios { get; set; }
            = new List<Recordatorio>();
    }
}