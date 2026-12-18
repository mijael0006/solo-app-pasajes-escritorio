using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAC
{
    public interface IViajeRepositorio : IRepositorio<Entities.Viaje>
    {
        Task<IEnumerable<InfoViaje>> ObtenerTablaAsync(string estado = "", string origen = "", string destino = "");
        Task<IEnumerable<AsientoViaje>> ObtenerDisponibilidadAsync(int idViaje);
        Task<IEnumerable<AsientoViaje>> ObtenerMapaAsientosAsync(int idViaje);
        Task<CatalogoViaje> ObtenerCatalogoAsync();
        Task<decimal?> ObtenerDuracionRutaAsync(int idRuta);
        Task<IEnumerable<FechaViaje>> ObtenerFechasAsync(DateTime desde, DateTime hasta);
    }

    public class InfoViaje
    {
        public int ID_Viaje { get; set; }
        public string Ruta { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public string Conductor { get; set; } = string.Empty;
        public System.DateTime FechaSalida { get; set; }
        public System.DateTime LlegadaEstimada { get; set; }
        public decimal Precio { get; set; }
        public string Estado { get; set; } = string.Empty;
        public int Capacidad { get; set; }
        public int AsientosDisponibles { get; set; }
        public int AsientosOcupados { get; set; }
    }

    public class AsientoViaje
    {
        public int ID_ViajeAsiento { get; set; }
        public int ID_Asiento { get; set; }
        public int NumeroAsiento { get; set; }
        public int Piso { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public decimal PrecioBoleto { get; set; }
    }

    public class RutaCatalogo
    {
        public int ID_Ruta { get; set; }
        public string Origen { get; set; } = string.Empty;
        public string Destino { get; set; } = string.Empty;
        public decimal DuracionEstimadaHours { get; set; }
        public decimal PrecioBase { get; set; }
        public bool Estado { get; set; }
    }

    public class BusCatalogo
    {
        public int ID_Bus { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int CapacidadTotal { get; set; }
        public int CantidadPisos { get; set; }
    }

    public class ConductorCatalogo
    {
        public int ID_Usuario { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

    public class CatalogoViaje
    {
        public List<RutaCatalogo> Rutas { get; set; } = new List<RutaCatalogo>();
        public List<BusCatalogo> Buses { get; set; } = new List<BusCatalogo>();
        public List<ConductorCatalogo> Conductores { get; set; } = new List<ConductorCatalogo>();
        public string[] Estados { get; set; } = System.Array.Empty<string>();
    }

    public class FechaViaje
    {
        public System.DateTime Fecha { get; set; }
        public int CantidadViajes { get; set; }
        public int AsientosDisponibles { get; set; }
    }
}