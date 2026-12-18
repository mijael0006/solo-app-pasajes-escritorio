using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("Reservas")]
    public class Reserva
    {
        [Key]
        [Column("ID_Reserva")]
        public int ID_Reserva { get; set; }

        [Column("ID_UsuarioCreador")]
        public int ID_UsuarioCreador { get; set; }

        [Column("ID_Viaje")]
        public int ID_Viaje { get; set; }

        [Column("FechaReserva")]
        public DateTime FechaReserva { get; set; }

        [Column("MontoTotal")]
        public decimal MontoTotal { get; set; }

        [Column("Estado")]
        public string Estado { get; set; } = string.Empty;

        [Column("FechaModificacion")]
        public DateTime? FechaModificacion { get; set; }

        public List<DetalleReserva> Detalles { get; set; } = new List<DetalleReserva>();
    }
}