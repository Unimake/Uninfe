using NFe.Components;
using Unimake.Business.DFe.Servicos;
using DFeAACBS = Unimake.Business.DFe.Servicos.AACBS;

namespace NFe.Service.AACBS
{
    /// <summary>Obtém o XML fiscal da solicitação AACBS pela URL assinada.</summary>
    /// <remarks>
    /// <para>
    /// Recebe o XML <c>baixarArquivoRetorno</c> com <c>tipoConsulta</c> igual a <c>DEBITOS</c>,
    /// <c>CREDITOS</c>, <c>PAGAMENTOS</c>, <c>RECOLHIMENTOS</c>, <c>DARF_ADQUIRENTE</c> ou <c>DARF_CONTRIBUINTE</c>,
    /// a mesma base de oito dígitos do CNPJ em <c>cnpj</c>,
    /// o <c>tiqueteSolicitacao</c>, a <c>urlAssinada</c> completa e, quando informada,
    /// a expiração em <c>urlAssinadaExpiraEm</c>.
    /// </para>
    /// <para>
    /// A DLL usa a autorização da própria URL, confere se o conteúdo corresponde à
    /// solicitação e o converte em XML. A tarefa grava na pasta Retorno o envelope
    /// <c>retBaixarArquivoRetorno</c> com o ramo correspondente à família do pedido.
    /// Para pagamentos e recolhimentos, a tarefa confere o tíquete do arquivo na entrega
    /// e na retomada. O <c>ni</c> de oito ou 14 dígitos é preservado no XML dessas duas famílias.
    /// Nos DARFs, <c>cdRetorno</c> informa o desfecho fiscal do processamento.
    /// Ao retomar um download de DARF, a tarefa confere também o tíquete do retorno local.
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
