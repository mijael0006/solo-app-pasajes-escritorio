using System;
using System.Windows.Forms;

namespace UI
{
    public partial class FormPerfil : FormBaseBase
    {
        public FormPerfil()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            var sesion = Factory?.Sesion;
            if (sesion == null)
                return;

            txtNombre.Text = sesion.NombreCompleto;
            txtCorreo.Text = sesion.Correo;
            txtTelefono.Text = sesion.Telefono;
            txtRol.Text = sesion.NombreRol;
        }

        private void btnCerrar_Click(object sender, EventArgs e) => Close();

        private void btnCambiarPassword_Click(object sender, EventArgs e)
        {
            if (Factory == null)
                return;

            using var dlg = new FormCambiarPassword(Factory);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                GrillaUtil.MostrarInfo("Contraseña actualizada.");
        }
    }
}