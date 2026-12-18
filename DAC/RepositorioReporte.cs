using System.Threading.Tasks;
using System.Data.SqlClient;

namespace DAC
{
    public class RepositorioReporte : IReporteRepositorio
    {
        private readonly ISqlConfiguration _config;

        public RepositorioReporte(ISqlConfiguration config) => _config = config;

        private SqlConnection Conexion() => new SqlConnection(_config.GetConnectionString());

        public async Task<ReporteIngresosRuta> ObtenerIngresosPorRutaAsync()
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT ID_Ruta, Ruta, TotalViajes, TotalBoletosVendidos, TotalIngresosRecaudados
                                FROM VW_Reporte_IngresosPorRuta
                                ORDER BY Ruta";

            var reporte = new ReporteIngresosRuta();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var ruta = new ReporteRuta
                {
                    Ruta = reader.GetString(reader.GetOrdinal("Ruta")),
                    TotalViajes = reader.IsDBNull(reader.GetOrdinal("TotalViajes")) ? 0 : reader.GetInt32(reader.GetOrdinal("TotalViajes")),
                    TotalBoletosVendidos = reader.IsDBNull(reader.GetOrdinal("TotalBoletosVendidos")) ? 0 : reader.GetInt32(reader.GetOrdinal("TotalBoletosVendidos")),
                    TotalIngresosRecaudados = reader.IsDBNull(reader.GetOrdinal("TotalIngresosRecaudados")) ? 0m : reader.GetDecimal(reader.GetOrdinal("TotalIngresosRecaudados"))
                };
                reporte.Rutas.Add(ruta);
                reporte.TotalViajes += ruta.TotalViajes;
                reporte.TotalBoletosVendidos += ruta.TotalBoletosVendidos;
                reporte.TotalIngresosRecaudados += ruta.TotalIngresosRecaudados;
            }
            return reporte;
        }
    }
}