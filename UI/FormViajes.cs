using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entities;

namespace UI
{
    public partial class FormViajes : FormBaseBase
    {
        public FormViajes()
        {
            InitializeComponent();
        }

        private void FormViajes_Shown(object sender, EventArgs e)
        {
            cmbEstado.Items.Add("Todos");
            cmbEstado.Items.AddRange(ReglasViaje.EstadosValidos);
            cmbEstado.SelectedIndex = 0;
            _ = RecargarAsync();
        }

        private async Task RecargarAsync()
        {
            if (Factory == null)
                return;

            btnRecargar.Enabled = false;
            try
            {
                var estado = cmbEstado.SelectedIndex <= 0 ? "" : cmbEstado.SelectedItem.ToString();
                var lista = await Factory.Viaje().ObtenerTablaAsync(estado, txtOrigen.Text.Trim(), txtDestino.Text.Trim());
                GrillaUtil.Cargar(grilla, lista.ToList());
                if (grilla.Columns.Count == 0)
                    return;
                grilla.Columns["ID_Viaje"].Visible = false;
                grilla.Columns["Ruta"].HeaderText = "Ruta (origen → destino)";
                grilla.Columns["Placa"].HeaderText = "Bus";
                grilla.Columns["Precio"].HeaderText = "Precio";
                grilla.Columns["AsientosOcupados"].HeaderText = "Ocupados";
                grilla.Columns["AsientosDisponibles"].HeaderText = "Disponibles";
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("No se pudieron cargar los viajes.\n\n" + ex.Message);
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

            using var dlg = new FormViajeDialog(Factory, null);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                await RecargarAsync();
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            if (Factory == null || grilla.CurrentRow == null)
                return;

            int id = (int)grilla.CurrentRow.Cells["ID_Viaje"].Value;
            using var dlg = new FormViajeDialog(Factory, id);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                await RecargarAsync();
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (Factory == null || grilla.CurrentRow == null)
                return;

            var ruta = grilla.CurrentRow.Cells["Ruta"].Value?.ToString() ?? "";
            if (!GrillaUtil.Confirmar($"¿Eliminar el viaje '{ruta}'?"))
                return;

            try
            {
                int id = (int)grilla.CurrentRow.Cells["ID_Viaje"].Value;
                var ok = await Factory.Viaje().EliminarAsync(id);
                if (ok)
                    await RecargarAsync();
                else
                    GrillaUtil.MostrarError("No se pudo eliminar el viaje (puede tener reservas asociadas).");
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("Ocurrió un error al eliminar.\n\n" + ex.Message);
            }
        }

        private async void btnRecargar_Click(object sender, EventArgs e) => await RecargarAsync();

        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            if (Factory == null)
                return;

            using var dlg = new FormReservaNueva(Factory);
            _ = dlg.ShowDialog(this);
        }
    }
}