using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalonBelleza.Models
{
    public class Pago
    {
        [Key]
        public int PagoId { get; set; }

        public int VentaId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }

        public DateTime Fecha { get; set; }

        public string MetodoPago { get; set; } = string.Empty;

        public string Estado { get; set; } = string.Empty;

        public Venta? Venta { get; set; }
    }
}