using System.Collections.Generic;
using System.Threading.Tasks;
using Entities;
using System.Data.SqlClient;

namespace DAC
{
    public class RepositorioRol : IRolRepositorio
    {
        private readonly ISqlConfiguration _config;

        public RepositorioRol(ISqlConfiguration config) => _config = config;

        private SqlConnection Conexion() => new SqlConnection(_config.GetConnectionString());

        private static Rol Mapear(SqlDataReader r)
        {
            return new Rol
            {
                ID_Rol = r.GetInt32(r.GetOrdinal("ID_Rol")),
                NombreRol = r.GetString(r.GetOrdinal("NombreRol")),
                Descripcion = r.IsDBNull(r.GetOrdinal("Descripcion")) ? null : r.GetString(r.GetOrdinal("Descripcion")),
                Estado = r.GetBoolean(r.GetOrdinal("Estado"))
            };
        }

        public async Task<IEnumerable<Rol>> ObtenerTodosAsync()
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Roles ORDER BY NombreRol";
            var lista = new List<Rol>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(Mapear(reader));
            return lista;
        }

        public async Task<Rol?> ObtenerPorIdAsync(int id)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Roles WHERE ID_Rol = @id";
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? Mapear(reader) : null;
        }

        public async Task<Rol?> ObtenerPorNombreAsync(string nombreRol)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Roles WHERE NombreRol = @nombre";
            cmd.Parameters.AddWithValue("@nombre", nombreRol);
            using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? Mapear(reader) : null;
        }

        public async Task<bool> GuardarAsync(Rol entidad)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Roles (NombreRol, Descripcion, Estado) VALUES (@nombre, @descripcion, @estado)";
            cmd.Parameters.AddWithValue("@nombre", entidad.NombreRol);
            cmd.Parameters.AddWithValue("@descripcion", SqlHelper.Nulo(entidad.Descripcion));
            cmd.Parameters.AddWithValue("@estado", entidad.Estado);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> ActualizarAsync(Rol entidad)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Roles SET NombreRol = @nombre, Descripcion = @descripcion, Estado = @estado WHERE ID_Rol = @id";
            cmd.Parameters.AddWithValue("@id", entidad.ID_Rol);
            cmd.Parameters.AddWithValue("@nombre", entidad.NombreRol);
            cmd.Parameters.AddWithValue("@descripcion", SqlHelper.Nulo(entidad.Descripcion));
            cmd.Parameters.AddWithValue("@estado", entidad.Estado);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            using var conn = Conexion();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Roles WHERE ID_Rol = @id";
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}