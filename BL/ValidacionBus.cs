namespace BL
{
    /// <summary>Validación de un bus antes de persistirlo.</summary>
    public static class ValidacionBus
    {
        public static readonly string[] EstadosValidos = { "Activo", "Mantenimiento", "Inactivo" };

        public static bool Validar(string placa, string marca, string modelo, int capacidadTotal,
            int cantidadPisos, string tipoAsiento, string estado, out string mensaje)
        {
            mensaje = string.Empty;

            if (string.IsNullOrWhiteSpace(placa))
                mensaje = "La placa es obligatoria";
            else if (string.IsNullOrWhiteSpace(marca))
                mensaje = "La marca es obligatoria";
            else if (string.IsNullOrWhiteSpace(modelo))
                mensaje = "El modelo es obligatorio";
            else if (capacidadTotal <= 0)
                mensaje = "La capacidad debe ser mayor a 0";
            else if (cantidadPisos != 1 && cantidadPisos != 2)
                mensaje = "La cantidad de pisos debe ser 1 o 2";
            else if (!Entities.UtilesAsientos.EsTipoAsientoValido(tipoAsiento))
                mensaje = "El tipo de asiento no es válido";
            else if (string.IsNullOrEmpty(estado) || System.Array.IndexOf(EstadosValidos, estado) < 0)
                mensaje = "El estado no es válido";

            return string.IsNullOrEmpty(mensaje);
        }
    }
}