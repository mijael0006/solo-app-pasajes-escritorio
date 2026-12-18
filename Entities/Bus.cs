using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("Buses")]
    public class Bus
    {
        [Key]
        [Column("ID_Bus")]
        public int ID_Bus { get; set; }

        [Column("Placa")]
        public string Placa { get; set; } = string.Empty;

        [Column("Marca")]
        public string Marca { get; set; } = string.Empty;

        [Column("Modelo")]
        public string Modelo { get; set; } = string.Empty;

        [Column("CapacidadTotal")]
        public int CapacidadTotal { get; set; }

        [Column("CantidadPisos")]
        public int CantidadPisos { get; set; }

        [Column("Estado")]
        public string Estado { get; set; } = string.Empty;

        [Column("FechaCreacion")]
        public DateTime FechaCreacion { get; set; }

        [Column("FechaModificacion")]
        public DateTime? FechaModificacion { get; set; }

        public List<Asiento> Asientos { get; set; } = new List<Asiento>();
    }
}