using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;

namespace UI
{
    /// <summary>
    /// Utilidades compartidas para los formularios (DataGridViews y mensajes).
    /// </summary>
    public static class GrillaUtil
    {
        public static readonly string[] Monedas = { "Efectivo", "Tarjeta Credito", "Tarjeta Debito", "Transferencia", "Yape/Plin" };

        public static void Cargar<T>(DataGridView grilla, IEnumerable<T> items)
        {
            grilla.DataSource = null;
            grilla.AutoGenerateColumns = true;
            grilla.DataSource = new List<T>(items);
        }

        public static void Limpiar(DataGridView grilla)
        {
            grilla.DataSource = null;
            grilla.Columns.Clear();
        }

        public static void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void MostrarInfo(string mensaje)
        {
            MessageBox.Show(mensaje, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirmar(string mensaje)
        {
            return MessageBox.Show(mensaje, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}