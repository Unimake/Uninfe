using NFe.Components;
using Unimake.Business.DFe.Servicos;
using DFeAACBS = Unimake.Business.DFe.Servicos.AACBS;

namespace NFe.Service.AACBS
{
    /// <summary>Abre uma solicitação assíncrona de DARF do contribuinte para um período de apuração.</summary>
    /// <remarks>
    /// Recebe a base do CNPJ da matriz, o período de apuração e a modalidade de pagamento.
    /// Quando aceita, a abertura devolve o tíquete e a estimativa de processamento.
    /// O ERP guarda o tíquete e acompanha a solicitação com <see cref="TaskAACBSConsultarSituacaoSolicitacao"/>.
    /// </remarks>
    internal sealed class TaskAACBSGerarDarfContribuinte : TaskAACBS
    {
        internal TaskAACBSGerarDarfContribuinte(string arquivo)
            : base(arquivo, Servicos.AACBSGerarDarfContribuinte, Unimake.Business.DFe.Servicos.Servico.AACBSGerarDarfContribuinte, "gerarDarfContribuinte", abertura: true)
        {
        }

        protected override DFeAACBS.ServicoBase CriarServico(string xml, Configuracao configuracao) =>
            new DFeAACBS.GerarDarfContribuinte(xml, configuracao);
    }
}
