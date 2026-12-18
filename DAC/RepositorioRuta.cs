using System.Collections.Generic;
using System.Threading.Tasks;
using Entities;
using System.Data.SqlClient;

namespace DAC
{
    public class RepositorioRuta : IRutaRepositorio
    {
        private readonly ISqlConfiguration _config;

        public RepositorioRuta(ISqlConfiguration config) => _config = config;

        private SqlConnection Conexion() => new SqlConnection(_config.GetConnectionString());

        private static Ruta Mapear(SqlDataReader r)
        {
            return new Ruta
            {
                ID_Ruta = r.GetInt32(r.GetOrdinal("ID_Ruta")),
                Origen = r.GetString(r.GetOrdinal("Origen")),
                Destino = r.GetString(r.GetOrdinal("Destino")),
                DuracionEstimadaHours = r.GetDecimal(r.GetOrdinal("DuracionEstimadaHours")),
                PrecioBase = r.GetDecimal(r.GetOrdinal("PrecioBase")),
                Estado = r.GetBoolean(r.GetOrdinal("Estado")),
                FechaCreacion = r.GetDateTime(r.GetOrdinal("FechaCreacion"))
            };
        }

        public async Task<IEnumerable<Ruta>> ObtenerTodosAsync()
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Rutas ORDER BY Origen, Destino";
            var lista = new List<Ruta>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(Mapear(reader));
            return lista;
        }

        public async Task<Ruta?> ObtenerPorIdAsync(int id)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Rutas WHERE ID_Ruta = @id";
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? Mapear(reader) : null;
        }

        public async Task<bool> GuardarAsync(Ruta entidad)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Rutas (Origen, Destino, DuracionEstimadaHours, PrecioBase, Estado, FechaCreacion)
                                VALUES (@origen, @destino, @duracion, @precioBase, @estado, @fechaCreacion)";
            cmd.Parameters.AddWithValue("@origen", entidad.Origen);
            cmd.Parameters.AddWithValue("@destino", entidad.Destino);
            cmd.Parameters.AddWithValue("@duracion", entidad.DuracionEstimadaHours);
            cmd.Parameters.AddWithValue("@precioBase", entidad.PrecioBase);
            cmd.Parameters.AddWithValue("@estado", entidad.Estado);
            cmd.Parameters.AddWithValue("@fechaCreacion", entidad.FechaCreacion);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> ActualizarAsync(Ruta entidad)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"UPDATE Rutas SET Origen = @origen, Destino = @destino,
                                DuracionEstimadaHours = @duracion, PrecioBase = @precioBase,
                                Estado = @estado, FechaModificacion = @fechaModificacion
                                WHERE ID_Ruta = @id";
            cmd.Parameters.AddWithValue("@id", entidad.ID_Ruta);
            cmd.Parameters.AddWithValue("@origen", entidad.Origen);
            cmd.Parameters.AddWithValue("@destino", entidad.Destino);
            cmd.Parameters.AddWithValue("@duracion", entidad.DuracionEstimadaHours);
            cmd.Parameters.AddWithValue("@precioBase", entidad.PrecioBase);
            cmd.Parameters.AddWithValue("@estado", entidad.Estado);
            cmd.Parameters.AddWithValue("@fechaModificacion", SqlHelper.Nulo(entidad.FechaModificacion));
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Rutas WHERE ID_Ruta = @id";
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}