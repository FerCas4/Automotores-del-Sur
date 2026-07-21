using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutomotoresDelSur.Models
{
    public class Reserva
    {
        [Key]
        public int IdReserva { get; set; }

        public int IdCliente { get; set; }

        [ForeignKey("IdCliente")]
        public virtual Cliente Cliente { get; set; } = null!;

        public int IdVehiculo { get; set; }

        [ForeignKey("IdVehiculo")]
        public virtual Vehiculo Vehiculo { get; set; } = null!;

        [Required, StringLength(50)]
        public string TipoReserva { get; set; } = string.Empty; // prueba_manejo, apartado

        public DateTime FechaReserva { get; set; } = DateTime.Now;

        [Required, StringLength(20)]
        public string Estado { get; set; } = string.Empty; // activa, cancelada, completada
    }
}