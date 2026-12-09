using NFe.Components;
using Unimake.Business.DFe.Servicos;
using DFeAACBS = Unimake.Business.DFe.Servicos.AACBS;

namespace NFe.Service.AACBS
{
    /// <summary>Abre uma solicitação assíncrona de DARF do adquirente para um lote de DF-e.</summary>
    /// <remarks>
    /// Recebe a base do CNPJ da matriz, as chaves do lote e a modalidade de pagamento.
    /// Quando aceita, a abertura devolve o tíquete e a estimativa de processamento.
    /// O ERP guarda o tíquete e acompanha a solicitação com <see cref="TaskAACBSConsultarSituacaoSolicitacao"/>.
    /// </remarks>
    internal sealed class TaskAACBSGerarDarfAdquirente : TaskAACBS
    {
        internal TaskAACBSGerarDarfAdquirente(string arquivo)
            : base(arquivo, Servicos.AACBSGerarDarfAdquirente, Unimake.Business.DFe.Servicos.Servico.AACBSGerarDarfAdquirente, "gerarDarfAdquirente", abertura: true)
        {
        }

        protected override DFeAACBS.ServicoBase CriarServico(string xml, Configuracao configuracao) =>
            new DFeAACBS.GerarDarfAdquirente(xml, configuracao);
    }
}
