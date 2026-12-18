using System;

namespace DAC
{
    internal static class SqlHelper
    {
        public static object Nulo(object? valor) => valor ?? DBNull.Value;

        public static string O(object? valor) => valor == null || valor == DBNull.Value ? string.Empty : Convert.ToString(valor);

        public static int I(object? valor) => valor == null || valor == DBNull.Value ? 0 : Convert.ToInt32(valor);

        public static bool B(object? valor) => valor != null && valor != DBNull.Value && Convert.ToBoolean(valor);

        public static decimal D(object? valor) => valor == null || valor == DBNull.Value ? 0m : Convert.ToDecimal(valor);

        public static DateTime DT(object? valor) => valor == null || valor == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(valor);
    }
}