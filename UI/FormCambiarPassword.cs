using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using BL;

namespace UI
{
    public partial class FormCambiarPassword : Form
    {
        private readonly RepositorioFactory _factory;

        public FormCambiarPassword(RepositorioFactory factory)
        {
            InitializeComponent();
            _factory = factory;
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            var actual = txtActual.Text;
            var nueva = txtNueva.Text;
            var confirmacion = txtConfirmacion.Text;

            if (string.IsNullOrWhiteSpace(actual))
            {
                GrillaUtil.MostrarError("Ingrese la contraseña actual.");
                return;
            }
            if (nueva.Length < 6)
            {
                GrillaUtil.MostrarError("La nueva contraseña debe tener al menos 6 caracteres.");
                return;
            }
            if (nueva != confirmacion)
            {
                GrillaUtil.MostrarError("La confirmación no coincide con la nueva contraseña.");
                return;
            }

            btnGuardar.Enabled = false;
            try
            {
                var repo = _factory.Usuario();
                var usuario = await repo.ObtenerPorCorreoAsync(_factory.Sesion.Correo);
                if (usuario == null)
                {
                    GrillaUtil.MostrarError("No se encontró el usuario.");
                    return;
                }

                if (!SeguridadPassword.Verificar(actual, usuario.PasswordHash))
                {
                    GrillaUtil.MostrarError("La contraseña actual es incorrecta.");
                    return;
                }

                usuario.PasswordHash = SeguridadPassword.Hash(nueva);
                var ok = await repo.ActualizarAsync(usuario);
                if (!ok)
                {
                    GrillaUtil.MostrarError("No se pudo actualizar la contraseña.");
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("Ocurrió un error al actualizar la contraseña.\n\n" + ex.Message);
            }
            finally
            {
                btnGuardar.Enabled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}