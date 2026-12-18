using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("DetalleReserva")]
    public class DetalleReserva
    {
        [Key]
        [Column("ID_Detalle")]
        public int ID_Detalle { get; set; }

        [Column("ID_Reserva")]
        public int ID_Reserva { get; set; }

        [Column("ID_ViajeAsiento")]
        public int ID_ViajeAsiento { get; set; }

        [Column("ID_Pasajero")]
        public int ID_Pasajero { get; set; }

        [Column("PrecioBoleto")]
        public decimal PrecioBoleto { get; set; }
    }
}