using NFe.Components;
using NFe.Settings;
using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Xml;
using Unimake.Business.DFe;
using Unimake.Business.DFe.Servicos;
using AACBSAutenticacaoException = Unimake.Business.DFe.Servicos.AACBS.AACBSAutenticacaoException;
using ServicoAACBS = Unimake.Business.DFe.Servicos.AACBS.ServicoBase;

namespace NFe.Service.AACBS
{
    internal abstract class TaskAACBS : TaskAbst
    {
        private sealed class ReferenciaDownload
        {
            internal static readonly ReferenciaDownload LegadoEntregue = new ReferenciaDownload(null);

            internal string Ramo { get; }
            internal string Tiquete { get; }
            internal bool EhPagamentoOuRecolhimento { get; }
            internal bool EhDebitoOuCredito => Ramo == "retArquivoDebitos" || Ramo == "retArquivoCreditos";

            internal ReferenciaDownload(string ramo, string tiquete = null, bool ehPagamentoOuRecolhimento = false)
            {
                Ramo = ramo;
                Tiquete = tiquete;
                EhPagamentoOuRecolhimento = ehPagamentoOuRecolhimento;
            }
        }

        // Substituição usada pelos testes de arquivo para manter a execução offline.
        internal static Func<Servicos, string, Configuracao, string> ExecutarServico { get; set; }

        private readonly string raizEnvio;
        private readonly string raizRetorno;
        private readonly Servico servicoDll;
        private readonly bool abertura;
        private readonly bool confereCnpj;
        private bool EhLink => Servico == Servicos.AACBSConsultarLinkDownload;
        private bool EhAberturaDarf => Servico == Servicos.AACBSGerarDarfAdquirente ||
            Servico == Servicos.AACBSGerarDarfContribuinte;
        private bool EhAberturaPagamentosOuRecolhimentos => Servico == Servicos.AACBSConsultarPagamentos ||
            Servico == Servicos.AACBSConsultarRecolhimentos;
        private bool EhAberturaDebitoOuCredito => Servico == Servicos.AACBSConsultarDebitos || Servico == Servicos.AACBSConsultarCreditos;

        protected TaskAACBS(string arquivo, Servicos servico, Servico servicoDll, string raizEnvio, bool abertura = false)
        {
            NomeArquivoXML = arquivo;
            Servico = servico;
            this.servicoDll = servicoDll;
            this.raizEnvio = raizEnvio;
            raizRetorno = "ret" + char.ToUpperInvariant(raizEnvio[0]) + raizEnvio.Substring(1);
            this.abertura = abertura;
            confereCnpj = abertura || servico == Servicos.AACBSBaixarArquivoRetorno;
        }

        protected abstract ServicoAACBS CriarServico(string xml, Configuracao configuracao);

        public sealed override void Execute() =>
            Executar(AACBSRetornos.CapturarEmpresa(Empresas.FindEmpresaByThread(), NomeArquivoXML));

        internal void Executar(Empresa empresa)
        {
            try
            {
                ValidarOrigem(empresa);
                var xml = LerPedidoValidado(out var documento);
                var raiz = documento.DocumentElement;
                var download = IdentificarDownload(raiz);

                if (abertura || download?.EhPagamentoOuRecolhimento == true || ExecutarServico != null)
                {
                    // Valida antes de reservar uma abertura ou reaproveitar uma entrega de pagamentos ou recolhimentos.
                    ValidarContratoEnvio(documento);
                }

                // Uma entrega histórica pode ser recuperada sem a configuração atual de acesso à Receita.
                if (TentarEntregarRegistro(empresa, reconciliando: false, download: download) ||
                    TentarEntregarCopiaLocal(empresa, download))
                {
                    return;
                }

                var configuracao = ObterConfiguracao(empresa, out var cnpjBase);
                if (confereCnpj && raiz["cnpj", AACBSArquivos.NamespaceXml]?.InnerText != cnpjBase)
                {
                    throw new AACBSFalha("Arquivo", "Informe a base de oito dígitos do CNPJ da matriz configurada para AACBS.");
                }

                var contexto = AACBSContextoSolicitacao.Capturar(empresa, configuracao, cnpjBase);
                if (abertura)
                {
                    ExecutarComRegistro(empresa, xml, configuracao, contexto, FamiliaDaAbertura());
                }
                else
                {
                    var tiquete = raiz["tiqueteSolicitacao", AACBSArquivos.NamespaceXml]?.InnerText;
                    if (string.IsNullOrEmpty(tiquete))
                    {
                        throw new AACBSFalha("Arquivo", "Informe o tíquete da solicitação AACBS.");
                    }

                    var familia = raiz["tipoConsulta", AACBSArquivos.NamespaceXml]?.InnerText;
                    var url = download == null ? null : raiz["urlAssinada", AACBSArquivos.NamespaceXml]?.InnerText ?? string.Empty;
                    familia = contexto.Validar(empresa, tiquete, familia, url);
                    if (EhLink)
                    {
                        ExecutarComRegistro(empresa, xml, configuracao, contexto, familia, tiquete);
                    }
                    else
                    {
                        ExecutarConsulta(empresa, xml, configuracao, download);
                    }
                }
            }
            catch (AACBSFalha falha)
            {
                AACBSRetornos.Rejeitar(empresa, NomeArquivoXML, Servico, falha);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                AACBSRetornos.Registrar(Servico, "Não foi possível acessar os arquivos locais do pedido para processamento.");
            }
            catch (Exception)
            {
                AACBSRetornos.Rejeitar(empresa, NomeArquivoXML, Servico,
                    new AACBSFalha("Arquivo", "Não foi possível preparar ou concluir o processamento local do pedido."));
            }
        }

        private string FamiliaDaAbertura()
        {
            switch (Servico)
            {
                case Servicos.AACBSConsultarDebitos: return "DEBITOS";
                case Servicos.AACBSConsultarCreditos: return "CREDITOS";
                case Servicos.AACBSConsultarPagamentos: return "PAGAMENTOS";
                case Servicos.AACBSConsultarRecolhimentos: return "RECOLHIMENTOS";
                case Servicos.AACBSGerarDarfAdquirente: return "DARF_ADQUIRENTE";
                case Servicos.AACBSGerarDarfContribuinte: return "DARF_CONTRIBUINTE";
                default: throw new InvalidOperationException("Serviço de abertura AACBS desconhecido.");
            }
        }

        private ReferenciaDownload IdentificarDownload(XmlElement raiz)
        {
            if (Servico != Servicos.AACBSBaixarArquivoRetorno)
            {
                return null;
            }

            var familia = raiz?["tipoConsulta", AACBSArquivos.NamespaceXml]?.InnerText;
            switch (familia)
            {
                case "DEBITOS": return new ReferenciaDownload("retArquivoDebitos", TiqueteDoDownload(raiz, "AACBS"));
                case "CREDITOS": return new ReferenciaDownload("retArquivoCreditos", TiqueteDoDownload(raiz, "AACBS"));
                case "PAGAMENTOS":
                    return new ReferenciaDownload("retArquivoPagamentos", TiqueteDoDownload(raiz, "AACBS"), ehPagamentoOuRecolhimento: true);
                case "RECOLHIMENTOS":
                    return new ReferenciaDownload("retArquivoRecolhimentos", TiqueteDoDownload(raiz, "AACBS"), ehPagamentoOuRecolhimento: true);
                case "DARF_ADQUIRENTE": return new ReferenciaDownload("retArquivoDarfAdquirente", TiqueteDoDownload(raiz, "do DARF"));
                case "DARF_CONTRIBUINTE": return new ReferenciaDownload("retArquivoDarfContribuinte", TiqueteDoDownload(raiz, "do DARF"));
                default: throw new AACBSFalha("Arquivo",
                    "Informe DEBITOS, CREDITOS, PAGAMENTOS, RECOLHIMENTOS, DARF_ADQUIRENTE ou DARF_CONTRIBUINTE para o download AACBS.");
            }
        }

        private static string TiqueteDoDownload(XmlElement raiz, string complemento)
        {
            var tiquete = raiz["tiqueteSolicitacao", AACBSArquivos.NamespaceXml]?.InnerText;
            if (string.IsNullOrEmpty(tiquete))
            {
                throw new AACBSFalha("Arquivo", "Informe o tíquete da solicitação no pedido de download " + complemento + ".");
            }
            return tiquete;
        }

        private void ValidarOrigem(Empresa empresa)
        {
            if (empresa?.ConfiguracaoAusente == true)
            {
                throw new AACBSFalha("Configuração", Empresa.MensagemConfiguracaoAusente);
            }

            if (empresa == null || !AACBSRetornos.NaPastaOuTemp(NomeArquivoXML, empresa.PastaXmlEnvio) ||
                AACBSRetornos.NaPastaOuTemp(NomeArquivoXML, empresa.PastaValidar) ||
                AACBSRetornos.NaPastaOuTemp(NomeArquivoXML, empresa.PastaXmlEmLote) ||
                AACBSRetornos.NaPastaOuTemp(NomeArquivoXML, empresa.PastaContingencia))
            {
                throw new AACBSFalha("Origem", "Envie o XML pela pasta de envio da empresa habilitada para AACBS.");
            }
        }

        internal void Reconciliar(Empresa empresa)
        {
            if (empresa?.ConfiguracaoAusente == true)
            {
                return;
            }

            try
            {
                ValidarOrigem(empresa);
                if (TentarEntregarRegistro(empresa, reconciliando: true) ||
                    TentarEntregarCopiaLocal(empresa, reconciliando: true))
                {
                    return;
                }

                if (abertura)
                {
                    ConservarAberturaInterrompida(empresa);
                    return;
                }

                if (TentarRecuperarPublicacao(empresa))
                {
                    return;
                }

                throw new AACBSFalha("Tentativa",
                    "O processamento local foi interrompido antes de registrar um resultado. Repita apenas esta etapa com outro identificador de arquivo e o mesmo tíquete, se o seu contexto estiver comprovado.");
            }
            catch (AACBSFalha falha)
            {
                AACBSRetornos.Rejeitar(empresa, NomeArquivoXML, Servico, falha);
            }
            catch (Exception)
            {
                AACBSRetornos.Registrar(Servico, "Não foi possível reconciliar o registro da tentativa local.");
            }
        }

        private void ConservarAberturaInterrompida(Empresa empresa)
        {
            ValidarNomePedido();
            if (!AACBSArquivos.TentarIdentificarRetornoXml(NomeArquivoXML, out var ehRetorno))
            {
                return;
            }
            if (ehRetorno)
            {
                throw new AACBSFalha("Arquivo", "Raiz, namespace ou versão XML incompatível com o pedido.");
            }

            // Em Temp, a abertura pode ter sido enviada antes de o arquivo ou o registro se tornar ilegível.
            var caminho = CaminhoRegistro(empresa);
            using (var tentativa = AACBSTentativa.Abrir(caminho, out var nova))
            {
                if (tentativa == null)
                {
                    return;
                }
                if (nova && !EhAberturaDarf)
                {
                    // Reserve a identidade antes de retirar de Temp um pedido que pode ter sido enviado.
                    AACBSTentativa.RegistrarInicio(tentativa);
                    tentativa.Position = 0;
                }
                TratarRegistro(empresa, tentativa, caminho, reconciliando: true);
            }
            AACBSTentativa.LimparDesfechoEntregue(caminho, Servico, NomeArquivoXML);
        }

        private bool TentarRecuperarPublicacao(Empresa empresa, FileStream tentativa = null, ReferenciaDownload download = null)
        {
            var caminhoXml = AACBSRetornos.CaminhoXml(empresa, NomeArquivoXML, Servico);
            if (tentativa == null && Servico != Servicos.AACBSBaixarArquivoRetorno)
            {
                if (File.Exists(caminhoXml))
                {
                    AACBSRetornos.RemoverPedido(NomeArquivoXML, Servico);
                    return true;
                }
            }
            else if (!RegistroAusente(caminhoXml))
            {
                var xml = LerXmlLocal(caminhoXml, ReferenciaDownloadRecuperada(download), out var incompativel);
                if (xml != null)
                {
                    // A entrega ao ERP já ocorreu. Confirme o estado mesmo se o ERP consumir o arquivo nesta janela.
                    if (tentativa == null || (GuardarTentativa(tentativa, AACBSTentativa.Resposta, xml) &&
                                              TentarConfirmarEntrega(tentativa, erro: false)))
                    {
                        AACBSRetornos.RemoverErroAnterior(empresa, NomeArquivoXML, Servico);
                        AACBSRetornos.RemoverPedido(NomeArquivoXML, Servico);
                    }
                    return true;
                }
                if (incompativel)
                {
                    if (!AACBSRetornos.ArquivarXmlIncompativel(empresa, caminhoXml, Servico))
                    {
                        return true;
                    }
                    if (tentativa == null)
                    {
                        throw RetornoInvalido(0);
                    }
                }
            }

            var caminhoErro = AACBSRetornos.CaminhoErro(empresa, NomeArquivoXML, Servico);
            if (!File.Exists(caminhoErro))
            {
                return false;
            }

            var erro = File.ReadAllText(caminhoErro);
            if (tentativa == null)
            {
                AACBSRetornos.ArquivarErro(empresa, NomeArquivoXML, Servico, erro);
            }
            else
            {
                if (!AACBSRetornos.ErroFormatado(erro))
                {
                    return false;
                }
                if (GuardarTentativa(tentativa, AACBSTentativa.Falha, erro) && TentarConfirmarEntrega(tentativa, erro: true))
                {
                    AACBSRetornos.ArquivarErro(empresa, NomeArquivoXML, Servico, erro);
                }
            }
            return true;
        }

        private bool TentarEntregarRegistro(Empresa empresa, bool reconciliando, ReferenciaDownload download = null)
        {
            if (string.IsNullOrWhiteSpace(empresa.PastaXmlErro))
            {
                return false;
            }

            var caminho = CaminhoRegistro(empresa, criarPasta: false);
            try
            {
                using (var tentativa = AACBSTentativa.AbrirExistente(caminho, out var ocupada))
                {
                    if (tentativa != null)
                    {
                        TratarRegistro(empresa, tentativa, caminho, reconciliando, download);
                    }
                    else if (ocupada)
                    {
                        return true;
                    }
                    else
                    {
                        if (!RegistroAusente(caminho))
                        {
                            AACBSRetornos.Registrar(Servico, "Não foi possível verificar os registros locais do pedido.");
                            return true;
                        }
                        return false;
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                AACBSRetornos.Registrar(Servico, "Não foi possível verificar os registros locais do pedido.");
                return true;
            }

            AACBSTentativa.LimparDesfechoEntregue(caminho, Servico, NomeArquivoXML);
            return true;
        }

        private string CaminhoRegistro(Empresa empresa, bool criarPasta = true) =>
            AACBSTentativa.Caminho(empresa, NomeArquivoXML,
                abertura ? AACBSTentativa.ExtensaoAbertura : AACBSTentativa.ExtensaoEntrega, criarPasta);

        private static bool RegistroAusente(string caminho) =>
            AACBSArquivos.AusenciaConfirmada(caminho) || AACBSArquivos.AusenciaConfirmada(Path.GetDirectoryName(caminho));

        private static Configuracao ObterConfiguracao(Empresa empresa, out string cnpjBase)
        {
            try
            {
                var configuracao = empresa.CriarConfiguracaoAACBS(out cnpjBase);
                configuracao.BuscarConfiguracaoPastaBase = false;
                return configuracao;
            }
            catch (InvalidOperationException falha)
            {
                // As mensagens desse método são validações locais da configuração AACBS.
                throw new AACBSFalha("Configuração", falha.Message);
            }
        }

        private void ValidarNomePedido()
        {
            var extensao = AACBSArquivos.Extensao(Servico).EnvioXML;
            var nome = Path.GetFileName(NomeArquivoXML);
            if (nome.Length <= extensao.Length || !nome.EndsWith(extensao, StringComparison.OrdinalIgnoreCase))
            {
                throw new AACBSFalha("Arquivo", "Use um identificador no nome e o sufixo XML de envio da operação.");
            }
        }

        private string LerPedidoValidado(out XmlDocument documento)
        {
            ValidarNomePedido();
            var xml = LerPedido(out documento);
            if (!RaizEsperada(documento.DocumentElement, raizEnvio))
            {
                throw new AACBSFalha("Arquivo", "Raiz, namespace ou versão XML incompatível com o pedido.");
            }
            return xml;
        }

        private string LerPedido(out XmlDocument documento)
        {
            try
            {
                using (var stream = new FileStream(NomeArquivoXML, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var leitor = new XmlTextReader(stream)
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null,
                    Normalization = true
                })
                {
                    leitor.Read();
                    var codificacao = leitor.Encoding;
                    documento = new XmlDocument { PreserveWhitespace = true, XmlResolver = null };
                    documento.Load(leitor);
                    stream.Position = 0;
                    using (var texto = new StreamReader(stream, codificacao ?? AACBSRetornos.Utf8, true, 4096, true))
                    {
                        return texto.ReadToEnd();
                    }
                }
            }
            catch (Exception ex) when (!(ex is IOException || ex is UnauthorizedAccessException))
            {
                throw new AACBSFalha("Arquivo", "XML de envio inválido ou indisponível para leitura.");
            }
        }

        private void ValidarContratoEnvio(XmlDocument documento) =>
            ValidarContrato(documento, "Arquivo", "XML de envio incompatível com o contrato da operação.");

        private void ValidarContrato(XmlDocument documento, string categoria, string mensagem)
        {
            var configuracao = new Configuracao
            {
                TipoDFe = TipoDFe.AACBS,
                CodigoUF = (int)UFBrasil.AN,
                TipoAmbiente = TipoAmbiente.Producao,
                Servico = servicoDll,
                SchemaVersao = AACBSArquivos.Versao,
                BuscarConfiguracaoPastaBase = false
            };

            try
            {
                if (new ValidarEstruturaXML().ValidarServico(documento, configuracao).Validado)
                {
                    return;
                }
            }
            catch (Exception)
            {
                // A validação pode informar trechos do XML em sua exceção.
            }

            throw new AACBSFalha(categoria, mensagem, categoria == "Retorno" && abertura);
        }

        private void ExecutarComRegistro(Empresa empresa, string xml, Configuracao configuracao,
            AACBSContextoSolicitacao contexto, string familia, string tiquete = null)
        {
            FileStream tentativa;
            bool nova;
            string caminho;
            try
            {
                caminho = CaminhoRegistro(empresa);
                tentativa = AACBSTentativa.Abrir(caminho, out nova);
            }
            catch (Exception)
            {
                throw new AACBSFalha("Armazenamento", "Não foi possível acessar o registro local da tentativa.");
            }

            if (tentativa == null)
            {
                AACBSRetornos.Registrar(Servico, "Esta tentativa já está em processamento.");
                return;
            }

            try
            {
                using (tentativa)
                {
                    if (!nova)
                    {
                        TratarRegistro(empresa, tentativa, caminho, reconciliando: false);
                        return;
                    }

                    try
                    {
                        AACBSTentativa.RegistrarInicio(tentativa, exigeOrigem: true);
                        // Registra a origem antes da chamada para recuperá-la mesmo após troca de configuração.
                        contexto.GuardarOrigem(caminho, familia, tiquete);
                    }
                    catch (Exception)
                    {
                        RegistrarFalha(empresa, tentativa, new AACBSFalha("Armazenamento",
                            "Não foi possível registrar a origem da tentativa. O pedido não foi enviado."));
                        return;
                    }

                    string retorno;
                    try
                    {
                        retorno = ExecutarEConferirRetorno(xml, configuracao);
                    }
                    catch (AACBSFalha falha)
                    {
                        RegistrarFalha(empresa, tentativa, falha, exigirRegistro: EhAberturaPagamentosOuRecolhimentos);
                        return;
                    }

                    if (GuardarTentativa(tentativa, AACBSTentativa.Resposta, retorno))
                    {
                        EntregarRegistro(empresa, tentativa, retorno, erro: false, recuperado: false);
                    }
                    else
                    {
                        // A recuperação escreve o contexto antes de publicar a cópia ao ERP.
                        PreservarCopiaLocal(empresa, retorno, AACBSTentativa.ExtensaoCopiaComOrigem);
                    }
                }
            }
            finally
            {
                AACBSTentativa.LimparDesfechoEntregue(caminho, Servico, NomeArquivoXML);
            }
        }

        private void ExecutarConsulta(Empresa empresa, string xml, Configuracao configuracao, ReferenciaDownload download)
        {
            string retorno;
            var erro = false;
            try
            {
                retorno = ExecutarEConferirRetorno(xml, configuracao, download);
            }
            catch (AACBSFalha falha)
            {
                retorno = AACBSRetornos.FormatarErro(Servico, falha);
                erro = true;
            }

            // As consultas só precisam de um registro transitório entre o resultado e a entrega.
            var guardado = false;
            string caminho = null;
            try
            {
                caminho = CaminhoRegistro(empresa);
                using (var entrega = AACBSTentativa.Abrir(caminho, out var nova))
                {
                    if (!nova)
                    {
                        guardado = true;
                        if (entrega != null)
                        {
                            TratarRegistro(empresa, entrega, caminho, reconciliando: false, download: download);
                        }
                    }
                    else if (GuardarTentativa(entrega, erro ? AACBSTentativa.Falha : AACBSTentativa.Resposta, retorno))
                    {
                        guardado = true;
                        EntregarRegistro(empresa, entrega, retorno, erro, recuperado: false);
                    }
                }
            }
            catch (Exception)
            {
                AACBSRetornos.Registrar(Servico, "Não foi possível gravar ou entregar o resultado no registro local.");
            }

            if (!guardado)
            {
                EntregarSemRegistro(empresa, retorno, erro);
            }
            if (caminho != null)
            {
                AACBSTentativa.LimparDesfechoEntregue(caminho, Servico, NomeArquivoXML);
            }
        }

        private void TratarRegistro(Empresa empresa, FileStream tentativa, string caminho, bool reconciliando,
            ReferenciaDownload download = null)
        {
            var estado = AACBSTentativa.LerEstado(tentativa, out var exigeOrigem);
            if (estado == AACBSTentativa.RespostaEntregue && reconciliando && !abertura &&
                Servico != Servicos.AACBSBaixarArquivoRetorno)
            {
                AACBSRetornos.RemoverPedido(NomeArquivoXML, Servico);
                return;
            }

            var estadoConfirmado = estado >= AACBSTentativa.Resposta && estado <= AACBSTentativa.FalhaEntregue;
            if (TentarEntregarDesfecho(empresa, tentativa, download, estado, estadoConfirmado, reconciliando))
            {
                return;
            }

            if (abertura)
            {
                var conciliacao = Path.ChangeExtension(caminho, AACBSTentativa.ExtensaoConciliacao);
                if (LerXmlLocal(conciliacao, null, out _) != null)
                {
                    if (!exigeOrigem)
                    {
                        AACBSTentativa.RegistrarInicio(tentativa, exigeOrigem: true);
                    }
                    RegistrarFalhaDeContexto(empresa, tentativa, Path.GetFileName(conciliacao),
                        "A abertura AACBS foi encaminhada para conciliação após uma falha na comprovação de origem.");
                    return;
                }
            }

            download = ReferenciaDownloadRecuperada(download);
            var resposta = estadoConfirmado ? null : LerRespostaDaTentativa(tentativa, download);
            var copiaIncompativel = false;
            if (resposta == null && (abertura || EhLink))
            {
                var copiaComOrigem = Path.ChangeExtension(caminho, AACBSTentativa.ExtensaoCopiaComOrigem);
                resposta = LerXmlLocal(copiaComOrigem, download, out copiaIncompativel);
                if (!exigeOrigem && (resposta != null || copiaIncompativel))
                {
                    // A cópia atual conserva a exigência mesmo se o diário precisar ser reconstruído.
                    AACBSTentativa.RegistrarInicio(tentativa, exigeOrigem: true);
                    exigeOrigem = true;
                }
            }
            if (resposta == null && !exigeOrigem)
            {
                var copiaLegada = Path.ChangeExtension(caminho, AACBSTentativa.ExtensaoCopia);
                resposta = LerXmlLocal(copiaLegada, download, out copiaIncompativel);
            }

            if (resposta == null)
            {
                // O recibo de abertura de pagamentos ou recolhimentos depende do vínculo com a tentativa local.
                if (!exigeOrigem && (EhAberturaDarf || Servico == Servicos.AACBSBaixarArquivoRetorno) &&
                    TentarRecuperarPublicacao(empresa, tentativa, download))
                {
                    return;
                }

                var mensagem = EhAberturaDarf
                    ? "A abertura do DARF ficou sem resultado recuperável. Concilie o desfecho da solicitação antes de decidir sobre outra abertura."
                    : "Já existe um registro sem resultado recuperável para este identificador. O pedido não foi reenviado.";
                if (EhAberturaDebitoOuCredito)
                {
                    mensagem = "A abertura da consulta ficou sem desfecho recuperável e foi reservada para conciliação. Se já houver um tíquete com contexto comprovado, retome pelo mesmo tíquete.";
                }
                var falha = copiaIncompativel && !EhAberturaDarf
                    ? RetornoInvalido(0, EhAberturaDebitoOuCredito ? mensagem : null)
                    : new AACBSFalha("Tentativa", mensagem, abertura);
                RegistrarFalha(empresa, tentativa, falha, exigirRegistro: abertura);
                return;
            }

            if (GuardarTentativa(tentativa, AACBSTentativa.Resposta, resposta))
            {
                EntregarRegistro(empresa, tentativa, resposta, erro: false, recuperado: true);
            }
        }

        private bool TentarEntregarDesfecho(Empresa empresa, FileStream tentativa, ReferenciaDownload download,
            int estado, bool estadoConfirmado, bool reconciliando)
        {
            string conteudo;
            bool erro;
            try
            {
                if (estadoConfirmado)
                {
                    conteudo = AACBSTentativa.LerConteudo(tentativa, ref estado);
                    erro = estado == AACBSTentativa.Falha || estado == AACBSTentativa.FalhaEntregue;
                }
                else if (AACBSTentativa.TentarLerDesfecho(tentativa, out var desfecho, out conteudo))
                {
                    erro = desfecho == AACBSTentativa.Falha;
                }
                else
                {
                    return false;
                }

                if (string.IsNullOrEmpty(conteudo) || (erro && !AACBSRetornos.ErroFormatado(conteudo)))
                {
                    return false;
                }
                if (!erro)
                {
                    download = ReferenciaDownloadRecuperada(download,
                        permitirLegadoEntregue: reconciliando && estado == AACBSTentativa.RespostaEntregue);
                    ConferirRetorno(conteudo, 0, download, recuperando: true);
                }
            }
            catch (AACBSFalha) { return false; }
            catch (InvalidDataException) { return false; }
            catch (DecoderFallbackException) { return false; }

            if (reconciliando && estado == AACBSTentativa.RespostaEntregue)
            {
                if (download?.EhPagamentoOuRecolhimento == true)
                {
                    var destino = AACBSRetornos.CaminhoXml(empresa, NomeArquivoXML, Servico);
                    LerXmlLocal(destino, download, out var incompativel);
                    // Um nome em uma pasta monitorada também pode pertencer a outro pedido.
                    if (incompativel && (RetornoEmOrigemMonitorada(empresa, destino) ||
                                        !PublicarXmlLocal(empresa, conteudo)))
                    {
                        return true;
                    }
                }
                AACBSRetornos.RemoverErroAnterior(empresa, NomeArquivoXML, Servico);
                AACBSRetornos.RemoverPedido(NomeArquivoXML, Servico);
            }
            else if (reconciliando && estado == AACBSTentativa.FalhaEntregue)
            {
                AACBSRetornos.ArquivarErro(empresa, NomeArquivoXML, Servico, conteudo);
            }
            else
            {
                EntregarRegistro(empresa, tentativa, conteudo, erro, recuperado: true,
                    republicacaoConfirmada: estado == AACBSTentativa.RespostaEntregue);
            }
            return true;
        }

        private void RegistrarFalha(Empresa empresa, FileStream tentativa, AACBSFalha falha, bool exigirRegistro = false)
        {
            var erro = AACBSRetornos.FormatarErro(Servico, falha);
            if (GuardarTentativa(tentativa, AACBSTentativa.Falha, erro))
            {
                EntregarRegistro(empresa, tentativa, erro, erro: true, recuperado: false);
            }
            else if (!exigirRegistro)
            {
                EntregarSemRegistro(empresa, erro, erro: true);
            }
        }

        private void EntregarRegistro(Empresa empresa, FileStream tentativa, string conteudo, bool erro, bool recuperado,
            bool republicacaoConfirmada = false)
        {
            if (!erro && !republicacaoConfirmada && (abertura || EhLink))
            {
                try
                {
                    AACBSTentativa.LerEstado(tentativa, out var exigeOrigem);
                    AACBSContextoSolicitacao.RegistrarRetorno(empresa, tentativa.Name, conteudo, abertura,
                        exigeOrigem, abertura ? FamiliaDaAbertura() : null);
                }
                catch (Exception ex) when (ex is AACBSFalha || ex is XmlException ||
                                           ex is DecoderFallbackException || ex is FormatException)
                {
                    PreservarEComunicarFalhaDeContexto(empresa, tentativa, conteudo, ex as AACBSFalha);
                    return;
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    AACBSRetornos.Registrar(Servico, "O resultado aguarda a gravação do contexto local AACBS.");
                    return;
                }
            }

            if (erro)
            {
                if (!AACBSRetornos.PublicarErro(empresa, NomeArquivoXML, Servico, conteudo, recuperado))
                {
                    return;
                }
            }
            else if (!PublicarXmlLocal(empresa, conteudo))
            {
                return;
            }

            if (!TentarConfirmarEntrega(tentativa, erro))
            {
                return;
            }

            if (erro)
            {
                AACBSRetornos.ArquivarErro(empresa, NomeArquivoXML, Servico, conteudo);
            }
            else
            {
                AACBSRetornos.RemoverPedido(NomeArquivoXML, Servico);
            }
        }

        private void PreservarEComunicarFalhaDeContexto(Empresa empresa, FileStream tentativa, string retorno, AACBSFalha falha)
        {
            string recibo;
            try
            {
                // O diário mantém a resposta até haver uma cópia durável para conciliação.
                recibo = AACBSContextoSolicitacao.PreservarParaConciliacao(tentativa.Name, retorno);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                AACBSRetornos.Registrar(Servico, "O resultado aguarda o arquivamento para conciliação AACBS.");
                return;
            }

            RegistrarFalhaDeContexto(empresa, tentativa, recibo,
                falha?.Message ?? "A comprovação de origem do resultado AACBS está inválida.");
        }

        private void RegistrarFalhaDeContexto(Empresa empresa, FileStream tentativa, string recibo, string mensagem)
        {
            RegistrarFalha(empresa, tentativa, new AACBSFalha("Contexto",
                mensagem + " Consulte o arquivo " + recibo + " na pasta Erro\\AACBS.", abertura), exigirRegistro: true);
        }

        private bool TentarConfirmarEntrega(FileStream tentativa, bool erro)
        {
            try
            {
                AACBSTentativa.MarcarEstado(tentativa, erro ? AACBSTentativa.FalhaEntregue : AACBSTentativa.RespostaEntregue);
                return true;
            }
            catch (Exception)
            {
                AACBSRetornos.Registrar(Servico, "O retorno foi gravado, mas não foi possível confirmar a entrega no registro local.");
                return false;
            }
        }

        private static bool RetornoEmOrigemMonitorada(Empresa empresa, string arquivo)
        {
            var pasta = Path.GetDirectoryName(arquivo);
            return AACBSRetornos.OrigemGeral(arquivo) ||
                new[] { empresa }.Concat(Empresas.Configuracoes.ToArray()).Any(cadastro => cadastro != null &&
                    (Empresa.EhPastaOuTempAACBS(pasta, cadastro.PastaXmlEnvio) ||
                     cadastro.EhPastaReservadaParaOutroServicoAACBS(pasta)));
        }

        private string LerXmlLocal(string caminho, ReferenciaDownload download, out bool incompativel)
        {
            incompativel = false;
            try
            {
                string xml;
                using (var leitor = new StreamReader(caminho, AACBSRetornos.Utf8, detectEncodingFromByteOrderMarks: false))
                {
                    xml = leitor.ReadToEnd();
                }
                if (xml.Length > 0 && xml[0] == '\uFEFF')
                {
                    xml = xml.Substring(1);
                }
                ConferirRetorno(xml, 0, download, recuperando: true);
                return xml;
            }
            catch (Exception ex) when (ex is AACBSFalha || ex is DecoderFallbackException)
            {
                incompativel = true;
                return null;
            }
            catch (IOException ex) when ((ex is FileNotFoundException || ex is DirectoryNotFoundException) && RegistroAusente(caminho))
            {
                return null;
            }
        }

        private string LerRespostaDaTentativa(FileStream tentativa, ReferenciaDownload download)
        {
            // Registros legados sem confirmação só permitem recuperar um XML válido.
            if (tentativa.Length <= 1)
            {
                return null;
            }

            try
            {
                var retorno = AACBSTentativa.LerConteudoLegado(tentativa);
                ConferirRetorno(retorno, 0, download, recuperando: true);
                return retorno;
            }
            catch (AACBSFalha) { return null; }
            catch (DecoderFallbackException) { return null; }
        }

        private bool GuardarTentativa(FileStream tentativa, int estado, string conteudo)
        {
            try
            {
                AACBSTentativa.Guardar(tentativa, estado, conteudo);
                return true;
            }
            catch (Exception)
            {
                AACBSRetornos.Registrar(Servico, "Não foi possível gravar o resultado no registro da tentativa.");
                return false;
            }
        }

        private void EntregarSemRegistro(Empresa empresa, string retorno, bool erro)
        {
            if (erro)
            {
                if (AACBSRetornos.PublicarErro(empresa, NomeArquivoXML, Servico, retorno))
                {
                    AACBSRetornos.ArquivarErro(empresa, NomeArquivoXML, Servico, retorno);
                }
                return;
            }

            if (PublicarXmlLocal(empresa, retorno))
            {
                AACBSRetornos.RemoverPedido(NomeArquivoXML, Servico);
                return;
            }

            PreservarCopiaLocal(empresa, retorno);
        }

        private void PreservarCopiaLocal(Empresa empresa, string retorno, string extensao = AACBSTentativa.ExtensaoCopia)
        {
            try
            {
                var copia = AACBSTentativa.Caminho(empresa, NomeArquivoXML, extensao);
                TFunctions.GravarRetornoLocal(copia, retorno, atomico: true);
            }
            catch (Exception)
            {
                AACBSRetornos.Registrar(Servico, "Não foi possível preservar o XML na pasta Erro.");
            }
        }

        private bool TentarEntregarCopiaLocal(Empresa empresa, ReferenciaDownload download = null, bool reconciliando = false)
        {
            if (string.IsNullOrWhiteSpace(empresa.PastaXmlErro))
            {
                return false;
            }

            var caminho = CaminhoRegistro(empresa, criarPasta: false);
            var copia = Path.ChangeExtension(caminho, AACBSTentativa.ExtensaoCopia);
            if (RegistroAusente(copia) && (!(abertura || EhLink) ||
                RegistroAusente(Path.ChangeExtension(caminho, AACBSTentativa.ExtensaoCopiaComOrigem))) &&
                (!abertura || RegistroAusente(Path.ChangeExtension(caminho, AACBSTentativa.ExtensaoConciliacao))))
            {
                return false;
            }

            try
            {
                // Mesmo a cópia sem registro ganha uma confirmação persistida antes da retirada do pedido.
                using (var tentativa = AACBSTentativa.Abrir(caminho, out _))
                {
                    if (tentativa != null)
                    {
                        TratarRegistro(empresa, tentativa, caminho, reconciliando, download);
                    }
                }
                AACBSTentativa.LimparDesfechoEntregue(caminho, Servico, NomeArquivoXML);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                AACBSRetornos.Registrar(Servico, "Não foi possível recuperar a cópia local do resultado.");
            }
            return true;
        }

        private ReferenciaDownload ReferenciaDownloadRecuperada(ReferenciaDownload download, bool permitirLegadoEntregue = false)
        {
            if (download == null && Servico == Servicos.AACBSBaixarArquivoRetorno)
            {
                XmlDocument pedido;
                try
                {
                    LerPedidoValidado(out pedido);
                }
                catch (AACBSFalha) when (permitirLegadoEntregue)
                {
                    // Um download legado já confirmado pode concluir a limpeza mesmo com o pedido em Temp danificado.
                    return ReferenciaDownload.LegadoEntregue;
                }
                download = IdentificarDownload(pedido.DocumentElement);
                if (download.EhPagamentoOuRecolhimento)
                {
                    ValidarContratoEnvio(pedido);
                }
            }
            return download;
        }

        private bool PublicarXmlLocal(Empresa empresa, string retorno)
        {
            vStrXmlRetorno = retorno;
            try
            {
                AACBSRetornos.PublicarXml(NomeArquivoXML, Servico, empresa, retorno);
                return true;
            }
            catch (Exception)
            {
                AACBSRetornos.Registrar(Servico, "Não foi possível entregar o XML na pasta Retorno.");
                return false;
            }
        }

        private string ExecutarEConferirRetorno(string xml, Configuracao configuracao, ReferenciaDownload download = null)
        {
            ServicoAACBS servico = null;
            string retorno;
            // A sessão acompanha apenas esta execução e permite distinguir OAuth do transporte fiscal.
            configuracao.ColetarTelemetriaDisponibilidade = true;
            var canal = new Unimake.Business.DFe.Utility.CanalObservacoesDisponibilidade(1);
            using (var sessao = canal.IniciarOperacao(configuracao, Guid.NewGuid(), Guid.NewGuid()))
            {
                try
                {
                    var executar = ExecutarServico;
                    if (executar != null)
                    {
                        retorno = executar(Servico, xml, configuracao);
                    }
                    else
                    {
                        servico = CriarServico(xml, configuracao);
                        servico.Executar();
                        retorno = servico.RetornoWSString;
                    }
                }
                catch (AACBSFalha)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    var http = servico?.HttpStatusCode ?? 0;
                    sessao.Falhar(ex, http);
                    var etapa = canal.TentarLer(out var observacao) && observacao.TransporteObservado
                        ? observacao.Etapa
                        : null;
                    var httpAutenticacao = etapa == "Autenticacao" ? observacao.HttpStatusCode : 0;
                    if (download?.EhDebitoOuCredito == true)
                    {
                        var httpDownload = http != 0 ? (int)http : etapa == "Servico" ? observacao.HttpStatusCode : 0;
                        if (httpDownload == 404 || httpDownload == 410)
                        {
                            throw new AACBSFalha("Download",
                                "O arquivo da apuração está indisponível e pode haver uma lacuna no período. Obtenha outro link para o mesmo tíquete se a solicitação ainda estiver disponível.",
                                http: httpDownload);
                        }
                    }
                    throw ClassificarFalha(ex, (int)http, etapa, httpAutenticacao);
                }
            }

            if (servico == null)
            {
                ConferirRetorno(retorno, 0, download);
            }
            else
            {
                // A DLL validou o DOM antes de disponibilizar o texto oficial do retorno.
                var http = (int)servico.HttpStatusCode;
                ConferirEnvelope(string.IsNullOrWhiteSpace(retorno) ? null : servico.RetornoWSXML, http, download, recuperando: false);
            }

            return retorno;
        }

        private void ConferirRetorno(string retorno, int http, ReferenciaDownload download, bool recuperando = false)
        {
            try
            {
                var raiz = new XmlDocument { PreserveWhitespace = true, XmlResolver = null };
                using (var texto = new StringReader(retorno ?? string.Empty))
                using (var leitor = XmlReader.Create(texto, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
                {
                    raiz.Load(leitor);
                }

                ConferirEnvelope(raiz, http, download, recuperando);
                ValidarContrato(raiz, "Retorno", "O serviço não devolveu um XML de aplicação válido.");
            }
            catch (XmlException)
            {
                throw RetornoInvalido(http);
            }
            catch (AACBSFalha)
            {
                throw RetornoInvalido(http);
            }
        }

        private void ConferirEnvelope(XmlDocument documento, int http, ReferenciaDownload download, bool recuperando)
        {
            var elemento = documento?.DocumentElement;
            if (!RaizEsperada(elemento, raizRetorno) ||
                elemento["erroLocal", AACBSArquivos.NamespaceXml] != null)
            {
                throw RetornoInvalido(http);
            }

            if (download != null)
            {
                var ramo = download == ReferenciaDownload.LegadoEntregue
                    ? elemento["retArquivoDebitos", AACBSArquivos.NamespaceXml] ?? elemento["retArquivoCreditos", AACBSArquivos.NamespaceXml]
                    : elemento[download.Ramo, AACBSArquivos.NamespaceXml];
                if (ramo == null || ((recuperando || download.EhPagamentoOuRecolhimento) && download.Tiquete != null &&
                    !string.Equals(ramo["tiqueteSolicitacao", AACBSArquivos.NamespaceXml]?.InnerText,
                        download.Tiquete, StringComparison.Ordinal)))
                {
                    throw RetornoInvalido(http);
                }
            }
        }

        private AACBSFalha RetornoInvalido(int http, string mensagem = null) =>
            new AACBSFalha("Retorno", mensagem ?? "O serviço não devolveu um XML de aplicação válido.", abertura, http);

        private AACBSFalha ClassificarFalha(Exception ex, int http, string etapa, int httpAutenticacao)
        {
            // O corpo da resposta OAuth pode falhar sem o prefixo Autenticar. A etapa observada
            // distingue essa falha de um POST fiscal cujo resultado pode ser indeterminado.
            var falhaTransporte = ex is TimeoutException || ex is HttpRequestException || ex is OperationCanceledException;
            var rejeicaoOAuth = ex as AACBSAutenticacaoException;
            var autenticacao = rejeicaoOAuth != null ||
                                (falhaTransporte && etapa == "Autenticacao") ||
                                ex.Message.StartsWith("AACBS Autenticar:", StringComparison.Ordinal) ||
                                ex.Message.StartsWith("AACBS: autenticação sem token", StringComparison.Ordinal);
            if (autenticacao)
            {
                var statusOAuth = rejeicaoOAuth != null ? (int)rejeicaoOAuth.HttpStatusCode : http;
                return new AACBSFalha("Autenticação", "Falha na autenticação interna da integração.",
                    http: statusOAuth != 0 ? statusOAuth : httpAutenticacao, codigoOAuth: rejeicaoOAuth?.CodigoOAuth);
            }

            if (ex is TimeoutException)
            {
                return new AACBSFalha("Transporte", "Tempo limite na comunicação com o serviço.", abertura, http);
            }

            if (falhaTransporte)
            {
                return new AACBSFalha("Transporte", "Falha na comunicação com o serviço.", abertura, http);
            }

            if (ex is Unimake.Exceptions.ValidarXMLException)
            {
                return new AACBSFalha("Arquivo", "XML de envio incompatível com o contrato da operação.", false, http);
            }

            return new AACBSFalha("Serviço", "Falha na execução ou na leitura do retorno da integração.", abertura, http);
        }

        private static bool RaizEsperada(XmlElement raiz, string nome) =>
            raiz != null && raiz.LocalName == nome && raiz.NamespaceURI == AACBSArquivos.NamespaceXml &&
            raiz.GetAttribute("versao") == AACBSArquivos.Versao;
    }
}
