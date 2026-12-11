using NFe.Components;
using Unimake.Business.DFe.Servicos;
using DFeAACBS = Unimake.Business.DFe.Servicos.AACBS;

namespace NFe.Service.AACBS
{
    /// <summary>Solicita à Receita Federal o processamento dos dados de pagamentos da CBS.</summary>
    /// <remarks>
    /// <para>
    /// Recebe o XML <c>consultarPagamentos</c> com a base de oito dígitos do CNPJ da matriz
    /// em <c>cnpj</c>. O campo opcional <c>urlRetorno</c> indica o endereço HTTPS para a
    /// notificação de conclusão.
    /// </para>
    /// <para>
    /// Quando aceita, a abertura grava na pasta Retorno o XML <c>retConsultarPagamentos</c>
    /// com <c>tiqueteSolicitacao</c> e a estimativa de processamento em segundos em <c>tEASegundos</c>.
    /// </para>
    /// <para>
    /// O ERP usa esta tarefa para iniciar a consulta, guarda o tíquete e acompanha a solicitação
    /// com <see cref="TaskAACBSConsultarSituacaoSolicitacao"/>. Os dados de pagamentos são entregues
    /// por <see cref="TaskAACBSBaixarArquivoRetorno"/>.
    /// </para>
    /// </remarks>
    internal sealed class TaskAACBSConsultarPagamentos : TaskAACBS
    {
        internal TaskAACBSConsultarPagamentos(string arquivo)
            : base(arquivo, Servicos.AACBSConsultarPagamentos, Unimake.Business.DFe.Servicos.Servico.AACBSConsultarPagamentos, "consultarPagamentos", abertura: true)
        {
        }

        protected override DFeAACBS.ServicoBase CriarServico(string xml, Configuracao configuracao) =>
            new DFeAACBS.ConsultarPagamentos(xml, configuracao);
    }
}
