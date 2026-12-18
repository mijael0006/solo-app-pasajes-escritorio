using System.Windows.Forms;

namespace UI
{
    /// <summary>
    /// Formulario base de la aplicación: recibe la cadena de conexión y el factory
    /// compartido (que incluye la sesión activa) cuando se abre desde FormPrincipal.
    /// </summary>
    public class FormBaseBase : Form
    {
        protected string Cadena { get; private set; } = string.Empty;
        protected RepositorioFactory? Factory { get; private set; }

        public void AsignarContexto(string connectionString, RepositorioFactory factory)
        {
            Cadena = connectionString;
            Factory = factory;
        }
    }
}