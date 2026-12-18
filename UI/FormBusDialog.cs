using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BL;
using Entities;

namespace UI
{
    public partial class FormBusDialog : Form
    {
        private readonly RepositorioFactory _factory;
        private readonly int? _idBus;

        public FormBusDialog(RepositorioFactory factory, int? idBus)
        {
            InitializeComponent();
            _factory = factory;
            _idBus = idBus;
        }

        private async void FormBusDialog_Shown(object sender, EventArgs e)
        {
            cmbTipoAsiento.Items.AddRange(UtilesAsientos.TiposAsientoValidos);
            cmbEstado.Items.AddRange(ValidacionBus.EstadosValidos);
            cmbTipoAsiento.SelectedIndex = 0;
            cmbEstado.SelectedIndex = 0;
            nudPisos.Maximum = 2;
            nudPisos.Minimum = 1;

            if (!_idBus.HasValue)
                return;

            try
            {
                Text = "Editar bus";
                var busEntidad = await _factory.Bus().ObtenerPorIdAsync(_idBus.Value);
                if (busEntidad == null)
                {
                    GrillaUtil.MostrarError("El bus no existe.");
                    Close();
                    return;
                }

                txtPlaca.Text = busEntidad.Placa;
                txtMarca.Text = busEntidad.Marca;
                txtModelo.Text = busEntidad.Modelo;
                nudCapacidad.Value = busEntidad.CapacidadTotal;
                nudPisos.Value = busEntidad.CantidadPisos;
                cmbEstado.SelectedItem = busEntidad.Estado;

                var asientos = (await _factory.Bus().ObtenerAsientosAsync(_idBus.Value)).ToList();
                var tipos = asientos.Select(a => a.Tipo).Distinct().ToList();
                if (tipos.Count == 1)
                    cmbTipoAsiento.SelectedItem = tipos[0];

                CargarAsientos(asientos);
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("No se pudo preparar el formulario.\n\n" + ex.Message);
                Close();
            }
        }

        private void CargarAsientos(System.Collections.Generic.List<Asiento> asientos)
        {
            var origen = asientos
                .OrderBy(a => a.Piso)
                .ThenBy(a => a.NumeroAsiento)
                .Select(a => new
                {
                    a.NumeroAsiento,
                    a.Piso,
                    a.Tipo,
                    a.Estado
                }).ToList();
            GrillaUtil.Cargar(grillaAsientos, origen);
        }

        private void nudCapacidad_ValueChanged(object sender, EventArgs e)
        {
            lblResumen.Text = $"Piso 1: {UtilesAsientos.AsientosPiso1((int)nudCapacidad.Value, (int)nudPisos.Value)} asiento(s) · Piso 2: {((int)nudCapacidad.Value) - UtilesAsientos.AsientosPiso1((int)nudCapacidad.Value, (int)nudPisos.Value)} asiento(s)";
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var placa = txtPlaca.Text.Trim();
                var marca = txtMarca.Text.Trim();
                var modelo = txtModelo.Text.Trim();
                var capacidad = (int)nudCapacidad.Value;
                var pisos = (int)nudPisos.Value;
                var tipo = cmbTipoAsiento.SelectedItem?.ToString() ?? "";
                var estado = cmbEstado.SelectedItem?.ToString() ?? "";

                if (!ValidacionBus.Validar(placa, marca, modelo, capacidad, pisos, tipo, estado, out string mensaje))
                {
                    GrillaUtil.MostrarError(mensaje);
                    return;
                }

                var bus = _idBus.HasValue
                    ? await _factory.Bus().ObtenerPorIdAsync(_idBus.Value)
                    : new Bus { FechaCreacion = DateTime.Now };
                if (bus == null)
                {
                    GrillaUtil.MostrarError("El bus no existe.");
                    return;
                }

                bus.Placa = placa;
                bus.Marca = marca;
                bus.Modelo = modelo;
                bus.CapacidadTotal = capacidad;
                bus.CantidadPisos = pisos;
                bus.Estado = estado;

                bool ok;
                if (_idBus.HasValue)
                {
                    bus.FechaModificacion = DateTime.Now;
                    ok = await _factory.Bus().ActualizarConAsientosAsync(bus, tipo);
                }
                else
                {
                    ok = await _factory.Bus().GuardarConAsientosAsync(bus, tipo) > 0;
                }

                if (!ok)
                {
                    GrillaUtil.MostrarError("No se pudo guardar el bus.");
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