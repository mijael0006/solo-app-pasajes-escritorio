using System.Threading.Tasks;
using System.Data.SqlClient;

namespace DAC
{
    public class RepositorioPago : IPagoRepositorio
    {
        private readonly ISqlConfiguration _config;

        public RepositorioPago(ISqlConfiguration config) => _config = config;

        private SqlConnection Conexion() => new SqlConnection(_config.GetConnectionString());

        public async Task<ResultadoRegistrarPago> RegistrarAsync(int idReserva, int idUsuario, int idRol, string metodoPago, string? codigoTransaccion)
        {
            var resultado = new ResultadoRegistrarPago { Exito = false };
            bool esPersonal = idRol != Entities.ReglasReserva.ROL_CLIENTE;

            using var conn = Conexion();
            await conn.OpenAsync();
            using var tran = (SqlTransaction)conn.BeginTransaction();

            try
            {
                decimal montoTotal;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tran;
                    cmd.CommandText = @"SELECT MontoTotal FROM Reservas WITH (UPDLOCK, ROWLOCK)
                                        WHERE ID_Reserva = @id AND Estado IN ('Pendiente', 'Confirmada')
                                          AND (@esPersonal = 1 OR ID_UsuarioCreador = @idUsuario)";
                    cmd.Parameters.AddWithValue("@id", idReserva);
                    cmd.Parameters.AddWithValue("@esPersonal", esPersonal ? 1 : 0);
                    cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

                    object? valor = await cmd.ExecuteScalarAsync();
                    if (valor == null)
                    {
                        resultado.Mensaje = "La reserva no existe o ya no puede pagarse";
                        return resultado;
                    }
                    montoTotal = (decimal)valor;
                }

                int idPago;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tran;
                    cmd.CommandText = @"INSERT INTO Pagos (ID_Reserva, FechaPago, Monto, MetodoPago, CodigoTransaccion, Estado)
                                        VALUES (@id, SYSDATETIME(), @monto, @metodo, @codigo, 'Completado');
                                        SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    cmd.Parameters.AddWithValue("@id", idReserva);
                    cmd.Parameters.AddWithValue("@monto", montoTotal);
                    cmd.Parameters.AddWithValue("@metodo", metodoPago);
                    cmd.Parameters.AddWithValue("@codigo", SqlHelper.Nulo(codigoTransaccion));
                    idPago = (int)(await cmd.ExecuteScalarAsync())!;
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tran;
                    cmd.CommandText = @"UPDATE Reservas SET Estado = 'Pagada', FechaModificacion = SYSDATETIME()
                                        WHERE ID_Reserva = @id";
                    cmd.Parameters.AddWithValue("@id", idReserva);
                    await cmd.ExecuteNonQueryAsync();
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tran;
                    cmd.CommandText = @"UPDATE ViajeAsientos SET Estado = 'Vendido', FechaActualizacion = SYSDATETIME()
                                        WHERE ID_ViajeAsiento IN (
                                            SELECT ID_ViajeAsiento FROM DetalleReserva WHERE ID_Reserva = @id
                                        )";
                    cmd.Parameters.AddWithValue("@id", idReserva);
                    await cmd.ExecuteNonQueryAsync();
                }

                tran.Commit();
                resultado.Exito = true;
                resultado.ID_Pago = idPago;
                resultado.Monto = montoTotal;
                resultado.Mensaje = "Pago registrado correctamente";
                return resultado;
            }
            catch
            {
                tran.Rollback();
                resultado.Mensaje = "Error al registrar el pago";
                return resultado;
            }
        }
    }
}
