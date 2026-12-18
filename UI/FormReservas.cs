using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entities;

namespace UI
{
    public partial class FormReservas : FormBaseBase
    {
        private bool _cargando;

        public FormReservas()
        {
            InitializeComponent();
        }

        private async void FormReservas_Shown(object sender, EventArgs e)
        {
            cmbEstado.Items.Add("Todos");
            cmbEstado.Items.AddRange(ReglasReserva.EstadosReservaValidos);
            cmbEstado.SelectedIndex = 0;

            cmbMetodoPago.Items.AddRange(GrillaUtil.Monedas);
            if (cmbMetodoPago.Items.Count > 0)
                cmbMetodoPago.SelectedIndex = 0;

            await RecargarAsync();
        }

        private async Task RecargarAsync()
        {
            if (Factory == null)
                return;

            _cargando = true;
            btnRecargar.Enabled = false;
            try
            {
                var estado = cmbEstado.SelectedIndex <= 0 ? "" : cmbEstado.SelectedItem.ToString();
                var lista = await Factory.Reserva()
                    .ObtenerTablaAsync(Factory.Sesion.ID_Usuario, Factory.Sesion.ID_Rol,
                        estado, txtOrigen.Text.Trim(), txtDestino.Text.Trim());
                var items = lista.ToList();
                GrillaUtil.Cargar(grilla, items);

                if (grilla.Columns.Count == 0)
                    return;

                grilla.Columns["ID_Reserva"].Visible = false;
                grilla.Columns["ID_Viaje"].Visible = false;
                grilla.Columns["Ruta"].HeaderText = "Ruta (origen - destino)";
                grilla.Columns["FechaSalida"].HeaderText = "Salida";
                grilla.Columns["FechaReserva"].HeaderText = "Fecha reserva";
                grilla.Columns["UsuarioCreador"].HeaderText = "Creado por";
                grilla.Columns["CantidadBoletos"].HeaderText = "Boletos";
                grilla.Columns["MontoTotal"].HeaderText = "Monto total";
                grilla.Columns["Estado"].HeaderText = "Estado";

                lblResumen.Text = items.Count == 0
                    ? "Sin reservas"
                    : $"Reservas: {items.Count}   Total: S/ {items.Sum(i => i.MontoTotal):N2}";

                if (grilla.Rows.Count > 0)
                {
                    DataGridViewColumn primeraVisible = null;
                    foreach (DataGridViewColumn col in grilla.Columns)
                    {
                        if (col.Visible)
                        {
                            primeraVisible = col;
                            break;
                        }
                    }

                    if (primeraVisible != null)
                        grilla.CurrentCell = grilla.Rows[0].Cells[primeraVisible.Index];
                }

                grilla.ClearSelection();
                if (grilla.Rows.Count > 0)
                    grilla.Rows[0].Selected = true;
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("No se pudieron cargar las reservas.\n\n" + ex.Message);
            }
            finally
            {
                _cargando = false;
                btnRecargar.Enabled = true;
            }
        }

        private async void grilla_SelectionChanged(object sender, EventArgs e)
        {
            if (_cargando)
                return;

            if (grilla.CurrentRow == null)
            {
                GrillaUtil.Limpiar(grillaDetalle);
                lblDetalle.Text = "";
                ActualizarBotones("");
                return;
            }

            await CargarDetalleAsync();
        }

        private async Task CargarDetalleAsync()
        {
            if (Factory == null || grilla.CurrentRow == null)
                return;

            try
            {
                var fila = grilla.CurrentRow;
                int idReserva = (int)fila.Cells["ID_Reserva"].Value;
                string ruta = fila.Cells["Ruta"].Value?.ToString() ?? "";
                decimal monto = (decimal)fila.Cells["MontoTotal"].Value;
                string estado = fila.Cells["Estado"].Value?.ToString() ?? "";

                lblDetalle.Text = $"Reserva #{idReserva}  ·  {ruta}  ·  S/ {monto:N2}  ·  {estado}";

                var boletos = (await Factory.Reserva().ObtenerDetallesAsync(idReserva)).ToList();
                GrillaUtil.Cargar(grillaDetalle, boletos);

                if (grillaDetalle.Columns.Count == 0)
                    return;
                grillaDetalle.Columns["ID_Detalle"].Visible = false;
                grillaDetalle.Columns["ID_ViajeAsiento"].Visible = false;
                grillaDetalle.Columns["Asiento"].HeaderText = "Asiento";
                grillaDetalle.Columns["NumeroDocumento"].HeaderText = "Documento";
                grillaDetalle.Columns["PrecioBoleto"].HeaderText = "Precio";

                ActualizarBotones(estado);
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("No se pudo cargar el detalle de la reserva.\n\n" + ex.Message);
            }
        }

        private void ActualizarBotones(string estado)
        {
            btnPagar.Enabled = ReglasReserva.EsEstadoPagable(estado);
            btnAnular.Enabled = ReglasReserva.EsEstadoCancelable(estado);
        }

        private async void btnPagar_Click(object sender, EventArgs e)
        {
            if (Factory == null || grilla.CurrentRow == null)
                return;

            int idReserva = (int)grilla.CurrentRow.Cells["ID_Reserva"].Value;
            string estado = grilla.CurrentRow.Cells["Estado"].Value?.ToString() ?? "";
            if (!ReglasReserva.EsEstadoPagable(estado))
            {
                GrillaUtil.MostrarError("La reserva ya no puede pagarse.");
                return;
            }

            try
            {
                var metodo = cmbMetodoPago.SelectedItem?.ToString() ?? "";
                var codigo = string.IsNullOrWhiteSpace(txtCodigoTransaccion.Text) ? null : txtCodigoTransaccion.Text.Trim();

                var resultado = await Factory.Pago().RegistrarAsync(
                    idReserva, Factory.Sesion.ID_Usuario, Factory.Sesion.ID_Rol, metodo, codigo);

                if (resultado.Exito)
                    GrillaUtil.MostrarInfo($"{resultado.Mensaje}.\nMonto: S/ {resultado.Monto:N2} · N° pago: {resultado.ID_Pago}");
                else
                    GrillaUtil.MostrarError(resultado.Mensaje);

                txtCodigoTransaccion.Clear();
                await RecargarAsync();
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("Ocurrió un error al registrar el pago.\n\n" + ex.Message);
            }
        }

        private async void btnAnular_Click(object sender, EventArgs e)
        {
            if (Factory == null || grilla.CurrentRow == null)
                return;

            int idReserva = (int)grilla.CurrentRow.Cells["ID_Reserva"].Value;
            string ruta = grilla.CurrentRow.Cells["Ruta"].Value?.ToString() ?? "";
            string estado = grilla.CurrentRow.Cells["Estado"].Value?.ToString() ?? "";
            if (!ReglasReserva.EsEstadoCancelable(estado))
            {
                GrillaUtil.MostrarError("La reserva ya no puede anularse.");
                return;
            }

            if (!GrillaUtil.Confirmar($"¿Anular la reserva #{idReserva} ({ruta})?\nLos asientos volverán a estar disponibles."))
                return;

            try
            {
                var ok = await Factory.Reserva().CancelarAsync(idReserva, Factory.Sesion.ID_Usuario, Factory.Sesion.ID_Rol);
                if (ok)
                {
                    GrillaUtil.MostrarInfo($"Reserva #{idReserva} anulada correctamente.");
                    await RecargarAsync();
                }
                else
                {
                    GrillaUtil.MostrarError("No se pudo anular la reserva.");
                }
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("Ocurrió un error al anular.\n\n" + ex.Message);
            }
        }

        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            if (Factory == null)
                return;

            using var dlg = new FormReservaNueva(Factory);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                _ = RecargarAsync();
        }

        private async void btnRecargar_Click(object sender, EventArgs e) => await RecargarAsync();

        private void txtFiltro_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnRecargar.PerformClick();
                e.SuppressKeyPress = true;
            }
        }
    }
}