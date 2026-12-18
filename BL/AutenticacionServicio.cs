using System.Threading.Tasks;
using DAC;
using Entities;

namespace BL
{
    public class AutenticacionServicio : IAutenticacionServicio
    {
        private readonly string _connectionString;
        private readonly IUsuarioRepositorio? _repoUsuario;
        private readonly IRolRepositorio? _repoRol;

        public AutenticacionServicio(string connectionString)
        {
            _connectionString = connectionString;
            var config = new SqlConfiguration(connectionString);
            _repoUsuario = new RepositorioUsuario(config);
            _repoRol = new RepositorioRol(config);
        }

        public AutenticacionServicio(IUsuarioRepositorio repoUsuario, IRolRepositorio repoRol)
        {
            _connectionString = string.Empty;
            _repoUsuario = repoUsuario;
            _repoRol = repoRol;
        }

        public async Task<ResultadoLogin> LoginAsync(string correo, string password)
        {
            var resultado = new ResultadoLogin { Exito = false };

            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(password))
            {
                resultado.Mensaje = "Ingrese correo y contraseña";
                return resultado;
            }

            var usuario = await _repoUsuario!.ObtenerPorCorreoAsync(correo.Trim());
            if (usuario == null || usuario.PasswordHash == null)
            {
                resultado.Mensaje = "Credenciales inválidas";
                return resultado;
            }

            if (!usuario.Estado)
            {
                resultado.Mensaje = "Usuario inactivo";
                return resultado;
            }

            if (!SeguridadPassword.Verificar(password, usuario.PasswordHash))
            {
                resultado.Mensaje = "Credenciales inválidas";
                return resultado;
            }

            var rol = await _repoRol!.ObtenerPorIdAsync(usuario.ID_Rol);

            resultado.Exito = true;
            resultado.Mensaje = "Bienvenido";
            resultado.Sesion = new Sesion
            {
                ID_Usuario = usuario.ID_Usuario,
                ID_Rol = usuario.ID_Rol,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Correo = usuario.Correo,
                Telefono = usuario.Telefono ?? string.Empty,
                NombreRol = rol?.NombreRol ?? string.Empty
            };
            return resultado;
        }
    }

    public class ResultadoLogin
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public Sesion? Sesion { get; set; }
    }
}