using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("Usuarios")]
    public class Usuario
    {
        [Key]
        [Column("ID_Usuario")]
        public int ID_Usuario { get; set; }

        [Column("ID_Rol")]
        public int ID_Rol { get; set; }

        [Column("Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Column("Apellido")]
        public string Apellido { get; set; } = string.Empty;

        [Column("Correo")]
        public string Correo { get; set; } = string.Empty;

        [Column("PasswordHash")]
        public byte[]? PasswordHash { get; set; }

        [Column("Telefono")]
        public string? Telefono { get; set; }

        [Column("Estado")]
        public bool Estado { get; set; }

        [Column("FechaCreacion")]
        public DateTime FechaCreacion { get; set; }

        [Column("FechaModificacion")]
        public DateTime? FechaModificacion { get; set; }

        [NotMapped]
        public string NombreRol { get; set; } = string.Empty;
    }
}