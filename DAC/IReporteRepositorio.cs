using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAC
{
    public interface IReporteRepositorio
    {
        Task<ReporteIngresosRuta> ObtenerIngresosPorRutaAsync();
    }

    public class ReporteRuta
    {
        public string Ruta { get; set; } = string.Empty;
        public int TotalViajes { get; set; }
        public int TotalBoletosVendidos { get; set; }
        public decimal TotalIngresosRecaudados { get; set; }
    }

    public class ReporteIngresosRuta
    {
        public List<ReporteRuta> Rutas { get; set; } = new List<ReporteRuta>();
        public int TotalViajes { get; set; }
        public int TotalBoletosVendidos { get; set; }
        public decimal TotalIngresosRecaudados { get; set; }
    }
}