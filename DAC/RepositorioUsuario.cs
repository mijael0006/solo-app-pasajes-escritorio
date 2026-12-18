using System.Collections.Generic;
using System.Threading.Tasks;
using Entities;
using System.Data.SqlClient;

namespace DAC
{
    public class RepositorioUsuario : IUsuarioRepositorio
    {
        private readonly ISqlConfiguration _config;

        public RepositorioUsuario(ISqlConfiguration config) => _config = config;

        private SqlConnection Conexion() => new SqlConnection(_config.GetConnectionString());

        private static Usuario Mapear(SqlDataReader r)
        {
            return new Usuario
            {
                ID_Usuario = r.GetInt32(r.GetOrdinal("ID_Usuario")),
                ID_Rol = r.GetInt32(r.GetOrdinal("ID_Rol")),
                Nombre = r.GetString(r.GetOrdinal("Nombre")),
                Apellido = r.GetString(r.GetOrdinal("Apellido")),
                Correo = r.GetString(r.GetOrdinal("Correo")),
                PasswordHash = r.IsDBNull(r.GetOrdinal("PasswordHash")) ? null : (byte[])r["PasswordHash"],
                Telefono = r.IsDBNull(r.GetOrdinal("Telefono")) ? null : r.GetString(r.GetOrdinal("Telefono")),
                Estado = r.GetBoolean(r.GetOrdinal("Estado")),
                FechaCreacion = r.GetDateTime(r.GetOrdinal("FechaCreacion"))
            };
        }

        public async Task<IEnumerable<Usuario>> ObtenerTodosAsync()
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Usuarios ORDER BY Nombre";
            var lista = new List<Usuario>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(Mapear(reader));
            return lista;
        }

        public async Task<IEnumerable<Usuario>> ObtenerConRolAsync(string busqueda = "")
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT u.ID_Usuario, u.ID_Rol, u.Nombre, u.Apellido, u.Correo, u.PasswordHash, u.Telefono, u.Estado, u.FechaCreacion,
                                       r.NombreRol
                                FROM Usuarios u
                                INNER JOIN Roles r ON u.ID_Rol = r.ID_Rol
                                WHERE (@busqueda = '' OR u.Nombre LIKE @filtro OR u.Apellido LIKE @filtro OR u.Correo LIKE @filtro)
                                ORDER BY u.Nombre, u.Apellido";
            cmd.Parameters.AddWithValue("@busqueda", busqueda ?? "");
            cmd.Parameters.AddWithValue("@filtro", $"%{busqueda}%");
            var lista = new List<Usuario>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var u = Mapear(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("NombreRol")))
                    u.NombreRol = reader.GetString(reader.GetOrdinal("NombreRol"));
                lista.Add(u);
            }
            return lista;
        }

        public async Task<Usuario?> ObtenerPorIdAsync(int id)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Usuarios WHERE ID_Usuario = @id";
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? Mapear(reader) : null;
        }

        public async Task<Usuario?> ObtenerPorCorreoAsync(string correo)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Usuarios WHERE Correo = @correo";
            cmd.Parameters.AddWithValue("@correo", correo);
            using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? Mapear(reader) : null;
        }

        public async Task<bool> GuardarAsync(Usuario entidad)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Usuarios (ID_Rol, Nombre, Apellido, Correo, PasswordHash, Telefono, Estado, FechaCreacion)
                                VALUES (@idRol, @nombre, @apellido, @correo, @passwordHash, @telefono, @estado, @fechaCreacion)";
            cmd.Parameters.AddWithValue("@idRol", entidad.ID_Rol);
            cmd.Parameters.AddWithValue("@nombre", entidad.Nombre);
            cmd.Parameters.AddWithValue("@apellido", entidad.Apellido);
            cmd.Parameters.AddWithValue("@correo", entidad.Correo);
            cmd.Parameters.AddWithValue("@passwordHash", SqlHelper.Nulo(entidad.PasswordHash));
            cmd.Parameters.AddWithValue("@telefono", SqlHelper.Nulo(entidad.Telefono));
            cmd.Parameters.AddWithValue("@estado", entidad.Estado);
            cmd.Parameters.AddWithValue("@fechaCreacion", entidad.FechaCreacion);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> ActualizarAsync(Usuario entidad)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"UPDATE Usuarios SET ID_Rol = @idRol, Nombre = @nombre, Apellido = @apellido,
                                Correo = @correo, PasswordHash = @passwordHash, Telefono = @telefono,
                                Estado = @estado, FechaModificacion = @fechaModificacion
                                WHERE ID_Usuario = @id";
            cmd.Parameters.AddWithValue("@id", entidad.ID_Usuario);
            cmd.Parameters.AddWithValue("@idRol", entidad.ID_Rol);
            cmd.Parameters.AddWithValue("@nombre", entidad.Nombre);
            cmd.Parameters.AddWithValue("@apellido", entidad.Apellido);
            cmd.Parameters.AddWithValue("@correo", entidad.Correo);
            cmd.Parameters.AddWithValue("@passwordHash", SqlHelper.Nulo(entidad.PasswordHash));
            cmd.Parameters.AddWithValue("@telefono", SqlHelper.Nulo(entidad.Telefono));
            cmd.Parameters.AddWithValue("@estado", entidad.Estado);
            cmd.Parameters.AddWithValue("@fechaModificacion", SqlHelper.Nulo(entidad.FechaModificacion));
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Usuarios WHERE ID_Usuario = @id";
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}