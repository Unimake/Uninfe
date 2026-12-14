using System;
using System.Reflection;
using Unimake.Business.DFe.Xml.AACBS;
using Xunit;

namespace UniNFe.Test.AACBS
{
    [AttributeUsage(AttributeTargets.Method)]
    internal sealed class TeoriaDominiosAtuaisAACBSAttribute : TheoryAttribute
    {
        public TeoriaDominiosAtuaisAACBSAttribute()
        {
            const string pacoteAnterior = "20261212.1044.38+18912ff1bb0af98e13842c21cec04e4354ed547a";
            var versao = typeof(RetBaixarArquivoRetorno).Assembly
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

            // Apenas o pacote anterior conhecido fica isento. Os demais são avaliados pelos testes de contrato.
            if (string.Equals(versao, pacoteAnterior, StringComparison.Ordinal))
            {
                Skip = "Requer o pacote Unimake.DFe com os domínios atualizados de débitos e créditos AACBS.";
            }
        }
    }
}
