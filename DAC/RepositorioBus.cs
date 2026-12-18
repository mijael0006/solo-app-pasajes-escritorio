using System.Collections.Generic;
using System.Threading.Tasks;
using Entities;
using System.Data.SqlClient;

namespace DAC
{
    public class RepositorioBus : IBusRepositorio
    {
        private readonly ISqlConfiguration _config;

        public RepositorioBus(ISqlConfiguration config) => _config = config;

        private SqlConnection Conexion() => new SqlConnection(_config.GetConnectionString());

        private static Bus Mapear(SqlDataReader r)
        {
            return new Bus
            {
                ID_Bus = r.GetInt32(r.GetOrdinal("ID_Bus")),
                Placa = r.GetString(r.GetOrdinal("Placa")),
                Marca = r.GetString(r.GetOrdinal("Marca")),
                Modelo = r.GetString(r.GetOrdinal("Modelo")),
                CapacidadTotal = r.GetInt32(r.GetOrdinal("CapacidadTotal")),
                CantidadPisos = r.GetInt32(r.GetOrdinal("CantidadPisos")),
                Estado = r.GetString(r.GetOrdinal("Estado")),
                FechaCreacion = r.GetDateTime(r.GetOrdinal("FechaCreacion"))
            };
        }

        public async Task<IEnumerable<Bus>> ObtenerTodosAsync()
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Buses ORDER BY Placa";
            var lista = new List<Bus>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(Mapear(reader));
            return lista;
        }

        public async Task<IEnumerable<InfoBus>> ObtenerTablaAsync()
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT b.ID_Bus, b.Placa, b.Marca, b.Modelo, b.CapacidadTotal, b.CantidadPisos, b.Estado,
                                       (SELECT COUNT(*) FROM Asientos a WHERE a.ID_Bus = b.ID_Bus) AS CantidadAsientos
                                FROM Buses b
                                ORDER BY b.Placa";
            var lista = new List<InfoBus>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new InfoBus
                {
                    ID_Bus = reader.GetInt32(reader.GetOrdinal("ID_Bus")),
                    Placa = reader.GetString(reader.GetOrdinal("Placa")),
                    Marca = reader.GetString(reader.GetOrdinal("Marca")),
                    Modelo = reader.GetString(reader.GetOrdinal("Modelo")),
                    CapacidadTotal = reader.GetInt32(reader.GetOrdinal("CapacidadTotal")),
                    CantidadPisos = reader.GetInt32(reader.GetOrdinal("CantidadPisos")),
                    Estado = reader.GetString(reader.GetOrdinal("Estado")),
                    CantidadAsientos = reader.GetInt32(reader.GetOrdinal("CantidadAsientos"))
                });
            }
            return lista;
        }

        public async Task<Bus?> ObtenerPorIdAsync(int id)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Buses WHERE ID_Bus = @id";
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? Mapear(reader) : null;
        }

        public async Task<IEnumerable<Asiento>> ObtenerAsientosAsync(int idBus)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT a.ID_Asiento, a.ID_Bus, a.NumeroAsiento, a.Piso, a.Tipo, a.Estado
                                FROM Asientos a
                                WHERE a.ID_Bus = @idBus
                                ORDER BY a.Piso, a.NumeroAsiento";
            cmd.Parameters.AddWithValue("@idBus", idBus);
            var lista = new List<Asiento>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new Asiento
                {
                    ID_Asiento = reader.GetInt32(reader.GetOrdinal("ID_Asiento")),
                    ID_Bus = reader.GetInt32(reader.GetOrdinal("ID_Bus")),
                    NumeroAsiento = reader.GetInt32(reader.GetOrdinal("NumeroAsiento")),
                    Piso = reader.GetInt32(reader.GetOrdinal("Piso")),
                    Tipo = reader.GetString(reader.GetOrdinal("Tipo")),
                    Estado = reader.GetString(reader.GetOrdinal("Estado"))
                });
            }
            return lista;
        }

        public async Task<bool> GuardarAsync(Bus entidad)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Buses (Placa, Marca, Modelo, CapacidadTotal, CantidadPisos, Estado, FechaCreacion)
                                VALUES (@placa, @marca, @modelo, @capacidadTotal, @cantidadPisos, @estado, @fechaCreacion)";
            AgregarParametros(cmd, entidad);
            cmd.Parameters.AddWithValue("@fechaCreacion", entidad.FechaCreacion);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<int> GuardarConAsientosAsync(Bus bus, string tipoAsiento)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            using var tx = conn.BeginTransaction();

            int nuevoId;
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"INSERT INTO Buses (Placa, Marca, Modelo, CapacidadTotal, CantidadPisos, Estado, FechaCreacion)
                                    VALUES (@placa, @marca, @modelo, @capacidadTotal, @cantidadPisos, @estado, @fechaCreacion);
                                    SELECT CAST(SCOPE_IDENTITY() AS INT)";
                AgregarParametros(cmd, bus);
                cmd.Parameters.AddWithValue("@fechaCreacion", bus.FechaCreacion);
                nuevoId = (int)(await cmd.ExecuteScalarAsync())!;
            }

            await GenerarAsientosAsync(conn, tx, nuevoId, bus.CapacidadTotal, bus.CantidadPisos, tipoAsiento);
            tx.Commit();
            return nuevoId;
        }

        public async Task<bool> ActualizarAsync(Bus entidad)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"UPDATE Buses SET Placa = @placa, Marca = @marca, Modelo = @modelo,
                                CapacidadTotal = @capacidadTotal, CantidadPisos = @cantidadPisos,
                                Estado = @estado, FechaModificacion = @fechaModificacion
                                WHERE ID_Bus = @id";
            cmd.Parameters.AddWithValue("@id", entidad.ID_Bus);
            AgregarParametros(cmd, entidad);
            cmd.Parameters.AddWithValue("@fechaModificacion", SqlHelper.Nulo(entidad.FechaModificacion));
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> ActualizarConAsientosAsync(Bus bus, string tipoAsiento)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            using var tx = conn.BeginTransaction();

            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"UPDATE Buses SET Placa = @placa, Marca = @marca, Modelo = @modelo,
                                    CapacidadTotal = @capacidadTotal, CantidadPisos = @cantidadPisos,
                                    Estado = @estado, FechaModificacion = @fechaModificacion
                                    WHERE ID_Bus = @id";
                cmd.Parameters.AddWithValue("@id", bus.ID_Bus);
                AgregarParametros(cmd, bus);
                cmd.Parameters.AddWithValue("@fechaModificacion", SqlHelper.Nulo(bus.FechaModificacion));
                if (await cmd.ExecuteNonQueryAsync() == 0)
                {
                    tx.Rollback();
                    return false;
                }
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = "DELETE FROM Asientos WHERE ID_Bus = @idBus";
                cmd.Parameters.AddWithValue("@idBus", bus.ID_Bus);
                await cmd.ExecuteNonQueryAsync();
            }

            await GenerarAsientosAsync(conn, tx, bus.ID_Bus, bus.CapacidadTotal, bus.CantidadPisos, tipoAsiento);
            tx.Commit();
            return true;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Buses WHERE ID_Bus = @id";
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> TieneViajesAsync(int idBus)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Viajes WHERE ID_Bus = @idBus";
            cmd.Parameters.AddWithValue("@idBus", idBus);
            return (int)(await cmd.ExecuteScalarAsync())! > 0;
        }

        private static void AgregarParametros(SqlCommand cmd, Bus bus)
        {
            cmd.Parameters.AddWithValue("@placa", bus.Placa);
            cmd.Parameters.AddWithValue("@marca", bus.Marca);
            cmd.Parameters.AddWithValue("@modelo", bus.Modelo);
            cmd.Parameters.AddWithValue("@capacidadTotal", bus.CapacidadTotal);
            cmd.Parameters.AddWithValue("@cantidadPisos", bus.CantidadPisos);
            cmd.Parameters.AddWithValue("@estado", bus.Estado);
        }

        private static async Task GenerarAsientosAsync(SqlConnection conn, SqlTransaction tx, int idBus, int capacidad, int pisos, string tipo)
        {
            for (int i = 1; i <= capacidad; i++)
            {
                int piso = Entities.UtilesAsientos.PisoDelAsiento(i, capacidad, pisos);
                using var cmd = conn.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = @"INSERT INTO Asientos (ID_Bus, NumeroAsiento, Piso, Tipo, Estado)
                                    VALUES (@idBus, @numero, @piso, @tipo, 'Disponible')";
                cmd.Parameters.AddWithValue("@idBus", idBus);
                cmd.Parameters.AddWithValue("@numero", i);
                cmd.Parameters.AddWithValue("@piso", piso);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}