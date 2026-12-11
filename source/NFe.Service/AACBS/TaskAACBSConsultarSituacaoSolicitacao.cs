using NFe.Components;
using Unimake.Business.DFe.Servicos;
using DFeAACBS = Unimake.Business.DFe.Servicos.AACBS;

namespace NFe.Service.AACBS
{
    /// <summary>Consulta o andamento de uma solicitação de débitos, créditos, pagamentos, recolhimentos ou DARF da AACBS.</summary>
    /// <remarks>
    /// <para>
    /// Recebe o XML <c>consultarSituacaoSolicitacao</c> contendo apenas o
    /// <c>tiqueteSolicitacao</c> obtido na abertura. Cada arquivo executa uma consulta.
    /// </para>
    /// <para>
    /// Grava na pasta Retorno o XML <c>retConsultarSituacaoSolicitacao</c>. As situações previstas
    /// são <c>PENDENTE</c>, <c>EM_PROCESSAMENTO</c>, <c>CONCLUIDA</c>, <c>ERRO</c> e <c>EXPIRADA</c>.
    /// O XML preserva os detalhes de erro informados pela Receita.
    /// </para>
    /// <para>
    /// O ERP usa esta tarefa após a abertura. Em <c>PENDENTE</c> ou <c>EM_PROCESSAMENTO</c>,
    /// decide quando consultar novamente com o mesmo tíquete. Em <c>CONCLUIDA</c>, solicita o
    /// link com <see cref="TaskAACBSConsultarLinkDownload"/>. Em <c>ERRO</c> ou <c>EXPIRADA</c>,
    /// trata o desfecho com os dados do retorno.
    /// </para>
    /// </remarks>
    internal sealed class TaskAACBSConsultarSituacaoSolicitacao : TaskAACBS
    {
        internal TaskAACBSConsultarSituacaoSolicitacao(string arquivo)
            : base(arquivo, Servicos.AACBSConsultarSituacaoSolicitacao, Unimake.Business.DFe.Servicos.Servico.AACBSConsultarSituacaoSolicitacao, "consultarSituacaoSolicitacao")
        {
        }

        protected override DFeAACBS.ServicoBase CriarServico(string xml, Configuracao configuracao) =>
            new DFeAACBS.ConsultarSituacaoSolicitacao(xml, configuracao);
    }
}
