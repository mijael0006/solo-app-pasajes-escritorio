using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using BL;

namespace UI
{
    public partial class FormLogin : Form
    {
        private readonly AutenticacionServicio _autenticacion;
        private readonly string _connectionString;

        public FormLogin(string connectionString)
        {
            InitializeComponent();
            _connectionString = connectionString;
            _autenticacion = new AutenticacionServicio(connectionString);
        }

        private async void btnIngresar_Click(object sender, EventArgs e)
        {
            btnIngresar.Enabled = false;
            lblMensaje.Text = "Validando...";
            try
            {
                var resultado = await _autenticacion.LoginAsync(txtCorreo.Text, txtPassword.Text);
                if (resultado.Exito && resultado.Sesion != null)
                {
                    lblMensaje.Text = string.Empty;
                    var principal = new FormPrincipal(_connectionString, resultado.Sesion);
                    Hide();
                    principal.ShowDialog(this);
                    txtPassword.Clear();
                    txtCorreo.Focus();
                    Show();
                }
                else
                {
                    lblMensaje.Text = resultado.Mensaje;
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "No se pudo iniciar sesión";
                GrillaUtil.MostrarError("No se pudo iniciar sesión.\n\n" + ex.Message);
            }
            finally
            {
                btnIngresar.Enabled = true;
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnIngresar.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private void txtCorreo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPassword.Focus();
                e.SuppressKeyPress = true;
            }
        }
    }
}