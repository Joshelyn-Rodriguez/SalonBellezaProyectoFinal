using System.ComponentModel.DataAnnotations;

namespace SalonBelleza.Models
{
    public class HistorialAcceso
    {
        [Key]
        public int HistorialAccesoId { get; set; }

        public int? UsuarioId { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreUsuarioIntentado { get; set; }
            = string.Empty;

        public bool Exitoso { get; set; }

        [Required]
        [StringLength(200)]
        public string Detalle { get; set; }
            = string.Empty;

        public DateTime Fecha { get; set; } = DateTime.Now;

        public Usuario? Usuario { get; set; }
    }
}