using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutomotoresDelSur.Models
{
    public class Vehiculo
    {
        [Key]
        public int IdVehiculo { get; set; }

        [Required, StringLength(50)]
        public string Marca { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Modelo { get; set; } = string.Empty;

        public int Ano { get; set; }

        [StringLength(30)]
        public string Color { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Placa { get; set; } = string.Empty;

        [Range(0, 99999999.99)]
        public decimal Precio { get; set; }

        [Range(0, 99999999.99)]
        public decimal PrecioCompra { get; set; }

        [Required, StringLength(20)]
        public string Estado { get; set; } = string.Empty; 

        public bool EsActivo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

       
        public virtual ICollection<Reserva> Reservas { get; set; } = new HashSet<Reserva>();
        public virtual ICollection<DetalleVenta> DetallesVentas { get; set; } = new HashSet<DetalleVenta>();
    }
}