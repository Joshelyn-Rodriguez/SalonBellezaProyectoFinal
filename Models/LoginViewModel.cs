using System.ComponentModel.DataAnnotations;

namespace SalonBelleza.Models
{
    public class LoginViewModel
    {
        [Required]
        [Display(Name = "Usuario o correo")]
        public string UsuarioOCorreo { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}