using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace DAC
{
    public class RepositorioViaje : IViajeRepositorio
    {
        private readonly ISqlConfiguration _config;

        public RepositorioViaje(ISqlConfiguration config) => _config = config;

        private SqlConnection Conexion() => new SqlConnection(_config.GetConnectionString());

        public async Task<IEnumerable<Entities.Viaje>> ObtenerTodosAsync()
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Viajes ORDER BY FechaHoraSalida";
            var lista = new List<Entities.Viaje>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(MapearViaje(reader));
            return lista;
        }

        public async Task<Entities.Viaje?> ObtenerPorIdAsync(int id)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Viajes WHERE ID_Viaje = @id";
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? MapearViaje(reader) : null;
        }

        private static Entities.Viaje MapearViaje(SqlDataReader r)
        {
            return new Entities.Viaje
            {
                ID_Viaje = r.GetInt32(r.GetOrdinal("ID_Viaje")),
                ID_Ruta = r.GetInt32(r.GetOrdinal("ID_Ruta")),
                ID_Bus = r.GetInt32(r.GetOrdinal("ID_Bus")),
                ID_Conductor = r.GetInt32(r.GetOrdinal("ID_Conductor")),
                FechaHoraSalida = r.GetDateTime(r.GetOrdinal("FechaHoraSalida")),
                FechaHoraLlegadaEstimada = r.GetDateTime(r.GetOrdinal("FechaHoraLlegadaEstimada")),
                PrecioEspecial = r.IsDBNull(r.GetOrdinal("PrecioEspecial")) ? null : r.GetDecimal(r.GetOrdinal("PrecioEspecial")),
                Estado = r.GetString(r.GetOrdinal("Estado")),
                FechaCreacion = r.GetDateTime(r.GetOrdinal("FechaCreacion"))
            };
        }

        public async Task<IEnumerable<InfoViaje>> ObtenerTablaAsync(string estado = "", string origen = "", string destino = "")
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            var sql = new System.Text.StringBuilder();
            sql.Append(@"SELECT v.ID_Viaje, v.FechaHoraSalida, v.FechaHoraLlegadaEstimada, v.PrecioEspecial, v.Estado,
                                r.Origen, r.Destino, r.PrecioBase,
                                b.Placa, b.Marca, b.Modelo,
                                u.Nombre as ConductorNombre,
                                ISNULL(dv.Capacidad, b.CapacidadTotal) AS Capacidad,
                                ISNULL(dv.AsientosDisponibles, 0) AS AsientosDisponibles,
                                ISNULL(dv.AsientosOcupados, 0) AS AsientosOcupados
                         FROM Viajes v
                         INNER JOIN Rutas r ON v.ID_Ruta = r.ID_Ruta
                         INNER JOIN Buses b ON v.ID_Bus = b.ID_Bus
                         LEFT JOIN Usuarios u ON v.ID_Conductor = u.ID_Usuario
                         LEFT JOIN VW_DisponibilidadViajes dv ON v.ID_Viaje = dv.ID_Viaje
                         WHERE 1 = 1");

            if (string.IsNullOrEmpty(estado))
            {
                sql.Append(" AND v.Estado IN ('Programado', 'En Ruta')");
            }
            else if (!string.Equals(estado, "Todos", StringComparison.OrdinalIgnoreCase))
            {
                sql.Append(" AND v.Estado = @estado");
                cmd.Parameters.AddWithValue("@estado", estado);
            }

            if (!string.IsNullOrEmpty(origen))
            {
                sql.Append(" AND r.Origen LIKE @origen");
                cmd.Parameters.AddWithValue("@origen", $"%{origen}%");
            }

            if (!string.IsNullOrEmpty(destino))
            {
                sql.Append(" AND r.Destino LIKE @destino");
                cmd.Parameters.AddWithValue("@destino", $"%{destino}%");
            }

            sql.Append(" ORDER BY v.FechaHoraSalida");
            cmd.CommandText = sql.ToString();

            var lista = new List<InfoViaje>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new InfoViaje
                {
                    ID_Viaje = reader.GetInt32(reader.GetOrdinal("ID_Viaje")),
                    Ruta = $"{reader.GetString(reader.GetOrdinal("Origen"))} - {reader.GetString(reader.GetOrdinal("Destino"))}",
                    Placa = reader.GetString(reader.GetOrdinal("Placa")),
                    Conductor = reader.IsDBNull(reader.GetOrdinal("ConductorNombre")) ? "N/A" : reader.GetString(reader.GetOrdinal("ConductorNombre")),
                    FechaSalida = reader.GetDateTime(reader.GetOrdinal("FechaHoraSalida")),
                    LlegadaEstimada = reader.GetDateTime(reader.GetOrdinal("FechaHoraLlegadaEstimada")),
                    Precio = reader.IsDBNull(reader.GetOrdinal("PrecioEspecial"))
                        ? reader.GetDecimal(reader.GetOrdinal("PrecioBase"))
                        : reader.GetDecimal(reader.GetOrdinal("PrecioEspecial")),
                    Estado = reader.GetString(reader.GetOrdinal("Estado")),
                    Capacidad = reader.GetInt32(reader.GetOrdinal("Capacidad")),
                    AsientosDisponibles = reader.GetInt32(reader.GetOrdinal("AsientosDisponibles")),
                    AsientosOcupados = reader.GetInt32(reader.GetOrdinal("AsientosOcupados"))
                });
            }
            return lista;
        }

        public async Task<IEnumerable<AsientoViaje>> ObtenerDisponibilidadAsync(int idViaje)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT va.ID_ViajeAsiento, a.ID_Asiento, a.NumeroAsiento, a.Piso, a.Tipo, va.Estado,
                                       COALESCE(v.PrecioEspecial, r.PrecioBase) AS PrecioBoleto
                                FROM ViajeAsientos va
                                INNER JOIN Asientos a ON va.ID_Asiento = a.ID_Asiento
                                INNER JOIN Viajes v ON va.ID_Viaje = v.ID_Viaje
                                INNER JOIN Rutas r ON v.ID_Ruta = r.ID_Ruta
                                WHERE va.ID_Viaje = @id
                                ORDER BY a.Piso, a.NumeroAsiento";
            cmd.Parameters.AddWithValue("@id", idViaje);
            return await LeerAsientosAsync(cmd);
        }

        public async Task<IEnumerable<AsientoViaje>> ObtenerMapaAsientosAsync(int idViaje)
        {
            return await ObtenerDisponibilidadAsync(idViaje);
        }

        private static async Task<List<AsientoViaje>> LeerAsientosAsync(SqlCommand cmd)
        {
            var lista = new List<AsientoViaje>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new AsientoViaje
                {
                    ID_ViajeAsiento = reader.GetInt32(reader.GetOrdinal("ID_ViajeAsiento")),
                    ID_Asiento = reader.GetInt32(reader.GetOrdinal("ID_Asiento")),
                    NumeroAsiento = reader.GetInt32(reader.GetOrdinal("NumeroAsiento")),
                    Piso = reader.GetInt32(reader.GetOrdinal("Piso")),
                    Tipo = reader.GetString(reader.GetOrdinal("Tipo")),
                    Estado = reader.GetString(reader.GetOrdinal("Estado")),
                    PrecioBoleto = reader.GetDecimal(reader.GetOrdinal("PrecioBoleto"))
                });
            }
            return lista;
        }

        public async Task<CatalogoViaje> ObtenerCatalogoAsync()
        {
            var cat = new CatalogoViaje();
            using var conn = Conexion();
            await conn.OpenAsync();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT ID_Ruta, Origen, Destino, DuracionEstimadaHours, PrecioBase, Estado FROM Rutas WHERE Estado = 1 ORDER BY Origen, Destino";
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    cat.Rutas.Add(new RutaCatalogo
                    {
                        ID_Ruta = reader.GetInt32(reader.GetOrdinal("ID_Ruta")),
                        Origen = reader.GetString(reader.GetOrdinal("Origen")),
                        Destino = reader.GetString(reader.GetOrdinal("Destino")),
                        DuracionEstimadaHours = reader.GetDecimal(reader.GetOrdinal("DuracionEstimadaHours")),
                        PrecioBase = reader.GetDecimal(reader.GetOrdinal("PrecioBase")),
                        Estado = reader.GetBoolean(reader.GetOrdinal("Estado"))
                    });
                }
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT ID_Bus, Placa, Marca, Modelo, CapacidadTotal, CantidadPisos FROM Buses WHERE Estado = 'Activo' ORDER BY Placa";
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    cat.Buses.Add(new BusCatalogo
                    {
                        ID_Bus = reader.GetInt32(reader.GetOrdinal("ID_Bus")),
                        Placa = reader.GetString(reader.GetOrdinal("Placa")),
                        Marca = reader.GetString(reader.GetOrdinal("Marca")),
                        Modelo = reader.GetString(reader.GetOrdinal("Modelo")),
                        CapacidadTotal = reader.GetInt32(reader.GetOrdinal("CapacidadTotal")),
                        CantidadPisos = reader.GetInt32(reader.GetOrdinal("CantidadPisos"))
                    });
                }
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"SELECT ID_Usuario, Nombre, Apellido
                                    FROM Usuarios
                                    WHERE ID_Rol = 3 AND Estado = 1
                                    ORDER BY Nombre, Apellido";
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    cat.Conductores.Add(new ConductorCatalogo
                    {
                        ID_Usuario = reader.GetInt32(reader.GetOrdinal("ID_Usuario")),
                        Nombre = $"{reader.GetString(reader.GetOrdinal("Nombre"))} {reader.GetString(reader.GetOrdinal("Apellido"))}"
                    });
                }
            }

            cat.Estados = Entities.ReglasViaje.EstadosValidos;
            return cat;
        }

        public async Task<decimal?> ObtenerDuracionRutaAsync(int idRuta)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT DuracionEstimadaHours FROM Rutas WHERE ID_Ruta = @idRuta";
            cmd.Parameters.AddWithValue("@idRuta", idRuta);
            var resultado = await cmd.ExecuteScalarAsync();
            return resultado == null ? null : (decimal?)resultado;
        }

        public async Task<IEnumerable<FechaViaje>> ObtenerFechasAsync(DateTime desde, DateTime hasta)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT CONVERT(date, v.FechaHoraSalida) AS Fecha,
                                       COUNT(*) AS CantidadViajes,
                                       SUM(ISNULL(dv.AsientosDisponibles, 0)) AS AsientosDisponibles
                                FROM Viajes v
                                LEFT JOIN VW_DisponibilidadViajes dv ON v.ID_Viaje = dv.ID_Viaje
                                WHERE v.Estado IN ('Programado', 'En Ruta')
                                  AND v.FechaHoraSalida >= @desde
                                  AND v.FechaHoraSalida < @hasta
                                GROUP BY CONVERT(date, v.FechaHoraSalida)
                                ORDER BY Fecha";
            cmd.Parameters.AddWithValue("@desde", desde);
            cmd.Parameters.AddWithValue("@hasta", hasta);
            var lista = new List<FechaViaje>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new FechaViaje
                {
                    Fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")),
                    CantidadViajes = reader.GetInt32(reader.GetOrdinal("CantidadViajes")),
                    AsientosDisponibles = reader.GetInt32(reader.GetOrdinal("AsientosDisponibles"))
                });
            }
            return lista;
        }

        public async Task<bool> GuardarAsync(Entities.Viaje entidad)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            using var tran = (SqlTransaction)conn.BeginTransaction();

            try
            {
                int idViaje;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tran;
                    cmd.CommandText = @"INSERT INTO Viajes (ID_Ruta, ID_Bus, ID_Conductor, FechaHoraSalida, FechaHoraLlegadaEstimada, PrecioEspecial, Estado, FechaCreacion)
                                        VALUES (@idRuta, @idBus, @idConductor, @salida, @llegada, @precio, @estado, @fechaCreacion);
                                        SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    AgregarParametrosViaje(cmd, entidad);
                    cmd.Parameters.AddWithValue("@fechaCreacion", entidad.FechaCreacion);
                    idViaje = (int)(await cmd.ExecuteScalarAsync())!;
                }

                using (var cmdAsientos = conn.CreateCommand())
                {
                    cmdAsientos.Transaction = tran;
                    cmdAsientos.CommandText = @"INSERT INTO ViajeAsientos (ID_Viaje, ID_Asiento, Estado, FechaActualizacion)
                                                SELECT @idViaje, a.ID_Asiento, 'Disponible', SYSDATETIME()
                                                FROM Asientos a
                                                WHERE a.ID_Bus = @idBus AND a.Estado = 'Disponible'";
                    cmdAsientos.Parameters.AddWithValue("@idViaje", idViaje);
                    cmdAsientos.Parameters.AddWithValue("@idBus", entidad.ID_Bus);
                    if (await cmdAsientos.ExecuteNonQueryAsync() == 0)
                    {
                        tran.Rollback();
                        return false;
                    }
                }

                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<bool> ActualizarAsync(Entities.Viaje entidad)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"UPDATE Viajes SET ID_Ruta = @idRuta, ID_Bus = @idBus, ID_Conductor = @idConductor,
                                FechaHoraSalida = @salida, FechaHoraLlegadaEstimada = @llegada,
                                PrecioEspecial = @precio, Estado = @estado, FechaModificacion = @fechaModificacion
                                WHERE ID_Viaje = @id";
            cmd.Parameters.AddWithValue("@id", entidad.ID_Viaje);
            AgregarParametrosViaje(cmd, entidad);
            cmd.Parameters.AddWithValue("@fechaModificacion", SqlHelper.Nulo(entidad.FechaModificacion));
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        private static void AgregarParametrosViaje(SqlCommand cmd, Entities.Viaje v)
        {
            cmd.Parameters.AddWithValue("@idRuta", v.ID_Ruta);
            cmd.Parameters.AddWithValue("@idBus", v.ID_Bus);
            cmd.Parameters.AddWithValue("@idConductor", v.ID_Conductor);
            cmd.Parameters.AddWithValue("@salida", v.FechaHoraSalida);
            cmd.Parameters.AddWithValue("@llegada", v.FechaHoraLlegadaEstimada);
            cmd.Parameters.AddWithValue("@precio", SqlHelper.Nulo(v.PrecioEspecial));
            cmd.Parameters.AddWithValue("@estado", v.Estado);
        }

        public async Task<bool> EliminarAsync(int id)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Viajes WHERE ID_Viaje = @id";
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}