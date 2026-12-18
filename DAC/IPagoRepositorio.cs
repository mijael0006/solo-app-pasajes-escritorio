using System.Threading.Tasks;

namespace DAC
{
    public interface IPagoRepositorio
    {
        Task<ResultadoRegistrarPago> RegistrarAsync(int idReserva, int idUsuario, int idRol, string metodoPago, string? codigoTransaccion);
    }

    public class ResultadoRegistrarPago
    {
        public bool Exito { get; set; }
        public int ID_Pago { get; set; }
        public decimal Monto { get; set; }
        public string Mensaje { get; set; } = string.Empty;
    }
}