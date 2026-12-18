using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class FormBuses : FormBaseBase
    {
        public FormBuses()
        {
            InitializeComponent();
        }

        private void FormBuses_Shown(object sender, EventArgs e)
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
                var lista = await Factory.Bus().ObtenerTablaAsync();
                GrillaUtil.Cargar(grilla, lista.ToList());
                if (grilla.Columns.Count == 0)
                    return;
                grilla.Columns["ID_Bus"].Visible = false;
                grilla.Columns["CantidadAsientos"].HeaderText = "Asientos";
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("No se pudieron cargar los buses.\n\n" + ex.Message);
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

            using var dlg = new FormBusDialog(Factory, null);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                await RecargarAsync();
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            if (Factory == null || grilla.CurrentRow == null)
                return;

            int id = (int)grilla.CurrentRow.Cells["ID_Bus"].Value;
            using var dlg = new FormBusDialog(Factory, id);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                await RecargarAsync();
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (Factory == null || grilla.CurrentRow == null)
                return;

            var placa = grilla.CurrentRow.Cells["Placa"].Value?.ToString() ?? "";
            if (!GrillaUtil.Confirmar($"¿Eliminar el bus '{placa}'?"))
                return;

            try
            {
                int id = (int)grilla.CurrentRow.Cells["ID_Bus"].Value;
                if (await Factory.Bus().TieneViajesAsync(id))
                {
                    GrillaUtil.MostrarError("El bus tiene viajes asociados y no puede eliminarse.");
                    return;
                }

                var ok = await Factory.Bus().EliminarAsync(id);
                if (ok)
                    await RecargarAsync();
                else
                    GrillaUtil.MostrarError("No se pudo eliminar el bus.");
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("Ocurrió un error al eliminar.\n\n" + ex.Message);
            }
        }

        private async void btnRecargar_Click(object sender, EventArgs e) => await RecargarAsync();
    }
}