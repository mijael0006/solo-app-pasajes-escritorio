using System.Collections.Generic;
using System.Threading.Tasks;
using Entities;

namespace DAC
{
    public interface IBusRepositorio : IRepositorio<Bus>
    {
        Task<IEnumerable<InfoBus>> ObtenerTablaAsync();
        Task<IEnumerable<Asiento>> ObtenerAsientosAsync(int idBus);
        Task<int> GuardarConAsientosAsync(Bus bus, string tipoAsiento);
        Task<bool> ActualizarConAsientosAsync(Bus bus, string tipoAsiento);
        Task<bool> TieneViajesAsync(int idBus);
    }

    public class InfoBus
    {
        public int ID_Bus { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int CapacidadTotal { get; set; }
        public int CantidadPisos { get; set; }
        public string Estado { get; set; } = string.Empty;
        public int CantidadAsientos { get; set; }
    }
}