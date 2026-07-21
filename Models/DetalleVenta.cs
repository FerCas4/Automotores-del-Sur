using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutomotoresDelSur.Models
{
    public class DetalleVenta
    {
        [Key]
        public int IdDetalleVenta { get; set; }

        public int IdVenta { get; set; }

        [ForeignKey("IdVenta")]
        public virtual Venta Venta { get; set; } = null!;

        public int IdVehiculo { get; set; }

        [ForeignKey("IdVehiculo")]
        public virtual Vehiculo Vehiculo { get; set; } = null!;

        [Range(0, 99999999.99)]
        public decimal Precio { get; set; }

        [Range(0, 99999999.99)]
        public decimal Total { get; set; }
    }
}