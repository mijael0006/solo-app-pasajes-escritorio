using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace DAC
{
    public class RepositorioReserva : IReservaRepositorio
    {
        private readonly ISqlConfiguration _config;

        public RepositorioReserva(ISqlConfiguration config) => _config = config;

        private SqlConnection Conexion() => new SqlConnection(_config.GetConnectionString());

        public async Task<IEnumerable<InfoReserva>> ObtenerTablaAsync(int idUsuario, int idRol, string estado = "", string origen = "", string destino = "")
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            var sql = new System.Text.StringBuilder();
            sql.Append(@"SELECT res.ID_Reserva, res.ID_Viaje,
                                r.Origen, r.Destino,
                                v.FechaHoraSalida,
                                res.FechaReserva,
                                res.MontoTotal,
                                res.Estado AS EstadoReserva,
                                u.Nombre + ' ' + u.Apellido AS UsuarioCreador,
                                COUNT(dr.ID_Detalle) AS CantidadBoletos
                         FROM Reservas res
                         INNER JOIN Viajes v ON res.ID_Viaje = v.ID_Viaje
                         INNER JOIN Rutas r ON v.ID_Ruta = r.ID_Ruta
                         INNER JOIN Usuarios u ON res.ID_UsuarioCreador = u.ID_Usuario
                         LEFT JOIN DetalleReserva dr ON res.ID_Reserva = dr.ID_Reserva
                         WHERE (@esAdmin = 1 OR res.ID_UsuarioCreador = @idUsuario)");

            if (!string.IsNullOrEmpty(estado) && !string.Equals(estado, "Todos", System.StringComparison.OrdinalIgnoreCase))
            {
                sql.Append(" AND res.Estado = @estado");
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

            sql.Append(@" GROUP BY res.ID_Reserva, res.ID_Viaje, r.Origen, r.Destino,
                                 v.FechaHoraSalida, res.FechaReserva, res.MontoTotal,
                                 res.Estado, u.Nombre, u.Apellido
                          ORDER BY res.FechaReserva DESC");
            cmd.CommandText = sql.ToString();
            cmd.Parameters.AddWithValue("@esAdmin", idRol != Entities.ReglasReserva.ROL_CLIENTE ? 1 : 0);
            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

            var lista = new List<InfoReserva>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new InfoReserva
                {
                    ID_Reserva = reader.GetInt32(reader.GetOrdinal("ID_Reserva")),
                    ID_Viaje = reader.GetInt32(reader.GetOrdinal("ID_Viaje")),
                    Ruta = $"{reader.GetString(reader.GetOrdinal("Origen"))} - {reader.GetString(reader.GetOrdinal("Destino"))}",
                    FechaSalida = reader.GetDateTime(reader.GetOrdinal("FechaHoraSalida")),
                    FechaReserva = reader.GetDateTime(reader.GetOrdinal("FechaReserva")),
                    UsuarioCreador = reader.GetString(reader.GetOrdinal("UsuarioCreador")),
                    CantidadBoletos = reader.GetInt32(reader.GetOrdinal("CantidadBoletos")),
                    MontoTotal = reader.GetDecimal(reader.GetOrdinal("MontoTotal")),
                    Estado = reader.GetString(reader.GetOrdinal("EstadoReserva"))
                });
            }
            return lista;
        }

        public async Task<InfoReserva> ObtenerEncabezadoAsync(int idReserva, int idUsuario, int idRol)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT res.ID_Reserva, res.ID_Viaje,
                                       r.Origen, r.Destino,
                                       v.FechaHoraSalida, v.FechaHoraLlegadaEstimada,
                                       res.FechaReserva, res.MontoTotal,
                                       res.Estado AS EstadoReserva,
                                       u.Nombre + ' ' + u.Apellido AS UsuarioCreador
                                FROM Reservas res
                                INNER JOIN Viajes v ON res.ID_Viaje = v.ID_Viaje
                                INNER JOIN Rutas r ON v.ID_Ruta = r.ID_Ruta
                                INNER JOIN Usuarios u ON res.ID_UsuarioCreador = u.ID_Usuario
                                WHERE res.ID_Reserva = @id AND (@esAdmin = 1 OR res.ID_UsuarioCreador = @idUsuario)";
            cmd.Parameters.AddWithValue("@id", idReserva);
            cmd.Parameters.AddWithValue("@esAdmin", idRol != Entities.ReglasReserva.ROL_CLIENTE ? 1 : 0);
            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

            using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null!;

            return new InfoReserva
            {
                ID_Reserva = reader.GetInt32(reader.GetOrdinal("ID_Reserva")),
                ID_Viaje = reader.GetInt32(reader.GetOrdinal("ID_Viaje")),
                Ruta = $"{reader.GetString(reader.GetOrdinal("Origen"))} - {reader.GetString(reader.GetOrdinal("Destino"))}",
                FechaSalida = reader.GetDateTime(reader.GetOrdinal("FechaHoraSalida")),
                FechaReserva = reader.GetDateTime(reader.GetOrdinal("FechaReserva")),
                UsuarioCreador = reader.GetString(reader.GetOrdinal("UsuarioCreador")),
                MontoTotal = reader.GetDecimal(reader.GetOrdinal("MontoTotal")),
                Estado = reader.GetString(reader.GetOrdinal("EstadoReserva"))
            };
        }

        public async Task<IEnumerable<BoletoReserva>> ObtenerDetallesAsync(int idReserva)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT dr.ID_Detalle, dr.ID_ViajeAsiento, dr.PrecioBoleto,
                                      a.NumeroAsiento, a.Piso, a.Tipo,
                                      p.Nombre + ' ' + p.Apellido AS Pasajero,
                                      p.NumeroDocumento
                               FROM DetalleReserva dr
                               INNER JOIN ViajeAsientos va ON dr.ID_ViajeAsiento = va.ID_ViajeAsiento
                               INNER JOIN Asientos a ON va.ID_Asiento = a.ID_Asiento
                               INNER JOIN Pasajeros p ON dr.ID_Pasajero = p.ID_Pasajero
                               WHERE dr.ID_Reserva = @id
                               ORDER BY a.NumeroAsiento";
            cmd.Parameters.AddWithValue("@id", idReserva);
            var lista = new List<BoletoReserva>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new BoletoReserva
                {
                    ID_Detalle = reader.GetInt32(reader.GetOrdinal("ID_Detalle")),
                    ID_ViajeAsiento = reader.GetInt32(reader.GetOrdinal("ID_ViajeAsiento")),
                    Asiento = reader.GetInt32(reader.GetOrdinal("NumeroAsiento")).ToString(),
                    Piso = reader.GetInt32(reader.GetOrdinal("Piso")),
                    Tipo = reader.GetString(reader.GetOrdinal("Tipo")),
                    Pasajero = reader.GetString(reader.GetOrdinal("Pasajero")),
                    NumeroDocumento = reader.GetString(reader.GetOrdinal("NumeroDocumento")),
                    PrecioBoleto = reader.GetDecimal(reader.GetOrdinal("PrecioBoleto"))
                });
            }
            return lista;
        }

        public async Task<ResultadoCrearReserva> CrearAsync(int idUsuario, int idViaje, List<DetalleReservaNuevo> detalles)
        {
            var resultado = new ResultadoCrearReserva { Exito = false };

            if (detalles == null || detalles.Count == 0)
            {
                resultado.Mensaje = "Debe seleccionar al menos un asiento";
                return resultado;
            }

            using var conn = Conexion();
            await conn.OpenAsync();
            using var tran = (SqlTransaction)conn.BeginTransaction();
            var pendientes = new List<PasajeroPendiente>();

            try
            {
                using (var cmdValidar = conn.CreateCommand())
                {
                    cmdValidar.Transaction = tran;
cmdValidar.CommandText = "SELECT COUNT(*) FROM Viajes WHERE ID_Viaje = @id AND Estado = 'Programado' AND FechaHoraSalida > SYSDATETIME()";
                    cmdValidar.Parameters.AddWithValue("@id", idViaje);
                    if ((int)(await cmdValidar.ExecuteScalarAsync())! == 0)
                    {
                        resultado.Mensaje = "El viaje no existe, no está programado o ya partió";
                        return resultado;
                    }
                }

                foreach (var detalle in detalles)
                {
                    if (!Entities.ReglasReserva.PasajeroValido(detalle.Pasajero.Nombre, detalle.Pasajero.Apellido,
                            detalle.Pasajero.NumeroDocumento, detalle.Pasajero.TipoDocumento))
                    {
                        resultado.Mensaje = "Complete los datos de todos los pasajeros";
                        return resultado;
                    }

                    decimal precioBoleto;
                    using (var cmdAsiento = conn.CreateCommand())
                    {
                        cmdAsiento.Transaction = tran;
                        cmdAsiento.CommandText = @"SELECT va.ID_ViajeAsiento, va.Estado,
                                                          COALESCE(v.PrecioEspecial, r.PrecioBase) AS PrecioBoleto
                                                   FROM ViajeAsientos va WITH (UPDLOCK, ROWLOCK)
                                                   INNER JOIN Viajes v ON va.ID_Viaje = v.ID_Viaje
                                                   INNER JOIN Rutas r ON v.ID_Ruta = r.ID_Ruta
                                                   WHERE va.ID_ViajeAsiento = @idAsiento AND va.ID_Viaje = @idViaje";
                        cmdAsiento.Parameters.AddWithValue("@idAsiento", detalle.ID_ViajeAsiento);
                        cmdAsiento.Parameters.AddWithValue("@idViaje", idViaje);

                        using (var reader = await cmdAsiento.ExecuteReaderAsync())
                        {
                            if (!await reader.ReadAsync())
                            {
                                resultado.Mensaje = $"El asiento {detalle.ID_ViajeAsiento} no pertenece a este viaje";
                                return resultado;
                            }
                            if (!string.Equals(reader.GetString(reader.GetOrdinal("Estado")), "Disponible", System.StringComparison.Ordinal))
                            {
                                resultado.Mensaje = "El asiento seleccionado ya no está disponible";
                                return resultado;
                            }
                            precioBoleto = reader.GetDecimal(reader.GetOrdinal("PrecioBoleto"));
                        }
                    }

                    int idPasajero;
                    using (var cmdPasajero = conn.CreateCommand())
                    {
                        cmdPasajero.Transaction = tran;
                        cmdPasajero.CommandText = @"SELECT ID_Pasajero FROM Pasajeros WITH (UPDLOCK, ROWLOCK)
                                                    WHERE NumeroDocumento = @numDoc";
                        cmdPasajero.Parameters.AddWithValue("@numDoc", detalle.Pasajero.NumeroDocumento);
                        object? p = await cmdPasajero.ExecuteScalarAsync();
                        if (p != null)
                        {
                            idPasajero = (int)p;
                        }
                        else
                        {
                            cmdPasajero.CommandText = @"INSERT INTO Pasajeros (TipoDocumento, NumeroDocumento, Nombre, Apellido, Telefono, Correo)
                                                        VALUES (@tipoDoc, @numDoc, @nombre, @apellido, @telefono, @correo);
                                                        SELECT CAST(SCOPE_IDENTITY() AS INT);";
                            cmdPasajero.Parameters.AddWithValue("@tipoDoc", detalle.Pasajero.TipoDocumento);
                            cmdPasajero.Parameters.AddWithValue("@nombre", detalle.Pasajero.Nombre);
                            cmdPasajero.Parameters.AddWithValue("@apellido", detalle.Pasajero.Apellido);
                            cmdPasajero.Parameters.AddWithValue("@telefono", SqlHelper.Nulo(detalle.Pasajero.Telefono));
                            cmdPasajero.Parameters.AddWithValue("@correo", SqlHelper.Nulo(detalle.Pasajero.Correo));
                            idPasajero = (int)(await cmdPasajero.ExecuteScalarAsync())!;
                        }
                    }

                    pendientes.Add(new PasajeroPendiente { ID_ViajeAsiento = detalle.ID_ViajeAsiento, ID_Pasajero = idPasajero, Precio = precioBoleto });
                }

                decimal montoTotal = 0m;
                foreach (var p in pendientes)
                    montoTotal += p.Precio;

                int idReserva;
                using (var cmdReserva = conn.CreateCommand())
                {
                    cmdReserva.Transaction = tran;
                    cmdReserva.CommandText = @"INSERT INTO Reservas (ID_UsuarioCreador, ID_Viaje, FechaReserva, MontoTotal, Estado)
                                               VALUES (@idUsuario, @idViaje, SYSDATETIME(), @monto, 'Pendiente');
                                               SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    cmdReserva.Parameters.AddWithValue("@idUsuario", idUsuario);
                    cmdReserva.Parameters.AddWithValue("@idViaje", idViaje);
                    cmdReserva.Parameters.AddWithValue("@monto", montoTotal);
                    idReserva = (int)(await cmdReserva.ExecuteScalarAsync())!;
                }

                foreach (var p in pendientes)
                {
                    using (var cmdDetalle = conn.CreateCommand())
                    {
                        cmdDetalle.Transaction = tran;
                        cmdDetalle.CommandText = @"INSERT INTO DetalleReserva (ID_Reserva, ID_ViajeAsiento, ID_Pasajero, PrecioBoleto)
                                                   VALUES (@idReserva, @idViajeAsiento, @idPasajero, @precio)";
                        cmdDetalle.Parameters.AddWithValue("@idReserva", idReserva);
                        cmdDetalle.Parameters.AddWithValue("@idViajeAsiento", p.ID_ViajeAsiento);
                        cmdDetalle.Parameters.AddWithValue("@idPasajero", p.ID_Pasajero);
                        cmdDetalle.Parameters.AddWithValue("@precio", p.Precio);
                        await cmdDetalle.ExecuteNonQueryAsync();
                    }

                    using (var cmdUpdate = conn.CreateCommand())
                    {
                        cmdUpdate.Transaction = tran;
                        cmdUpdate.CommandText = @"UPDATE ViajeAsientos SET Estado = 'Reservado', FechaActualizacion = SYSDATETIME()
                                                  WHERE ID_ViajeAsiento = @idViajeAsiento AND Estado = 'Disponible'";
                        cmdUpdate.Parameters.AddWithValue("@idViajeAsiento", p.ID_ViajeAsiento);
                        if (await cmdUpdate.ExecuteNonQueryAsync() == 0)
                        {
                            tran.Rollback();
                            resultado.Mensaje = "No se pudo reservar un asiento (ya ocupado)";
                            return resultado;
                        }
                    }
                }

                tran.Commit();
                resultado.Exito = true;
                resultado.ID_Reserva = idReserva;
                resultado.MontoTotal = montoTotal;
                resultado.Mensaje = "Reserva creada correctamente";
                return resultado;
            }
            catch
            {
                tran.Rollback();
                resultado.Mensaje = "Error al crear la reserva";
                return resultado;
            }
        }

        public async Task<bool> CancelarAsync(int idReserva, int idUsuario, int idRol)
        {
            bool esPersonal = idRol != Entities.ReglasReserva.ROL_CLIENTE;

            using var conn = Conexion();
            await conn.OpenAsync();
            using var tran = (SqlTransaction)conn.BeginTransaction();

            try
            {
                using (var cmdCheck = conn.CreateCommand())
                {
                    cmdCheck.Transaction = tran;
                    cmdCheck.CommandText = @"SELECT COUNT(*) FROM Reservas
                                             WHERE ID_Reserva = @id
                                               AND (@esPersonal = 1 OR ID_UsuarioCreador = @idUsuario)";
                    cmdCheck.Parameters.AddWithValue("@id", idReserva);
                    cmdCheck.Parameters.AddWithValue("@esPersonal", esPersonal ? 1 : 0);
                    cmdCheck.Parameters.AddWithValue("@idUsuario", idUsuario);
                    if ((int)(await cmdCheck.ExecuteScalarAsync())! == 0)
                    {
                        tran.Rollback();
                        return false;
                    }
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tran;
                    cmd.CommandText = @"UPDATE ViajeAsientos
                                        SET Estado = 'Disponible', FechaActualizacion = SYSDATETIME()
                                        WHERE ID_ViajeAsiento IN (
                                            SELECT ID_ViajeAsiento FROM DetalleReserva WHERE ID_Reserva = @id
                                        )";
                    cmd.Parameters.AddWithValue("@id", idReserva);
                    await cmd.ExecuteNonQueryAsync();
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tran;
                    cmd.CommandText = @"UPDATE Reservas SET Estado = 'Cancelada', FechaModificacion = SYSDATETIME()
                                        WHERE ID_Reserva = @id AND Estado IN ('Pendiente', 'Confirmada')";
                    cmd.Parameters.AddWithValue("@id", idReserva);
                    if (await cmd.ExecuteNonQueryAsync() == 0)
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
                return false;
            }
        }

        private class PasajeroPendiente
        {
            public int ID_ViajeAsiento { get; set; }
            public int ID_Pasajero { get; set; }
            public decimal Precio { get; set; }
        }
    }
}
