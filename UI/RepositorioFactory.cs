using System;
using DAC;
using BL;

namespace UI
{
    /// <summary>
    /// Punto de composición de la UI: crea los repositorios a partir de la cadena
    /// de conexión y conserva la sesión activa. Permite inyectar dependencias en
    /// las capas de forma centralizada.
    /// </summary>
    public class RepositorioFactory
    {
        private readonly ISqlConfiguration _config;

        public RepositorioFactory(string connectionString)
        {
            _config = new SqlConfiguration(connectionString);
        }

        public Sesion Sesion { get; set; } = new Sesion();

        public IUsuarioRepositorio Usuario() => new RepositorioUsuario(_config);
        public IRolRepositorio Rol() => new RepositorioRol(_config);
        public IBusRepositorio Bus() => new RepositorioBus(_config);
        public IRutaRepositorio Ruta() => new RepositorioRuta(_config);
        public IViajeRepositorio Viaje() => new RepositorioViaje(_config);
        public IReservaRepositorio Reserva() => new RepositorioReserva(_config);
        public IPagoRepositorio Pago() => new RepositorioPago(_config);
        public IReporteRepositorio Reporte() => new RepositorioReporte(_config);
    }
}