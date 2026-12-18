using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("ViajeAsientos")]
    public class ViajeAsiento
    {
        [Key]
        [Column("ID_ViajeAsiento")]
        public int ID_ViajeAsiento { get; set; }

        [Column("ID_Viaje")]
        public int ID_Viaje { get; set; }

        [Column("ID_Asiento")]
        public int ID_Asiento { get; set; }

        [Column("Estado")]
        public string Estado { get; set; } = string.Empty;

        [Column("FechaActualizacion")]
        public DateTime FechaActualizacion { get; set; }
    }
}