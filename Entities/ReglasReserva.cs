using System;
using System.Collections.Generic;

namespace Entities
{
    /// <summary>
    /// Reglas de negocio de reservas. Sin dependencias externas (unit-test friendly).
    /// </summary>
    public static class ReglasReserva
    {
        public const int ROL_CLIENTE = 4;

        public static readonly string[] EstadosReservaValidos = { "Pendiente", "Confirmada", "Pagada", "Cancelada" };
        public static readonly string[] EstadosCancelables = { "Pendiente", "Confirmada" };
        public static readonly string[] EstadosPagables = { "Pendiente", "Confirmada" };
        public static readonly string[] TiposDocumentoValidos = { "DNI", "CE", "PASAPORTE" };

        public static bool EsEstadoValido(string estado) =>
            estado != null && Array.IndexOf(EstadosReservaValidos, estado) >= 0;

        public static bool EsEstadoCancelable(string estado) =>
            estado != null && Array.IndexOf(EstadosCancelables, estado) >= 0;

        public static bool EsEstadoPagable(string estado) =>
            estado != null && Array.IndexOf(EstadosPagables, estado) >= 0;

        public static bool EsTipoDocumentoValido(string? tipoDocumento) =>
            tipoDocumento != null && Array.IndexOf(TiposDocumentoValidos, tipoDocumento) >= 0;

        public static bool EsRolInterno(int idRol) => idRol != ROL_CLIENTE;

        public static bool EsAdministrador(int idRol) => idRol == 1;

        public static bool TieneAsientosDuplicados(IEnumerable<int> idViajeAsientos)
        {
            var ids = idViajeAsientos as int[] ?? new List<int>(idViajeAsientos).ToArray();
            var unicos = new List<int>();
            foreach (var id in ids)
            {
                if (!unicos.Contains(id))
                    unicos.Add(id);
            }
            return unicos.Count != ids.Length;
        }

        public static bool PasajeroValido(string? nombre, string? apellido, string? numeroDocumento, string? tipoDocumento)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return false;
            if (string.IsNullOrWhiteSpace(apellido)) return false;
            if (string.IsNullOrWhiteSpace(numeroDocumento)) return false;
            if (string.IsNullOrWhiteSpace(tipoDocumento)) return false;
            return true;
        }
    }
}