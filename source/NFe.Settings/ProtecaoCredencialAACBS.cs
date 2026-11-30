using System;
using System.Security.Cryptography;
using System.Text;

namespace NFe.Settings
{
    internal static class ProtecaoCredencialAACBS
    {
        internal const string Prefixo = ProtecaoDpapi.Prefixo;
        private static readonly byte[] Entropia = Encoding.UTF8.GetBytes("UniNFe:AACBS:ClientSecret:DPAPI:v1");
        private static readonly Encoding Codificacao = new UTF8Encoding(false, true);

        internal static string Proteger(string valor)
        {
            try
            {
                return ProtecaoDpapi.Proteger(valor, Entropia, Codificacao);
            }
            catch (Exception ex) when (ex is CryptographicException || ex is EncoderFallbackException)
            {
                throw new InvalidOperationException("Não foi possível proteger o ClientSecret da integração AACBS.");
            }
        }

        internal static bool TryDesproteger(string valor, out string segredo)
        {
            segredo = null;
            if (string.IsNullOrEmpty(valor))
            {
                return true;
            }

            if (!valor.StartsWith(Prefixo, StringComparison.Ordinal))
            {
                return false;
            }

            try
            {
                segredo = ProtecaoDpapi.Desproteger(valor, Entropia, Codificacao);
                return !string.IsNullOrEmpty(segredo);
            }
            catch (Exception ex) when (ex is FormatException || ex is ArgumentException || ex is CryptographicException)
            {
                return false;
            }
        }
    }
}
