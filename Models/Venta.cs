using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutomotoresDelSur.Models
{
    public class Venta
    {
        [Key]
        public int IdVenta { get; set; }

        public int IdCliente { get; set; }

        [ForeignKey("IdCliente")]
        public virtual Cliente Cliente { get; set; } = null!;

        [Required, StringLength(40)]
        public string NumeroDocumento { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string TipoPago { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Range(0, 99999999.99)]
        public decimal Total { get; set; }

        // Propiedad de navegación: Una Venta tiene muchos detalles
        public virtual ICollection<DetalleVenta> DetallesVenta { get; set; } = new HashSet<DetalleVenta>();
    }
}