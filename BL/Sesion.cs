using System;

namespace BL
{
    /// <summary>Estado de sesión de la aplicación de escritorio.</summary>
    public class Sesion
    {
        public int ID_Usuario { get; set; }
        public int ID_Rol { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string NombreRol { get; set; } = string.Empty;

        public string NombreCompleto => $"{Nombre} {Apellido}".Trim();

        public bool EsRolInterno => Entities.ReglasReserva.EsRolInterno(ID_Rol);
        public bool EsAdministrador => Entities.ReglasReserva.EsAdministrador(ID_Rol);
        public bool Puede(Modulo modulo) => PermisosServicio.PuedeVer(modulo, ID_Rol);
    }
}