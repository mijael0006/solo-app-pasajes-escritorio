using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("Pagos")]
    public class Pago
    {
        [Key]
        [Column("ID_Pago")]
        public int ID_Pago { get; set; }

        [Column("ID_Reserva")]
        public int ID_Reserva { get; set; }

        [Column("FechaPago")]
        public DateTime FechaPago { get; set; }

        [Column("Monto")]
        public decimal Monto { get; set; }

        [Column("MetodoPago")]
        public string MetodoPago { get; set; } = string.Empty;

        [Column("CodigoTransaccion")]
        public string? CodigoTransaccion { get; set; }

        [Column("Estado")]
        public string Estado { get; set; } = string.Empty;
    }
}