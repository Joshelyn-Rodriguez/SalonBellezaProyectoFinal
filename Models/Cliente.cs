using System.ComponentModel.DataAnnotations;

namespace SalonBelleza.Models
{
    public class Cliente
    {
        public int ClienteId { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreCompleto { get; set; }

        [Required]
        [StringLength(20)]
        public string Identificacion { get; set; }

        [Required]
        [StringLength(20)]
        public string Telefono { get; set; }

        [EmailAddress]
        public string Correo { get; set; }

        public string? Observaciones { get; set; }

        public ICollection<Cita> Citas { get; set; } = new List<Cita>();

        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    }
}