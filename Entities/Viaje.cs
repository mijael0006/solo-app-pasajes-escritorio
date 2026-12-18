using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("Viajes")]
    public class Viaje
    {
        [Key]
        [Column("ID_Viaje")]
        public int ID_Viaje { get; set; }

        [Column("ID_Ruta")]
        public int ID_Ruta { get; set; }

        [Column("ID_Bus")]
        public int ID_Bus { get; set; }

        [Column("ID_Conductor")]
        public int ID_Conductor { get; set; }

        [Column("FechaHoraSalida")]
        public DateTime FechaHoraSalida { get; set; }

        [Column("FechaHoraLlegadaEstimada")]
        public DateTime FechaHoraLlegadaEstimada { get; set; }

        [Column("PrecioEspecial")]
        public decimal? PrecioEspecial { get; set; }

        [Column("Estado")]
        public string Estado { get; set; } = string.Empty;

        [Column("FechaCreacion")]
        public DateTime FechaCreacion { get; set; }

        [Column("FechaModificacion")]
        public DateTime? FechaModificacion { get; set; }
    }
}