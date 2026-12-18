using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class FormRutas : FormBaseBase
    {
        public FormRutas()
        {
            InitializeComponent();
        }

        private void FormRutas_Shown(object sender, EventArgs e)
        {
            _ = RecargarAsync();
        }

        private async Task RecargarAsync()
        {
            if (Factory == null)
                return;

            btnRecargar.Enabled = false;
            try
            {
                var lista = await Factory.Ruta().ObtenerTodosAsync();
                GrillaUtil.Cargar(grilla, lista.Where(r => r.Estado).ToList());
                if (grilla.Columns.Count == 0)
                    return;
                grilla.Columns["ID_Ruta"].Visible = false;
                grilla.Columns["FechaCreacion"].Visible = false;
                grilla.Columns["FechaModificacion"].Visible = false;
                grilla.Columns["DuracionEstimadaHours"].HeaderText = "Duración (h)";
                grilla.Columns["PrecioBase"].HeaderText = "Precio base";
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("No se pudieron cargar las rutas.\n\n" + ex.Message);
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

            using var dlg = new FormRutaDialog(Factory, null);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                await RecargarAsync();
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            if (Factory == null || grilla.CurrentRow == null)
                return;

            int id = (int)grilla.CurrentRow.Cells["ID_Ruta"].Value;
            using var dlg = new FormRutaDialog(Factory, id);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                await RecargarAsync();
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (Factory == null || grilla.CurrentRow == null)
                return;

            var origen = grilla.CurrentRow.Cells["Origen"].Value?.ToString() ?? "";
            var destino = grilla.CurrentRow.Cells["Destino"].Value?.ToString() ?? "";
            if (!GrillaUtil.Confirmar($"¿Eliminar la ruta '{origen} → {destino}'?"))
                return;

            try
            {
                int id = (int)grilla.CurrentRow.Cells["ID_Ruta"].Value;
                var ok = await Factory.Ruta().EliminarAsync(id);
                if (ok)
                    await RecargarAsync();
                else
                    GrillaUtil.MostrarError("No se pudo eliminar la ruta (puede tener viajes asociados).");
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("Ocurrió un error al eliminar.\n\n" + ex.Message);
            }
        }

        private async void btnRecargar_Click(object sender, EventArgs e) => await RecargarAsync();
    }
}