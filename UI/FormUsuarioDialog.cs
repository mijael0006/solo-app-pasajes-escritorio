using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BL;
using Entities;

namespace UI
{
    public partial class FormUsuarioDialog : Form
    {
        private readonly RepositorioFactory _factory;
        private readonly int? _idUsuario;
        private Usuario? _original;

        public FormUsuarioDialog(RepositorioFactory factory, int? idUsuario)
        {
            InitializeComponent();
            _factory = factory;
            _idUsuario = idUsuario;
        }

        private async void FormUsuarioDialog_Shown(object sender, EventArgs e)
        {
            try
            {
                var roles = (await _factory.Rol().ObtenerTodosAsync()).Where(r => r.Estado).ToList();
                cmbRol.DisplayMember = "NombreRol";
                cmbRol.ValueMember = "ID_Rol";
                cmbRol.DataSource = roles;

                if (_idUsuario.HasValue)
                {
                    Text = "Editar usuario";
                    _original = await _factory.Usuario().ObtenerPorIdAsync(_idUsuario.Value);
                    if (_original == null)
                    {
                        GrillaUtil.MostrarError("El usuario no existe.");
                        Close();
                        return;
                    }

                    txtNombre.Text = _original.Nombre;
                    txtApellido.Text = _original.Apellido;
                    txtCorreo.Text = _original.Correo;
                    txtTelefono.Text = _original.Telefono ?? string.Empty;
                    cmbEstado.SelectedIndex = _original.Estado ? 0 : 1;
                    cmbRol.SelectedValue = _original.ID_Rol;
                    lblPassword.Text = "Nueva contraseña (opcional)";
                }
                else
                {
                    Text = "Nuevo usuario";
                    cmbEstado.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("No se pudo preparar el formulario.\n\n" + ex.Message);
                Close();
            }
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var nombre = txtNombre.Text.Trim();
                var apellido = txtApellido.Text.Trim();
                var correo = txtCorreo.Text.Trim();
                var telefono = txtTelefono.Text.Trim();
                var estado = cmbEstado.SelectedIndex == 0;
                var password = txtPassword.Text;

                if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido) || string.IsNullOrWhiteSpace(correo))
                {
                    GrillaUtil.MostrarError("Nombre, apellido y correo son obligatorios.");
                    return;
                }
                if (cmbRol.SelectedValue == null)
                {
                    GrillaUtil.MostrarError("Seleccione un rol.");
                    return;
                }

                var usuario = _idUsuario.HasValue
                    ? _original!
                    : new Usuario { FechaCreacion = DateTime.Now };

                usuario.Nombre = nombre;
                usuario.Apellido = apellido;
                usuario.Correo = correo;
                usuario.Telefono = string.IsNullOrWhiteSpace(telefono) ? null : telefono;
                usuario.Estado = estado;
                usuario.ID_Rol = (int)cmbRol.SelectedValue;

                if (!string.IsNullOrWhiteSpace(password))
                    usuario.PasswordHash = SeguridadPassword.Hash(password);
                else if (!_idUsuario.HasValue)
                {
                    GrillaUtil.MostrarError("La contraseña es obligatoria.");
                    return;
                }

                var ok = _idUsuario.HasValue
                    ? await _factory.Usuario().ActualizarAsync(usuario)
                    : await _factory.Usuario().GuardarAsync(usuario);

                if (!ok)
                {
                    GrillaUtil.MostrarError("No se pudo guardar el usuario.");
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("Ocurrió un error al guardar.\n\n" + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}