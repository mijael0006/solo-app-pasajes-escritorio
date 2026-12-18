using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("Rutas")]
    public class Ruta
    {
        [Key]
        [Column("ID_Ruta")]
        public int ID_Ruta { get; set; }

        [Column("Origen")]
        public string Origen { get; set; } = string.Empty;

        [Column("Destino")]
        public string Destino { get; set; } = string.Empty;

        [Column("DuracionEstimadaHours")]
        public decimal DuracionEstimadaHours { get; set; }

        [Column("PrecioBase")]
        public decimal PrecioBase { get; set; }

        [Column("Estado")]
        public bool Estado { get; set; }

        [Column("FechaCreacion")]
        public DateTime FechaCreacion { get; set; }

        [Column("FechaModificacion")]
        public DateTime? FechaModificacion { get; set; }
    }
}