using System;

namespace BL
{
    /// <summary>Validación de una ruta antes de persistirla.</summary>
    public static class ValidacionRuta
    {
        public static bool Validar(string origen, string destino, decimal duracionEstimadaHours,
            decimal precioBase, out string mensaje)
        {
            mensaje = string.Empty;

            if (string.IsNullOrWhiteSpace(origen))
                mensaje = "El origen es obligatorio";
            else if (string.IsNullOrWhiteSpace(destino))
                mensaje = "El destino es obligatorio";
            else if (string.Equals(origen.Trim(), destino.Trim(), StringComparison.OrdinalIgnoreCase))
                mensaje = "El origen y el destino deben ser diferentes";
            else if (duracionEstimadaHours <= 0)
                mensaje = "La duración estimada debe ser mayor a 0";
            else if (precioBase < 0)
                mensaje = "El precio base no puede ser negativo";

            return string.IsNullOrEmpty(mensaje);
        }
    }
}