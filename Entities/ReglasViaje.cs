using System;

namespace Entities
{
    /// <summary>
    /// Estados permitidos de un viaje. Sin dependencias externas (unit-test friendly).
    /// </summary>
    public static class ReglasViaje
    {
        public static readonly string[] EstadosValidos = { "Programado", "En Ruta", "Completado", "Cancelado" };

        public static bool EsEstadoValido(string estado) =>
            estado != null && Array.IndexOf(EstadosValidos, estado) >= 0;

        public static bool PrecioEspecialValido(decimal? precio) =>
            !precio.HasValue || precio.Value >= 0;

        public static DateTime CalcularLlegadaPorDuracion(DateTime salida, decimal duracionHoras) =>
            salida.AddHours((double)duracionHoras);

        public static bool LlegadaValida(DateTime salida, DateTime llegada) =>
            llegada > salida;
    }
}