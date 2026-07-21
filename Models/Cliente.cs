using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutomotoresDelSur.Models
{
    public class Cliente
    {
        [Key]
        public int IdCliente { get; set; }

        [Required, StringLength(100)]
        public string NombreCompleto { get; set; } = string.Empty;

        [StringLength(20)]
        public string Telefono { get; set; } = string.Empty;

        [StringLength(50), EmailAddress]
        public string Correo { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Propiedades de navegación
        public virtual ICollection<Reserva> Reservas { get; set; } = new HashSet<Reserva>();
        public virtual ICollection<Venta> Ventas { get; set; } = new HashSet<Venta>();
    }
}