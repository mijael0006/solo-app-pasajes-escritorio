using System.Threading.Tasks;

namespace BL
{
    /// <summary>
    /// Abstracción del servicio de autenticación para permitir inyección de
    /// dependencias y pruebas unitarias con repositorios simulados (mocks).
    /// </summary>
    public interface IAutenticacionServicio
    {
        Task<ResultadoLogin> LoginAsync(string correo, string password);
    }
}