using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutomotoresDelSur.Models
{
    public class Rol
    {
        [Key]
        public int IdRol { get; set; }

        [Required, StringLength(50)]
        public string Descripcion { get; set; } = string.Empty;

        public bool EsActivo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public virtual ICollection<Usuario> Usuarios { get; set; } = new HashSet<Usuario>();
    }
}