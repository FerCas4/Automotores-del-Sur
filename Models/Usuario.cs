using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutomotoresDelSur.Models
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required, StringLength(100)]
        public string NombreApellidos { get; set; } = string.Empty;

        [Required, StringLength(40), EmailAddress]
        public string Correo { get; set; } = string.Empty;

        [Required, StringLength(40)]
        public string Clave { get; set; } = string.Empty;

        public bool EsActivo { get; set; } = true;

        // Relación con Rol
        public int IdRol { get; set; }

        [ForeignKey("IdRol")]
        public virtual Rol Rol { get; set; } = null!;
    }
}