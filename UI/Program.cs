using System;
using System.Windows.Forms;

namespace UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string cadena;
            try
            {
                cadena = Configuracion.ObtenerCadenaSql();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BACKEND_APP_PASAJES", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new FormLogin(cadena));
        }
    }
}