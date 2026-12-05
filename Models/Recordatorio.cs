using System.ComponentModel.DataAnnotations;

namespace SalonBelleza.Models
{
    public class Recordatorio
    {
        [Key]
        public int RecordatorioId { get; set; }

        public int CitaId { get; set; }

        public DateTime FechaEnvio { get; set; }

        public string Mensaje { get; set; } = string.Empty;

        public string Estado { get; set; } = string.Empty;

        public Cita? Cita { get; set; }
    }
}