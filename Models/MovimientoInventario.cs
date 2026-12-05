using System.ComponentModel.DataAnnotations;

namespace SalonBelleza.Models
{
    public class MovimientoInventario
    {
        [Key]
        public int MovimientoInventarioId { get; set; }

        public int ProductoId { get; set; }

        [Required]
        public string TipoMovimiento { get; set; } = string.Empty;

        public int Cantidad { get; set; }

        public DateTime Fecha { get; set; }

        public string Detalle { get; set; } = string.Empty;

        public Producto? Producto { get; set; }
    }
}