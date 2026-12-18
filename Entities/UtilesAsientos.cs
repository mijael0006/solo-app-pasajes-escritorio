namespace Entities
{
    /// <summary>
    /// Reglas de soporte para asientos físicos de un bus.
    /// Sin dependencias externas para poder usarse en pruebas unitarias y en todas las capas.
    /// </summary>
    public static class UtilesAsientos
    {
        public static readonly string[] TiposAsientoValidos =
        {
            "Standard",
            "Semicama",
            "Cama Executivo",
            "VIP"
        };

        public static bool EsTipoAsientoValido(string tipo) =>
            tipo != null && System.Array.IndexOf(TiposAsientoValidos, tipo) >= 0;

        public static int AsientosPiso1(int capacidad, int pisos) =>
            pisos == 2 ? (capacidad + 1) / 2 : capacidad;

        public static int PisoDelAsiento(int numeroAsiento, int capacidad, int pisos) =>
            numeroAsiento <= AsientosPiso1(capacidad, pisos) ? 1 : 2;
    }
}