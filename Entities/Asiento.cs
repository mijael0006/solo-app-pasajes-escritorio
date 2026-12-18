using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("Asientos")]
    public class Asiento
    {
        [Key]
        [Column("ID_Asiento")]
        public int ID_Asiento { get; set; }

        [Column("ID_Bus")]
        public int ID_Bus { get; set; }

        [Column("NumeroAsiento")]
        public int NumeroAsiento { get; set; }

        [Column("Piso")]
        public int Piso { get; set; }

        [Column("Tipo")]
        public string Tipo { get; set; } = string.Empty;

        [Column("Estado")]
        public string Estado { get; set; } = string.Empty;
    }
}