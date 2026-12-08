using NFe.Components;
using Unimake.Business.DFe.Servicos;
using DFeAACBS = Unimake.Business.DFe.Servicos.AACBS;

namespace NFe.Service.AACBS
{
    /// <summary>Solicita à Receita Federal o processamento dos débitos da CBS.</summary>
    /// <remarks>
    /// <para>
    /// Recebe o XML <c>consultarDebitos</c> com a base de oito dígitos do CNPJ da matriz
    /// configurada para AACBS em <c>cnpj</c>, preservando os zeros à esquerda.
    /// O campo opcional <c>urlRetorno</c> indica o endereço HTTPS para a notificação de conclusão.
    /// </para>
    /// <para>
    /// Quando a abertura é aceita, grava na pasta Retorno o XML <c>retConsultarDebitos</c>
    /// com o tíquete em <c>tiqueteSolicitacao</c> e, em <c>tEASegundos</c>, a estimativa
    /// de processamento em segundos.
    /// </para>
    /// <para>
    /// O ERP usa esta tarefa para iniciar uma consulta de débitos. Deve guardar o tíquete
    /// e acompanhar a mesma solicitação com <see cref="TaskAACBSConsultarSituacaoSolicitacao"/>.
    /// O XML com os débitos é entregue por <see cref="TaskAACBSBaixarArquivoRetorno"/>.
    /// </para>
    /// </remarks>
    internal sealed class TaskAACBSConsultarDebitos : TaskAACBS
    {
        internal TaskAACBSConsultarDebitos(string arquivo)
            : base(arquivo, Servicos.AACBSConsultarDebitos, Unimake.Business.DFe.Servicos.Servico.AACBSConsultarDebitos, "consultarDebitos", abertura: true)
        {
        }

        protected override DFeAACBS.ServicoBase CriarServico(string xml, Configuracao configuracao) =>
            new DFeAACBS.ConsultarDebitos(xml, configuracao);
    }
}
