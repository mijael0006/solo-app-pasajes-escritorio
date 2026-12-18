using System;
using System.Windows.Forms;
using BL;

namespace UI
{
    public partial class FormPrincipal : Form
    {
        private readonly string _connectionString;
        private readonly RepositorioFactory _factory;

        public FormPrincipal(string connectionString, Sesion sesion)
        {
            InitializeComponent();
            _connectionString = connectionString;
            _factory = new RepositorioFactory(connectionString);
            _factory.Sesion = sesion;

            lblBienvenida.Text = "Bienvenido: " + sesion.NombreCompleto + "  (" + sesion.NombreRol + ")";

            ConfigurarPermisos(sesion);
        }

        private void ConfigurarPermisos(Sesion sesion)
        {
            btnReportes.Visible = sesion.Puede(Modulo.Reportes);
            btnBuses.Visible = sesion.Puede(Modulo.Buses);
            btnRutas.Visible = sesion.Puede(Modulo.Rutas);
            btnUsuarios.Visible = sesion.Puede(Modulo.Usuarios);

            lblReportes.Visible = btnReportes.Visible;
            lblBuses.Visible = btnBuses.Visible;
            lblRutas.Visible = btnRutas.Visible;
            lblUsuarios.Visible = btnUsuarios.Visible;
        }

        private void AbrirForm<T>(Form formulario) where T : Form
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f.GetType() == typeof(T))
                {
                    f.WindowState = FormWindowState.Normal;
                    f.BringToFront();
                    return;
                }
            }

            if (formulario is FormBaseBase baseForm)
                baseForm.AsignarContexto(_connectionString, _factory);

            formulario.MdiParent = this;
            formulario.Show();
        }

        private void btnViajes_Click(object sender, EventArgs e) => AbrirForm<FormViajes>(new FormViajes());
        private void btnReservas_Click(object sender, EventArgs e) => AbrirForm<FormReservas>(new FormReservas());
        private void btnReportes_Click(object sender, EventArgs e) => AbrirForm<FormReportes>(new FormReportes());
        private void btnBuses_Click(object sender, EventArgs e) => AbrirForm<FormBuses>(new FormBuses());
        private void btnRutas_Click(object sender, EventArgs e) => AbrirForm<FormRutas>(new FormRutas());
        private void btnUsuarios_Click(object sender, EventArgs e) => AbrirForm<FormUsuarios>(new FormUsuarios());
        private void btnPerfil_Click(object sender, EventArgs e) => AbrirForm<FormPerfil>(new FormPerfil());
    }
}