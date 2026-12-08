using NFe.Components;
using System;
using System.Security.Cryptography;
using System.Text;

namespace NFe.Settings
{
    internal static class ProtecaoPinCertificado
    {
        internal const string Prefixo = ProtecaoDpapi.Prefixo;
        private static readonly byte[] Entropia = Encoding.UTF8.GetBytes("UniNFe:CertificadoPIN:DPAPI:v1");

        internal static string Proteger(string pin)
        {
            if (string.IsNullOrEmpty(pin))
            {
                return string.Empty;
            }

            return ProtecaoDpapi.Proteger(pin, Entropia, Encoding.UTF8);
        }

        internal static bool TryDesproteger(string valorPersistido, out string pin, out string mensagem)
        {
            pin = string.Empty;
            mensagem = string.Empty;

            if (string.IsNullOrEmpty(valorPersistido))
            {
                return true;
            }

            if (valorPersistido.StartsWith(Prefixo, StringComparison.Ordinal))
            {
                return TryDesprotegerDpapi(valorPersistido, out pin, out mensagem);
            }

            if (EhTextoDeErroLegado(valorPersistido))
            {
                mensagem = "O PIN armazenado está inválido e deve ser informado novamente.";
                return false;
            }

            if (Criptografia.IsCriptografadaSenha(valorPersistido))
            {
                var valorLegado = Criptografia.descriptografaSenha(valorPersistido);
                if (EhTextoDeErroLegado(valorLegado))
                {
                    mensagem = "Não foi possível ler o PIN legado. Informe o PIN novamente.";
                    return false;
                }

                pin = valorLegado;
                return true;
            }

            // Compatibilidade temporária com configurações antigas que receberam texto puro.
            pin = valorPersistido;
            return true;
        }

        private static bool TryDesprotegerDpapi(string valor, out string pin, out string mensagem)
        {
            pin = string.Empty;
            mensagem = string.Empty;
            try
            {
                pin = ProtecaoDpapi.Desproteger(valor, Entropia, Encoding.UTF8);
                return true;
            }
            catch (Exception ex) when (ex is FormatException || ex is CryptographicException)
            {
                mensagem = "Não foi possível abrir o PIN protegido nesta máquina. Informe o PIN novamente.";
                return false;
            }
        }

        private static bool EhTextoDeErroLegado(string valor)
        {
            return valor != null &&
                (valor.StartsWith("Wrong Input.", StringComparison.OrdinalIgnoreCase) ||
                 valor.StartsWith("Digite os valores Corretamente.", StringComparison.OrdinalIgnoreCase) ||
                 valor.StartsWith("String errada.", StringComparison.OrdinalIgnoreCase));
        }
    }
}
