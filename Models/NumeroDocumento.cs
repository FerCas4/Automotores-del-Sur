using System;
using System.ComponentModel.DataAnnotations;

namespace AutomotoresDelSur.Models
{
    public class NumeroDocumento
    {
        [Key]
        public int IdNumeroDocumento { get; set; }

        [Required]
        public int Ultimo_Numero { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}