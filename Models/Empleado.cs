using System.ComponentModel.DataAnnotations;

namespace SalonBelleza.Models
{
    public class Empleado
    {
        public int EmpleadoId { get; set; }

        [Required]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required]
        public string Identificacion { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;

        [EmailAddress]
        public string Correo { get; set; } = string.Empty;

        public string Puesto { get; set; } = string.Empty;

        public ICollection<Cita> Citas { get; set; }
            = new List<Cita>();
    }
}