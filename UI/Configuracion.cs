using System;
using System.Configuration;

namespace UI
{
    public static class Configuracion
    {
        public const string NOMBRE_CADENA = "CadenaSql";

        public static string ObtenerCadenaSql()
        {
            var conexion = ConfigurationManager.ConnectionStrings[NOMBRE_CADENA];
            if (conexion == null || string.IsNullOrWhiteSpace(conexion.ConnectionString))
                throw new InvalidOperationException($"No se encontró la cadena de conexión '{NOMBRE_CADENA}' en el App.config.");
            return conexion.ConnectionString;
        }
    }
}