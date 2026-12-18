using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAC;
using Entities;

namespace UI
{
    public partial class FormViajeDialog : Form
    {
        private readonly RepositorioFactory _factory;
        private readonly int? _idViaje;
        private CatalogoViaje _catalogo = new CatalogoViaje();

        public FormViajeDialog(RepositorioFactory factory, int? idViaje)
        {
            InitializeComponent();
            _factory = factory;
            _idViaje = idViaje;
        }

        private async void FormViajeDialog_Shown(object sender, EventArgs e)
        {
            dtpSalida.Format = DateTimePickerFormat.Custom;
            dtpSalida.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpLlegada.Format = DateTimePickerFormat.Custom;
            dtpLlegada.CustomFormat = "dd/MM/yyyy HH:mm";

            try
            {
                _catalogo = await _factory.Viaje().ObtenerCatalogoAsync();

                cmbRuta.DisplayMember = "NombreMostrar";
                cmbRuta.ValueMember = "ID_Ruta";
                cmbRuta.DataSource = _catalogo.Rutas.Select(r => new RutaItem { ID_Ruta = r.ID_Ruta, NombreMostrar = $"{r.Origen} → {r.Destino}" }).ToList();

                cmbBus.DisplayMember = "NombreMostrar";
                cmbBus.ValueMember = "ID_Bus";
                cmbBus.DataSource = _catalogo.Buses.Select(b => new BusItem { ID_Bus = b.ID_Bus, NombreMostrar = $"{b.Placa} ({b.Marca} {b.Modelo})" }).ToList();

                cmbConductor.DisplayMember = "NombreMostrar";
                cmbConductor.ValueMember = "ID_Usuario";
                cmbConductor.DataSource = _catalogo.Conductores.Select(c => new ConductorItem { ID_Usuario = c.ID_Usuario, NombreMostrar = c.Nombre }).ToList();

                cmbEstado.Items.AddRange(_catalogo.Estados.Length > 0 ? _catalogo.Estados : ReglasViaje.EstadosValidos);
                cmbEstado.SelectedIndex = 0;

                if (cmbRuta.Items.Count > 0)
                    cmbRuta.SelectedIndex = 0;

                if (!_idViaje.HasValue)
                {
                    dtpSalida.Value = DateTime.Now.AddDays(1).Date.AddHours(8);
                    ActualizarLlegada();
                    return;
                }

                Text = "Editar viaje";
                var viaje = await _factory.Viaje().ObtenerPorIdAsync(_idViaje.Value);
                if (viaje == null)
                {
                    GrillaUtil.MostrarError("El viaje no existe.");
                    Close();
                    return;
                }

                cmbRuta.SelectedValue = viaje.ID_Ruta;
                cmbBus.SelectedValue = viaje.ID_Bus;
                cmbConductor.SelectedValue = viaje.ID_Conductor;
                dtpSalida.Value = viaje.FechaHoraSalida;
                dtpLlegada.Value = viaje.FechaHoraLlegadaEstimada;
                cmbEstado.SelectedItem = viaje.Estado;
                chkPrecioEspecial.Checked = viaje.PrecioEspecial.HasValue;
                nudPrecioEspecial.Enabled = viaje.PrecioEspecial.HasValue;
                nudPrecioEspecial.Value = viaje.PrecioEspecial ?? nudPrecioEspecial.Value;
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("No se pudo preparar el formulario.\n\n" + ex.Message);
                Close();
            }
        }

        private void ActualizarLlegada()
        {
            if (cmbRuta.SelectedItem is RutaItem ruta && _catalogo.Rutas.Count > 0)
            {
                var catalogo = _catalogo.Rutas.FirstOrDefault(r => r.ID_Ruta == ruta.ID_Ruta);
                if (catalogo != null)
                {
                    dtpLlegada.Value = ReglasViaje.CalcularLlegadaPorDuracion(dtpSalida.Value, catalogo.DuracionEstimadaHours);
                    lblDuracion.Text = "Duración estimada: " + catalogo.DuracionEstimadaHours.ToString("0.##") + " h";
                }
            }
        }

        private void cmbRuta_SelectedIndexChanged(object sender, EventArgs e) => ActualizarLlegada();

        private void dtpSalida_ValueChanged(object sender, EventArgs e) => ActualizarLlegada();

        private void chkPrecioEspecial_CheckedChanged(object sender, EventArgs e) => nudPrecioEspecial.Enabled = chkPrecioEspecial.Checked;

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbRuta.SelectedValue == null || cmbBus.SelectedValue == null || cmbConductor.SelectedValue == null)
                {
                    GrillaUtil.MostrarError("Seleccione ruta, bus y conductor.");
                    return;
                }

                var estado = cmbEstado.SelectedItem?.ToString() ?? "";
                if (!ReglasViaje.EsEstadoValido(estado))
                {
                    GrillaUtil.MostrarError("El estado del viaje no es válido.");
                    return;
                }

                decimal? precioEspecial = chkPrecioEspecial.Checked ? nudPrecioEspecial.Value : (decimal?)null;
                if (!ReglasViaje.PrecioEspecialValido(precioEspecial))
                {
                    GrillaUtil.MostrarError("El precio especial no puede ser negativo.");
                    return;
                }

                if (!ReglasViaje.LlegadaValida(dtpSalida.Value, dtpLlegada.Value))
                {
                    GrillaUtil.MostrarError("La hora de llegada estimada debe ser posterior a la salida.");
                    return;
                }

                var viaje = _idViaje.HasValue
                    ? await _factory.Viaje().ObtenerPorIdAsync(_idViaje.Value)
                    : new Viaje { FechaCreacion = DateTime.Now };
                if (viaje == null)
                {
                    GrillaUtil.MostrarError("El viaje no existe.");
                    return;
                }

                viaje.ID_Ruta = (int)cmbRuta.SelectedValue;
                viaje.ID_Bus = (int)cmbBus.SelectedValue;
                viaje.ID_Conductor = (int)cmbConductor.SelectedValue;
                viaje.FechaHoraSalida = dtpSalida.Value;
                viaje.FechaHoraLlegadaEstimada = dtpLlegada.Value;
                viaje.PrecioEspecial = precioEspecial;
                viaje.Estado = estado;

                bool ok = _idViaje.HasValue ? await ActualizarAsync(viaje) : await _factory.Viaje().GuardarAsync(viaje);
                if (!ok)
                {
                    GrillaUtil.MostrarError("No se pudo guardar el viaje.");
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

        private async Task<bool> ActualizarAsync(Viaje viaje)
        {
            viaje.FechaModificacion = DateTime.Now;
            return await _factory.Viaje().ActualizarAsync(viaje);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    internal class RutaItem
    {
        public int ID_Ruta { get; set; }
        public string NombreMostrar { get; set; } = string.Empty;
    }

    internal class BusItem
    {
        public int ID_Bus { get; set; }
        public string NombreMostrar { get; set; } = string.Empty;
    }

    internal class ConductorItem
    {
        public int ID_Usuario { get; set; }
        public string NombreMostrar { get; set; } = string.Empty;
    }
}