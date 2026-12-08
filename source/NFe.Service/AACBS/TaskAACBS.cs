using NFe.Components;
using NFe.Settings;
using System;
using System.IO;
using System.Net.Http;
using System.Xml;
using Unimake.Business.DFe;
using Unimake.Business.DFe.Servicos;
using AACBSAutenticacaoException = Unimake.Business.DFe.Servicos.AACBS.AACBSAutenticacaoException;
using ServicoAACBS = Unimake.Business.DFe.Servicos.AACBS.ServicoBase;

namespace NFe.Service.AACBS
{
    internal abstract class TaskAACBS : TaskAbst
    {
        // Substituição usada pelos testes de arquivo para manter a execução offline.
        internal static Func<Servicos, string, Configuracao, string> ExecutarServico { get; set; }

        private readonly string raizEnvio;
        private readonly string raizRetorno;
        private readonly Servico servicoDll;
        private readonly bool abertura;
        private readonly bool confereCnpj;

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
                var extensao = AACBSArquivos.Extensao(Servico).EnvioXML;
                var nome = Path.GetFileName(NomeArquivoXML);
                if (nome.Length <= extensao.Length || !nome.EndsWith(extensao, StringComparison.OrdinalIgnoreCase))
                {
                    throw new AACBSFalha("Arquivo", "Use um identificador no nome e o sufixo XML de envio da operação.");
                }

                var xml = LerPedido(out var documento);
                var raiz = documento.DocumentElement;
                if (!RaizEsperada(raiz, raizEnvio))
                {
                    throw new AACBSFalha("Arquivo", "Raiz, namespace ou versão XML incompatível com o pedido.");
                }

                if (abertura || ExecutarServico != null)
                {
                    // O pedido de abertura precisa ser validado antes de reservar o identificador.
                    ValidarContrato(documento, "Arquivo", "XML de envio incompatível com o contrato da operação.");
                }

                // Uma entrega histórica só depende da origem, da operação e do identificador já registrados.
                var ramoRetorno = RamoRetorno(raiz);
                if (TentarEntregarRegistro(empresa, reconciliando: false, ramoRetorno: ramoRetorno) ||
                    TentarEntregarCopiaLocal(empresa, ramoRetorno))
                {
                    return;
                }

                var configuracao = ObterConfiguracao(empresa, out var cnpjBase);
                if (confereCnpj && raiz["cnpj", AACBSArquivos.NamespaceXml]?.InnerText != cnpjBase)
                {
                    throw new AACBSFalha("Arquivo", "Informe a base de oito dígitos do CNPJ da matriz configurada para AACBS.");
                }

                if (abertura)
                {
                    ExecutarAbertura(empresa, xml, configuracao);
                }
                else
                {
                    ExecutarConsulta(empresa, xml, configuracao, ramoRetorno);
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

        private string RamoRetorno(XmlElement raiz)
        {
            if (Servico != Servicos.AACBSBaixarArquivoRetorno)
            {
                return null;
            }

            var familia = raiz?["tipoConsulta", AACBSArquivos.NamespaceXml]?.InnerText;
            switch (familia)
            {
                case "DEBITOS": return "retArquivoDebitos";
                case "CREDITOS": return "retArquivoCreditos";
                default: throw new AACBSFalha("Arquivo", "O download AACBS aceita apenas DEBITOS ou CREDITOS.");
            }
        }

        private void ValidarOrigem(Empresa empresa)
        {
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
            try
            {
                ValidarOrigem(empresa);
                if (TentarEntregarRegistro(empresa, reconciliando: true) ||
                    TentarEntregarCopiaLocal(empresa, reconciliando: true))
                {
                    return;
                }

                if (AACBSRetornos.XmlPublicado(empresa, NomeArquivoXML, Servico))
                {
                    AACBSRetornos.RemoverPedido(NomeArquivoXML, Servico);
                    return;
                }

                var erroPublicado = AACBSRetornos.CaminhoErro(empresa, NomeArquivoXML, Servico);
                if (File.Exists(erroPublicado))
                {
                    AACBSRetornos.ArquivarErro(empresa, NomeArquivoXML, Servico, File.ReadAllText(erroPublicado));
                    return;
                }

                throw new AACBSFalha("Tentativa",
                    "O processamento local foi interrompido antes de registrar um resultado. Envie um novo pedido com outro identificador.");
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

        private bool TentarEntregarRegistro(Empresa empresa, bool reconciliando, string ramoRetorno = null)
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
                        TratarRegistro(empresa, tentativa, caminho, reconciliando, ramoRetorno);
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

        private void ExecutarAbertura(Empresa empresa, string xml, Configuracao configuracao)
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

            if (!nova)
            {
                using (tentativa)
                {
                    TratarRegistro(empresa, tentativa, caminho, reconciliando: false);
                }
                AACBSTentativa.LimparDesfechoEntregue(caminho, Servico, NomeArquivoXML);
                return;
            }

            using (tentativa)
            {
                try
                {
                    AACBSTentativa.RegistrarInicio(tentativa);
                }
                catch (Exception)
                {
                    throw new AACBSFalha("Armazenamento", "Não foi possível registrar o início da tentativa. O pedido não foi enviado.");
                }

                string retorno;
                try
                {
                    retorno = ExecutarEConferirRetorno(xml, configuracao);
                }
                catch (AACBSFalha falha)
                {
                    RegistrarFalha(empresa, tentativa, falha);
                    return;
                }

                if (GuardarTentativa(tentativa, AACBSTentativa.Resposta, retorno))
                {
                    EntregarRegistro(empresa, tentativa, retorno, erro: false, recuperado: false);
                }
                else
                {
                    EntregarSemRegistro(empresa, retorno, erro: false);
                }
            }
        }

        private void ExecutarConsulta(Empresa empresa, string xml, Configuracao configuracao, string ramoRetorno)
        {
            string retorno;
            var erro = false;
            try
            {
                retorno = ExecutarEConferirRetorno(xml, configuracao, ramoRetorno);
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
                            TratarRegistro(empresa, entrega, caminho, reconciliando: false, ramoRetorno: ramoRetorno);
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

        private void TratarRegistro(Empresa empresa, FileStream tentativa, string caminho, bool reconciliando, string ramoRetorno = null)
        {
            var estado = tentativa.ReadByte();
            if (estado == AACBSTentativa.RespostaEntregue && reconciliando)
            {
                AACBSRetornos.RemoverPedido(NomeArquivoXML, Servico);
                return;
            }

            var estadoConfirmado = estado >= AACBSTentativa.Resposta && estado <= AACBSTentativa.FalhaEntregue;
            if (TentarEntregarDesfecho(empresa, tentativa, ramoRetorno, estado, estadoConfirmado, reconciliando))
            {
                return;
            }

            var ramo = RamoRetornoRecuperado(ramoRetorno);
            var resposta = estadoConfirmado ? null : LerRespostaDaTentativa(tentativa, ramo);
            var arquivoRecuperado = Path.ChangeExtension(caminho, AACBSTentativa.ExtensaoCopia);
            if (resposta == null && !AACBSArquivos.AusenciaConfirmada(arquivoRecuperado))
            {
                resposta = File.ReadAllText(arquivoRecuperado, AACBSRetornos.Utf8);
                ConferirRetorno(resposta, 0, ramo);
            }

            if (resposta == null)
            {
                RegistrarFalha(empresa, tentativa, new AACBSFalha("Tentativa",
                    "Já existe um registro sem resultado recuperável para este identificador. O pedido não foi reenviado.", abertura));
                return;
            }

            if (GuardarTentativa(tentativa, AACBSTentativa.Resposta, resposta))
            {
                EntregarRegistro(empresa, tentativa, resposta, erro: false, recuperado: true);
            }
        }

        private bool TentarEntregarDesfecho(Empresa empresa, FileStream tentativa, string ramoRetorno,
            int estado, bool estadoConfirmado, bool reconciliando)
        {
            string conteudo;
            bool erro;
            try
            {
                if (estadoConfirmado)
                {
                    conteudo = AACBSTentativa.LerConteudo(tentativa, estado);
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
                    ConferirRetorno(conteudo, 0, RamoRetornoRecuperado(ramoRetorno));
                }
            }
            catch (AACBSFalha) { return false; }
            catch (InvalidDataException) { return false; }
            catch (System.Text.DecoderFallbackException) { return false; }

            if (reconciliando && estado == AACBSTentativa.FalhaEntregue)
            {
                AACBSRetornos.ArquivarErro(empresa, NomeArquivoXML, Servico, conteudo);
            }
            else
            {
                EntregarRegistro(empresa, tentativa, conteudo, erro, recuperado: true);
            }
            return true;
        }

        private void RegistrarFalha(Empresa empresa, FileStream tentativa, AACBSFalha falha)
        {
            var erro = AACBSRetornos.FormatarErro(Servico, falha);
            if (GuardarTentativa(tentativa, AACBSTentativa.Falha, erro))
            {
                EntregarRegistro(empresa, tentativa, erro, erro: true, recuperado: false);
            }
            else
            {
                EntregarSemRegistro(empresa, erro, erro: true);
            }
        }

        private void EntregarRegistro(Empresa empresa, FileStream tentativa, string conteudo, bool erro, bool recuperado)
        {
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

            try
            {
                AACBSTentativa.MarcarEstado(tentativa, erro ? AACBSTentativa.FalhaEntregue : AACBSTentativa.RespostaEntregue);
            }
            catch (Exception)
            {
                AACBSRetornos.Registrar(Servico, "O retorno foi gravado, mas não foi possível confirmar a entrega no registro local.");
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

        private string LerRespostaDaTentativa(FileStream tentativa, string ramoRetorno)
        {
            // Registros legados sem confirmação só permitem recuperar um XML válido.
            if (tentativa.Length <= 1)
            {
                return null;
            }

            try
            {
                var retorno = AACBSTentativa.LerConteudoLegado(tentativa);
                ConferirRetorno(retorno, 0, ramoRetorno);
                return retorno;
            }
            catch (AACBSFalha) { return null; }
            catch (System.Text.DecoderFallbackException) { return null; }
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

            try
            {
                var copia = AACBSTentativa.Caminho(empresa, NomeArquivoXML, AACBSTentativa.ExtensaoCopia);
                TFunctions.GravarRetornoLocal(copia, retorno, atomico: true);
            }
            catch (Exception)
            {
                AACBSRetornos.Registrar(Servico, "Não foi possível preservar o XML na pasta Erro.");
            }
        }

        private bool TentarEntregarCopiaLocal(Empresa empresa, string ramoRetorno = null, bool reconciliando = false)
        {
            if (string.IsNullOrWhiteSpace(empresa.PastaXmlErro))
            {
                return false;
            }

            var caminho = CaminhoRegistro(empresa, criarPasta: false);
            var copia = Path.ChangeExtension(caminho, AACBSTentativa.ExtensaoCopia);
            if (RegistroAusente(copia))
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
                        TratarRegistro(empresa, tentativa, caminho, reconciliando, ramoRetorno);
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

        private string RamoRetornoRecuperado(string ramoRetorno)
        {
            if (ramoRetorno == null && Servico == Servicos.AACBSBaixarArquivoRetorno)
            {
                LerPedido(out var pedido);
                return RamoRetorno(pedido.DocumentElement);
            }
            return ramoRetorno;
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

        private string ExecutarEConferirRetorno(string xml, Configuracao configuracao, string ramoRetorno = null)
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
                    throw ClassificarFalha(ex, (int)http, etapa, httpAutenticacao);
                }
            }

            if (servico == null)
            {
                ConferirRetorno(retorno, 0, ramoRetorno);
            }
            else
            {
                // A DLL validou o DOM antes de disponibilizar o texto oficial do retorno.
                var http = (int)servico.HttpStatusCode;
                ConferirEnvelope(string.IsNullOrWhiteSpace(retorno) ? null : servico.RetornoWSXML, http, ramoRetorno);
            }

            return retorno;
        }

        private void ConferirRetorno(string retorno, int http, string ramoRetorno = null)
        {
            try
            {
                var raiz = new XmlDocument { PreserveWhitespace = true, XmlResolver = null };
                using (var texto = new StringReader(retorno ?? string.Empty))
                using (var leitor = XmlReader.Create(texto, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
                {
                    raiz.Load(leitor);
                }

                ConferirEnvelope(raiz, http, ramoRetorno);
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

        private void ConferirEnvelope(XmlDocument documento, int http, string ramoRetorno)
        {
            var elemento = documento?.DocumentElement;
            if (!RaizEsperada(elemento, raizRetorno) ||
                elemento["erroLocal", AACBSArquivos.NamespaceXml] != null ||
                (ramoRetorno != null && elemento[ramoRetorno, AACBSArquivos.NamespaceXml] == null))
            {
                throw RetornoInvalido(http);
            }
        }

        private AACBSFalha RetornoInvalido(int http) =>
            new AACBSFalha("Retorno", "O serviço não devolveu um XML de aplicação válido.", abertura, http);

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
