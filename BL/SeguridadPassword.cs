using System;
using System.Security.Cryptography;
using System.Text;

namespace BL
{
    /// <summary>
    /// Hashing de contraseñas compatible con la base de datos
    /// (los datos semilla se generaron con HASHBYTES('SHA2_512', ...) en UTF-8).
    /// </summary>
    public static class SeguridadPassword
    {
        public static byte[] Hash(string password)
        {
            using var sha512 = SHA512.Create();
            return sha512.ComputeHash(Encoding.UTF8.GetBytes(password));
        }

        public static bool Verificar(string password, byte[]? hash)
        {
            if (hash == null || hash.Length == 0)
                return false;

            var candidato = Hash(password);

            if (candidato.Length != hash.Length)
                return false;

            return ComparacionConstante(candidato, hash);
        }

        /// <summary>Comparación en tiempo aproximadamente constante para evitar ataques de timing.</summary>
        public static bool ComparacionConstante(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
                diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}