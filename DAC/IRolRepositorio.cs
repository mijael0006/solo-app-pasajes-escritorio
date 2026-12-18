using System.Collections.Generic;
using System.Threading.Tasks;
using Entities;

namespace DAC
{
    public interface IRolRepositorio : IRepositorio<Rol>
    {
        Task<Rol?> ObtenerPorNombreAsync(string nombreRol);
    }
}