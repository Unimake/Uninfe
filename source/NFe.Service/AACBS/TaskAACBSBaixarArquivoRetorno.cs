using NFe.Components;
using Unimake.Business.DFe.Servicos;
using DFeAACBS = Unimake.Business.DFe.Servicos.AACBS;

namespace NFe.Service.AACBS
{
    /// <summary>Obtém o XML fiscal de débitos ou créditos pela URL assinada da solicitação.</summary>
    /// <remarks>
    /// <para>
    /// Recebe o XML <c>baixarArquivoRetorno</c> com <c>tipoConsulta</c> igual a <c>DEBITOS</c>
    /// ou <c>CREDITOS</c>, a mesma base de oito dígitos do CNPJ em <c>cnpj</c>,
    /// o <c>tiqueteSolicitacao</c>, a <c>urlAssinada</c> completa e, quando informada,
    /// a expiração em <c>urlAssinadaExpiraEm</c>.
    /// </para>
    /// <para>
    /// A DLL usa a autorização da própria URL, confere se o conteúdo corresponde à
    /// solicitação e o converte em XML. A tarefa grava na pasta Retorno o envelope
    /// <c>retBaixarArquivoRetorno</c> com <c>retArquivoDebitos</c> ou <c>retArquivoCreditos</c>,
    /// conforme a família consultada. Uma apuração vazia é um resultado válido.
    /// </para>
    /// <para>
    /// O ERP usa esta tarefa após obter a URL assinada. É a etapa em que o ERP recebe
    /// os dados fiscais para ler, armazenar ou incorporar ao sistema.
    /// </para>
    /// </remarks>
    internal sealed class TaskAACBSBaixarArquivoRetorno : TaskAACBS
    {
        internal TaskAACBSBaixarArquivoRetorno(string arquivo)
            : base(arquivo, Servicos.AACBSBaixarArquivoRetorno, Unimake.Business.DFe.Servicos.Servico.AACBSBaixarArquivoRetorno, "baixarArquivoRetorno")
        {
        }

        protected override DFeAACBS.ServicoBase CriarServico(string xml, Configuracao configuracao) =>
            new DFeAACBS.BaixarArquivoRetorno(xml, configuracao);
    }
}
