using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using BL;
using Entities;

namespace UI
{
    public partial class FormRutaDialog : Form
    {
        private readonly RepositorioFactory _factory;
        private readonly int? _idRuta;

        public FormRutaDialog(RepositorioFactory factory, int? idRuta)
        {
            InitializeComponent();
            _factory = factory;
            _idRuta = idRuta;
        }

        private async void FormRutaDialog_Shown(object sender, EventArgs e)
        {
            cmbEstado.Items.AddRange(new string[] { "Activo", "Inactivo" });
            cmbEstado.SelectedIndex = 0;

            if (!_idRuta.HasValue)
                return;

            try
            {
                Text = "Editar ruta";
                var ruta = await _factory.Ruta().ObtenerPorIdAsync(_idRuta.Value);
                if (ruta == null)
                {
                    GrillaUtil.MostrarError("La ruta no existe.");
                    Close();
                    return;
                }

                txtOrigen.Text = ruta.Origen;
                txtDestino.Text = ruta.Destino;
                nudDuracion.Value = ruta.DuracionEstimadaHours;
                nudPrecio.Value = ruta.PrecioBase;
                cmbEstado.SelectedIndex = ruta.Estado ? 0 : 1;
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("No se pudo preparar el formulario.\n\n" + ex.Message);
                Close();
            }
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var origen = txtOrigen.Text.Trim();
                var destino = txtDestino.Text.Trim();
                var duracion = nudDuracion.Value;
                var precio = nudPrecio.Value;

                if (!ValidacionRuta.Validar(origen, destino, duracion, precio, out string mensaje))
                {
                    GrillaUtil.MostrarError(mensaje);
                    return;
                }

                var ruta = _idRuta.HasValue
                    ? await _factory.Ruta().ObtenerPorIdAsync(_idRuta.Value)
                    : new Ruta { FechaCreacion = DateTime.Now };
                if (ruta == null)
                {
                    GrillaUtil.MostrarError("La ruta no existe.");
                    return;
                }

                ruta.Origen = origen;
                ruta.Destino = destino;
                ruta.DuracionEstimadaHours = duracion;
                ruta.PrecioBase = precio;
                ruta.Estado = cmbEstado.SelectedIndex == 0;

                bool ok = _idRuta.HasValue
                    ? await ActualizarAsync(ruta)
                    : await _factory.Ruta().GuardarAsync(ruta);

                if (!ok)
                {
                    GrillaUtil.MostrarError("No se pudo guardar la ruta.");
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

        private async Task<bool> ActualizarAsync(Ruta ruta)
        {
            ruta.FechaModificacion = DateTime.Now;
            return await _factory.Ruta().ActualizarAsync(ruta);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}