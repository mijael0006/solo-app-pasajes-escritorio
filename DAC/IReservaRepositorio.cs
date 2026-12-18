using System.Collections.Generic;
using System.Threading.Tasks;
using Entities;

namespace DAC
{
    public interface IReservaRepositorio
    {
        Task<IEnumerable<InfoReserva>> ObtenerTablaAsync(int idUsuario, int idRol, string estado = "", string origen = "", string destino = "");
        Task<InfoReserva> ObtenerEncabezadoAsync(int idReserva, int idUsuario, int idRol);
        Task<IEnumerable<BoletoReserva>> ObtenerDetallesAsync(int idReserva);
        Task<ResultadoCrearReserva> CrearAsync(int idUsuario, int idViaje, List<DetalleReservaNuevo> detalles);
        Task<bool> CancelarAsync(int idReserva, int idUsuario, int idRol);
    }

    public class InfoReserva
    {
        public int ID_Reserva { get; set; }
        public int ID_Viaje { get; set; }
        public string Ruta { get; set; } = string.Empty;
        public System.DateTime FechaSalida { get; set; }
        public System.DateTime FechaReserva { get; set; }
        public string UsuarioCreador { get; set; } = string.Empty;
        public int CantidadBoletos { get; set; }
        public decimal MontoTotal { get; set; }
        public string Estado { get; set; } = string.Empty;
    }

    public class BoletoReserva
    {
        public int ID_Detalle { get; set; }
        public int ID_ViajeAsiento { get; set; }
        public string Asiento { get; set; } = string.Empty;
        public int Piso { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Pasajero { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public decimal PrecioBoleto { get; set; }
    }

    public class DatosPasajero
    {
        public string TipoDocumento { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
    }

    public class DetalleReservaNuevo
    {
        public int ID_ViajeAsiento { get; set; }
        public DatosPasajero Pasajero { get; set; } = new DatosPasajero();
    }

    public class ResultadoCrearReserva
    {
        public bool Exito { get; set; }
        public int ID_Reserva { get; set; }
        public decimal MontoTotal { get; set; }
        public string Mensaje { get; set; } = string.Empty;
    }
}