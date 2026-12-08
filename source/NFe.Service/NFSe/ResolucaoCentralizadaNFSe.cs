using NFe.Components;
using NFe.Settings;
using System;
using System.IO;
using System.Linq;
using System.Xml;
using Unimake.Business.DFe;
using Unimake.Business.DFe.Servicos;

namespace NFe.Service.NFSe
{
    /// <summary>Identifica o autorizador e o serviço usados durante uma operação de NFS-e.</summary>
    internal sealed class ResultadoResolucaoNFSe
    {
        /// <summary>Cria o resultado local da resolução de uma operação.</summary>
        internal ResultadoResolucaoNFSe(string versao, Servico servico, PadraoNFSe padrao, int codigoAutorizador)
        {
            Versao = versao;
            Servico = servico;
            Padrao = padrao;
            CodigoAutorizador = codigoAutorizador;
        }

        internal Servico Servico { get; }

        internal string Versao { get; }
        internal PadraoNFSe Padrao { get; }
        internal int CodigoAutorizador { get; }

        /// <summary>Prepara a configuração da DLL para esta operação sem alterar o cadastro da empresa.</summary>
        internal Configuracao CriarConfiguracao(Empresa empresa, bool usaTokenSoap = false, bool usaCredenciaisMunicipais = true)
        {
            var configuracao = new Configuracao
            {
                PrepararConexaoTLSAntesDoEnvio = empresa.AtivarPreparacaoTLSAntesEnvioXML,
                TipoDFe = TipoDFe.NFSe,
                CertificadoDigital = empresa.X509Certificado,
                TipoAmbiente = (TipoAmbiente)empresa.AmbienteCodigo,
                CodigoMunicipio = CodigoAutorizador,
                PadraoNFSe = Padrao,
                Servico = Servico,
                SchemaVersao = Versao
            };

            if (Padrao != PadraoNFSe.NACIONAL && usaCredenciaisMunicipais)
            {
                configuracao.MunicipioUsuario = empresa.UsuarioWS;
                configuracao.MunicipioSenha = empresa.SenhaWS;
                configuracao.MunicipioToken = empresa.SenhaWS;
                if (usaTokenSoap)
                {
                    configuracao.TokenSoap = empresa.SenhaWS;
                }
            }

            return configuracao;
        }
    }

    /// <summary>Resolve o destino e delega o catálogo de versões e serviços à Unimake.DFe.</summary>
    internal static class ResolucaoCentralizadaNFSe
    {
        internal const int CodigoNacional = 1001058;
        internal const string NamespaceNacional = "http://www.sped.fazenda.gov.br/nfse";

        /// <summary>Resolve uma operação de arquivo, incluindo leiautes nacionais que também são usados por municípios.</summary>
        internal static ResultadoResolucaoNFSe ResolverOperacao(XmlDocument xml, Servicos operacao, Empresa empresa,
            string arquivo, Servico? servicoFixo = null)
        {
            var raiz = xml.DocumentElement ?? throw new InvalidOperationException("O XML de NFS-e não contém elemento raiz.");
            var municipio = empresa.UnidadeFederativaCodigo;
            var ambiente = (TipoAmbiente)empresa.AmbienteCodigo;
            var padraoCadastrado = Functions.BuscaPadraoNFSe(municipio);
            var instrucoes = xml.ChildNodes.OfType<XmlProcessingInstruction>().Where(item => item.Target == "uninfe-nfse").ToArray();
            if (instrucoes.Length > 1 || (instrucoes.Length == 1 && instrucoes[0].Data.Trim() != "nacional"))
            {
                throw new InvalidOperationException("Para indicar o destino, use uma única instrução <?uninfe-nfse nacional?> antes do elemento raiz.");
            }

            var nacionalExplicito = instrucoes.Length == 1;
            var servicoNacional = IdentificarServicoNacional(raiz, operacao);
            var exclusivoNacional = operacao == Servicos.NFSeConsultarEventosNFSeChaveAcesso ||
                operacao == Servicos.NFSeConsultarDistribuicaoNFSeNSU;
            var raizCompartilhada = raiz.NamespaceURI == NamespaceNacional &&
                (raiz.LocalName == "DPS" || raiz.LocalName == "NFSe" || raiz.LocalName == "pedRegEvento");
            ResultadoResolucaoNFSe resultado;

            if (!nacionalExplicito && !exclusivoNacional && padraoCadastrado != PadraoNFSe.NACIONAL &&
                raizCompartilhada && TentarResolverLeiauteMunicipal(xml, operacao, municipio, padraoCadastrado, ambiente, servicoFixo, out resultado))
            {
                RegistrarDestino(resultado, ambiente, arquivo);
                return resultado;
            }

            if (servicoNacional.HasValue || nacionalExplicito || exclusivoNacional || raizCompartilhada ||
                (raiz.NamespaceURI == NamespaceNacional && raiz.LocalName == "consPedRegEvento"))
            {
                if (operacao == Servicos.NFSeRecepcionarLoteRps && raiz.LocalName == "NFSe" &&
                    raiz.NamespaceURI == NamespaceNacional)
                {
                    throw new InvalidOperationException("NFS-e Nacional: a emissão comum exige uma DPS. O XML com raiz NFSe, inclusive de decisão judicial, não é aceito nessa operação.");
                }

                var versao = DefinirVersao(xml, PadraoNFSe.NACIONAL, CodigoNacional);
                if (!servicoNacional.HasValue)
                {
                    throw new InvalidOperationException($"NFS-e Nacional: o elemento '{raiz.LocalName}' é incompatível com a operação '{operacao}'.");
                }

                resultado = new ResultadoResolucaoNFSe(versao, servicoNacional.Value, PadraoNFSe.NACIONAL, CodigoNacional);
                RegistrarDestino(resultado, ambiente, arquivo);
                ValidarPedidoNacional(raiz, operacao, ambiente);

                if (operacao == Servicos.NFSeRecepcionarLoteRps || operacao == Servicos.NFSeCancelar)
                {
                    // A DLL decide quais versões do leiaute são reconhecidas pelo pacote instalado.
                    var servicoCatalogo = Resolver(xml, PadraoNFSe.NACIONAL, CodigoNacional, ambiente).Servico;
                    if (servicoCatalogo != resultado.Servico)
                    {
                        throw new InvalidOperationException($"NFS-e Nacional: o XML é incompatível com o serviço '{resultado.Servico}'.");
                    }
                }

                // A instrução é local à integração por arquivos e fica fora do documento fiscal.
                if (nacionalExplicito)
                {
                    xml.RemoveChild(instrucoes[0]);
                }
                PrepararPrefixosNacionais(xml);
                return resultado;
            }

            resultado = ResolverConfigurado(xml, padraoCadastrado, municipio, ambiente, servicoFixo);
            RegistrarDestino(resultado, ambiente, arquivo);
            return resultado;
        }

        /// <summary>Adapta XMLs sem assinatura às buscas por nome qualificado feitas pela DLL.</summary>
        private static void PrepararPrefixosNacionais(XmlDocument xml)
        {
            var elementos = xml.GetElementsByTagName("*", NamespaceNacional).OfType<XmlElement>()
                .Where(elemento => elemento.Prefix.Length > 0).ToArray();
            if (elementos.Length == 0)
            {
                return;
            }

            if (xml.GetElementsByTagName("Signature", "http://www.w3.org/2000/09/xmldsig#").Count > 0)
            {
                throw new InvalidOperationException("NFS-e Nacional: a DLL atual não processa este XML assinado com prefixos no namespace fiscal. Envie o XML assinado com namespace padrão ou deixe o UniNFe assinar o documento.");
            }

            foreach (var elemento in elementos)
            {
                elemento.Prefix = string.Empty;
                if (elemento.HasAttribute("xmlns"))
                {
                    elemento.SetAttribute("xmlns", NamespaceNacional);
                }
            }
            // Declara os namespaces padrão necessários antes de a DLL assinar o DOM.
            xml.LoadXml(xml.OuterXml);
        }

        /// <summary>Lista os pares de operação e elemento raiz aceitos pelo Ambiente Nacional.</summary>
        private static Servico? IdentificarServicoNacional(XmlElement raiz, Servicos operacao)
        {
            if (raiz.NamespaceURI.Length == 0 || raiz.NamespaceURI == NamespaceNacional)
            {
                if (operacao == Servicos.NFSeConsultarDistribuicaoNFSeNSU && raiz.LocalName == "distribuicaoNFSe")
                    return Servico.NFSeConsultarDistribuicaoNFSeNSU;
                if (operacao == Servicos.NFSeConsultarEventosNFSeChaveAcesso && raiz.LocalName == "consultaEventosNFSeChaveAcesso")
                    return Servico.NFSeConsultarEventosNFSeChaveAcesso;
            }

            if (raiz.NamespaceURI != NamespaceNacional)
                return null;

            switch (operacao)
            {
                case Servicos.NFSeRecepcionarLoteRps when raiz.LocalName == "DPS":
                    return Servico.NFSeGerarNfse;
                case Servicos.NFSeConsultar when raiz.LocalName == "NFSe":
                    return Servico.NFSeConsultarNfse;
                case Servicos.NFSeConsultarPorRps when raiz.LocalName == "DPS":
                    return Servico.NFSeConsultarNfsePorRps;
                case Servicos.NFSeCancelar when raiz.LocalName == "pedRegEvento":
                    return Servico.NFSeCancelarNfse;
                case Servicos.NFSeRecepcionarEventosDiversos when raiz.LocalName == "pedRegEvento":
                    return Servico.NFSeRecepcionarEventosDiversos;
                case Servicos.NFSeConsultarEventosDiversos when raiz.LocalName == "consPedRegEvento":
                    return Servico.NFSeConsultarEventosDiversos;
                default:
                    return null;
            }
        }

        /// <summary>Verifica a compatibilidade do pedido nacional antes de chamar o serviço da DLL.</summary>
        private static void ValidarPedidoNacional(XmlElement raiz, Servicos operacao, TipoAmbiente ambiente)
        {
            switch (operacao)
            {
                case Servicos.NFSeRecepcionarLoteRps when raiz.LocalName == "DPS":
                    var infDps = raiz["infDPS", NamespaceNacional];
                    if (string.IsNullOrWhiteSpace(raiz.GetAttribute("versao")) ||
                        raiz.ChildNodes.OfType<XmlElement>().Count(elemento => elemento.LocalName == "infDPS" &&
                            elemento.NamespaceURI == NamespaceNacional) != 1)
                    {
                        throw new InvalidOperationException("NFS-e Nacional: a emissão exige DPS com versão declarada e um único elemento infDPS.");
                    }
                    ExigirId(infDps, "DPS");
                    if (!int.TryParse(infDps["tpAmb", NamespaceNacional]?.InnerText, out var tpAmb) || tpAmb != (int)ambiente)
                    {
                        throw new InvalidOperationException("NFS-e Nacional: o tpAmb da DPS deve corresponder ao ambiente da empresa.");
                    }
                    foreach (var campo in new[] { "dhEmi", "verAplic", "serie", "nDPS", "dCompet", "tpEmit", "cLocEmi", "prest", "serv", "valores" })
                    {
                        ExigirConteudo(infDps, campo, NamespaceNacional);
                    }
                    break;
                case Servicos.NFSeConsultar:
                    ExigirId(raiz["infNFSe", NamespaceNacional], "NFS");
                    break;
                case Servicos.NFSeConsultarPorRps:
                    ExigirId(raiz["infDPS", NamespaceNacional], "DPS");
                    break;
                case Servicos.NFSeCancelar:
                case Servicos.NFSeRecepcionarEventosDiversos:
                    var infEvento = raiz["infPedReg", NamespaceNacional];
                    ExigirId(infEvento, "PRE");
                    ExigirConteudo(infEvento, "chNFSe", NamespaceNacional);
                    if (!int.TryParse(infEvento["tpAmb", NamespaceNacional]?.InnerText, out tpAmb) || tpAmb != (int)ambiente)
                    {
                        throw new InvalidOperationException("NFS-e Nacional: o tpAmb do evento deve corresponder ao ambiente da empresa.");
                    }
                    if (operacao == Servicos.NFSeCancelar)
                    {
                        ExigirConteudo(infEvento, "e101101", NamespaceNacional);
                    }
                    break;
                case Servicos.NFSeConsultarEventosDiversos:
                    var consulta = raiz["infConsPedRegEvento", NamespaceNacional];
                    foreach (var campo in new[] { "chNFSe", "tipoEvento", "numSeqEvento" })
                    {
                        ExigirConteudo(consulta, campo, NamespaceNacional);
                    }
                    break;
                case Servicos.NFSeConsultarDistribuicaoNFSeNSU:
                    ExigirConteudo(raiz, "NSU", raiz.NamespaceURI);
                    break;
                case Servicos.NFSeConsultarEventosNFSeChaveAcesso:
                    ExigirConteudo(raiz, "ChaveNFSe", raiz.NamespaceURI);
                    break;
            }
        }

        /// <summary>Exige um identificador no elemento de dados reconhecido pelo serviço nacional.</summary>
        private static void ExigirId(XmlElement elemento, string prefixo)
        {
            var id = elemento?.GetAttribute("Id");
            if (string.IsNullOrWhiteSpace(id) || id.Length <= prefixo.Length || !id.StartsWith(prefixo, StringComparison.Ordinal))
            {
                throw new InvalidOperationException($"NFS-e Nacional: o atributo Id da operação deve começar com '{prefixo}' e conter o identificador.");
            }
        }

        /// <summary>Rejeita um pedido com campo obrigatório ausente ou vazio.</summary>
        private static void ExigirConteudo(XmlElement elemento, string campo, string ns)
        {
            if (string.IsNullOrWhiteSpace(elemento?[campo, ns]?.InnerText))
            {
                throw new InvalidOperationException($"NFS-e Nacional: campo obrigatório '{campo}' ausente ou vazio para a operação.");
            }
        }

        /// <summary>Preserva o destino anterior quando o catálogo municipal reconhece o leiaute compartilhado.</summary>
        private static bool TentarResolverLeiauteMunicipal(XmlDocument xml, Servicos operacao, int municipio, PadraoNFSe padrao,
            TipoAmbiente ambiente, Servico? servicoFixo, out ResultadoResolucaoNFSe resultado)
        {
            resultado = null;
            try
            {
                var candidato = Resolver(xml, padrao, municipio, ambiente);
                if (servicoFixo.HasValue && candidato.Servico != servicoFixo.Value)
                    return false;

                switch (operacao)
                {
                    case Servicos.NFSeRecepcionarLoteRps when candidato.Servico != Servico.NFSeGerarNfse:
                    case Servicos.NFSeConsultar when candidato.Servico != Servico.NFSeConsultarNfse:
                    case Servicos.NFSeConsultarPorRps when candidato.Servico != Servico.NFSeConsultarNfsePorRps:
                    case Servicos.NFSeCancelar when candidato.Servico != Servico.NFSeCancelarNfse:
                        return false;
                }

                resultado = candidato;
                return true;
            }
            catch (Exception ex) when (ex.GetType() == typeof(Exception) &&
                ex.Message.StartsWith("Não foi possível encontrar a configuração para identificar o tipo de serviço NFSe", StringComparison.Ordinal))
            {
                return false;
            }
        }

        /// <summary>Resolve o serviço do cadastro, preservando as exceções municipais da DLL.</summary>
        private static ResultadoResolucaoNFSe ResolverConfigurado(XmlDocument xml, PadraoNFSe padrao, int municipio,
            TipoAmbiente ambiente, Servico? servicoFixo)
        {
            return servicoFixo.HasValue
                ? new ResultadoResolucaoNFSe(DefinirVersao(xml, padrao, municipio), servicoFixo.Value, padrao, CodigoAutorizador(padrao, municipio))
                : Resolver(xml, padrao, municipio, ambiente);
        }

        /// <summary>Converte o código do cadastro em código de conexão sem aplicar exceções municipais ao Nacional.</summary>
        private static int CodigoAutorizador(PadraoNFSe padrao, int municipio) =>
            padrao == PadraoNFSe.NACIONAL ? CodigoNacional : TFunctions.DefiniMunicioPadrao(padrao, municipio);

        /// <summary>Registra os metadados da operação fiscal sem incluir credenciais ou conteúdo do XML.</summary>
        private static void RegistrarDestino(ResultadoResolucaoNFSe resultado, TipoAmbiente ambiente, string arquivo)
        {
            Auxiliar.WriteLogComEsperaLimitada($"NFS-e. ArquivoEntrada={Path.GetFileName(arquivo)}, " +
                $"Padrao={resultado.Padrao}, Autorizador={resultado.CodigoAutorizador}, Serviço={resultado.Servico}, " +
                $"Versão={resultado.Versao}, Ambiente={ambiente}.");
        }

        internal static string DefinirVersao(XmlDocument conteudoXML, PadraoNFSe padraoNFSe, int codigoMunicipio)
        {
            return ValidarEstruturaXML.DefinirVersaoNFSe(conteudoXML, padraoNFSe, codigoMunicipio);
        }

        internal static ResultadoResolucaoNFSe Resolver(XmlDocument conteudoXML, PadraoNFSe padraoNFSe, int codigoMunicipio)
        {
            return Resolver(conteudoXML, padraoNFSe, codigoMunicipio, TipoAmbiente.Producao);
        }

        internal static ResultadoResolucaoNFSe Resolver(XmlDocument conteudoXML, PadraoNFSe padraoNFSe, int codigoMunicipio, TipoAmbiente tipoAmbiente)
        {
            var versao = DefinirVersao(conteudoXML, padraoNFSe, codigoMunicipio);
            var servico = ValidarEstruturaXML.DefinirTipoServicoNFSe(
                conteudoXML,
                padraoNFSe,
                versao,
                codigoMunicipio,
                tipoAmbiente);

            if (servico == Servico.NFSeConsultaNotaFiscal)
            {
                servico = Servico.NFSeConsultarNotaFiscal;
            }

            // Compatibilidade com identificadores antigos ainda presentes no ValidarConfig.xml da DLL.
            switch (servico.ToString())
            {
                case "NFSeCancelaNota":
                    servico = Servico.NFSeCancelarNfse;
                    break;

                case "NFSeConsultarRpsServicoPrestado":
                    servico = Servico.NFSeConsultarNfsePorRps;
                    break;
            }

            return new ResultadoResolucaoNFSe(versao, servico, padraoNFSe, CodigoAutorizador(padraoNFSe, codigoMunicipio));
        }
    }
}
