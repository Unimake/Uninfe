using NFe.Components;
using Unimake.Business.DFe.Servicos;
using DFeAACBS = Unimake.Business.DFe.Servicos.AACBS;

namespace NFe.Service.AACBS
{
    /// <summary>Obtém a URL assinada e temporária do resultado de uma solicitação AACBS concluída.</summary>
    /// <remarks>
    /// <para>
    /// Recebe o XML <c>consultarLinkDownload</c> contendo apenas o mesmo
    /// <c>tiqueteSolicitacao</c> usado para consultar a situação.
    /// </para>
    /// <para>
    /// Quando o link é obtido, grava na pasta Retorno o XML <c>retConsultarLinkDownload</c>
    /// com a <c>urlAssinada</c> do arquivo e, quando informada pela Receita,
    /// a expiração em <c>urlAssinadaExpiraEm</c>.
    /// </para>
    /// <para>
    /// O ERP usa esta tarefa quando a consulta de situação indicar <c>CONCLUIDA</c>.
    /// Deve proteger a URL e preservá-la por inteiro, incluindo parâmetros e escapes,
    /// para enviá-la a <see cref="TaskAACBSBaixarArquivoRetorno"/>.
    /// </para>
    /// </remarks>
    internal sealed class TaskAACBSConsultarLinkDownload : TaskAACBS
    {
        internal TaskAACBSConsultarLinkDownload(string arquivo)
            : base(arquivo, Servicos.AACBSConsultarLinkDownload, Unimake.Business.DFe.Servicos.Servico.AACBSConsultarLinkDownload, "consultarLinkDownload")
        {
        }

        protected override DFeAACBS.ServicoBase CriarServico(string xml, Configuracao configuracao) =>
            new DFeAACBS.ConsultarLinkDownload(xml, configuracao);
    }
}
