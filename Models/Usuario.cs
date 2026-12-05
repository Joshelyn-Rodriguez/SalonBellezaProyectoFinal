using System.ComponentModel.DataAnnotations;

namespace SalonBelleza.Models
{
    public class Usuario
    {
        [Key]
        public int UsuarioId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Nombre de usuario")]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        public string PasswordSalt { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Rol")]
        public int RolId { get; set; }

        public bool Activo { get; set; } = true;

        [Display(Name = "Intentos fallidos")]
        public int IntentosFallidos { get; set; }

        [Display(Name = "Fecha de registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Display(Name = "Último acceso")]
        public DateTime? UltimoAcceso { get; set; }

        // Se utilizará para relacionar una cuenta con un cliente.
        public int? ClienteId { get; set; }

        public Rol? Rol { get; set; }

        public Cliente? Cliente { get; set; }
    }
}