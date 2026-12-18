using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("Pasajeros")]
    public class Pasajero
    {
        [Key]
        [Column("ID_Pasajero")]
        public int ID_Pasajero { get; set; }

        [Column("TipoDocumento")]
        public string TipoDocumento { get; set; } = string.Empty;

        [Column("NumeroDocumento")]
        public string NumeroDocumento { get; set; } = string.Empty;

        [Column("Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Column("Apellido")]
        public string Apellido { get; set; } = string.Empty;

        [Column("Telefono")]
        public string? Telefono { get; set; }

        [Column("Correo")]
        public string? Correo { get; set; }
    }
}