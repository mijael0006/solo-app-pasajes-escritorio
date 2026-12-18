using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using DAC;
using Entities;

namespace UI
{
    public partial class FormReservaNueva : Form
    {
        private readonly RepositorioFactory _factory;
        private List<InfoViaje> _viajes = new List<InfoViaje>();
        private readonly Dictionary<int, AsientoViaje> _seleccion = new Dictionary<int, AsientoViaje>();
        private readonly BindingList<FilaPasajero> _pasajeros = new BindingList<FilaPasajero>();
        private int _idViaje;
        private DateTime? _fechaFiltro;
        private bool _cargandoCal;

        public FormReservaNueva(RepositorioFactory factory)
        {
            InitializeComponent();
            _factory = factory;

            DataGridViewComboBoxColumn colTipo = new DataGridViewComboBoxColumn
            {
                HeaderText = "Tipo doc.",
                DataSource = ReglasReserva.TiposDocumentoValidos.ToList(),
                DataPropertyName = nameof(FilaPasajero.TipoDocumento),
                FlatStyle = FlatStyle.Flat
            };
            grillaPasajeros.Columns.Add(colTipo);
            grillaPasajeros.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "N° documento",
                DataPropertyName = nameof(FilaPasajero.NumeroDocumento),
                Width = 130
            });
            grillaPasajeros.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Nombres",
                DataPropertyName = nameof(FilaPasajero.Nombre),
                Width = 170
            });
            grillaPasajeros.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Apellidos",
                DataPropertyName = nameof(FilaPasajero.Apellido),
                Width = 170
            });
            grillaPasajeros.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Teléfono",
                DataPropertyName = nameof(FilaPasajero.Telefono),
                Width = 110
            });
            grillaPasajeros.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Correo",
                DataPropertyName = nameof(FilaPasajero.Correo),
                Width = 160
            });

            grillaPasajeros.DataSource = _pasajeros;
        }

        private async void FormReservaNueva_Shown(object sender, EventArgs e)
        {
            cmbMetodoPago.Items.AddRange(GrillaUtil.Monedas);
            if (cmbMetodoPago.Items.Count > 0)
                cmbMetodoPago.SelectedIndex = 0;

            try
            {
                var viajes = (await _factory.Viaje().ObtenerTablaAsync("Programado", "", "")).ToList();
                _viajes = viajes;

                cmbViajes.DisplayMember = "NombreMostrar";
                cmbViajes.ValueMember = "ID_Viaje";

                ConfigurarCalendario();

                if (viajes.Count == 0)
                {
                    GrillaUtil.MostrarInfo("No hay viajes programados para vender boletos.");
                    lblCalInfo.Text = "No hay viajes programados.";
                    btnReservar.Enabled = false;
                    btnVender.Enabled = false;
                }
                else
                {
                    _fechaFiltro = null;
                    RecargarListaViajes();
                }
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("No se pudieron cargar los viajes programados.\n\n" + ex.Message);
            }
        }

        private void ConfigurarCalendario()
        {
            calViajes.MinDate = DateTime.Today;

            calViajes.RemoveAllBoldedDates();
            foreach (var fecha in _viajes.Select(v => v.FechaSalida.Date).Distinct())
                calViajes.AddBoldedDate(fecha);

            // Truco estándar para forzar el repintado de las fechas en negrita.
            int max = calViajes.MaxSelectionCount;
            calViajes.MaxSelectionCount = 2;
            calViajes.MaxSelectionCount = max;

            calViajes.UpdateBoldedDates();
        }

        private void RecargarListaViajes()
        {
            List<InfoViaje> origen = _viajes;

            if (_fechaFiltro.HasValue)
            {
                var dia = _fechaFiltro.Value.Date;
                origen = _viajes.Where(v => v.FechaSalida.Date == dia).ToList();
                lblCalInfo.Text = origen.Count == 0
                    ? $"No hay viajes el {dia:dd/MM/yyyy}."
                    : $"Viajes el {dia:dd/MM/yyyy}: {origen.Count}";
            }
            else
            {
                lblCalInfo.Text = "Seleccione una fecha para ver los viajes de ese día.";
            }

            cmbViajes.DataSource = origen
                .OrderBy(v => v.FechaSalida)
                .Select(v => new ViajeItem
                {
                    ID_Viaje = v.ID_Viaje,
                    NombreMostrar = $"{v.Ruta}  ·  {v.FechaSalida:dd/MM/yyyy HH:mm}  ·  S/ {v.Precio:N2}"
                })
                .ToList();

            if (cmbViajes.Items.Count == 0)
            {
                _idViaje = 0;
                lblInfoViaje.Text = "No hay viajes en la fecha seleccionada.";
                pnlAsientos.Controls.Clear();
                _seleccion.Clear();
                _pasajeros.Clear();
                ActualizarTotal();
            }
            else if (cmbViajes.SelectedIndex != 0)
            {
                cmbViajes.SelectedIndex = 0;
            }
        }

        private void calViajes_DateChanged(object sender, DateRangeEventArgs e)
        {
            if (_cargandoCal)
                return;

            _fechaFiltro = calViajes.SelectionStart.Date;
            RecargarListaViajes();
        }

        private void btnVerTodos_Click(object sender, EventArgs e)
        {
            _cargandoCal = true;
            if (DateTime.Today >= calViajes.MinDate)
                calViajes.SetDate(DateTime.Today);
            _cargandoCal = false;

            _fechaFiltro = null;
            RecargarListaViajes();
        }

        private async void cmbViajes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbViajes.SelectedItem is not ViajeItem viaje)
                return;

            _idViaje = viaje.ID_Viaje;
            await CargarAsientosAsync();
        }

        private async System.Threading.Tasks.Task CargarAsientosAsync()
        {
            lblInfoViaje.Text = "";
            pnlAsientos.Controls.Clear();
            _seleccion.Clear();
            _pasajeros.Clear();
            ActualizarTotal();

            try
            {
                var info = _viajes.FirstOrDefault(v => v.ID_Viaje == _idViaje);
                if (info != null)
                    lblInfoViaje.Text = $"{info.Ruta}  ·  Bus {info.Placa}  ·  Salida {info.FechaSalida:dd/MM/yyyy HH:mm}  ·  " +
                                        $"Precio S/ {info.Precio:N2}  ·  {info.AsientosDisponibles} asientos disponibles";

                var asientos = (await _factory.Viaje().ObtenerDisponibilidadAsync(_idViaje)).ToList();
                var ordenados = asientos.OrderBy(a => a.Piso).ThenBy(a => a.NumeroAsiento).ToList();

                int pisoActual = -1;
                foreach (var asiento in ordenados)
                {
                    if (asiento.Piso != pisoActual)
                    {
                        pisoActual = asiento.Piso;
                        var lbl = new Label
                        {
                            Text = $"Piso {pisoActual}",
                            AutoSize = true,
                            Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                            ForeColor = System.Drawing.Color.FromArgb(37, 43, 54),
                            Margin = new Padding(0, 8, 12, 0)
                        };
                        pnlAsientos.Controls.Add(lbl);
                    }

                    bool disponible = string.Equals(asiento.Estado, "Disponible", StringComparison.Ordinal);
                    var btn = new Button
                    {
                        Text = asiento.NumeroAsiento.ToString(),
                        Tag = asiento,
                        Width = 56,
                        Height = 40,
                        Enabled = disponible,
                        BackColor = disponible ? System.Drawing.Color.FromArgb(220, 240, 220) : System.Drawing.Color.LightGray,
                        Margin = new Padding(4)
                    };
                    btn.Click += (s, e) => AlternarAsiento((Button)s, asiento);
                    toolTip.SetToolTip(btn, $"Asiento {asiento.NumeroAsiento} · Piso {asiento.Piso} · {asiento.Tipo} · {asiento.Estado}");
                    pnlAsientos.Controls.Add(btn);
                }
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("No se pudo cargar el mapa de asientos.\n\n" + ex.Message);
            }
        }

        private void AlternarAsiento(Button btn, AsientoViaje asiento)
        {
            if (_seleccion.ContainsKey(asiento.ID_ViajeAsiento))
            {
                _seleccion.Remove(asiento.ID_ViajeAsiento);
                btn.BackColor = System.Drawing.Color.FromArgb(220, 240, 220);

                var fila = _pasajeros.FirstOrDefault(p => p.ID_ViajeAsiento == asiento.ID_ViajeAsiento);
                if (fila != null)
                    _pasajeros.Remove(fila);
            }
            else
            {
                _seleccion[asiento.ID_ViajeAsiento] = asiento;
                btn.BackColor = System.Drawing.Color.FromArgb(255, 219, 88);
                _pasajeros.Add(new FilaPasajero
                {
                    ID_ViajeAsiento = asiento.ID_ViajeAsiento,
                    Asiento = asiento.NumeroAsiento.ToString(),
                    Precio = asiento.PrecioBoleto,
                    TipoDocumento = ReglasReserva.TiposDocumentoValidos[0]
                });
            }

            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            decimal total = _seleccion.Values.Sum(a => a.PrecioBoleto);
            lblTotal.Text = $"Total: S/ {total:N2}   ({_seleccion.Count} asiento(s))";
            btnReservar.Enabled = _seleccion.Count > 0;
            btnVender.Enabled = _seleccion.Count > 0;
        }

        private List<DetalleReservaNuevo> ConstruirDetalles()
        {
            var detalles = new List<DetalleReservaNuevo>();
            foreach (var fila in _pasajeros)
            {
                detalles.Add(new DetalleReservaNuevo
                {
                    ID_ViajeAsiento = fila.ID_ViajeAsiento,
                    Pasajero = new DatosPasajero
                    {
                        TipoDocumento = (fila.TipoDocumento ?? "").Trim(),
                        NumeroDocumento = (fila.NumeroDocumento ?? "").Trim(),
                        Nombre = (fila.Nombre ?? "").Trim(),
                        Apellido = (fila.Apellido ?? "").Trim(),
                        Telefono = string.IsNullOrWhiteSpace(fila.Telefono) ? null : fila.Telefono.Trim(),
                        Correo = string.IsNullOrWhiteSpace(fila.Correo) ? null : fila.Correo.Trim()
                    }
                });
            }
            return detalles;
        }

        private bool DetallesValidos(out string mensaje)
        {
            foreach (var fila in _pasajeros)
            {
                if (!ReglasReserva.EsTipoDocumentoValido((fila.TipoDocumento ?? "").Trim()))
                {
                    mensaje = $"Tipo de documento no válido para el asiento {fila.Asiento}.";
                    return false;
                }
                if (!ReglasReserva.PasajeroValido(fila.Nombre, fila.Apellido, fila.NumeroDocumento, fila.TipoDocumento))
                {
                    mensaje = $"Complete nombre, apellido y documento del asiento {fila.Asiento}.";
                    return false;
                }
                if (ReglasReserva.TieneAsientosDuplicados(_seleccion.Keys))
                {
                    mensaje = "Hay asientos duplicados en la selección.";
                    return false;
                }
            }
            mensaje = string.Empty;
            return true;
        }

        private async void btnReservar_Click(object sender, EventArgs e) => await CrearReservaAsync(false);

        private async void btnVender_Click(object sender, EventArgs e) => await CrearReservaAsync(true);

        private async System.Threading.Tasks.Task CrearReservaAsync(bool vender)
        {
            if (_seleccion.Count == 0)
            {
                GrillaUtil.MostrarError("Seleccione al menos un asiento.");
                return;
            }

            if (!DetallesValidos(out string mensaje))
            {
                GrillaUtil.MostrarError(mensaje);
                return;
            }

            try
            {
                btnReservar.Enabled = false;
                btnVender.Enabled = false;

                var detalles = ConstruirDetalles();
                var resultado = await _factory.Reserva().CrearAsync(
                    _factory.Sesion.ID_Usuario, _idViaje, detalles);

                if (!resultado.Exito)
                {
                    GrillaUtil.MostrarError(resultado.Mensaje);
                    await CargarAsientosAsync();
                    return;
                }

                if (vender)
                {
                    var metodo = cmbMetodoPago.SelectedItem?.ToString() ?? "";
                    var pago = await _factory.Pago().RegistrarAsync(
                        resultado.ID_Reserva, _factory.Sesion.ID_Usuario, _factory.Sesion.ID_Rol, metodo, null);

                    if (pago.Exito)
                        GrillaUtil.MostrarInfo($"Reserva #{resultado.ID_Reserva} creada y pagada.\nMonto: S/ {pago.Monto:N2} · Pago N° {pago.ID_Pago}");
                    else
                        GrillaUtil.MostrarInfo($"{resultado.Mensaje} (reserva #{resultado.ID_Reserva}).\nEl pago no se completó: {pago.Mensaje}");
                }
                else
                {
                    GrillaUtil.MostrarInfo($"{resultado.Mensaje}.\nReserva N° {resultado.ID_Reserva} · Monto: S/ {resultado.MontoTotal:N2}");
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("Ocurrió un error al crear la reserva.\n\n" + ex.Message);
            }
            finally
            {
                btnReservar.Enabled = _seleccion.Count > 0;
                btnVender.Enabled = _seleccion.Count > 0;
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    public class ViajeItem
    {
        public int ID_Viaje { get; set; }
        public string NombreMostrar { get; set; } = string.Empty;
    }

    public class FilaPasajero : INotifyPropertyChanged
    {
        private string _tipoDocumento = string.Empty;
        private string _numeroDocumento = string.Empty;
        private string _nombre = string.Empty;
        private string _apellido = string.Empty;
        private string _telefono = string.Empty;
        private string _correo = string.Empty;

        public int ID_ViajeAsiento { get; set; }
        public string Asiento { get; set; } = string.Empty;
        public decimal Precio { get; set; }

        public string TipoDocumento
        {
            get => _tipoDocumento;
            set { _tipoDocumento = value; Notificar(nameof(TipoDocumento)); }
        }

        public string NumeroDocumento
        {
            get => _numeroDocumento;
            set { _numeroDocumento = value; Notificar(nameof(NumeroDocumento)); }
        }

        public string Nombre
        {
            get => _nombre;
            set { _nombre = value; Notificar(nameof(Nombre)); }
        }

        public string Apellido
        {
            get => _apellido;
            set { _apellido = value; Notificar(nameof(Apellido)); }
        }

        public string Telefono
        {
            get => _telefono;
            set { _telefono = value; Notificar(nameof(Telefono)); }
        }

        public string Correo
        {
            get => _correo;
            set { _correo = value; Notificar(nameof(Correo)); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void Notificar(string propiedad) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));
    }
}