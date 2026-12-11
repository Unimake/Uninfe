using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Xml;
using Unimake.Business.DFe;

namespace NFe.Components
{
    /// <summary>
    /// Propriedades publicas
    /// </summary>
    public class Propriedade
    {
        public static Assembly AssemblyEXE;

        public static bool ExecutandoPeloUniNFe = true;

        public static string ServiceName = "UniNFeServico";

        public static string SenhaAdm = "6669cd292bdd72783706b013860c546a";

        /// <summary>
        /// Se o processo para reconfigurar automaticamente o UNINFE está em andamento. Usado para evitar duas reconfigurações ao mesmo tempo.
        /// </summary>
        public static bool ProcessoReconfigurarUniNFeEmAndamento { get; set; } = false;

        public const string UrlManualUniNFe = "https://wiki.unimake.com.br/index.php/Manuais:UniNFe";

        /// <summary>
        /// Nome para a pasta dos XML assinados
        /// </summary>
        public const string NomePastaXMLAssinado = "\\Assinado";

        public const string NomeArqERRUniNFe = "UniNFeErro_{0}.err";

        /// <summary>
        /// Nome do arquivo XML de configurações
        /// </summary>
        public const string NomeArqConfig = "UniNfeConfig.xml";

        /// <summary>
        /// Nome do arquivo XML que é gravado as empresas cadastradas
        /// </summary>
        public static string NomeArqEmpresas => Propriedade.PastaExecutavel + "\\UniNfeEmpresa.xml";

        /// <summary>
        /// Nome do arquivo para controle da numeração sequencial do lote.
        /// </summary>
        public const string NomeArqXmlLote = "UniNfeLote.xml";

        /// <summary>
        /// Nome do arquivo 1 de backup de segurança do arquivo de controle da numeração sequencial do lote
        /// </summary>
        public const string NomeArqXmlLoteBkp1 = "Bkp1_UniNfeLote.xml";

        /// <summary>
        /// Nome do arquivo 2 de backup de segurança do arquivo de controle da numeração sequencial do lote
        /// </summary>
        public const string NomeArqXmlLoteBkp2 = "Bkp2_UniNfeLote.xml";

        /// <summary>
        /// Nome do arquivo 3 de backup de segurança do arquivo de controle da numeração sequencial do lote
        /// </summary>
        public const string NomeArqXmlLoteBkp3 = "Bkp3_UniNfeLote.xml";

        /// <summary>
        /// Nome do arquivo que grava as notas fiscais em fluxo de envio
        /// </summary>
        public const string NomeArqXmlFluxoNfe = "fluxonfe.xml";

        /// <summary>
        /// Retorna a pasta do executável
        /// </summary>
        /// <returns>Retorna a pasta onde está o executável</returns>
        private static string _PastaExecutavel = string.Empty;

        public static string PastaExecutavel
        {
            get
            {
                if (string.IsNullOrEmpty(_PastaExecutavel))
                {
                    return System.IO.Path.GetDirectoryName(Application.ExecutablePath);
                }

                return _PastaExecutavel;
            }
            set => _PastaExecutavel = value;
        }

        #region Pastas de comunicação geral do ERP com o UniNFe

        private static string _pastaGeral { get; set; }

        /// <summary>
        /// Pasta de comunicação geral do ERP com o UniNFe (Envio)
        /// </summary>
        public static string PastaGeral
        {
            get
            {
                if (string.IsNullOrEmpty(_pastaGeral))
                {
                    _pastaGeral = Propriedade.PastaExecutavel + "\\Geral";

                    var arqConfigPastaGeral = Propriedade.PastaExecutavel + "\\UniNFePastaGeral.xml";
                    if (File.Exists(arqConfigPastaGeral))
                    {
                        var doc = new XmlDocument();
                        doc.Load(arqConfigPastaGeral);

                        if (doc.GetElementsByTagName("PastaGeral")[0] != null)
                        {
                            _pastaGeral = doc.GetElementsByTagName("PastaGeral")[0].InnerText.Trim() + "\\Geral";
                        }
                    }
                }

                return _pastaGeral;
            }
        }

        /// <summary>
        /// Pasta de comunicação geral do ERP com o UniNFe (Temporária)
        /// </summary>
        public static string PastaGeralTemporaria => Propriedade.PastaGeral + "\\Temp";

        public static string PastaGeralDuplicados => Path.Combine(PastaGeral, "Erro", "Duplicados");

        private const string PrefixoDuplicadoGeral = "uninfe-duplicado-";

        public static string NomeArquivoDuplicadoGeral(string extensao) => $"{PrefixoDuplicadoGeral}{Guid.NewGuid():N}{extensao}";

        public static bool EhArquivoDuplicadoGeral(string nome)
        {
            var nomeSemExtensao = Path.GetFileNameWithoutExtension(nome);
            return nomeSemExtensao?.Length == PrefixoDuplicadoGeral.Length + 32 &&
                nomeSemExtensao.StartsWith(PrefixoDuplicadoGeral, StringComparison.OrdinalIgnoreCase) &&
                Guid.TryParseExact(nomeSemExtensao.Substring(PrefixoDuplicadoGeral.Length), "N", out _);
        }

        /// <summary>
        /// Pasta de comunicação geral do ERP com o UniNFe (Retornos)
        /// </summary>
        public static string PastaGeralRetorno => Propriedade.PastaGeral + "\\Retorno";

        #endregion Pastas de comunicação geral do ERP com o UniNFe

        public static TipoAplicativo TipoAplicativo { get; set; }

        public static List<MunicipioNFSeConfiguracao> Municipios { get; set; }

        private static List<MunicipioNFSeConfiguracao> _Estados = null;

        public static List<MunicipioNFSeConfiguracao> Estados
        {
            get
            {
                if (_Estados == null)
                {
                    _Estados = Configuration.CarregarEstados();
                }
                return _Estados;
            }
            set => _Estados = value;
        }

        /// <summary>
        /// Retorna a pasta onde são gravados os log´s do UniNFe
        /// </summary>
        /// <returns>Pasta de log</returns>
        public static string PastaLog => PastaExecutavel + "\\log";

        /// <summary>
        /// Retorna a pasta dos schemas para validar os XML´s
        /// </summary>
        /// <returns></returns>
        public static string PastaSchemas => PastaExecutavel + "\\schemas";

        public class ExtensaoClass
        {
            public string EnvioXML { get; set; }

            public string EnvioTXT { get; set; }

            public string RetornoXML { get; set; }

            public string RetornoTXT { get; set; }

            public string RetornoERR { get; set; }

            public string descricao { get; set; }

            public ExtensaoClass(string exml, string etxt, string rxml, string rtxt, string rerr, string descr)
            {
                EnvioXML = exml;
                EnvioTXT = etxt;
                RetornoXML = rxml;
                RetornoTXT = rtxt;
                RetornoERR = rerr;
                descricao = descr;
            }
        }

        public enum TipoEnvio
        {
            AltCon,
            ConsCertificado,
            ConsInf,
            Update,
            GerarChaveNFe,

            /// <summary>
            /// NFe
            /// </summary>
            NFe,

            EnvCancelamento,
            EnvCCe,
            EnvManifestacao,
            DownloadNFCe,
            ConsultaChavesNFCe,

            /// <summary>
            /// CTe
            /// </summary>
            CTe,

            /// <summary>
            /// CTe modelo 67
            /// </summary>
            CTeOS,

            /// <summary>
            /// MDFe
            /// </summary>
            MDFe,

            MDFeConsNaoEncerrados,

            /// <summary>
            /// NFSe
            /// </summary>
            EnvLoteRps,

            PedCanNFSe,
            PedInuNFSe,
            PedLoteRps,
            PedNFSePDF,
            PedNFSePNG,
            PedNFSeXML,
            PedSitLoteRps,
            PedSitNFSe,
            PedSitNFSeRps,
            PedSitCanNFSe,
            PedURLNFSe,
            PedURLNFSeSerie,
            PedSeqLoteNotaRPS,
            PedConsRpsDisp,
            PedSubstNfse,
            PedSitNFSeRec,
            PedSitNFSeTom,
            PedStaNFse,
            PedNFSeEmit,
            PedConvenio,
            PedAliquotas,
            PedHistorico,
            PedRegimes,
            PedRetencoes,
            PedBeneficio,
            PedRegEvento,
            PedConsEventosNfse,
            PedConsNsuNfse,
            PedConsEventosNFSeChaveAcesso,
            PedConsDadosCadastraisNFSe,

            /// <summary>
            /// CFSe
            /// </summary>
            EnvLoteCFSe,

            PedCanCFSe,
            PedLoteCFSe,
            PedSitCFSe,
            EnvConfigTermCFSe,
            EnvInfManutCFSe,
            EnvInfSemMovCFSe,
            ConsDadosCadCFSe,

            /// <summary>
            /// Extensões em comum entre NFe, CTe e MDF-e
            /// </summary>
            ConsCad,

            EnvDFe,
            EnvDFeCTe,
            EnvDanfeReport,
            EnvImpressaoDanfe,
            EnvLot,
            MontarLote,
            PedEve,
            PedInu,
            PedRec,
            PedSit,
            PedSta,

            ///
            /// Exporadicos
            ///
            cce_XML,

            cancel_XML,
            sair_XML,
            pedUpdatewsdl = sair_XML + 2, // Preserva a numeração após a remoção do pedido de layouts.
            pedRestart,

            ///
            /// EFDReinf
            ///
            Reinf_evt,
            Reinf_loteevt,
            Reinf_consloteevt,
            Reinf_cons,

            ///
            /// eSocial
            ///
            eSocial_evt,

            eSocial_loteevt,
            eSocial_consloteevt,
            eSocial_considevt,
            eSocial_downevt,

            ///
            /// GNRE
            ///
            GNRE,
            GNRE_consconfiguf,

            ///
            /// CCG
            ///
            CCG_consgtin,

            ///
            /// PIX
            ///
            PIXCobrancaCreateRequest,
            PIXGetRequest,
            PIXConsultaRequest,

            /// 
            /// eBoleto
            /// 
            BoletoRegistrar,
            BoletoCancelar,
            BoletoConsultar,
            BoletoAlterarVencto,
            BoletoEnviarInstrucao,
            BoletoInformarPagto,

            ///
            /// UMessenger
            ///
            UMessenger,

            /// <summary>
            /// FTP
            /// </summary>
            FTP,

            ///
            /// DARE
            ///
            RecepcaoDARE,
            ConsultaReceitasDARE,

            /// <summary>
            /// NF3e
            /// </summary>
            NF3e,

            /// <summary>
            /// NFCom
            /// </summary>
            NFCom,

            /// <summary>
            /// NFGas
            /// </summary>
            NFGas,

            /// <summary>
            /// BPe
            /// </summary>
            BPe,

            /// <summary>
            /// BPe TA
            /// </summary>
            BPeTA,

            /// <summary>
            /// BPe TM
            /// </summary>
            BPeTM,

            /// <summary>
            /// CIOT
            /// </summary>
            CIOT,

            /// <summary>
            /// Eventos do CIOT
            /// </summary>
            CIOTPedEve,

            /// <summary>
            /// Consultas do CIOT
            /// </summary>
            CIOTConsultar,

            /// <summary>
            /// Geração do identificador da operação de transporte do CIOT
            /// </summary>
            CIOTGerarIdOperacaoTransporte,

            /// <summary>
            /// DCe
            /// </summary>
            DCe,

            /// <summary>
            /// Cadastros exclusivos da eFrete
            /// </summary>
            CIOTCadastro,

            /// <summary>
            /// Obtenção do PDF da operação de transporte na eFrete
            /// </summary>
            CIOTPdf,

            /// <summary>
            /// NF-e ABI
            /// </summary>
            NFeABI,

            AACBSConsultarDebitos,
            AACBSConsultarCreditos,
            AACBSConsultarSituacaoSolicitacao,
            AACBSConsultarLinkDownload,
            AACBSBaixarArquivoRetorno,
            AACBSGerarDarfAdquirente,
            AACBSGerarDarfContribuinte,
            AACBSConsultarPagamentos,
            AACBSConsultarRecolhimentos,
        }

        private static readonly Dictionary<TipoEnvio, ExtensaoClass> ListaExtensoes = CriarListaExtensoes();

        public static ExtensaoClass Extensao(TipoEnvio value)
        {
            if (ListaExtensoes.TryGetValue(value, out var result))
            {
                return result;
            }

            throw new Exception($"{value} não encontrado na lista 'ListaExtensoes'.");
        }

        internal static bool PossuiSufixoEnvio(string nome)
        {
            foreach (var extensao in ListaExtensoes.Values)
            {
                if ((!string.IsNullOrEmpty(extensao.EnvioXML) && nome.EndsWith(extensao.EnvioXML, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(extensao.EnvioTXT) && nome.EndsWith(extensao.EnvioTXT, StringComparison.OrdinalIgnoreCase)))
                {
                    return true;
                }
            }

            return false;
        }

        private static Dictionary<TipoEnvio, ExtensaoClass> CriarListaExtensoes()
        {
            var ListaExtensoes = new Dictionary<TipoEnvio, ExtensaoClass>();

            #region Extensões gerais

            ListaExtensoes.Add(TipoEnvio.AltCon, new ExtensaoClass(
                "-alt-con.xml", "-alt-con.txt",
                "-ret-alt-con.xml", "-ret-alt-con.txt",
                "",
                "Alteração de configuração de empresas"));

            ListaExtensoes.Add(TipoEnvio.ConsCertificado, new ExtensaoClass(
                "-cons-certificado.xml", "",
                "-ret-cons-certificado.xml", "",
                "",
                "Consulta aos certificados instalados"));

            ListaExtensoes.Add(TipoEnvio.ConsInf, new ExtensaoClass(
                "-cons-inf.xml", "-cons-inf.txt",
                "-ret-cons-inf.xml", "-ret-cons-inf.txt",
                "",
                "Consulta as configurações do UniNFe"));

            ListaExtensoes.Add(TipoEnvio.Update, new ExtensaoClass(
                "-upd.xml", "-upd.txt",
                "-ret-upd.xml", "-ret-upd.txt",
                "",
                "Atualização do UniNFe"));

            #endregion Extensões gerais

            #region Extensões da NFe

            ListaExtensoes.Add(TipoEnvio.EnvCancelamento, new ExtensaoClass(
                "-env-canc.xml", "-env-canc.txt",
                "-ret-env-canc.xml", "",
                "",
                "Pedido de cancelamento de NFe/NFCe, use a extensão -ped-eve.xml ou -ped-eve.txt"));

            ListaExtensoes.Add(TipoEnvio.EnvCCe, new ExtensaoClass(
                "-env-cce.xml", "-env-cce.txt",
                "-ret-env-cce.xml", "",
                "",
                "Carta de correção, use a extensao -ped-eve.xml ou -ped-eve.txt"));

            ListaExtensoes.Add(TipoEnvio.EnvManifestacao, new ExtensaoClass(
                "-env-manif.xml", "-env-manif.txt",
                "-ret-env-manif.xml", "",
                "",
                "Pedido de manifestação, use a extensao -ped-eve.xml ou -ped-eve.txt"));

            ListaExtensoes.Add(TipoEnvio.GerarChaveNFe, new ExtensaoClass(
                "-gerar-chave.xml", "-gerar-chave.txt",
                "-ret-gerar-chave.xml", "-ret-gerar-chave.txt",
                "",
                "Pedido de geração da chave de acesso da NFe/NFCe/MDFe/CTe"
            ));

            ListaExtensoes.Add(TipoEnvio.NFe, new ExtensaoClass(
                "-nfe.xml", "-nfe.txt",
                "-nfe-ret.xml", "",
                "",
                "Pedido de envio de NFe/NFCe"
            ));

            ListaExtensoes.Add(TipoEnvio.DownloadNFCe, new ExtensaoClass(
                "-download-nfce.xml", "",
                "-ret-download-nfce.xml", "",
                "-ret-download-nfce.err",
                "Download de XML da NFCe"
            ));

            ListaExtensoes.Add(TipoEnvio.ConsultaChavesNFCe, new ExtensaoClass(
                "-ped-chave-nfce.xml", "",
                "-ret-ped-chave-nfce.xml", "",
                "-ret-ped-chave-nfce.err",
                "Consulta de Lista de Chaves da NFCe"
            ));

            #endregion Extensões da NFe

            #region Extensões do CTe

            ListaExtensoes.Add(TipoEnvio.CTe, new ExtensaoClass(
                "-cte.xml", "",
                "", "",
                "",
                "Pedido de emissão de CTe"));

            ListaExtensoes.Add(TipoEnvio.CTeOS, new ExtensaoClass(
                "-cte.xml", "",
                "", "",
                "",
                "Pedido de emissão de CTeOS (modelo 67)"));

            #endregion Extensões do CTe

            #region Extensões do MDFe

            ListaExtensoes.Add(TipoEnvio.MDFe, new ExtensaoClass(
                "-mdfe.xml", "",
                "", "",
                "",
                "Pedido de emissão do MDFe"));

            ListaExtensoes.Add(TipoEnvio.MDFeConsNaoEncerrados, new ExtensaoClass(
                "-ped-cons-mdfe-naoenc.xml", "",
                "-ret-cons-mdfe-naoenc.xml", "",
                "",
                "Consulta de MDFe não encerrados"));

            #endregion Extensões do MDFe

            #region Extensoes da NFSe

            ListaExtensoes.Add(TipoEnvio.EnvLoteRps, new ExtensaoClass(
                "-env-loterps.xml", "",
                "-ret-loterps.xml", "",
                "-ret-loterps.err",
                "Envio de lote/rps (NFSe)"));

            ListaExtensoes.Add(TipoEnvio.PedCanNFSe, new ExtensaoClass(
                "-ped-cannfse.xml", "",
                "-cannfse.xml", "",
                "-cannfse.err",
                "Pedido de cancelamento (NFSe)"));

            ListaExtensoes.Add(TipoEnvio.PedLoteRps, new ExtensaoClass(
                "-ped-loterps.xml", "",
                "-loterps.xml", "",
                "-loterps.err",
                "Envio de consulta de lote/rps (NFSe)"));

            ListaExtensoes.Add(TipoEnvio.PedSitLoteRps, new ExtensaoClass(
                "-ped-sitloterps.xml", "",
                "-sitloterps.xml", "",
                "-sitloterps.err",
                "Pedido de situação de lote/rps (NFSe)"));

            ListaExtensoes.Add(TipoEnvio.PedSitNFSeRps, new ExtensaoClass(
                "-ped-sitnfserps.xml", "",
                "-sitnfserps.xml", "",
                "-sitnfserps.err",
                "Pedido de situação do rps (NFSe)"));

            ListaExtensoes.Add(TipoEnvio.PedSitNFSe, new ExtensaoClass(
                "-ped-sitnfse.xml", "",
                "-sitnfse.xml", "",
                "-sitnfse.err",
                "Pedido de situação da nota (NFSe)"));

            ListaExtensoes.Add(TipoEnvio.PedURLNFSe, new ExtensaoClass(
                "-ped-urlnfse.xml", "",
                "-urlnfse.xml", "",
                "-urlnfse.err",
                "XML de Consulta da URL de Visualização da NFSe"));

            ListaExtensoes.Add(TipoEnvio.PedURLNFSeSerie, new ExtensaoClass(
                "-ped-urlnfseserie.xml", "",
                "-urlnfseserie.xml", "",
                "-urlnfseserie.err",
                "XML de Consulta da URL de Visualização da NFSe-Serie"));

            ListaExtensoes.Add(TipoEnvio.PedNFSePDF, new ExtensaoClass(
                "-ped-nfsepdf.xml", "",
                "-nfsepdf.xml", "",
                "-nfsepdf.err",
                "Pedido do link da NFSe"));

            ListaExtensoes.Add(TipoEnvio.PedNFSeXML, new ExtensaoClass(
                "-ped-nfsexml.xml", "",
                "-nfsexml.xml", "",
                "-nfsexml.err",
                "Pedido do XML da NFSe"
                ));

            ListaExtensoes.Add(TipoEnvio.PedNFSePNG, new ExtensaoClass(
                "-ped-nfsepng.xml", "",
                "-nfsepng.xml", "",
                "-nfsepng.err",
                "Pedido do link da NFSe"));

            ListaExtensoes.Add(TipoEnvio.PedInuNFSe, new ExtensaoClass(
                "-ped-inunfse.xml", "",
                "-inunfse.xml", "",
                "-inunfse.err",
                "Inutilização de NFSe"));

            ListaExtensoes.Add(TipoEnvio.PedSeqLoteNotaRPS, new ExtensaoClass(
                "-ped-seqlotenotarps.xml", "",
                "-seqlotenotarps.xml", "",
                "-seqlotenotarps.err",
                "Consulta sequência do lote da nota RPS"));

            ListaExtensoes.Add(TipoEnvio.PedConsRpsDisp, new ExtensaoClass(
                "-ped-consrpsdisp.xml", "",
                "-consrpsdisp.xml", "",
                "-consrpsdisp.err",
                "Consultar RPS disponível"));

            ListaExtensoes.Add(TipoEnvio.PedSubstNfse, new ExtensaoClass(
                "-ped-substnfse.xml", "",
                "-substnfse.xml", "",
                "-substnfse.err",
                "Substituir Nfse"));

            ListaExtensoes.Add(TipoEnvio.PedSitNFSeRec, new ExtensaoClass(
                "-ped-sitnfserec.xml", "",
                "-sitnfserec.xml", "",
                "-sitnfserec.err",
                "Consultar NFSe recebidas"));

            ListaExtensoes.Add(TipoEnvio.PedSitNFSeTom, new ExtensaoClass(
                "-ped-sitnfsetom.xml", "",
                "-sitnfsetom.xml", "",
                "-sitnfsetom.err",
                "Consultar NFSe recebidas"));

            ListaExtensoes.Add(TipoEnvio.PedStaNFse, new ExtensaoClass(
                "-ped-stanfse.xml", "",
                "-stanfse.xml", "",
                "",
                "Pedido de Status da nota (NFSe)"));

            ListaExtensoes.Add(TipoEnvio.PedNFSeEmit, new ExtensaoClass(
                "-ped-nfseemit.xml", "",
                "-nfseemit.xml", "",
                "-nfseemit.err",
                "Consultar NFSe emitidas"));

            ListaExtensoes.Add(TipoEnvio.PedSitCanNFSe, new ExtensaoClass(
                "-ped-sitcannfse.xml", "",
                "-sitcannfse.xml", "",
                "-ped-sitcannfse.err",
                "Consultar Situação do cancelamento da NFSe"
                ));

            ListaExtensoes.Add(TipoEnvio.PedConvenio, new ExtensaoClass(
                "-ped-convenio.xml", "",
                "-convenio.xml", "",
                "-convenio.err",
                "Pedido de Convênio"));

            ListaExtensoes.Add(TipoEnvio.PedAliquotas, new ExtensaoClass(
                "-ped-aliquotas.xml", "",
                "-aliquotas.xml", "",
                "-aliquotas.err",
                "Pedido de Alíquotas"));

            ListaExtensoes.Add(TipoEnvio.PedHistorico, new ExtensaoClass(
                "-ped-historico.xml", "",
                "-historico.xml", "",
                "-historico.err",
                "Pedido de Histórico"));

            ListaExtensoes.Add(TipoEnvio.PedRegimes, new ExtensaoClass(
                "-ped-regimes.xml", "",
                "-regimes.xml", "",
                "-regimes.err",
                "Pedido de Regimes Especiais"));

            ListaExtensoes.Add(TipoEnvio.PedRetencoes, new ExtensaoClass(
                "-ped-retencoes.xml", "",
                "-retencoes.xml", "",
                "-retencoes.err",
                "Pedido de Retenções"));

            ListaExtensoes.Add(TipoEnvio.PedBeneficio, new ExtensaoClass(
                "-ped-beneficio.xml", "",
                "-beneficio.xml", "",
                "-beneficio.err",
                "Pedido de Benefício"));

            ListaExtensoes.Add(TipoEnvio.PedRegEvento, new ExtensaoClass(
                "-ped-regev.xml", "",
                "-regev.xml", "",
                "-regev.err",
                "Pedido de Registro de Evento da NFSe"));

            ListaExtensoes.Add(TipoEnvio.PedConsEventosNfse, new ExtensaoClass(
                "-ped-consevennfse.xml", "",
                "-consevennfse.xml", "",
                "-consevennfse.err",
                "Pedido de Consulta de Eventos da NFSe"));

            ListaExtensoes.Add(TipoEnvio.PedConsNsuNfse, new ExtensaoClass(
                "-cons-nsunfse.xml", "",
                "-nsunfse.xml", "",
                "-nsunfse.err",
                "Consultar NSU da NFSe NACIONAL"));

            ListaExtensoes.Add(TipoEnvio.PedConsEventosNFSeChaveAcesso, new ExtensaoClass(
                "-cons-chaveacesso.xml", "",
                "-chaveacesso.xml", "",
                "-chaveacesso.err",
                "Consultar Eventos da NFSe por Chave de Acesso"));

            ListaExtensoes.Add(TipoEnvio.PedConsDadosCadastraisNFSe, new ExtensaoClass(
                "-ped-consdadoscad.xml", "",
                "consdadoscad.xml", "",
                "-consdadoscad.err",
                "Consultar Dados Cadastrais da NFSe"));


            #endregion Extensoes da NFSe

            #region Extensões CFSe

            ListaExtensoes.Add(TipoEnvio.EnvLoteCFSe, new ExtensaoClass(
                "-env-lotecfse.xml", "",
                "-ret-lotecfse.xml", "",
                "-ret-lotecfse.err",
                "Envio de lote do CFSe"));

            ListaExtensoes.Add(TipoEnvio.PedCanCFSe, new ExtensaoClass(
                "-ped-cancfse.xml", "",
                "-cancfse.xml", "",
                "-cancfse.err",
                "Pedido de cancelamento (CFSe)"));

            ListaExtensoes.Add(TipoEnvio.PedLoteCFSe, new ExtensaoClass(
                "-ped-lotecfse.xml", "",
                "-lotecfse.xml", "",
                "-lotecfse.err",
                "Envio de consulta de lote (CFSe)"));

            ListaExtensoes.Add(TipoEnvio.PedSitCFSe, new ExtensaoClass(
                "-ped-sitcfse.xml", "",
                "-sitcfse.xml", "",
                "-sitcfse.err",
                "Pedido de situação do cupom (CFSe)"));

            ListaExtensoes.Add(TipoEnvio.EnvConfigTermCFSe, new ExtensaoClass(
                "-env-configtermcfse.xml", "",
                "-configtermcfse.xml", "",
                "-configtermcfse.err",
                "Envio do XML de configuração/ativação de terminal de CFSe"));

            ListaExtensoes.Add(TipoEnvio.EnvInfManutCFSe, new ExtensaoClass(
                "-env-infmanutcfse.xml", "",
                "-infmanutcfse.xml", "",
                "-infmanutcfse.err",
                "Envio do XML para informar que o terminal de CFSe está em manutenção"));

            ListaExtensoes.Add(TipoEnvio.EnvInfSemMovCFSe, new ExtensaoClass(
                "-env-infsemmovcfse.xml", "",
                "-infsemmovcfse.xml", "",
                "-infsemmovcfse.err",
                "Envio do XML para informar que não teve movimento de CFSe no dia"));

            ListaExtensoes.Add(TipoEnvio.ConsDadosCadCFSe, new ExtensaoClass(
                "-cons-dadoscadcfse.xml", "",
                "-dadoscadcfse.xml", "",
                "-dadoscadcfse.err",
                "Envio do XML para consultar dados cadastro terminal CFSe"));

            #endregion Extensões CFSe

            #region Extensões EFDReinf

            ListaExtensoes.Add(TipoEnvio.Reinf_evt, new ExtensaoClass(
                "-reinf-evt.xml", "",
                "-ret-reinf-evt.xml", "",
                "-ret-reinf-evt.err",
                "XML EFDReinf - Eventos"));

            ListaExtensoes.Add(TipoEnvio.Reinf_loteevt, new ExtensaoClass(
                "-reinf-loteevt.xml", "",
                "-ret-reinf-loteevt.xml", "",
                "-ret-reinf-loteevt.err",
                "XML EFDReinf - Lote de Eventos"));

            ListaExtensoes.Add(TipoEnvio.Reinf_consloteevt, new ExtensaoClass(
                "-reinf-consloteevt.xml", "",
                "-ret-reinf-consloteevt.xml", "",
                "-ret-reinf-consloteevt.err",
                "XML EFDReinf - Consultar Lote de Eventos"));

            ListaExtensoes.Add(TipoEnvio.Reinf_cons, new ExtensaoClass(
                "-reinf-cons.xml", "",
                "-ret-reinf-cons.xml", "",
                "-ret-reinf-cons.err",
                "XML EFDReinf - Consultas"));

            #endregion Extensões EFDReinf

            #region Extensões eSocial

            ListaExtensoes.Add(TipoEnvio.eSocial_evt, new ExtensaoClass(
                "-esocial-evt.xml", "",
                "-ret-esocial-evt.xml", "",
                "-ret-esocial-evt.err",
                "XML eSocial - Eventos"));

            ListaExtensoes.Add(TipoEnvio.eSocial_loteevt, new ExtensaoClass(
                "-esocial-loteevt.xml", "",
                "-ret-esocial-loteevt.xml", "",
                "-ret-esocial-loteevt.err",
                "XML eSocial - Lote de Eventos"));

            ListaExtensoes.Add(TipoEnvio.eSocial_consloteevt, new ExtensaoClass(
                "-esocial-consloteevt.xml", "",
                "-ret-esocial-consloteevt.xml", "",
                "-ret-esocial-consloteevt.err",
                "XML eSocial - Consultar Lote de Eventos"));

            ListaExtensoes.Add(TipoEnvio.eSocial_considevt, new ExtensaoClass(
                "-esocial-considevt.xml", "",
                "-ret-esocial-considevt.xml", "",
                "-ret-esocial-considevt.err",
                "XML eSocial - Consultar Identificadores dos Eventos"));

            ListaExtensoes.Add(TipoEnvio.eSocial_downevt, new ExtensaoClass(
                "-esocial-downevt.xml", "",
                "-ret-esocial-downevt.xml", "",
                "-ret-esocial-downevt.err",
                "XML eSocial - Download dos Eventos"));

            #endregion Extensões eSocial

            #region Extensões em comum entre NFe, CTe e MDF-e

            ListaExtensoes.Add(TipoEnvio.ConsCad, new ExtensaoClass(
                "-cons-cad.xml", "-cons-cad.txt",
                "-ret-cons-cad.xml", "",
                "",
                "Consulta ao cadastro de contribuinte"));

            ListaExtensoes.Add(TipoEnvio.EnvLot, new ExtensaoClass(
                "-env-lot.xml", "",
                "", "",
                "",
                "Pedido de envio de lote de NFe/NFCe/MDFe/CTe"));

            ListaExtensoes.Add(TipoEnvio.MontarLote, new ExtensaoClass(
                "-montar-lote.xml", "-montar-lote.txt",
                "", "",
                "",
                "Criação de XML contendo várias NFe/NFCe/MDFe/CTe"));

            ListaExtensoes.Add(TipoEnvio.PedEve, new ExtensaoClass(
                "-ped-eve.xml", "-ped-eve.txt",
                "-eve.xml", "",
                "",
                "Pedido de eventos associados a NFe/NFCe/MDFe/CTe"));

            ListaExtensoes.Add(TipoEnvio.PedInu, new ExtensaoClass(
                "-ped-inu.xml", "-ped-inu.txt",
                "-inu.xml", "",
                "",
                "Pedido de inutilização de NFe/NFCe/CTe"));

            ListaExtensoes.Add(TipoEnvio.PedRec, new ExtensaoClass(
                "-ped-rec.xml", "",
                "-pro-rec.xml", "",
                "",
                "Pedido do recibo da NFe, NFCe, CTe, MDFe e GNRE"));

            ListaExtensoes.Add(TipoEnvio.PedSit, new ExtensaoClass(
                "-ped-sit.xml", "-ped-sit.txt",
                "-sit.xml", "",
                "",
                "Pedido de situação da NFe/NFCe/MDFe/CTe"));

            ListaExtensoes.Add(TipoEnvio.PedSta, new ExtensaoClass(
                "-ped-sta.xml", "-ped-sta.txt",
                "-sta.xml", "",
                "",
                "Pedido de situação de serviços de NFe/NFCe/MDFe/CTe junto a Sefaz"));

            ListaExtensoes.Add(TipoEnvio.EnvDanfeReport, new ExtensaoClass(
                "-env-danfe-report.xml", "-env-danfe-report.txt",
                "-ret-env-danfe-report.xml", "-ret-env-danfe-report.txt",
                "",
                "Pedido de solicitação do relatório de e-mail enviado pelo DAMFe/DACTe/DAMDFe/CCe"));

            ListaExtensoes.Add(TipoEnvio.EnvImpressaoDanfe, new ExtensaoClass(
                "-env-danfe.xml", "-env-danfe.txt",
                "-ret-danfe.xml", "-ret-danfe.txt",
                "",
                "Pedido de impressão do DAMFe/DACTe/DAMDFe/CCe"));

            ListaExtensoes.Add(TipoEnvio.EnvDFe, new ExtensaoClass(
                "-con-dist-dfe.xml", "-con-dist-dfe.txt",
                "-dist-dfe.xml", "-dist-dfe.txt",
                "",
                "Consulta de DFe (NFe)"));

            ListaExtensoes.Add(TipoEnvio.EnvDFeCTe, new ExtensaoClass(
                "-con-dist-dfecte.xml", "-con-dist-dfecte.txt",
                "-dist-dfecte.xml", "-dist-dfecte.txt",
                "",
                "Consulta de DFe (CTe)"));

            #endregion Extensões em comum entre NFe, CTe e MDF-e

            #region GNRE

            ListaExtensoes.Add(TipoEnvio.GNRE, new ExtensaoClass(
                "-gnre.xml", "",
                "-ret-gnre.xml", "",
                "-ret-gnre.err",
                "Envio do lote de GNRE"));

            ListaExtensoes.Add(TipoEnvio.GNRE_consconfiguf, new ExtensaoClass(
               "-consconfiguf.xml", "",
               "-ret-consconfiguf.xml", "",
               "-ret-consconfiguf.err",
               "Envio da consulta configuração da UF da GNRE"));

            #endregion

            #region CCG

            ListaExtensoes.Add(TipoEnvio.CCG_consgtin, new ExtensaoClass(
               "-consGTIN.xml", "-consgtin.txt",
               "-ret-consGTIN.xml", "-ret-consgtin.txt",
               "-ret-consGTIN.err",
               "Consulta Centralizada de Código GTIN (CCG)"));

            #endregion CCG

            #region Exporadicos

            ListaExtensoes.Add(TipoEnvio.pedUpdatewsdl, new ExtensaoClass(
                "-updatewsdl.xml", "-updatewsdl.txt",
                "-ret-updatewsdl.xml", "-ret-updatewsdl.txt",
                "",
                "Executar a atualização dos WSDL's e Schemas"));

            ListaExtensoes.Add(TipoEnvio.pedRestart, new ExtensaoClass(
                "-restart.xml", "-restart.txt",
                "", "",
                "",
                "Reiniciar o UniNFe."));

            ListaExtensoes.Add(TipoEnvio.sair_XML, new ExtensaoClass(
                "-sair.xml", "-sair.txt",
                "", "",
                "",
                "Fechar o UniNFe"));

            ListaExtensoes.Add(TipoEnvio.cce_XML, new ExtensaoClass(
                "-cce.xml", "",
                "", "",
                "",
                "Uso específico, não usar"));

            ListaExtensoes.Add(TipoEnvio.cancel_XML, new ExtensaoClass(
                "-cancel.xml", "",
                "", "",
                "",
                "Uso específico, não usar"));

            #endregion 

            #region PIX

            ListaExtensoes.Add(TipoEnvio.PIXCobrancaCreateRequest, new ExtensaoClass(
                "-PIXCobCreate.xml", "",
                "-ret-PIXCobCreate.xml", "",
                "",
                "Gerar cobrança (Sinalizar recebimento) com PIX no banco"));

            ListaExtensoes.Add(TipoEnvio.PIXGetRequest, new ExtensaoClass(
                "-PIXGet.xml", "",
                "-ret-PIXGet.xml", "",
                "",
                "Consultar situação do PIX no banco"));

            ListaExtensoes.Add(TipoEnvio.PIXConsultaRequest, new ExtensaoClass(
                "-PIXConsulta.xml", "",
                "-ret-PIXConsulta.xml", "",
                "",
                "Consultar movimentação de recebimentos de PIX no banco"));

            #endregion

            #region eBoleto

            ListaExtensoes.Add(TipoEnvio.BoletoRegistrar, new ExtensaoClass(
                "-BoletoRegistrar.xml", "",
                "-ret-BoletoRegistrar.xml", "",
                "",
                "Registrar boleto no banco via eBank"));

            ListaExtensoes.Add(TipoEnvio.BoletoCancelar, new ExtensaoClass(
                "-BoletoCancelar.xml", "",
                "-ret-BoletoCancelar.xml", "",
                "",
                "Cancelar boleto no banco via eBank"));

            ListaExtensoes.Add(TipoEnvio.BoletoConsultar, new ExtensaoClass(
                "-BoletoConsultar.xml", "",
                "-ret-BoletoConsultar.xml", "",
                "",
                "Consultar status do boleto no banco via eBank"));

            ListaExtensoes.Add(TipoEnvio.BoletoAlterarVencto, new ExtensaoClass(
                "-BoletoAlterarVencto.xml", "",
                "-ret-BoletoAlterarVencto.xml", "",
                "",
                "Alterar vencimento do boleto no banco via eBank"));

            ListaExtensoes.Add(TipoEnvio.BoletoEnviarInstrucao, new ExtensaoClass(
                "-BoletoEnviarInstrucao.xml", "",
                "-ret-BoletoEnviarInstrucao.xml", "",
                "",
                "Enviar instruções do boleto via eBank"));

            ListaExtensoes.Add(TipoEnvio.BoletoInformarPagto, new ExtensaoClass(
                "-BoletoInformarPagto.xml", "",
                "-ret-BoletoInformarPagto.xml", "",
                "",
                "Enviar instrução para marcar o boleto como pago via eBank."));

            #endregion

            #region UMessenger

            ListaExtensoes.Add(TipoEnvio.UMessenger, new ExtensaoClass(
                "-mb.xml", "",
                "-ret-mb.xml", "",
                "",
                "Enviar mensagens via WhatsApp"));

            #endregion

            #region FTP

            ListaExtensoes.Add(TipoEnvio.FTP, new ExtensaoClass(
                "-ftp.xml", "",
                "-ret-ftp.xml", "",
                "",
                "Enviar arquivos para FTP."));

            #endregion FTP

            #region DARE

            ListaExtensoes.Add(TipoEnvio.RecepcaoDARE, new ExtensaoClass(
                "-dare.xml", "",
                "-ret-dare.xml", "",
                "-ret-dare.err",
                "XML Dare SP."));

            ListaExtensoes.Add(TipoEnvio.ConsultaReceitasDARE, new ExtensaoClass(
                "-dare-consreceita.xml", "",
                "-ret-dare-consreceita.xml", "",
                "-ret-dare-consreceita.err",
                "Consultar receitas do DARE SP."
                ));

            #endregion DARE

            #region NF3e

            ListaExtensoes.Add(TipoEnvio.NF3e, new ExtensaoClass(
                "-nf3e.xml", "",
                "-ret-nf3e.xml", "",
                "-ret-nf3e.err",
                "XML de NF3e"
                ));

            #endregion NF3e

            #region NFCom

            ListaExtensoes.Add(TipoEnvio.NFCom, new ExtensaoClass(
               "-nfcom.xml", "",
               "-ret-nfcom.xml", "",
               "-ret-nfcom.err",
               "XML de nfcom"
               ));

            #endregion NFCom

            #region NFGas

            ListaExtensoes.Add(TipoEnvio.NFGas, new ExtensaoClass(
               "-nfgas.xml", "",
               "-ret-nfgas.xml", "",
               "-ret-nfgas.err",
               "XML de nfgas"
               ));

            #endregion NFGas

            #region NFeABI

            ListaExtensoes.Add(TipoEnvio.NFeABI, new ExtensaoClass(
               "-nfeabi.xml", "",
               "-ret-nfeabi.xml", "",
               "-ret-nfeabi.err",
               "XML de NF-e ABI"
               ));

            #endregion NFeABI

            #region BPe

            ListaExtensoes.Add(TipoEnvio.BPe, new ExtensaoClass(
               "-bpe.xml", "",
               "-ret-bpe.xml", "",
               "-ret-bpe.err",
               "XML de bpe"
               ));

            ListaExtensoes.Add(TipoEnvio.BPeTA, new ExtensaoClass(
               "-bpe-ta.xml", "",
               "-ret-bpe-ta.xml", "",
               "-ret-bpe-ta.err",
               "XML de bpe ta"
               ));

            ListaExtensoes.Add(TipoEnvio.BPeTM, new ExtensaoClass(
               "-bpe-tm.xml", "",
               "-ret-bpe-tm.xml", "",
               "-ret-bpe-tm.err",
               "XML de bpe tm"
               ));

            #endregion BPe

            #region CIOT

            ListaExtensoes.Add(TipoEnvio.CIOT, new ExtensaoClass(
               "-ciot.xml", "",
               "-ret-ciot.xml", "",
               "-ret-ciot.err",
               "XML de ciot"
               ));

            ListaExtensoes.Add(TipoEnvio.CIOTPedEve, new ExtensaoClass(
               "-ped-eve.xml", "",
               "-ret-ped-eve.xml", "",
               "-ret-ped-eve.err",
               "XML de evento ciot"
               ));

            ListaExtensoes.Add(TipoEnvio.CIOTConsultar, new ExtensaoClass(
               "-consultar.xml", "",
               "-ret-consultar.xml", "",
               "-ret-consultar.err",
               "XML de consulta ciot"
               ));

            ListaExtensoes.Add(TipoEnvio.CIOTGerarIdOperacaoTransporte, new ExtensaoClass(
               "-GerarIdOpTransp.xml", "",
               "-ret-GerarIdOpTransp.xml", "",
               "-ret-GerarIdOpTransp.err",
               "XML de geração do identificador da operação de transporte do ciot"
               ));

            ListaExtensoes.Add(TipoEnvio.CIOTCadastro, new ExtensaoClass(
               "-cadciot.xml", "",
               "-ret-cadciot.xml", "",
               "-ret-cadciot.err",
               "XML de cadastro eFrete do CIOT"
               ));

            ListaExtensoes.Add(TipoEnvio.CIOTPdf, new ExtensaoClass(
               "-pdfciot.xml", "",
               "-ret-pdfciot.xml", "",
               "-ret-pdfciot.err",
               "XML para obtenção do PDF da operação de transporte na eFrete"
               ));

            #endregion CIOT

            #region DCe

            ListaExtensoes.Add(TipoEnvio.DCe, new ExtensaoClass(
               "-dce.xml", "",
               "-ret-dce.xml", "",
               "-ret-dce.err",
               "XML de dce"
               ));

            #endregion DCe

            #region AACBS

            ListaExtensoes.Add(TipoEnvio.AACBSConsultarDebitos, ExtensaoAACBS("consultar-debitos", "AACBS - Consulta de débitos"));
            ListaExtensoes.Add(TipoEnvio.AACBSConsultarCreditos, ExtensaoAACBS("consultar-creditos", "AACBS - Consulta de créditos"));
            ListaExtensoes.Add(TipoEnvio.AACBSConsultarPagamentos, ExtensaoAACBS("consultar-pagamentos", "AACBS - Consulta de pagamentos"));
            ListaExtensoes.Add(TipoEnvio.AACBSConsultarRecolhimentos, ExtensaoAACBS("consultar-recolhimentos", "AACBS - Consulta de recolhimentos"));
            ListaExtensoes.Add(TipoEnvio.AACBSConsultarSituacaoSolicitacao, ExtensaoAACBS("consultar-situacao-solicitacao", "AACBS - Consulta de situação"));
            ListaExtensoes.Add(TipoEnvio.AACBSConsultarLinkDownload, ExtensaoAACBS("consultar-link-download", "AACBS - Consulta de link"));
            ListaExtensoes.Add(TipoEnvio.AACBSBaixarArquivoRetorno, ExtensaoAACBS("baixar-arquivo", "AACBS - Download do retorno"));
            ListaExtensoes.Add(TipoEnvio.AACBSGerarDarfAdquirente, ExtensaoAACBS("gerar-darf-adquirente", "AACBS - Solicitação de DARF do adquirente"));
            ListaExtensoes.Add(TipoEnvio.AACBSGerarDarfContribuinte, ExtensaoAACBS("gerar-darf-contribuinte", "AACBS - Solicitação de DARF do contribuinte"));

            #endregion AACBS

            return ListaExtensoes;
        }

        private static ExtensaoClass ExtensaoAACBS(string operacao, string descricao)
        {
            var sufixo = "-ped-aacbs-" + operacao;
            return new ExtensaoClass(sufixo + ".xml", "", "-ret" + sufixo + ".xml", "", "-ret" + sufixo + ".err", descricao);
        }

        #region Propriedades com as extensões dos XML ou TXT de envio

        /// <summary>
        /// Classe com as propriedades com as extensões dos XML ou TXT de envio
        /// </summary>
        public class ExtEnvio
        {
            #region Extensoes que so estao aqui para quem utiliza o codigo em seus projetos

            #region Extensões gerais

            /// <summary>
            /// -cons-certificado.xml
            /// </summary>
            public static string ConsCertificado = Extensao(TipoEnvio.ConsCertificado).EnvioXML;

            ///// <summary>
            ///// -alt-con.xml | -alt-con.txt
            ///// </summary>
            public static string AltCon_XML = Extensao(TipoEnvio.AltCon).EnvioXML;

            public static string AltCon_TXT = Extensao(TipoEnvio.AltCon).EnvioTXT;

            /// <summary>
            /// -cons-inf.xml | -cons-nf.txt
            /// </summary>
            public static string ConsInf_XML = Extensao(TipoEnvio.ConsInf).EnvioXML;

            public static string ConsInf_TXT = Extensao(TipoEnvio.ConsInf).EnvioTXT;

            #endregion Extensões gerais

            #region Extensões da NFe

            /// <summary>
            /// -nfe.xml
            /// </summary>
            public static string NFe = Extensao(TipoEnvio.NFe).EnvioXML;

            /// <summary>
            /// -nfe.txt
            /// </summary>
            public static string NFe_TXT = Extensao(TipoEnvio.NFe).EnvioTXT;

            /// <summary>
            /// -env-cce.xml
            /// </summary>
            public static string EnvCCe = Extensao(TipoEnvio.EnvCCe).EnvioXML;

            /// <summary>
            /// -env-cce.txt
            /// </summary>
            public static string EnvCCe_TXT = Extensao(TipoEnvio.EnvCCe).EnvioTXT;

            /// <summary>
            /// -env-manif.xml
            /// </summary>
            public static string EnvManifestacao = Extensao(TipoEnvio.EnvManifestacao).EnvioTXT;

            /// <summary>
            /// -env-manif.txt
            /// </summary>
            public static string EnvManifestacao_TXT = Extensao(TipoEnvio.EnvManifestacao).EnvioTXT;

            /// <summary>
            /// -env-canc.xml
            /// </summary>
            public static string EnvCancelamento = Extensao(TipoEnvio.EnvCancelamento).EnvioXML;

            /// <summary>
            /// -env-canc.txt
            /// </summary>
            public static string EnvCancelamento_TXT = Extensao(TipoEnvio.EnvCancelamento).EnvioTXT;

            /// <summary>
            /// -gerar-chave.xml
            /// </summary>
            public static string GerarChaveNFe = Extensao(TipoEnvio.GerarChaveNFe).EnvioXML;

            /// <summary>
            /// -gerar-chave.txt
            /// </summary>
            public static string GerarChaveNFe_TXT = Extensao(TipoEnvio.GerarChaveNFe).EnvioTXT;

            #endregion Extensões da NFe

            #region Extensões do CTe

            /// <summary>
            /// -cte.xml
            /// </summary>
            public static string CTe = Extensao(TipoEnvio.CTe).EnvioXML;

            #endregion Extensões do CTe

            #region Extensões da NFS-e

            /// <summary>
            /// -env-loterps.xml X -ret-loterps.xml
            /// </summary>
            public static string EnvLoteRps = Extensao(TipoEnvio.EnvLoteRps).EnvioXML;

            /// <summary>
            /// -ped-cannfse.xml
            /// </summary>
            public static string PedCanNfse = Extensao(TipoEnvio.PedCanNFSe).EnvioXML;

            /// <summary>
            /// -ped-loterps.xml
            /// </summary>
            public static string PedLoteRps = Extensao(TipoEnvio.PedLoteRps).EnvioXML;

            /// <summary>
            /// -ped-sitloterps.xml
            /// </summary>
            public static string PedSitLoteRps = Extensao(TipoEnvio.PedSitLoteRps).EnvioXML;

            /// <summary>
            /// -ped-sitnfserps.xml
            /// </summary>
            public static string PedSitNfseRps = Extensao(TipoEnvio.PedSitNFSeRps).EnvioXML;

            /// <summary>
            /// -ped-sitnfse.xml
            /// </summary>
            public static string PedSitNfse = Extensao(TipoEnvio.PedSitNFSe).EnvioXML;

            /// <summary>
            /// -ped-urlnfse.xml x -urlnfse.xml
            /// </summary>
            public static string PedURLNfse = Extensao(TipoEnvio.PedURLNFSe).EnvioXML;

            /// <summary>
            /// -ped-urlnfseserie.xml x -urlnfseserie.xml
            /// </summary>
            public static string PedURLNfseSerie = Extensao(TipoEnvio.PedURLNFSeSerie).EnvioXML;

            /// <summary>
            /// -ped-nfsepng.xml x -nfsepng.xml
            /// </summary>
            public static string PedNfsePNG = Extensao(TipoEnvio.PedNFSePNG).EnvioXML;

            /// <summary>
            /// -ped-inunfse.xml x -inunfse.xml
            /// </summary>
            public static string PedInuNfse = Extensao(TipoEnvio.PedInuNFSe).EnvioXML;

            /// <summary>
            /// -ped-nfsepdf.xml x -nfsepdf.xml
            /// </summary>
            public static string PedNfsePDF = Extensao(TipoEnvio.PedNFSePDF).EnvioXML;

            /// <summary>
            /// -ped-consrpsdisp.xml
            /// </summary>
            public static string PedConsRpsDisp = Extensao(TipoEnvio.PedConsRpsDisp).EnvioXML;

            /// <summary>
            /// -ped-convenio.xml
            /// </summary>
            public static string PedConvenio = Extensao(TipoEnvio.PedConvenio).EnvioXML;

            /// <summary>
            /// -ped-aliquotas.xml
            /// </summary>
            public static string PedAliquotas = Extensao(TipoEnvio.PedAliquotas).EnvioXML;

            /// <summary>
            /// -ped-historico.xml
            /// </summary>
            public static string PedHistorico = Extensao(TipoEnvio.PedHistorico).EnvioXML;

            /// <summary>
            /// -ped-regimes.xml
            /// </summary>
            public static string PedRegimes = Extensao(TipoEnvio.PedRegimes).EnvioXML;

            /// <summary>
            /// -ped-retencoes.xml
            /// </summary>
            public static string PedRetencoes = Extensao(TipoEnvio.PedRetencoes).EnvioXML;

            /// <summary>
            /// -ped-beneficio.xml
            /// </summary>
            public static string PedBeneficio = Extensao(TipoEnvio.PedBeneficio).EnvioXML;

            #endregion Extensões da NFS-e

            #region Extensões MDF-e

            /// <summary>
            /// -mdfe.xml
            /// </summary>
            public static string MDFe = Extensao(TipoEnvio.MDFe).EnvioXML;

            /// <summary>
            /// -ped-cons-mdfe-naoenc.xml
            /// </summary>
            public static string MDFeConsNaoEncerrados = Extensao(TipoEnvio.MDFeConsNaoEncerrados).EnvioXML;

            #endregion Extensões MDF-e

            #region Extensões em comum entre NFe, CTe e MDF-e

            /// <summary>
            /// -ped-eve.xml
            /// </summary>
            public static string PedEve = Extensao(TipoEnvio.PedEve).EnvioXML;

            /// <summary>
            /// -ped-eve.txt
            /// </summary>
            public static string PedEve_TXT = Extensao(TipoEnvio.PedEve).EnvioTXT;

            /// <summary>
            /// -montar-lote.xml
            /// </summary>
            public static string MontarLote = Extensao(TipoEnvio.MontarLote).EnvioXML;

            /// <summary>
            /// -montar-lote.txt
            /// </summary>
            public static string MontarLote_TXT = Extensao(TipoEnvio.MontarLote).EnvioTXT;

            /// <summary>
            /// -cons-cad.xml
            /// </summary>
            public static string ConsCad = Extensao(TipoEnvio.ConsCad).EnvioXML;

            /// <summary>
            /// -cons-cad.txt
            /// </summary>
            public static string ConsCad_TXT = Extensao(TipoEnvio.ConsCad).EnvioTXT;

            /// <summary>
            /// -env-lot.xml
            /// </summary>
            public static string EnvLot = Extensao(TipoEnvio.EnvLot).EnvioXML;

            /// <summary>
            /// -ped-inu.xml
            /// </summary>
            public static string PedInu = Extensao(TipoEnvio.PedInu).EnvioXML;

            /// <summary>
            /// -ped-inu.txt
            /// </summary>
            public static string PedInu_TXT = Extensao(TipoEnvio.PedInu).EnvioTXT;

            /// <summary>
            /// -ped-rec.xml
            /// </summary>
            public static string PedRec = Extensao(TipoEnvio.PedRec).EnvioXML;

            /// <summary>
            /// -ped-sit.xml
            /// </summary>
            public static string PedSit = Extensao(TipoEnvio.PedSit).EnvioXML;

            /// <summary>
            /// -ped-sit.txt
            /// </summary>
            public static string PedSit_TXT = Extensao(TipoEnvio.PedSit).EnvioTXT;

            /// <summary>
            /// -ped-sta.xml
            /// </summary>
            public static string PedSta = Extensao(TipoEnvio.PedSta).EnvioXML;

            /// <summary>
            /// -ped-sta.txt
            /// </summary>
            public static string PedSta_TXT = Extensao(TipoEnvio.PedSta).EnvioTXT;

            #endregion Extensões em comum entre NFe, CTe e MDF-e

            #region DANFE

            public static string EnvImpressaoDanfe = Extensao(TipoEnvio.EnvImpressaoDanfe).EnvioXML;
            public static string EnvImpressaoDanfe_TXT = Extensao(TipoEnvio.EnvImpressaoDanfe).EnvioTXT;

            public static string EnvDanfeReport = Extensao(TipoEnvio.EnvDanfeReport).EnvioXML;
            public static string EnvDanfeReport_TXT = Extensao(TipoEnvio.EnvDanfeReport).EnvioTXT;

            #endregion DANFE

            #region Extensoes de DFe

            public static string EnvDFe = Extensao(TipoEnvio.EnvDFe).EnvioXML;
            public static string EnvDFe_TXT = Extensao(TipoEnvio.EnvDFe).EnvioTXT;
            public static string EnvDFeCTe = Extensao(TipoEnvio.EnvDFeCTe).EnvioXML;
            public static string EnvDFeCTe_TXT = Extensao(TipoEnvio.EnvDFeCTe).EnvioTXT;

            #endregion Extensoes de DFe

            #region Extensões só para resolver um problema de compatibilidade de um usuário, com o tempo poderemos excluir. Wandrey 10/12/2014

            public static string cce_XML = Extensao(TipoEnvio.cce_XML).EnvioXML;
            public static string cancel_XML = Extensao(TipoEnvio.cancel_XML).EnvioXML;

            #endregion Extensões só para resolver um problema de compatibilidade de um usuário, com o tempo poderemos excluir. Wandrey 10/12/2014

            #endregion Extensoes que so estao aqui para quem utiliza o codigo em seus projetos
        }

        #endregion Propriedades com as extensões dos XML ou TXT de envio

        #region Propriedades com as extensões dos XML ou TXT de retorno

        /// <summary>
        /// Classe com as propriedades com as extensões dos XML ou TXT de retorno
        /// </summary>
        public class ExtRetorno
        {
            /// <summary>
            /// -diagdispdfe.xml
            /// </summary>
            public const string DiagnosticoDisponibilidadeDFe = "-diagdispdfe.xml";

            #region Extensoes que so estao aqui para quem utiliza o codigo em seus projetos

            public static string RetAltCon_XML = Extensao(TipoEnvio.AltCon).RetornoXML;
            public static string RetAltCon_TXT = Extensao(TipoEnvio.AltCon).RetornoTXT;
            public static string RetGerarChaveNFe_XML = Extensao(TipoEnvio.GerarChaveNFe).RetornoXML;
            public static string RetGerarChaveNFe_TXT = Extensao(TipoEnvio.GerarChaveNFe).RetornoTXT;
            public static string RetConsInf_XML = Extensao(TipoEnvio.ConsInf).RetornoXML;
            public static string RetConsInf_TXT = Extensao(TipoEnvio.ConsInf).RetornoTXT;
            public static string retEnvCCe_XML = Extensao(TipoEnvio.EnvCCe).RetornoXML;
            public static string retCancelamento_XML = Extensao(TipoEnvio.EnvCancelamento).RetornoXML;
            public static string retManifestacao_XML = Extensao(TipoEnvio.EnvManifestacao).RetornoXML;
            public static string MDFeConsNaoEnc = Extensao(TipoEnvio.MDFeConsNaoEncerrados).RetornoXML;
            public static string Eve = Extensao(TipoEnvio.PedEve).RetornoXML;
            public static string Inu_XML = Extensao(TipoEnvio.PedInu).RetornoXML;
            public static string ConsCad_XML = Extensao(TipoEnvio.ConsCad).RetornoXML;
            public static string RetEnvLoteRps = Extensao(TipoEnvio.EnvLoteRps).RetornoXML;
            public static string CanNfse = Extensao(TipoEnvio.PedCanNFSe).RetornoXML;
            public static string Sit_XML = Extensao(TipoEnvio.PedSit).RetornoXML;
            public static string ProRec_XML = Extensao(TipoEnvio.PedRec).RetornoXML;
            public static string Sta_XML = Extensao(TipoEnvio.PedSta).RetornoXML;
            public static string LoteRps = Extensao(TipoEnvio.PedLoteRps).RetornoXML;
            public static string SitLoteRps = Extensao(TipoEnvio.PedSitLoteRps).RetornoXML;
            public static string SitNfse = Extensao(TipoEnvio.PedSitNFSe).RetornoXML;
            public static string SitNfseRps = Extensao(TipoEnvio.PedSitNFSeRps).RetornoXML;
            public static string Urlnfse = Extensao(TipoEnvio.PedURLNFSe).RetornoXML;
            public static string NFSePNG = Extensao(TipoEnvio.PedNFSePNG).RetornoXML;
            public static string InuNfse = Extensao(TipoEnvio.PedInuNFSe).RetornoXML;
            public static string NFSePDF = Extensao(TipoEnvio.PedNFSePDF).RetornoXML;
            public static string RetImpressaoDanfe_XML = Extensao(TipoEnvio.EnvImpressaoDanfe).RetornoXML;
            public static string RetImpressaoDanfe_TXT = Extensao(TipoEnvio.EnvImpressaoDanfe).RetornoTXT;
            public static string RetDanfeReport_XML = Extensao(TipoEnvio.EnvDanfeReport).RetornoXML;
            public static string RetDanfeReport_TXT = Extensao(TipoEnvio.EnvDanfeReport).RetornoTXT;
            public static string retEnvDFe_XML = Extensao(TipoEnvio.EnvDFe).RetornoXML;
            public static string retEnvDFe_TXT = Extensao(TipoEnvio.EnvDFe).RetornoTXT;
            public static string retEnvDFeCTe_XML = Extensao(TipoEnvio.EnvDFeCTe).RetornoXML;
            public static string retEnvDFeCTe_TXT = Extensao(TipoEnvio.EnvDFeCTe).RetornoTXT;

            #endregion Extensoes que so estao aqui para quem utiliza o codigo em seus projetos

            #region Extensões NFe

            /// <summary>
            /// -procnfe.xml
            /// </summary>
            public const string ProcNFe = "-procNFe.xml"; //Não deixar tudo minusculo para evitar problemas com Linux configurado para Case Sensitive. Wandrey 23/06/2011

            /// <summary>
            /// -den.xml
            /// </summary>
            public const string Den = "-den.xml";

            /// <summary>
            /// -ret-env-cce.err
            /// </summary>
            public const string retEnvCCe_ERR = "-ret-env-cce.err";

            /// <summary>
            /// -ret-canc.err
            /// </summary>
            public const string retCancelamento_ERR = "-ret-env-canc.err";

            /// <summary>
            /// -procEventoNFe.xml
            /// </summary>
            public const string ProcEventoNFe = "-procEventoNFe.xml";

            /// <summary>
            /// -procinutnfe.xml
            /// </summary>
            public const string ProcInutNFe = "-procInutNFe.xml"; //Não deixar tudo minusculo para evitar problemas com Linux configurado para Case Sensitive. Wandrey 23/06/2011

            /// <summary>
            /// -nfe.err
            /// </summary>
            public const string Nfe_ERR = "-nfe.err";

            /// <summary>
            /// -ret-cons-nfe-dest.err
            /// </summary>
            public const string retConsNFeDest_ERR = "-ret-cons-nfe-dest.err";

            /// <summary>
            /// -ret-manif.err
            /// </summary>
            public const string retManifestacao_ERR = "-ret-env-manif.err";

            /// <summary>
            /// -ret-download-nfce.xml
            /// </summary>
            public static string DownloadNFCe = Extensao(TipoEnvio.DownloadNFCe).RetornoXML;

            /// <summary>
            /// -ret-download-nfce.err
            /// </summary>
            public const string DownloadNFCe_ERR = "-ret-download-nfce.err";

            /// <summary>
            /// "-ret-ped-chave-nfce"
            /// </summary>
            public const string ConsultaChavesNFCe = "-ret-ped-chave-nfce";

            /// <summary>
            /// "-ret-ped-chave-nfce.err"
            /// </summary>
            public const string ConsultaChavesNFCe_ERR = "-ret-ped-chave-nfce.err";

            #endregion Extensões NFe

            #region Extensões CTe

            /// <summary>
            /// -procCTe.xml
            /// </summary>
            public const string ProcCTe = "-procCTe.xml"; //Não deixar tudo minusculo para evitar problemas com Linux configurado para Case Sensitive. Wandrey 23/06/2011

            /// <summary>
            /// -procEventoCTe.xml
            /// </summary>
            public const string ProcEventoCTe = "-procEventoCTe.xml";

            /// <summary>
            /// -procInutCTe.xml
            /// </summary>
            public static string ProcInutCTe = "-procInutCTe.xml"; //Não deixar tudo minusculo para evitar problemas com Linux configurado para Case Sensitive. Wandrey 23/06/2011

            /// <summary>
            /// -cte.err
            /// </summary>
            public static string Cte_ERR = "-cte.err";

            #endregion Extensões CTe

            #region Extensões MDFe

            /// <summary>
            /// -procMDFe.xml
            /// </summary>
            public const string ProcMDFe = "-procMDFe.xml"; //Não deixar tudo minusculo para evitar problemas com Linux configurado para Case Sensitive. Wandrey 23/06/2011

            /// <summary>
            /// -procEventoMDFe.xml
            /// </summary>
            public const string ProcEventoMDFe = "-procEventoMDFe.xml";

            /// <summary>
            /// -mdfe.err
            /// </summary>
            public const string MDFe_ERR = "-mdfe.err";

            /// <summary>
            /// -ret-consmdfenaoenc.err
            /// </summary>
            public static string MDFeConsNaoEnc_ERR = "-ret-cons-mdfe-naoenc.err";

            #endregion Extensões MDFe

            #region Extensões em comum entre NFe, CTe e MDF-e

            /// <summary>
            /// -eve.err
            /// </summary>
            public const string Eve_ERR = "-eve.err";

            /// <summary>
            /// -montar-lote.err
            /// </summary>
            public const string MontarLote_ERR = "-montar-lote.err";

            /// <summary>
            /// -ret-cons-cad.err
            /// </summary>
            public const string ConsCad_ERR = "-ret-cons-cad.err";

            /// <summary>
            /// -sit.err
            /// </summary>
            public const string Sit_ERR = "-sit.err";

            /// <summary>
            /// -pro-rec.err
            /// </summary>
            public const string ProRec_ERR = "-pro-rec.err";

            /// <summary>
            /// -sta.err
            /// </summary>
            public const string Sta_ERR = "-sta.err";

            /// <summary>
            /// -inu.err
            /// </summary>
            public const string Inu_ERR = "-inu.err";

            /// <summary>
            /// -rec.xml
            /// </summary>
            public const string Rec = "-rec.xml";

            /// <summary>
            /// -rec.err
            /// </summary>
            public const string Rec_ERR = "-rec.err";

            #endregion Extensões em comum entre NFe, CTe e MDF-e

            #region Extensões NFSe

            /// <summary>
            /// -ret-loterps.err
            /// </summary>
            public const string RetEnvLoteRps_ERR = "-ret-loterps.err";

            /// <summary>
            /// -cannfse.err
            /// </summary>
            public const string CanNfse_ERR = "-cannfse.err";

            /// <summary>
            /// -lotrps.err
            /// </summary>
            public const string LoteRps_ERR = "-loterps.err";

            /// <summary>
            /// -sitloterps.err
            /// </summary>
            public const string SitLoteRps_ERR = "-sitloterps.err";

            /// <summary>
            /// -sitnfse.err
            /// </summary>
            public const string SitNfse_ERR = "-sitnfse.err";

            /// <summary>
            /// -sitnfserps.err
            /// </summary>
            public const string SitNfseRps_ERR = "-sitnfserps.err";

            /// <summary>
            /// -urlnfse.xml x -ped-urlnfse.xml x -urlnfse.err
            /// </summary>
            public const string Urlnfse_ERR = "-urlnfse.err";

            public const string UrlnfseSerie_ERR = "-urlnfserie.err";

            /// <summary>
            /// nfsepng.err
            /// </summary>
            public const string NFSePNG_ERR = "-nfsepng.err";

            public const string NFSePDF_ERR = "-nfsepdf.err";
            public const string NFSeXML_ERR = "-nfsexml.err";

            /// <summary>
            /// -inunfse.err
            /// </summary>
            public const string InuNfse_ERR = "-inunfse.err";

            /// <summary>
            /// -seqlotenotarps.err
            /// </summary>
            public const string SeqLoteNotaRPS_ERR = "-seqlotenotarps.err";

            /// <summary>
            /// -consrpsdisp.err
            /// </summary>
            public const string ConsRpsDisp_ERR = "-consrpsdisp.err";

            /// <summary>
            /// -convenio.xml
            /// </summary>
            public static string Convenio = Extensao(TipoEnvio.PedConvenio).RetornoXML;

            /// <summary>
            /// -convenio.err
            /// </summary>
            public const string Convenio_ERR = "-convenio.err";

            /// <summary>
            /// -aliquotas.xml
            /// </summary>
            public static string Aliquotas = Extensao(TipoEnvio.PedAliquotas).RetornoXML;

            /// <summary>
            /// -aliquotas.err
            /// </summary>
            public const string Aliquotas_ERR = "-aliquotas.err";

            /// <summary>
            /// -historico.xml
            /// </summary>
            public static string Historico = Extensao(TipoEnvio.PedHistorico).RetornoXML;

            /// <summary>
            /// -historico.err
            /// </summary>
            public const string Historico_ERR = "-historico.err";

            /// <summary>
            /// -regimes.xml
            /// </summary>
            public static string Regimes = Extensao(TipoEnvio.PedRegimes).RetornoXML;

            /// <summary>
            /// -regimes.err
            /// </summary>
            public const string Regimes_ERR = "-regimes.err";

            /// <summary>
            /// -retencoes.xml
            /// </summary>
            public static string Retencoes = Extensao(TipoEnvio.PedRetencoes).RetornoXML;

            /// <summary>
            /// -retencoes.err
            /// </summary>
            public const string Retencoes_ERR = "-retencoes.err";

            /// <summary>
            /// -beneficio.xml
            /// </summary>
            public static string Beneficio = Extensao(TipoEnvio.PedBeneficio).RetornoXML;

            /// <summary>
            /// -beneficio.err
            /// </summary>
            public const string Beneficio_ERR = "-beneficio.err";

            /// <summary>
            /// -regev.xml
            /// </summary>
            public static string RegEvento = Extensao(TipoEnvio.PedRegEvento).RetornoXML;

            /// <summary>
            /// -regev.err
            /// </summary>
            public const string PedRegEvento_ERR = "-regev.err";

            /// <summary>
            /// -consecennfse.xml
            /// </summary>
            public static string ConsEventosNfse = Extensao(TipoEnvio.PedConsEventosNfse).RetornoXML;

            /// <summary>
            /// -consevennfse.err
            /// </summary>
            public const string ConsEventosNfse_ERR = "-consevennfse.err";

            /// <summary>
            /// -nsunfse.xml
            /// </summary>
            public static string ConsNsuNfse = Extensao(TipoEnvio.PedConsNsuNfse).RetornoXML;

            /// <summary>
            /// -nsunfse.err
            /// </summary>
            public const string ConsNsuNfse_ERR = "-nsunfse.err";

            /// <summary>
            /// -chaveacesso.xml
            /// </summary>
            public static string ConsEventosNFSeChaveAcesso = Extensao(TipoEnvio.PedConsEventosNFSeChaveAcesso).RetornoXML;

            /// <summary>
            /// -chaveacesso.err
            /// </summary>
            public const string ConsEventosNFSeChaveAcesso_ERR = "-chaveacesso.err";


            /// <summary>
            /// "-ped-consdadoscad.xml"
            /// </summary>
            public const string ConsDadosCadastraisNFSe_ERR = "-consdadoscad.err";

            #endregion Extensões NFSe

            #region Extensoes de DFe

            public const string retEnvDFe_ERR = "-con-dist-dfe.err";
            public const string retEnvDFeCTe_ERR = "-con-dist-dfecte.err";

            #endregion Extensoes de DFe

            #region EFD Reinf

            /// <summary>
            /// Arquivo de distribuição do EFD Reinf
            /// </summary>
            public static string ProcReinf = "-reinfproc.xml";

            #endregion EFD Reinf

            #region eSocial

            /// <summary>
            /// Arquivo de sistribuição do eSocial
            /// </summary>
            public static string ProceSocial = "-esocialproc.xml";

            #endregion eSocial

            #region NF3e

            /// <summary>
            /// -procNF3e.xml
            /// </summary>
            public const string ProcNF3e = "-procNF3e.xml"; //Não deixar tudo minusculo para evitar problemas com Linux configurado para Case Sensitive. Wandrey 23/06/2011

            /// <summary>
            /// -procEventoNF3e.xml
            /// </summary>
            public const string ProcEventoNF3e = "-procEventoNF3e.xml";

            /// <summary>
            /// -nf3e.err
            /// </summary>
            public const string NF3E_ERR = "-nf3e.err";


            #endregion NF3e

            #region NFCom

            /// <summary>
            /// -procNFCom.xml
            /// </summary>
            public const string ProcNFCom = "-procNFCom.xml"; //Não deixar tudo minusculo para evitar problemas com Linux configurado para Case Sensitive. Wandrey 23/06/2011

            /// <summary>
            /// -procEventoNFCom.xml
            /// </summary>
            public const string ProcEventoNFCom = "-procEventoNFCom.xml";

            /// <summary>
            /// -nfcom.err
            /// </summary>
            public const string NFCom_ERR = "-nfcom.err";

            #endregion NFCom

            #region NFGas

            /// <summary>
            /// -procNFGas.xml
            /// </summary>
            public const string ProcNFGas = "-procNFGas.xml";

            /// <summary>
            /// -procEventoNFGas.xml
            /// </summary>
            public const string ProcEventoNFGas = "-procEventoNFGas.xml";

            /// <summary>
            /// -nfgas.err
            /// </summary>
            public const string NFGas_ERR = "-nfgas.err";

            #endregion NFGas

            #region NFeABI

            /// <summary>
            /// -procNFeABI.xml
            /// </summary>
            public const string ProcNFeABI = "-procNFeABI.xml";

            /// <summary>
            /// -ret-nfeabi.err
            /// </summary>
            public const string NFeABI_ERR = "-ret-nfeabi.err";

            #endregion NFeABI

            #region BPe

            /// <summary>
            /// -procBPe.xml
            /// </summary>
            public const string ProcBPe = "-procBPe.xml";

            /// <summary>
            /// -procBPeTM.xml
            /// </summary>
            public const string ProcBPeTM = "-procBPeTM.xml";

            /// <summary>
            /// -procBPeTA.xml
            /// </summary>
            public const string ProcBPeTA = "-procBPeTA.xml";

            /// <summary>
            /// -procEventoBPe.xml
            /// </summary>
            public const string ProcEventoBPe = "-procEventoBPe.xml";

            /// <summary>
            /// -bpe.err
            /// </summary>
            public const string BPe_ERR = "-bpe.err";

            #endregion BPe

            #region CIOT

            /// <summary>
            /// -procCIOT.xml
            /// </summary>
            public const string ProcCIOT = "-procCIOT.xml"; //Não deixar tudo minusculo para evitar problemas com Linux configurado para Case Sensitive. Wandrey 23/06/2011

            /// <summary>
            /// -ret-ciot.err
            /// </summary>
            public const string CIOT_ERR = "-ret-ciot.err";

            /// <summary>
            /// -procEventoCIOT.xml
            /// </summary>
            public const string ProcEventoCIOT = "-procEventoCIOT.xml"; //Não deixar tudo minusculo para evitar problemas com Linux configurado para Case Sensitive. Wandrey 23/06/2011

            /// <summary>
            /// -procIdOpTransp.xml
            /// </summary>
            public const string ProcIdOpTransp = "-procIdOpTransp.xml";

            #endregion CIOT

            #region DCe

            /// <summary>
            /// -procDCe.xml
            /// </summary>
            public const string ProcDCe = "-procDCe.xml"; //Não deixar tudo minusculo para evitar problemas com Linux configurado para Case Sensitive. Wandrey 23/06/2011

            /// <summary>
            /// -procEventoDCe.xml
            /// </summary>
            public const string ProcEventoDCe = "-procEventoDCe.xml";

            /// <summary>
            /// -dce.err
            /// </summary>
            public const string DCe_ERR = "-dce.err";

            #endregion
        }

        #endregion Propriedades com as extensões dos XML ou TXT de retorno

        #region NomeAplicacao

        /// <summary>
        /// Retorna o nome do aplicativo
        /// </summary>
        /// <param name="oAssembly">Passar sempre: Assembly.GetExecutingAssembly() pois ele vai pegar o Assembly do EXE ou DLL de onde está sendo chamado o método</param>
        /// <returns>string contendo o nome do Aplicativo</returns>
        /// <by>Wandrey Mundin Ferreira</by>
        /// <date>31/07/2009</date>
        public static string NomeAplicacao
        {
            get
            {
                //Montar o nome da aplicação
                var Produto = string.Empty;

                foreach (var attr in Attribute.GetCustomAttributes(AssemblyEXE))
                {
                    if (attr.GetType() == typeof(AssemblyProductAttribute))
                    {
                        Produto = ((AssemblyProductAttribute)attr).Product;
                        break;
                    }
                }

                return Produto;
            }
        }

        #endregion NomeAplicacao

        #region Versao

        /// <summary>
        /// Retorna a versão do aplicativo
        /// </summary>
        public static string Versao
        {
            get
            {
                //Montar a versão do programa
                string versao;

                var _assembly = AssemblyEXE;
                if (!ExecutandoPeloUniNFe)
                {

                    //danasa 22/7/2011
                    //se o servico está sendo executado, pega a versão do 'uninfe.exe'
                    _assembly = System.Reflection.Assembly.LoadFile(Path.Combine(PastaExecutavel, "uninfe.exe"));
                }

                foreach (var attr in Attribute.GetCustomAttributes(_assembly))
                {
                    if (attr.GetType() == typeof(AssemblyVersionAttribute))
                    {
                        versao = ((AssemblyVersionAttribute)attr).Version;
                        break;
                    }
                }
                var delimStr = ",=";
                var delimiter = delimStr.ToCharArray();
                var strAssembly = _assembly.ToString().Split(delimiter);
                versao = strAssembly[2];

                return versao;
            }
        }

        #endregion Versao
        public static bool ServicoRodando   //danasa 22/7/2011
        {
            get
            {
                try
                {
                    if (ServiceProcess.IsServiceInstalled(Propriedade.ServiceName))
                    {
                        return ServiceProcess.StatusService(Propriedade.ServiceName) == System.ServiceProcess.ServiceControllerStatus.Running;
                    }
                    else
                    {
                        return false;
                    }
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// Data e hora da última modificação/compilação do EXE do UNINFE.
        /// </summary>
        public static string DataHoraUltimaModificacaoAplicacao => File.GetLastWriteTime(Propriedade.NomeAplicacao + ".exe").ToString("dd/MM/yyyy - HH:mm:ss");

        /// <summary>
        /// Retorna o XML para salvar os parametros das telas
        /// </summary>
        public static string NomeArqXMLParams => PastaExecutavel + "\\UniNFeParams.xml";

        #region Atributos

        /// <summary>
        /// Se pode encerrar a aplicação ou não
        /// </summary>
        public static bool EncerrarApp = false;

        #endregion Atributos

        #region DescricaoAplicacao

        /// <summary>
        /// Retorna a descrição da aplicação
        /// </summary>
        /// <returns>Descrição da aplicação</returns>
        public static string DescricaoAplicacao
        {
            get
            {
                //Montar o nome da aplicação
                var descricao = string.Empty;

                foreach (var attr in Attribute.GetCustomAttributes(AssemblyEXE))
                {
                    if (attr.GetType() == typeof(AssemblyDescriptionAttribute))
                    {
                        descricao = ((AssemblyDescriptionAttribute)attr).Description;
                        break;
                    }
                }

                return descricao;
            }
        }

        #endregion DescricaoAplicacao
    }
}
