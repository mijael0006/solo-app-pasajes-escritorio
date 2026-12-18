namespace BL
{
    public enum Modulo
    {
        Viajes,
        Reservas,
        Reportes,
        Buses,
        Rutas,
        Usuarios
    }

    /// <summary>
    /// Matriz de permisos por rol de forma pura (sin dependencias), para poder
    /// probarla en unit tests sin base de datos ni UI.
    /// </summary>
    public static class PermisosServicio
    {
        public static bool PuedeVer(Modulo modulo, int idRol)
        {
            switch (modulo)
            {
                case Modulo.Viajes:
                case Modulo.Reservas:
                    return true;
                case Modulo.Reportes:
                    return Entities.ReglasReserva.EsRolInterno(idRol);
                case Modulo.Buses:
                case Modulo.Rutas:
                case Modulo.Usuarios:
                    return Entities.ReglasReserva.EsAdministrador(idRol);
                default:
                    return false;
            }
        }
    }
}