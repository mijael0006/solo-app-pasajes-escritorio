using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class FormReportes : FormBaseBase
    {
        public FormReportes()
        {
            InitializeComponent();
        }

        private async void FormReportes_Shown(object sender, EventArgs e) => await RecargarAsync();

        private async Task RecargarAsync()
        {
            if (Factory == null)
                return;

            btnRecargar.Enabled = false;
            try
            {
                var reporte = await Factory.Reporte().ObtenerIngresosPorRutaAsync();

                GrillaUtil.Cargar(grilla, reporte.Rutas.ToList());
                if (grilla.Columns.Count == 0)
                {
                    lblTotales.Text = "Sin información";
                    return;
                }

                grilla.Columns["Ruta"].HeaderText = "Ruta (origen - destino)";
                grilla.Columns["TotalViajes"].HeaderText = "Viajes";
                grilla.Columns["TotalBoletosVendidos"].HeaderText = "Boletos vendidos";
                grilla.Columns["TotalIngresosRecaudados"].HeaderText = "Ingresos";

                lblTotales.Text =
                    $"Viajes: {reporte.TotalViajes}   ·   Boletos vendidos: {reporte.TotalBoletosVendidos}   ·   " +
                    $"Ingresos totales: S/ {reporte.TotalIngresosRecaudados:N2}";
            }
            catch (Exception ex)
            {
                GrillaUtil.MostrarError("No se pudieron cargar los reportes.\n\n" + ex.Message);
            }
            finally
            {
                btnRecargar.Enabled = true;
            }
        }

        private async void btnRecargar_Click(object sender, EventArgs e) => await RecargarAsync();
    }
}