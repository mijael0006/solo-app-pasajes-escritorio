using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("Roles")]
    public class Rol
    {
        [Key]
        [Column("ID_Rol")]
        public int ID_Rol { get; set; }

        [Column("NombreRol")]
        public string NombreRol { get; set; } = string.Empty;

        [Column("Descripcion")]
        public string? Descripcion { get; set; }

        [Column("Estado")]
        public bool Estado { get; set; }
    }
}