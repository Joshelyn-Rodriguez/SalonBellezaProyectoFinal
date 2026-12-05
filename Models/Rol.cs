using System.ComponentModel.DataAnnotations;

namespace SalonBelleza.Models
{
    public class Rol
    {
        public const int Administrador = 1;
        public const int Recepcion = 2;
        public const int Colaborador = 3;
        public const int Cliente = 4;

        [Key]
        public int RolId { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;

        public ICollection<Usuario> Usuarios { get; set; }
            = new List<Usuario>();
    }
}