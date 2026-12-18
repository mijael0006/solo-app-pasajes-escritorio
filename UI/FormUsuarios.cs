using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class FormUsuarios : FormBaseBase
    {
        public FormUsuarios()
        {
            InitializeComponent();
        }

        private async void FormUsuarios_Shown(object sender, EventArgs e)
        {
            await RecargarAsync();
        }

        private async Task RecargarAsync()
        {
            if (Factory == null)
                return;

            btnRecargar.Enabled = false;
            try
            {
                grilla.DataSource = null;
                var lista = await Factory.Usuario().ObtenerConRolAsync(txtBuscar.Text.Trim());
                GrillaUtil.Cargar(grilla, lista.ToList());
                grilla.Columns["PasswordHash"].Visible = false;
                grilla.Columns["ID_Usuario"].Visible = false;
                grilla.Columns["FechaCreacion"].Visible = false;
                grilla.Columns["FechaModificacion"].Visible = false;
                grilla.Columns["NombreRol"].HeaderText = "Rol";
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("No se pudieron cargar los usuarios.\n\n" + ex.Message);
            }
            finally
            {
                btnRecargar.Enabled = true;
            }
        }

        private async void btnNuevo_Click(object sender, EventArgs e)
        {
            if (Factory == null)
                return;

            using var dlg = new FormUsuarioDialog(Factory, null);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                await RecargarAsync();
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            if (Factory == null || grilla.CurrentRow == null)
                return;

            int id = (int)grilla.CurrentRow.Cells["ID_Usuario"].Value;
            using var dlg = new FormUsuarioDialog(Factory, id);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                await RecargarAsync();
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (Factory == null || grilla.CurrentRow == null)
                return;

            var correo = grilla.CurrentRow.Cells["Correo"].Value?.ToString() ?? "";
            if (!GrillaUtil.Confirmar($"¿Eliminar al usuario '{correo}'?"))
                return;

            try
            {
                int id = (int)grilla.CurrentRow.Cells["ID_Usuario"].Value;
                if (id == Factory.Sesion.ID_Usuario)
                {
                    GrillaUtil.MostrarError("No puede eliminarse a sí mismo.");
                    return;
                }

                var ok = await Factory.Usuario().EliminarAsync(id);
                if (ok)
                    await RecargarAsync();
                else
                    GrillaUtil.MostrarError("No se pudo eliminar el usuario.");
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("Ocurrió un error al eliminar.\n\n" + ex.Message);
            }
        }

        private async void btnBuscar_Click(object sender, EventArgs e) => await RecargarAsync();

        private void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnBuscar.PerformClick();
                e.SuppressKeyPress = true;
            }
        }
    }
}