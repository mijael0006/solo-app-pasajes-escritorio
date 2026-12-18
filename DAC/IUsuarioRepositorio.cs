using System.Collections.Generic;
using System.Threading.Tasks;
using Entities;

namespace DAC
{
    public interface IUsuarioRepositorio : IRepositorio<Usuario>
    {
        Task<Usuario?> ObtenerPorCorreoAsync(string correo);
        Task<IEnumerable<Usuario>> ObtenerConRolAsync(string busqueda = "");
    }
}