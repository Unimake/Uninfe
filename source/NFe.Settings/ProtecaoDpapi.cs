using System;
using System.Security.Cryptography;
using System.Text;

namespace NFe.Settings
{
    internal static class ProtecaoDpapi
    {
        internal const string Prefixo = "dpapi:v1:";

        internal static string Proteger(string valor, byte[] entropia, Encoding codificacao)
        {
            byte[] texto = null;
            byte[] protegido = null;
            try
            {
                texto = codificacao.GetBytes(valor);
                protegido = ProtectedData.Protect(texto, entropia, DataProtectionScope.LocalMachine);
                return Prefixo + Convert.ToBase64String(protegido);
            }
            finally
            {
                Limpar(texto);
                Limpar(protegido);
            }
        }

        internal static string Desproteger(string valor, byte[] entropia, Encoding codificacao)
        {
            byte[] protegido = null;
            byte[] texto = null;
            try
            {
                protegido = Convert.FromBase64String(valor.Substring(Prefixo.Length));
                texto = ProtectedData.Unprotect(protegido, entropia, DataProtectionScope.LocalMachine);
                return codificacao.GetString(texto);
            }
            finally
            {
                Limpar(protegido);
                Limpar(texto);
            }
        }

        private static void Limpar(byte[] buffer)
        {
            if (buffer != null)
            {
                Array.Clear(buffer, 0, buffer.Length);
            }
        }
    }
}
