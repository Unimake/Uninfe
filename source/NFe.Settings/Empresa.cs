using NFe.Components;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;
using Unimake.Business.DFe.Security;
using Unimake.Business.DFe.Servicos;
namespace NFe.Settings
{
    /// <summary>
    /// Classe contém os dados da empresa e suas configurações
    /// </summary>
    /// <remarks>
    /// Autor: Wandrey Mundin Ferreira
    /// Data: 28/07/2010
    /// </remarks>
    /// 
    //[System.Xml.Serialization.XmlRoot("nfe_configuracoes")]
    [Serializable]
    public class Empresa
    {
        internal static readonly object BloqueioGravacaoConfiguracao = new object();
        internal const string MensagemConfiguracaoAusente = "Empresa indisponível para processamento. O arquivo de configuração da empresa não foi encontrado.";
        private readonly object configuracaoLock = new object();
        private DateTime dataHoraUltimoEnvioNFSe;
        private volatile bool configuracaoAusente;

        internal bool ConfiguracaoAusente
        {
            get => configuracaoAusente;
            set => configuracaoAusente = value;
        }

        #region Propriedades

        #region Propriedades das pastas configuradas para utilização pelo UniNFe
        #region Ticket: #110
        /* 
         * Marcelo
         * 03/06/2013
         */
        /// <summary>
        /// Pasta base onde todas as outras estão configuradas. 
        /// <para>Diretório Root</para>
        /// </summary>
        /// <remarks>Esta propriedade tem como base a pasta envio</remarks>
        public string PastaBase
        {
            get
            {
                var result = "";
                try
                {
                    if (!string.IsNullOrEmpty(PastaXmlEnvio))
                    {
                        var dirs = PastaXmlEnvio.Split('\\');

                        for (var i = 0; i < dirs.Length - 1; i++)
                        {
                            result += dirs[i] + "\\";
                        }

                        result = result.Substring(0, result.Length - 1);
                    }
                }
                catch
                {
                    throw new Exception("Falha na definição da pasta base da empresa " + Nome + " do CNPJ " + CNPJ + "\r\n\r\nConfira a definição das pastas de envio, retorno, etc, pois tem algo de errado.");
                }

                return result;
            }
        }
        #endregion

        private string _PastaXmlEnvio;
        private string _PastaXmlRetorno;
        private string _PastaXmlEnviado;
        private string _PastaXmlErro;
        private string _PastaBackup;
        private string _PastaXmlEmLote;
        private string _PastaValidar;
        private string _PastaDanfeMon;
        private string _PastaDownloadNFeDest;
        private string _PastaExeUniDanfe;
        private string _PastaConfigUniDanfe;

        /// <summary>
        /// Pasta onde deve ser gravado os XML´s a serem enviados
        /// </summary>
        public string PastaXmlEnvio
        {
            get => _PastaXmlEnvio;
            set => _PastaXmlEnvio = CorrigePasta(value);
        }

        /// <summary>
        /// Pasta onde será gravado os XML´s de retorno para o ERP
        /// </summary>
        public string PastaXmlRetorno
        {
            get => _PastaXmlRetorno;
            set => _PastaXmlRetorno = CorrigePasta(value);
        }

        /// <summary>
        /// Pasta onde será gravado os XML´s enviados
        /// </summary>
        public string PastaXmlEnviado
        {
            get => _PastaXmlEnviado;
            set => _PastaXmlEnviado = CorrigePasta(value);
        }

        /// <summary>
        /// Pasta onde será gravado os XML´s que apresentaram algum tipo de erro em sua estrutura
        /// </summary>
        public string PastaXmlErro
        {
            get => _PastaXmlErro;
            set => _PastaXmlErro = CorrigePasta(value);
        }

        /// <summary>
        /// Pasta onde será gravado como forma de backup os XML´s enviados
        /// </summary>
        public string PastaBackup
        {
            get => _PastaBackup;
            set => _PastaBackup = CorrigePasta(value);
        }

        /// <summary>
        /// Pasta onde deve ser gravado os XML´s de notas fiscais a serem enviadas em lote
        /// </summary>
        [NFe.Components.AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public string PastaXmlEmLote
        {
            get => _PastaXmlEmLote;
            set => _PastaXmlEmLote = CorrigePasta(value);
        }

        /// <summary>
        /// Pasta onde é gravado os XML´s da NFE somente para validação
        /// </summary>
        public string PastaValidar
        {
            get => _PastaValidar;
            set => _PastaValidar = CorrigePasta(value);
        }

        /// <summary>
        /// Pasta para onde será gravado os XML´s de NFe para o DANFEMon fazer a impressão do DANFe
        /// </summary>
        [NFe.Components.AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public string PastaDanfeMon
        {
            get => _PastaDanfeMon;
            set => _PastaDanfeMon = CorrigePasta(value);
        }
        /// <summary>
        /// Pasta para onde será gravado os XML´s de download das NFe de destinatarios
        /// </summary>
        [NFe.Components.AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public string PastaDownloadNFeDest
        {
            get => _PastaDownloadNFeDest;
            set => _PastaDownloadNFeDest = CorrigePasta(value);
        }

        public string PastaContingencia => CorrigePasta(Path.Combine(PastaXmlEnvio, "Contingencia"));

        public string PastaValidado => CorrigePasta(Path.Combine(PastaValidar, "Validado"));

        public List<string> ObterPastasMonitoradas(bool incluirContingenciaAusente = false)
        {
            var pastas = new List<string> { PastaXmlEnvio };
            if (Servico != TipoAplicativo.Nfse && !string.IsNullOrEmpty(PastaXmlEmLote))
            {
                pastas.Add(PastaXmlEmLote);
            }

            pastas.Add(PastaValidar);
            if (!string.IsNullOrWhiteSpace(PastaXmlEnvio))
            {
                var contingencia = PastaContingencia;
                if (incluirContingenciaAusente || Directory.Exists(contingencia))
                {
                    pastas.Add(contingencia);
                }
            }

            return pastas;
        }

        #endregion

        #region Propriedades diversas
        /// <summary>
        /// CNPJ da Empresa
        /// </summary>
        public string CNPJ { get; set; }
        /// <summary>
        /// Nome da Empresa
        /// </summary>
        public string Nome { get; set; }
        /// <summary>
        /// Código da unidade Federativa da Empresa
        /// </summary>
        public int UnidadeFederativaCodigo { get; set; }
        /// <summary>
        /// Ambiente a ser utilizado para a emissão da nota fiscal eletrônica
        /// </summary>
        public int AmbienteCodigo { get; set; }
        /// <summary>
        /// Tipo de emissão a ser utilizado para a emissão da nota fiscal eletrônica
        /// </summary>
        public int tpEmis { get; set; }
        /// <summary>
        /// UsaCertificado
        /// Define se a empresa necessita de um certificado digital para assinatura/transmissao
        /// </summary>
        private bool _UsaCertificado;
        public bool UsaCertificado
        {
            get => _UsaCertificado;
            set
            {
                if (_UsaCertificado != value)
                {
                    _UsaCertificado = value;
                    InvalidarEstadoPinCertificado();
                }
            }
        }
        /// <summary>
        /// Define a utilização do certficado instalado no windows ou através de arquivo
        /// </summary>
        private bool _CertificadoInstalado;
        public bool CertificadoInstalado
        {
            get => _CertificadoInstalado;
            set
            {
                if (_CertificadoInstalado != value)
                {
                    _CertificadoInstalado = value;
                    InvalidarEstadoPinCertificado();
                }
            }
        }
        /// <summary>
        /// Quando utilizar o certificado através de arquivo será necessário informar o local de armazenamento do certificado digital
        /// </summary>
        public string CertificadoArquivo { get; set; }
        /// <summary>
        /// Quando utilizar o certificado através de arquivo será necessário informar a senha do certificado
        /// </summary>
        public string CertificadoSenha { get; set; }
        /// <summary>
        /// Utilizado para certificados A3
        /// </summary>
        private string _CertificadoPIN;
        public string CertificadoPIN
        {
            get => _CertificadoPIN;
            set
            {
                if (!string.Equals(_CertificadoPIN, value, StringComparison.Ordinal))
                {
                    _CertificadoPIN = value;
                    InvalidarEstadoPinCertificado();
                }
            }
        }
        /// <summary>
        /// Utiliza
        /// </summary>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool CertificadoPINCarregado = false;
        /// <summary>
        /// Certificado digital - Subject
        /// </summary>
        public string Certificado { get; set; }
        /// <summary>
        /// Certificado digital - ThumbPrint
        /// </summary>
        private string _CertificadoDigitalThumbPrint;
        public string CertificadoDigitalThumbPrint
        {
            get => _CertificadoDigitalThumbPrint;
            set
            {
                if (!string.Equals(_CertificadoDigitalThumbPrint, value, StringComparison.OrdinalIgnoreCase))
                {
                    _CertificadoDigitalThumbPrint = value;
                    InvalidarEstadoPinCertificado();
                }
            }
        }
        private X509Certificate2 _X509Certificado;

        /// <summary>       
        /// Certificado digital
        /// </summary>
        [System.Xml.Serialization.XmlIgnore()]
        [AttributeTipoAplicacao(TipoAplicativo.Nulo)]
        public X509Certificate2 X509Certificado
        {
            get => _X509Certificado;
            set
            {
                if (!ReferenceEquals(_X509Certificado, value))
                {
                    _X509Certificado = value;
                    InvalidarEstadoPinCertificado();
                }
            }
        }

        public void InvalidarEstadoPinCertificado()
        {
            GerenciadorPinCertificadoA3.Invalidar(this);
        }

        public ResultadoCarregamentoPinA3 CarregarPinCertificadoA3(bool tentativaExplicita)
        {
            return GerenciadorPinCertificadoA3.Carregar(this, tentativaExplicita);
        }

        public bool DeveSerializarOperacaoA3()
        {
            return GerenciadorPinCertificadoA3.DeveSerializar(this);
        }
        /// <summary>
        /// Gravar o retorno da NFe também em TXT
        /// </summary>
        [AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public bool GravarRetornoTXTNFe { get; set; }
        /// <summary>
        /// dias em que se deve manter os arquivos nas pastas retorno e temporario
        /// <para>coloque 0 para infinito</para>
        /// </summary>
        /// <by>http://desenvolvedores.net/marcelo</by>
        public int DiasLimpeza { get; set; }
        /// <summary>
        /// Tempo para execução da consulta do recibo após o envio do lote
        /// </summary>
        public int TempoConsulta { get; set; }
        /// <summary>
        /// Intervalo de tempo (em segundos) entre o envio de cada arquivo de NFSe
        /// </summary>
        public int TempoEnvioNFSe { get; set; }
        /// <summary>
        /// Data e hora que a última NFSe foi enviada
        /// </summary>
        public DateTime DataHoraUltimoEnvioNFSe
        {
            get
            {
                lock (configuracaoLock)
                {
                    return dataHoraUltimoEnvioNFSe;
                }
            }
            set
            {
                lock (configuracaoLock)
                {
                    dataHoraUltimoEnvioNFSe = value;
                }
            }
        }
        /// <summary>
        /// Versão do QrCode da NFCe
        /// 2 = Versão atual 
        /// 3 = Versão nova (default)
        /// </summary>
        public int VersaoQRCodeNFCe { get; set; }
        /// <summary>
        /// Usuário de acesso ao webservice (Utilizado pelo UniNFS-e para algumas prefeituras)
        /// </summary>
        public string UsuarioWS { get; set; }
        /// <summary>
        /// Senha de acesso ao webservice (Utilizado pelo UniNFS-e para algumas prefeituras)
        /// </summary>
        public string SenhaWS { get; set; }
        /// <summary>
        /// Serviço que está sendo monitorado na configuração da empresa
        /// </summary>
        public TipoAplicativo Servico { get; set; }
        /// <summary>
        /// Se verdadediro valida o DigestValue da NFe/NFCe/MDFe/CTe que estão na pasta em processamento com o DigestValeu do pedido de situação
        /// </summary>
        public bool CompararDigestValueDFeRetornadoSEFAZ { get; set; }
        /// <summary>
        /// Pode ser: CPF, CEI, CAEPF ou CNPJ
        /// </summary>
        public string Documento { get; set; }
        /// <summary>
        /// Esta propriedade se true, vai processar um arquivo de cada vez.
        /// </summary>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool CriarFilaProcesamento { get; set; }

        /// <summary>
        /// Se verdadeiro, só irá salvar o xml de distribuição na pasta de autorizados
        /// </summary>
        public bool SalvarSomenteXMLDistribuicao { get; set; }
        /// <summary>
        /// Se verdadeiro, ativa a preparação do TLS antes do envio do XML
        /// </summary>
        public bool AtivarPreparacaoTLSAntesEnvioXML { get; set; }

        /// <summary>
        /// Identificação do integrador utilizada nos serviços eFrete do CIOT.
        /// </summary>
        [AttributeTipoAplicacao(TipoAplicativo.CIOT)]
        [AttributeTipoAplicacao(TipoAplicativo.Todos)]
        public string EFreteIntegrador { get; set; }

        /// <summary>
        /// Token utilizado para autenticação nos serviços eFrete do CIOT.
        /// </summary>
        [AttributeTipoAplicacao(TipoAplicativo.CIOT)]
        [AttributeTipoAplicacao(TipoAplicativo.Todos)]
        public string EFreteToken { get; set; }

        /// <summary>
        /// Usuário utilizado para autenticação nos serviços eFrete do CIOT.
        /// </summary>
        [AttributeTipoAplicacao(TipoAplicativo.CIOT)]
        [AttributeTipoAplicacao(TipoAplicativo.Todos)]
        public string EFreteUsuario { get; set; }

        /// <summary>
        /// Senha utilizada para autenticação nos serviços eFrete do CIOT.
        /// </summary>
        [AttributeTipoAplicacao(TipoAplicativo.CIOT)]
        [AttributeTipoAplicacao(TipoAplicativo.Todos)]
        public string EFreteSenha { get; set; }

        /// <summary>
        /// Valida a combinação de dados utilizada para autenticação na eFrete.
        /// </summary>
        public void ValidarConfiguracaoEFrete()
        {
            if (Servico != TipoAplicativo.CIOT && Servico != TipoAplicativo.Todos)
            {
                return;
            }

            var informouIntegrador = !string.IsNullOrWhiteSpace(EFreteIntegrador);
            var informouToken = !string.IsNullOrWhiteSpace(EFreteToken);
            var informouUsuario = !string.IsNullOrWhiteSpace(EFreteUsuario);
            var informouSenha = !string.IsNullOrWhiteSpace(EFreteSenha);

            if (informouUsuario != informouSenha)
            {
                throw new Exception("Para autenticação eFrete por credenciais, informe o usuário e a senha.");
            }

            if ((informouToken || informouUsuario) && !informouIntegrador)
            {
                throw new Exception("Para utilizar a autenticação eFrete, informe o Integrador.");
            }
        }

        internal void CriptografarConfiguracaoEFrete()
        {
            EFreteIntegrador = Criptografia.criptografaSenha(EFreteIntegrador);
            EFreteToken = Criptografia.criptografaSenha(EFreteToken);
            EFreteUsuario = Criptografia.criptografaSenha(EFreteUsuario);
            EFreteSenha = Criptografia.criptografaSenha(EFreteSenha);
        }

        internal void DescriptografarConfiguracaoEFrete()
        {
            EFreteIntegrador = Criptografia.descriptografaSenha(EFreteIntegrador);
            EFreteToken = Criptografia.descriptografaSenha(EFreteToken);
            EFreteUsuario = Criptografia.descriptografaSenha(EFreteUsuario);
            EFreteSenha = Criptografia.descriptografaSenha(EFreteSenha);
        }
        /// <summary>
        /// Inscrição Estadual informada no cadastro da empresa
        /// </summary>
        public string InscricaoEstadual { get; set; }

        /// <summary>
        /// Alterna entre os serviços de RecepcionarLoteRps(Síncrono/Assíncrono) para municípios de padrão THEMA.
        /// </summary>
        public bool RpsSincAssincTHEMA { get; set; }

        /// <summary>
        /// Habilita ou desabilita a gravação de avisos na pasta retorno
        /// </summary>
        public bool GravarWarnings { get; set; }

        #endregion

        #region Propriedades da parte das configurações por empresa

        [System.Xml.Serialization.XmlIgnoreAttribute()]
        private readonly List<Thread> threads;

        /// <summary>
        /// Nome da pasta onde é gravado as configurações e informações da Empresa
        /// </summary>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string PastaEmpresa => Propriedade.PastaExecutavel + "\\" + CNPJ +
                    (Servico == TipoAplicativo.Nfe ||
                     Servico == TipoAplicativo.Todos ? "" : "\\" + Servico.ToString().ToLower());
        /// <summary>
        /// Nome do arquivo XML das configurações da empresa
        /// </summary>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string NomeArquivoConfig => Path.Combine(PastaEmpresa, Propriedade.NomeArqConfig);

        public bool CriaPastasAutomaticamente { get; set; }

        [AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public bool GravarEventosNaPastaEnviadosNFe { get; set; }

        [AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public bool GravarEventosCancelamentoNaPastaEnviadosNFe { get; set; }

        [AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public bool GravarEventosDeTerceiros { get; set; }

        [AttributeTipoAplicacao(TipoAplicativo.Nfe | TipoAplicativo.Todos)]
        public bool ArqNSU { get; set; }

        #endregion

        #region Propriedades para controle da impressão do DANFE
        /// <summary>
        /// Pasta do executável do UniDanfe
        /// </summary>
        [NFe.Components.AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public string PastaExeUniDanfe
        {
            get => _PastaExeUniDanfe;
            set => _PastaExeUniDanfe = CorrigePasta(value);
        }

        /// <summary>
        /// Pasta do arquivo de configurações do UniDanfe (Tem que ser sem o \dados)
        /// </summary>
        [NFe.Components.AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public string PastaConfigUniDanfe
        {
            get => _PastaConfigUniDanfe;
            set => _PastaConfigUniDanfe = CorrigePasta(value);
        }

        /// <summary>
        /// Nome da configuracao da empresa no UniDANFE
        /// </summary>
        [NFe.Components.AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public string ConfiguracaoDanfe { get; set; }
        /// <summary>
        /// Nome da configuracao da empresa no UniDANFE de CCe
        /// </summary>
        [NFe.Components.AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public string ConfiguracaoCCe { get; set; }
        /// <summary>
        /// Copiar o XML da NFe (-nfe.xml) para a pasta do danfemon? 
        /// </summary>
        [NFe.Components.AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public bool XMLDanfeMonNFe { get; set; }
        /// <summary>
        /// Copiar o XML de Distribuição da NFe (-procNfe.xml) para a pasta do danfemon?
        /// </summary>
        [NFe.Components.AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public bool XMLDanfeMonProcNFe { get; set; }
        /// <summary>
        /// Copiar o XML de denegacao da NFe (-procNfe.xml) para a pasta do danfemon?
        /// </summary>
        [NFe.Components.AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public bool XMLDanfeMonDenegadaNFe { get; set; }
        [NFe.Components.AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public string EmailDanfe { get; set; }
        [NFe.Components.AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public bool AdicionaEmailDanfe { get; set; }
        /// <summary>
        /// Codigo de identificacao do CSC
        /// </summary>
        [NFe.Components.AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public string IdentificadorCSC { get; set; }
        /// <summary>
        /// Codigo CSC/Token
        /// </summary>
        [NFe.Components.AttributeTipoAplicacao(TipoAplicativo.Nfe)]
        public string TokenCSC { get; set; }

        #endregion

        #region Propriedade para controle do nome da pasta a serem salvos os XML´s enviados
        private DiretorioSalvarComo mDiretorioSalvarComo = "";
        /// <summary>
        /// Define como devem ser salvos os diretórios dentro do Uninfe.
        /// <para>por enqto apenas usa a data e os valores possíveis para definir são:</para>
        /// <para>    A para ANO</para>
        /// <para>    M para MES</para>
        /// <para>    D para DIA</para>
        /// <para>    pode se passar como desejar</para>
        /// <para>    Ex:</para>
        /// <para>        AMD   para criar a pasta como ..\Enviados\Autorizados\ANOMESDIA\nfe.xml</para>
        /// <para>        AM    para criar a pasta como ..\Enviados\Autorizados\ANOMES\nfe.xml</para>
        /// <para>        AD    para criar a pasta como ..\Enviados\Autorizados\ANODIA\nfe.xml</para>
        /// <para>        A\M\D para criar a pasta como ..\Enviados\Autorizados\ANO\MES\DIA\nfe.xml</para>
        /// <para>        podem ser criadas outras combinações, ficando a critério do usuário</para>
        /// </summary>
        /// <by>http://desenvolvedores.net/marcelo</by>
        [NFe.Components.AttributeTipoAplicacao(TipoAplicativo.Nulo)]
        public string diretorioSalvarComo
        {
            get => DiretorioSalvarComo.ToString();
            set => DiretorioSalvarComo = value;
        }

        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public DiretorioSalvarComo DiretorioSalvarComo
        {
            get
            {
                if (string.IsNullOrEmpty(mDiretorioSalvarComo))
                {
                    mDiretorioSalvarComo = "AM";//padrão
                }

                return mDiretorioSalvarComo;
            }
            set => mDiretorioSalvarComo = value;
        }
        #endregion

        #region Propriedades para controle de FTP (posicionado aqui só para quando for gravar as informacoes a tag FTP seja a ultima da lista)
        public string FTPPastaAutorizados { get; set; }
        public string FTPPastaRetornos { get; set; }
        public string FTPNomeDoServidor { get; set; }
        public string FTPNomeDoUsuario { get; set; }
        public string FTPSenha { get; set; }
        public int FTPPorta { get; set; }
        public bool FTPAtivo { get; set; }
        public bool FTPPassivo { get; set; }
        public bool FTPGravaXMLPastaUnica { get; set; }
        public bool FTPIsAlive => FTPAtivo &&
            !string.IsNullOrEmpty(FTPNomeDoServidor) &&
            !string.IsNullOrEmpty(FTPNomeDoUsuario) &&
            !string.IsNullOrEmpty(FTPSenha);
        #endregion

        /// <summary>
        /// Código da aplicação que está cadastrada para acessar os serviços REST do município de Florianópolis-SC
        /// </summary>
        [AttributeTipoAplicacao(TipoAplicativo.Nfse)]
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string ClientID { get; set; }

        /// <summary>
        /// Código secreto da aplicação que está cadastrada para acessar os serviços REST do município de Florianópolis-SC
        /// </summary>
        [AttributeTipoAplicacao(TipoAplicativo.Nfse)]
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string ClientSecret { get; set; }

        /// <summary>
        /// Token utilizado pela para acessar os serviços REST do município de Florianópolis-SC
        /// </summary>
        [AttributeTipoAplicacao(TipoAplicativo.Nfse)]
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string TokenNFse { get; set; }

        /// <summary>
        /// Data e hora em que o token de acesso da nfse irá exiprar
        /// </summary>
        [AttributeTipoAplicacao(TipoAplicativo.Nfse)]
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public DateTime TokenNFSeExpire { get; set; }

        /// <summary>
        /// CNPJ do responsável técnico
        /// </summary>
        public string RespTecCNPJ { get; set; }

        /// <summary>
        /// Nome do contato do responsável técnico
        /// </summary>
        public string RespTecXContato { get; set; }

        /// <summary>
        /// E-mail do responsável técnico
        /// </summary>
        public string RespTecEmail { get; set; }

        /// <summary>
        /// Telefone do responsável técnico
        /// </summary>
        public string RespTecTelefone { get; set; }

        /// <summary>
        /// Identificador do CSRT do responsável técnico
        /// </summary>
        public string RespTecIdCSRT { get; set; }

        /// <summary>
        /// Número do CSRT do responsável técnico
        /// </summary>
        public string RespTecCSRT { get; set; }

        #region Propriedades EBank / uMessenger

        /// <summary>
        /// EBank - AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// EBank - Secret
        /// </summary>
        public string Secret { get; set; }

        /// <summary>
        /// uMessenger AppID
        /// </summary>
        public string AppID_UMessenger { get; set; }

        /// <summary>
        /// uMessenger Secret
        /// </summary>
        public string Secret_UMessenger { get; set; }

        /// <summary>
        /// uMessenger - Enviar os erros do UniNfe
        /// </summary>
        public bool ErrosUniNFe { get; set; }

        /// <summary>
        /// uMessenger - Utilizar os mesmos dados (Ebank e uMessenger)
        /// </summary>
        public bool MesmosDadosEb_Mb { get; set; }

        /// <summary>
        /// uMessenger - Avisar documentos denegados
        /// </summary>
        public bool DocumentosDenegados { get; set; }

        /// <summary>
        /// uMessenger - Avisar documentos rejeitados
        /// </summary>
        public bool DocumentosRejeitados { get; set; }

        /// <summary>
        /// uMessenger - Numero WhatsApp
        /// </summary>
        public string NumeroUMessenger { get; set; }


        #endregion Propriedades EBank uMessenger

        #region AACBS

        public bool AACBSHabilitado { get; set; }
        public string AACBSCnpjMatriz { get; set; }
        public string AACBSClientID { get; set; }

        [XmlIgnore]
        public int AACBSAmbiente { get; set; }

        // Mantém o elemento existente e permite carregar o cadastro fiscal mesmo com um ambiente AACBS ilegível.
        [XmlElement(nameof(AACBSAmbiente))]
        public string AACBSAmbienteXml
        {
            get => XmlConvert.ToString(AACBSAmbiente);
            set => AACBSAmbiente = int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var ambiente)
                ? ambiente : 0;
        }

        [XmlIgnore]
        public string AACBSClientSecret { get; set; }

        public string AACBSClientSecretProtegido { get; set; }

        public string AACBSIdentidadeTentativas { get; set; }

        [XmlIgnore]
        public bool AACBSClientSecretInvalido =>
            !string.IsNullOrEmpty(AACBSClientSecretProtegido) && string.IsNullOrEmpty(AACBSClientSecret);

        #endregion AACBS

        #endregion

        /// <summary>
        /// Empresa
        /// danasa 20-9-2010
        /// </summary>
        public Empresa()
        {
            LimparPropriedades(this);

            threads = new List<Thread>();
        }

        public bool ConfiguracaoAACBSDiferente(Empresa anterior)
        {
            anterior = anterior ?? new Empresa();
            return AACBSHabilitado != anterior.AACBSHabilitado ||
                AACBSAmbiente != anterior.AACBSAmbiente ||
                !TextoAACBSIgual(AACBSCnpjMatriz, anterior.AACBSCnpjMatriz) ||
                !TextoAACBSIgual(AACBSClientID, anterior.AACBSClientID) ||
                !TextoAACBSIgual(AACBSClientSecret, anterior.AACBSClientSecret) ||
                !TextoAACBSIgual(AACBSClientSecretProtegido, anterior.AACBSClientSecretProtegido);
        }

        internal Empresa CapturarConfiguracaoAACBS()
        {
            lock (configuracaoLock)
            {
                return (Empresa)MemberwiseClone();
            }
        }

        internal void CopiarConfiguracaoAACBSPara(Empresa destino)
        {
            lock (configuracaoLock)
            {
                destino.AACBSHabilitado = AACBSHabilitado;
                destino.AACBSCnpjMatriz = AACBSCnpjMatriz;
                destino.AACBSClientID = AACBSClientID;
                destino.AACBSClientSecret = AACBSClientSecret;
                destino.AACBSClientSecretProtegido = AACBSClientSecretProtegido;
                destino.AACBSAmbiente = AACBSAmbiente;
            }
        }

        internal static bool EhPastaOuTempAACBS(string diretorio, string pasta) =>
            !string.IsNullOrWhiteSpace(pasta) &&
            (ConfiguracaoApp.CaminhosIguais(diretorio, pasta) ||
             ConfiguracaoApp.CaminhosIguais(diretorio, Path.Combine(pasta, "Temp")));

        internal bool EhPastaReservadaParaOutroServicoAACBS(string diretorio) =>
            EhPastaOuTempAACBS(diretorio, PastaValidar) || EhPastaOuTempAACBS(diretorio, PastaXmlEmLote) ||
            (!string.IsNullOrWhiteSpace(PastaXmlEnvio) && EhPastaOuTempAACBS(diretorio, PastaContingencia));

        internal bool EnvioAACBSConflitaComPastaReservada(Empresa outra) =>
            !string.IsNullOrWhiteSpace(PastaXmlEnvio) &&
            (outra.EhPastaReservadaParaOutroServicoAACBS(PastaXmlEnvio) ||
             outra.EhPastaReservadaParaOutroServicoAACBS(Path.Combine(PastaXmlEnvio, "Temp")));

        internal string ObterIdentidadeTentativasAACBS()
        {
            // Cadastros anteriores à identidade persistida localizam os registros pela chave original.
            return string.IsNullOrEmpty(AACBSIdentidadeTentativas)
                ? CNPJ + "|" + (int)Servico
                : AACBSIdentidadeTentativas;
        }

        private static bool TextoAACBSIgual(string valor, string anterior)
        {
            return string.Equals(valor ?? string.Empty, anterior ?? string.Empty, StringComparison.Ordinal);
        }

        internal static bool TentarObterAmbienteAACBS(int ambiente, out TipoAmbiente tipoAmbiente)
        {
            switch (ambiente)
            {
                case (int)TipoAmbiente.Producao:
                    tipoAmbiente = TipoAmbiente.Producao;
                    return true;
                case (int)TipoAmbiente.Homologacao:
                    tipoAmbiente = TipoAmbiente.Homologacao;
                    return true;
                default:
                    tipoAmbiente = default(TipoAmbiente);
                    return false;
            }
        }

        public string ObterErroConfiguracaoAACBS() => ObterErroConfiguracaoAACBS(out _);

        private string ObterErroConfiguracaoAACBS(out TipoAmbiente ambiente)
        {
            var ambienteValido = TentarObterAmbienteAACBS(AACBSAmbiente, out ambiente);
            if (!AACBSHabilitado)
            {
                return "A integração AACBS está desabilitada para esta empresa.";
            }

            if (!ambienteValido)
            {
                return "Selecione Produção ou Produção Restrita (Piloto) na aba AACBS.";
            }

            if (AACBSCnpjMatriz == null || AACBSCnpjMatriz.Length != 14 ||
                !AACBSCnpjMatriz.All(digito => digito >= '0' && digito <= '9') ||
                !NFe.Components.CNPJ.Validate(AACBSCnpjMatriz))
            {
                return "Informe um CNPJ da matriz válido com 14 dígitos nas configurações AACBS.";
            }

            if (AACBSClientSecretInvalido)
            {
                return "Não foi possível ler o ClientSecret protegido da integração AACBS. Informe o segredo novamente na aba AACBS.";
            }

            if (string.IsNullOrWhiteSpace(AACBSClientID) || string.IsNullOrWhiteSpace(AACBSClientSecret))
            {
                return "Informe o ClientID e o ClientSecret nas configurações AACBS.";
            }

            return null;
        }

        public Configuracao CriarConfiguracaoAACBS(out string cnpjBase)
        {
            lock (configuracaoLock)
            {
                var erro = ObterErroConfiguracaoAACBS(out var ambiente);
                if (erro != null)
                {
                    throw new InvalidOperationException(erro);
                }

                if (Empresas.Configuracoes.ToArray().Any(outra => outra != null &&
                    (outra.CNPJ != CNPJ || outra.Servico != Servico) && Empresas.MesmoArquivoConfiguracao(this, outra)))
                {
                    throw new InvalidOperationException("O arquivo de configuração é compartilhado por mais de uma empresa. Regularize os cadastros para usar o AACBS.");
                }

                cnpjBase = AACBSCnpjMatriz.Substring(0, 8);
                var configuracao = new Configuracao
                {
                    TipoDFe = TipoDFe.AACBS,
                    TipoAmbiente = ambiente,
                    ClientID = AACBSClientID,
                    ClientSecret = AACBSClientSecret,
                    HasProxy = false
                };
                ConfiguracaoApp.AplicarConfiguracaoProxy(configuracao);
                return configuracao;
            }
        }

        private void DesprotegerCredencialAACBS()
        {
            if (ProtecaoCredencialAACBS.TryDesproteger(AACBSClientSecretProtegido, out var segredo))
            {
                AACBSClientSecret = segredo;
                AACBSClientSecretProtegido = null;
            }
        }

        #region BuscaConfiguracao()
        public string BuscaConfiguracao(ref int tipoerro)
        {
            tipoerro = 0;

            if (!Directory.Exists(PastaEmpresa))
            {
                Directory.CreateDirectory(PastaEmpresa);
            }

            LimparPropriedades(this);

            if (File.Exists(NomeArquivoConfig))
            {
                var etapaConfiguracao = "Ler arquivo de configuração";
                try
                {
                    var objObjectXMLSerializer = new ObjectXMLSerializer();
                    ///
                    /// verifica se precisa de conversao para que a Deserializacao funcione
                    var temp = File.ReadAllText(NomeArquivoConfig, Encoding.UTF8);

                    if (temp.Contains("<nfe_configuracoes>") || temp.Contains("<CertificadoDigital>"))
                    {
                        File.WriteAllText(NomeArquivoConfig + ".old", temp);

                        //this.BuscaConfiguracao(this);
                        //objObjectXMLSerializer.Save(this, this.NomeArquivoConfig);

                        temp = temp.Replace("<nfe_configuracoes>", "<Empresa xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">");
                        temp = temp.Replace("</nfe_configuracoes>", "</Empresa>");
                        temp = temp.Replace(">False<", ">false<").Replace(">True<", ">true<");
                        if (!temp.Contains("<diretorioSalvarComo>"))
                        {
                            temp = temp.Replace("<DiretorioSalvarComo>", "<diretorioSalvarComo>").Replace("</DiretorioSalvarComo>", "</diretorioSalvarComo>");
                        }
                        temp = temp.Replace("<CertificadoDigital>", "<Certificado>").Replace("</CertificadoDigital>", "</Certificado>");
                        File.WriteAllText(NomeArquivoConfig, temp);
                    }
                    var t = new Empresa();
                    etapaConfiguracao = "Desserializar configuração";
                    t = (Empresa)objObjectXMLSerializer.Load(typeof(Empresa), NomeArquivoConfig);

                    if (!temp.Contains("<UsaCertificado>"))
                    {
                        t.UsaCertificado = true;
                    }

                    if (!temp.Contains("<FTPPassivo>"))
                    {
                        t.FTPPassivo = false;
                    }

                    etapaConfiguracao = "Desproteger credenciais da configuração";
                    if (t.UsaCertificado)
                    {
                        if (!t.CertificadoInstalado && !string.IsNullOrEmpty(t.CertificadoSenha))
                        {
                            t.CertificadoSenha = Criptografia.descriptografaSenha(t.CertificadoSenha);
                        }
                    }

                    string pin;
                    string mensagemPin;
                    if (ProtecaoPinCertificado.TryDesproteger(t.CertificadoPIN, out pin, out mensagemPin))
                    {
                        t.CertificadoPIN = pin;
                    }
                    else
                    {
                        t.CertificadoPIN = string.Empty;
                        Auxiliar.WriteLog(mensagemPin + " Empresa: " + t.CNPJ + ".", true, true);
                    }
                    t.FTPNomeDoServidor = Criptografia.descriptografaSenha(t.FTPNomeDoServidor);
                    t.FTPNomeDoUsuario = Criptografia.descriptografaSenha(t.FTPNomeDoUsuario);
                    t.FTPSenha = Criptografia.descriptografaSenha(t.FTPSenha);
                    t.Secret = Criptografia.descriptografaSenha(t.Secret);
                    t.AppID = Criptografia.descriptografaSenha(t.AppID);
                    t.Secret_UMessenger = Criptografia.descriptografaSenha(t.Secret_UMessenger);
                    t.AppID_UMessenger = Criptografia.descriptografaSenha(t.AppID_UMessenger);
                    t.DescriptografarConfiguracaoEFrete();
                    t.DesprotegerCredencialAACBS();
                    t.Nome = Nome;
                    t.CNPJ = CNPJ;
                    t.Servico = Servico;
                    if (t.Servico != TipoAplicativo.Nfse)
                    {
                        t.UsaCertificado = true;
                    }

                    etapaConfiguracao = "Aplicar configuração da empresa";
                    lock (configuracaoLock)
                    {
                        t.CopyObjectTo(this);
                    }
                    InvalidarEstadoPinCertificado();

                    if (t.UnidadeFederativaCodigo.Equals(4205407))
                    {
                        etapaConfiguracao = "Recuperar configuração NFSe Softplan";
                        var result = t.RecuperarConfiguracaoNFSeSoftplan(t.CNPJ);
                        ClientID = result.ClientID;
                        ClientSecret = result.ClientSecret;
                        TokenNFse = result.TokenNFse;
                        TokenNFSeExpire = result.TokenNFSeExpire;
                    }

                    etapaConfiguracao = "Criar pastas da empresa";
                    CriarPastasDaEmpresa();

                    etapaConfiguracao = "Carregar certificado digital";
                    X509Certificado = BuscaConfiguracaoCertificado();
                }
                catch (Exception ex)
                {
                    string mensagemErro = "Ocorreu um erro ao efetuar a leitura das configurações da empresa " +
                        CNPJ + "=" + Nome.Trim() + ". Por favor entre na tela de configurações desta empresa e reconfigure.\r\n\r\nErro: " + ex.Message;

                    Auxiliar.WriteLog($"{mensagemErro}\r\n\r\nNome arquivo de configuração com falha {NomeArquivoConfig}" +
                        $"\r\nEtapa: {etapaConfiguracao}; HRESULT: 0x{ex.HResult:X8}.\r\nExceção original: {ex}", false, true);

                    //Não vou mais fazer isso pois estava gerando problemas com Certificados A3 - Renan 18/06/2013
                    //empresa.Certificado = string.Empty;
                    //empresa.CertificadoThumbPrint = string.Empty;
                    tipoerro = 2;
                    return mensagemErro;
                }
                return null;
            }
            else
            {
                tipoerro = 1;
                return "Arquivo [" + NomeArquivoConfig + "] de configuração da empresa [" + CNPJ + "=" + Nome.Trim() + "] não encontrado";
            }
        }

        #endregion

        #region BuscaConfiguracaoCertificado
        public X509Certificate2 BuscaConfiguracaoCertificado()
        {
            X509Certificate2 x509Cert = null;

            if (UsaCertificado)
            {
                //Certificado instalado no windows
                if (CertificadoInstalado)
                {
                    using (var store = new X509Store("MY", StoreLocation.CurrentUser))
                    {
                        store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);
                        var collection = store.Certificates;
                        X509Certificate2Collection encontrados;
                        if (!string.IsNullOrEmpty(CertificadoDigitalThumbPrint))
                        {
                            encontrados = collection.Find(X509FindType.FindByThumbprint, CertificadoDigitalThumbPrint.Replace(" ", string.Empty), false);
                        }
                        else
                        {
                            encontrados = collection.Find(X509FindType.FindBySubjectDistinguishedName, Certificado, false);
                        }

                        var agora = DateTime.Now;
                        X509Certificate2 certificadoVencido = null;
                        for (var i = 0; i < encontrados.Count; i++)
                        {
                            var candidato = encontrados[i];
                            if (candidato.NotBefore <= agora && agora <= candidato.NotAfter &&
                                candidato.HasPrivateKey && PermiteAssinaturaDigital(candidato) &&
                                (x509Cert == null || candidato.NotAfter > x509Cert.NotAfter))
                            {
                                x509Cert = candidato;
                            }
                            else if (candidato.NotAfter < agora && candidato.HasPrivateKey &&
                                PermiteAssinaturaDigital(candidato) &&
                                (certificadoVencido == null || candidato.NotAfter > certificadoVencido.NotAfter))
                            {
                                certificadoVencido = candidato;
                            }
                        }

                        //O vencimento deve ser tratado no processamento para gerar o .err vinculado ao arquivo do ERP.
                        if (x509Cert == null)
                        {
                            x509Cert = certificadoVencido;
                        }
                    }
                }
                else //Certificado está sendo acessado direto do arquivo .PFX
                {
                    if (string.IsNullOrEmpty(CertificadoArquivo))
                    {
                        throw new Exception("Nome do arquivo referente ao certificado digital não foi informado nas configurações do UniNFe.");
                    }
                    else if (!string.IsNullOrEmpty(CertificadoArquivo) && !File.Exists(CertificadoArquivo))
                    {
                        throw new Exception(string.Format("Certificado digital \"{0}\" não encontrado.", CertificadoArquivo));
                    }

                    using (var fs = new FileStream(CertificadoArquivo, FileMode.Open, FileAccess.Read))
                    {
                        var buffer = new byte[fs.Length];
                        fs.Read(buffer, 0, buffer.Length);
                        x509Cert = new X509Certificate2(buffer, CertificadoSenha);
                    }

                    var agora = DateTime.Now;
                    //Permitir o carregamento vencido; CertVencido bloqueia o processamento com o retorno esperado pelo ERP.
                    if (x509Cert.NotBefore > agora || !x509Cert.HasPrivateKey || !PermiteAssinaturaDigital(x509Cert))
                    {
                        throw new Exception("O certificado informado não está válido ou não possui chave privada para assinatura digital.");
                    }
                }
            }

            return x509Cert;
        }

        private static bool PermiteAssinaturaDigital(X509Certificate2 certificado)
        {
            foreach (X509Extension extensao in certificado.Extensions)
            {
                var keyUsage = extensao as X509KeyUsageExtension;
                if (keyUsage != null)
                {
                    return (keyUsage.KeyUsages & X509KeyUsageFlags.DigitalSignature) == X509KeyUsageFlags.DigitalSignature;
                }
            }

            return true;
        }
        #endregion

        #region ChecaCaminhoDiretorio
        /// <summary>
        /// Método para checagem dos caminhos e sua existencia ou não no pc
        /// </summary>
        /// <param name="empresa">Empresa a ser validado os caminhos das pastas</param>
        public void ChecaCaminhoDiretorio()
        {
            FileStream arqXml = null;

            if (File.Exists(NomeArquivoConfig))
            {
                try
                {
                    arqXml = new FileStream(NomeArquivoConfig, FileMode.Open, FileAccess.Read, FileShare.Read); //Abrir um arquivo XML usando FileStrem
                    var xml = new XmlDocument();
                    xml.Load(arqXml);
                    var configList = xml.GetElementsByTagName("Empresa");
                    foreach (XmlNode configNode in configList)
                    {
                        var configElemento = (XmlElement)configNode;

                        Empresas.VerificaPasta(this, configElemento, NFeStrConstants.PastaXmlEnvio, "Pasta onde serão gravados os arquivos XML´s a serem enviados individualmente para os WebServices", true);
                        Empresas.VerificaPasta(this, configElemento, NFeStrConstants.PastaXmlRetorno, "Pasta onde serão gravados os arquivos XML´s de retorno dos WebServices", true);
                        Empresas.VerificaPasta(this, configElemento, NFeStrConstants.PastaXmlErro, "Pasta para arquivamento temporário dos XML´s que apresentaram erro na tentativa do envio", true);
                        Empresas.VerificaPasta(this, configElemento, NFeStrConstants.PastaValidar, "Pasta onde serão gravados os arquivos XML´s a serem somente validados", true);
                        if (Servico != TipoAplicativo.Nfse)
                        {
                            Empresas.VerificaPasta(this, configElemento, NFeStrConstants.PastaXmlEnviado, "Pasta onde serão gravados os arquivos XML´s enviados", true);
                            Empresas.VerificaPasta(this, configElemento, NFeStrConstants.PastaXmlEmLote, "Pasta onde serão gravados os arquivos XML´s de NF-e a serem enviadas em lote para os WebServices", false);
                            Empresas.VerificaPasta(this, configElemento, NFeStrConstants.PastaBackup, "Pasta para Backup dos XML´s enviados", false);
                            Empresas.VerificaPasta(this, configElemento, NFeStrConstants.PastaDownloadNFeDest, "Pasta onde serão gravados os arquivos XML´s de download de NFe de destinatários e eventos de terceiros", false);
                        }
                    }
                }
                catch
                {
                }
                finally
                {
                    if (arqXml != null)
                    {
                        arqXml.Close();
                    }
                }
            }
        }
        #endregion


        /// <summary>
        /// Corrige falha de barras das pastas configuradas
        /// Por algum motivo, em algum sistema operacional, pode ser o ERP que esteja passando errado
        /// está ficando, nas pastas, com a barra caída para a direita e não a invertida, temos que corrigir para
        /// evitar erros.
        /// </summary>
        /// <param name="pasta">Pasta</param>
        /// <returns>Conteúdo da pasta já corrigida</returns>
        private string CorrigePasta(string pasta)
        {
            var retorna = pasta;

            if (pasta.Contains("/"))
            {
                retorna = pasta.Replace("/", "\\");
            }

            return retorna;
        }

        #region CriarSubPastaEnviado()
        /// <summary>
        /// Criar as subpastas (Autorizados/Denegados/EmProcessamento) dentro da pasta dos XML´s enviados para a empresa passada por parâmetro
        /// </summary>
        /// <param name="indexEmpresa">Index da Empresa a ser pesquisado na coleção de configurações das empresas cadastradas</param>
        /// <remarks>
        /// Autor: Wandrey Mundin Ferreira
        /// Date: 20/04/2010
        /// </remarks>
        public void CriarSubPastaEnviado()
        {
            if (!string.IsNullOrEmpty(PastaXmlEnviado))
            {
                //Criar a Pasta Autorizado
                if (!Directory.Exists(PastaXmlEnviado + "\\" + PastaEnviados.Autorizados.ToString()))
                {
                    Directory.CreateDirectory(PastaXmlEnviado + "\\" + PastaEnviados.Autorizados.ToString());
                }

                if (Servico != TipoAplicativo.Nfse)
                {
                    //Criar a pasta EmProcessamento
                    if (!Directory.Exists(PastaXmlEnviado + "\\" + PastaEnviados.EmProcessamento.ToString()))
                    {
                        Directory.CreateDirectory(PastaXmlEnviado + "\\" + PastaEnviados.EmProcessamento.ToString());
                    }

                    //Criar a Pasta Denegado
                    if (!Directory.Exists(PastaXmlEnviado + "\\" + PastaEnviados.Denegados.ToString()))
                    {
                        Directory.CreateDirectory(PastaXmlEnviado + "\\" + PastaEnviados.Denegados.ToString());
                    }

                    //Criar a Pasta Originais
                    if (!Directory.Exists(PastaXmlEnviado + "\\" + PastaEnviados.Originais.ToString()))
                    {
                        Directory.CreateDirectory(PastaXmlEnviado + "\\" + PastaEnviados.Originais.ToString());
                    }
                }
            }
        }
        #endregion

        #region CriarPastasDaEmpresa
        public void CriarPastasDaEmpresa()
        {
            if (!Directory.Exists(PastaEmpresa))
            {
                Directory.CreateDirectory(PastaEmpresa);
            }

            //Criar pasta de envio
            if (!string.IsNullOrEmpty(PastaXmlEnvio))
            {
                if (!Directory.Exists(PastaXmlEnvio))
                {
                    Directory.CreateDirectory(PastaXmlEnvio);
                }

                //Criar a pasta Temp dentro da pasta de envio. Wandrey 03/08/2011
                if (!Directory.Exists(PastaXmlEnvio.Trim() + "\\Temp"))
                {
                    Directory.CreateDirectory(PastaXmlEnvio.Trim() + "\\Temp");
                }

                if (!Directory.Exists(PastaContingencia) && Servico != TipoAplicativo.Nfse)
                {
                    Directory.CreateDirectory(PastaContingencia);
                }
            }

            if (Servico != TipoAplicativo.Nfse)
            {
                if (!string.IsNullOrEmpty(PastaXmlEnvio))
                {
                    //Criar subpasta Assinado na pasta de envio individual de nfe
                    if (!Directory.Exists(PastaXmlEnvio + Propriedade.NomePastaXMLAssinado))
                    {
                        System.IO.Directory.CreateDirectory(PastaXmlEnvio + Propriedade.NomePastaXMLAssinado);
                    }
                }

                //Criar pasta de Envio em Lote
                if (!string.IsNullOrEmpty(PastaXmlEmLote))
                {
                    if (!Directory.Exists(PastaXmlEmLote))
                    {
                        Directory.CreateDirectory(PastaXmlEmLote);
                    }

                    //Criar a pasta Temp dentro da pasta de envio em lote. Wandrey 05/10/2011
                    if (!Directory.Exists(PastaXmlEmLote.Trim() + "\\Temp"))
                    {
                        Directory.CreateDirectory(PastaXmlEmLote.Trim() + "\\Temp");
                    }
                    if (!Directory.Exists(PastaXmlEmLote + Propriedade.NomePastaXMLAssinado))
                    {
                        System.IO.Directory.CreateDirectory(PastaXmlEmLote + Propriedade.NomePastaXMLAssinado);
                    }
                }

                //Criar pasta Enviado
                if (!string.IsNullOrEmpty(PastaXmlEnviado))
                {
                    if (!Directory.Exists(PastaXmlEnviado))
                    {
                        Directory.CreateDirectory(PastaXmlEnviado);
                    }
                }
                //Criar pasta de Backup
                if (!string.IsNullOrEmpty(PastaBackup))
                {
                    if (!Directory.Exists(PastaBackup))
                    {
                        Directory.CreateDirectory(PastaBackup);
                    }
                }

                //Criar pasta para monitoramento do DANFEMon e impressão do DANFE
                if (!string.IsNullOrEmpty(PastaDanfeMon))
                {
                    if (!Directory.Exists(PastaDanfeMon))
                    {
                        System.IO.Directory.CreateDirectory(PastaDanfeMon);
                    }
                }

                //Criar pasta para gravar as nfe de destinatarios
                if (!string.IsNullOrEmpty(PastaDownloadNFeDest))
                {
                    if (!Directory.Exists(PastaDownloadNFeDest))
                    {
                        System.IO.Directory.CreateDirectory(PastaDownloadNFeDest);
                    }
                }
            }

            //Criar pasta de Retorno
            if (!string.IsNullOrEmpty(PastaXmlRetorno))
            {
                if (!Directory.Exists(PastaXmlRetorno))
                {
                    Directory.CreateDirectory(PastaXmlRetorno);
                }
            }

            //Criar pasta de XML´s com erro
            if (!string.IsNullOrEmpty(PastaXmlErro))
            {
                if (!Directory.Exists(PastaXmlErro))
                {
                    Directory.CreateDirectory(PastaXmlErro);
                }
            }

            //Criar pasta para somente validação de XML´s
            if (!string.IsNullOrEmpty(PastaValidar))
            {
                if (!Directory.Exists(PastaValidar))
                {
                    Directory.CreateDirectory(PastaValidar);
                }

                //Criar a pasta Temp dentro da pasta de envio em lote. Wandrey 05/10/2011
                if (!Directory.Exists(PastaValidar.Trim() + "\\Temp"))
                {
                    Directory.CreateDirectory(PastaValidar.Trim() + "\\Temp");
                }
            }

            CriarSubPastaEnviado();
        }
        #endregion

        #region Ticket: #110
        /* Validação do arquivo de lock
         * Marcelo
         * 03/06/2013
         */
        /// <summary>
        /// Exclui o arquivo de lock associado a esta empresa/ instancia
        /// </summary>
        public void DeleteLockFile()
        {
            var file = Empresas.GetLockFile(PastaBase);
            var fi = new FileInfo(file);

            if (fi.Exists)
            {
                fi.Delete();
            }
        }

        #region ExcluiPastas
        public void ExcluiPastas()
        {
            /*
            //Não vou mais excluir nenhuma pasta, usuário que exclua manualmente, pois aconteceu de usuários excluirem a empresa para cadastrar 
            //novamente e perdeu todos os XMLs da empresa. Wandrey 07/06/2016
            if (Directory.Exists(this.PastaEmpresa))
            {
                ///
                /// vazia?
                /// 
                bool vazia = true;
                foreach (var vfile in Directory.GetFiles(this.PastaEmpresa, "*.*", SearchOption.AllDirectories))
                {
                    if (vfile.EndsWith(Propriedade.NomeArqXmlFluxoNfe)) continue;
                    if (vfile.EndsWith(Propriedade.NomeArqConfig)) continue;
                    if (vfile.EndsWith(Propriedade.NomeArqXmlLoteBkp1)) continue;
                    if (vfile.EndsWith(Propriedade.NomeArqXmlLoteBkp2)) continue;
                    if (vfile.EndsWith(Propriedade.NomeArqXmlLoteBkp3)) continue;
                    if (vfile.EndsWith(".lock")) continue;

                    vazia = false;
                    break;
                }

                if (vazia)
                {
                    DeltreeMain.BeginDeleteTree(this.PastaBackup, true);
                    DeltreeMain.BeginDeleteTree(this.PastaDownloadNFeDest, true);
                    DeltreeMain.BeginDeleteTree(this.PastaValidar, true);
                    DeltreeMain.BeginDeleteTree(this.PastaXmlEmLote, true);
                    DeltreeMain.BeginDeleteTree(this.PastaXmlEnviado, true);
                    DeltreeMain.BeginDeleteTree(this.PastaXmlEnvio, true);
                    DeltreeMain.BeginDeleteTree(this.PastaXmlErro, true);
                    DeltreeMain.BeginDeleteTree(this.PastaXmlRetorno, true);
                    DeltreeMain.BeginDeleteTree(this.PastaEmpresa, true);
                }
            }
            */
        }
        #endregion

        #endregion

        #region Limpar conteúdo dos atributos de configurações da empresa
        private void LimparPropriedades(Empresa empresa)
        {
            empresa.PastaXmlEnvio =
                empresa.PastaXmlRetorno =
                empresa.PastaXmlEnviado =
                empresa.PastaXmlErro =
                empresa.PastaBackup =
                empresa.PastaXmlEmLote =
                empresa.PastaValidar =
                empresa.PastaDanfeMon =
                empresa.PastaExeUniDanfe =
                empresa.ConfiguracaoDanfe =
                empresa.ConfiguracaoCCe =
                empresa.PastaConfigUniDanfe =
                empresa.PastaDownloadNFeDest =
                empresa.EmailDanfe = string.Empty;

            empresa.X509Certificado = null;
            empresa.UsaCertificado = true;
            empresa.CertificadoInstalado = true;
            empresa.CertificadoArquivo =
                empresa.CertificadoDigitalThumbPrint =
                empresa.CertificadoSenha =
                empresa.CertificadoPIN =
                empresa.Certificado = string.Empty;

            empresa.FTPAtivo = false;
            empresa.FTPPorta = 21;
            empresa.FTPSenha =
                empresa.FTPNomeDoServidor =
                empresa.FTPNomeDoUsuario =
                empresa.FTPPastaRetornos =
                empresa.FTPPastaAutorizados = string.Empty;

            empresa.UnidadeFederativaCodigo = 0;
            empresa.DiasLimpeza = 0;
            empresa.TempoConsulta = 2;
            empresa.TempoEnvioNFSe = 0;

            empresa.CriaPastasAutomaticamente = false;

            empresa.UsuarioWS = string.Empty;
            empresa.SenhaWS = string.Empty;
            empresa.EFreteIntegrador = string.Empty;
            empresa.EFreteToken = string.Empty;
            empresa.EFreteUsuario = string.Empty;
            empresa.EFreteSenha = string.Empty;

            empresa.AACBSHabilitado = false;
            empresa.AACBSAmbiente = 0;
            empresa.AACBSCnpjMatriz = null;
            empresa.AACBSClientID = null;
            empresa.AACBSClientSecret = null;
            empresa.AACBSClientSecretProtegido = null;
            empresa.AACBSIdentidadeTentativas = null;

            empresa.AmbienteCodigo = (int)TipoAmbiente.Homologacao; //2
            empresa.tpEmis = (int)TipoEmissao.Normal; //1
            empresa.UnidadeFederativaCodigo = 41;

            empresa.GravarRetornoTXTNFe =
                empresa.AtivarPreparacaoTLSAntesEnvioXML =
                empresa.GravarEventosNaPastaEnviadosNFe =
                empresa.GravarEventosCancelamentoNaPastaEnviadosNFe =
                empresa.GravarEventosDeTerceiros =
                empresa.XMLDanfeMonNFe =
                empresa.XMLDanfeMonProcNFe =
                empresa.XMLDanfeMonDenegadaNFe = false;
            empresa.AdicionaEmailDanfe = true;
            empresa.DiretorioSalvarComo = "AM";
        }
        #endregion

        /// <summary>
        /// RemoveEndSlash
        /// </summary>
        public void RemoveEndSlash()
        {
            PastaXmlEnvio = ConfiguracaoApp.RemoveEndSlash(PastaXmlEnvio);
            PastaXmlErro = ConfiguracaoApp.RemoveEndSlash(PastaXmlErro);
            PastaXmlRetorno = ConfiguracaoApp.RemoveEndSlash(PastaXmlRetorno);
            PastaValidar = ConfiguracaoApp.RemoveEndSlash(PastaValidar);
            PastaXmlEnviado = ConfiguracaoApp.RemoveEndSlash(PastaXmlEnviado);
            PastaBackup = Servico == TipoAplicativo.Nfse ? "" : ConfiguracaoApp.RemoveEndSlash(PastaBackup);
            PastaXmlEmLote = Servico == TipoAplicativo.Nfse ? "" : ConfiguracaoApp.RemoveEndSlash(PastaXmlEmLote);
            PastaDownloadNFeDest = Servico == TipoAplicativo.Nfse ? "" : ConfiguracaoApp.RemoveEndSlash(PastaDownloadNFeDest);
            PastaDanfeMon = Servico == TipoAplicativo.Nfse ? "" : ConfiguracaoApp.RemoveEndSlash(PastaDanfeMon);
            PastaExeUniDanfe = ConfiguracaoApp.RemoveEndSlash(PastaExeUniDanfe, preservarRaiz: true);
            PastaConfigUniDanfe = ConfiguracaoApp.RemoveEndSlash(PastaConfigUniDanfe, preservarRaiz: true);
        }

        /// <summary>
        /// Corrigir Caminho Absoluto
        /// </summary>
        public void FixAbsolutePath()
        {
            PastaXmlEnvio = ConfiguracaoApp.FixAbsolutePath(PastaXmlEnvio);
            PastaXmlErro = ConfiguracaoApp.FixAbsolutePath(PastaXmlErro);
            PastaXmlRetorno = ConfiguracaoApp.FixAbsolutePath(PastaXmlRetorno);
            PastaValidar = ConfiguracaoApp.FixAbsolutePath(PastaValidar);
            PastaXmlEnviado = ConfiguracaoApp.FixAbsolutePath(PastaXmlEnviado);
            PastaBackup = Servico == TipoAplicativo.Nfse ? "" : ConfiguracaoApp.FixAbsolutePath(PastaBackup);
            PastaXmlEmLote = Servico == TipoAplicativo.Nfse ? "" : ConfiguracaoApp.FixAbsolutePath(PastaXmlEmLote);
            PastaDownloadNFeDest = Servico == TipoAplicativo.Nfse ? "" : ConfiguracaoApp.FixAbsolutePath(PastaDownloadNFeDest);
            PastaDanfeMon = Servico == TipoAplicativo.Nfse ? "" : ConfiguracaoApp.FixAbsolutePath(PastaDanfeMon);
            PastaExeUniDanfe = ConfiguracaoApp.FixAbsolutePath(PastaExeUniDanfe);
            PastaConfigUniDanfe = ConfiguracaoApp.FixAbsolutePath(PastaConfigUniDanfe);
        }

        #region SalvarConfiguracao()
        public void SalvarConfiguracao(bool validaCertificado, bool validarConfig)
        {
            SalvarConfiguracao(validaCertificado, validarConfig, null);
        }

        internal void SalvarConfiguracao(bool validaCertificado, bool validarConfig, Empresa empresaSubstituida,
            bool preservarConfiguracaoAACBS = false, bool somenteEmpresaAlterada = false)
        {
            lock (BloqueioGravacaoConfiguracao)
            {
                var indice = empresaSubstituida == null
                    ? Empresas.FindConfEmpresaIndex(CNPJ, Servico)
                    : Empresas.Configuracoes.IndexOf(empresaSubstituida);
                if (empresaSubstituida != null && indice < 0)
                {
                    throw new InvalidOperationException("A configuração da empresa foi recarregada. Abra o cadastro novamente antes de salvar.");
                }

                var anterior = indice < 0 ? null : Empresas.Configuracoes[indice];
                Empresas.ValidarArquivoConfiguracaoExclusivo(this, anterior);
                if (preservarConfiguracaoAACBS)
                {
                    // O -alt-con não edita o AACBS. O cadastro pode ter mudado após a leitura do arquivo.
                    anterior?.CopiarConfiguracaoAACBSPara(this);
                }
                if (AACBSHabilitado && ConfiguracaoAACBSDiferente(anterior))
                {
                    var erro = ObterErroConfiguracaoAACBS();
                    if (erro != null)
                    {
                        throw new InvalidOperationException(erro);
                    }
                }

                //Se não tiver a pasta do executável do Unidanfe, significa que não usa a parte de emissão do UNIDANFE.
                if (string.IsNullOrWhiteSpace(PastaExeUniDanfe))
                {
                    PastaConfigUniDanfe = string.Empty;
                }

                //Criptografar a senha do certificado digital para gravar no XML. Wandrey 23/09/2014
                if (validarConfig)
                {
                    new ConfiguracaoApp().ValidarConfig(validaCertificado, this, anterior, somenteEmpresaAlterada);
                }

                if (!Directory.Exists(PastaEmpresa))
                {
                    Directory.CreateDirectory(PastaEmpresa);
                }

                CriarPastasDaEmpresa();

                var dados = new Empresa();
                this.CopyObjectTo(dados);
                dados.AACBSIdentidadeTentativas = anterior?.ObterIdentidadeTentativasAACBS() ?? Guid.NewGuid().ToString("N");
                if (dados.UsaCertificado)
                {
                    dados.CertificadoSenha = Criptografia.criptografaSenha(dados.CertificadoSenha);
                }

                dados.CertificadoPIN = ProtecaoPinCertificado.Proteger(dados.CertificadoPIN);

                dados.FTPNomeDoServidor = Criptografia.criptografaSenha(dados.FTPNomeDoServidor);
                dados.FTPNomeDoUsuario = Criptografia.criptografaSenha(dados.FTPNomeDoUsuario);
                dados.FTPSenha = Criptografia.criptografaSenha(dados.FTPSenha);
                dados.AppID = Criptografia.criptografaSenha(dados.AppID);
                dados.Secret = Criptografia.criptografaSenha(dados.Secret);
                dados.AppID_UMessenger = Criptografia.criptografaSenha(dados.AppID_UMessenger);
                dados.Secret_UMessenger = Criptografia.criptografaSenha(dados.Secret_UMessenger);
                dados.CriptografarConfiguracaoEFrete();

                if (!string.IsNullOrEmpty(dados.AACBSClientSecret))
                {
                    dados.AACBSClientSecretProtegido = ProtecaoCredencialAACBS.Proteger(dados.AACBSClientSecret);
                    dados.AACBSClientSecret = null;
                }
                var empresaAtiva = anterior ?? this;
                lock (empresaAtiva.configuracaoLock)
                {
                    // As tarefas de NFSe podem atualizar o horário após a abertura do rascunho.
                    dados.DataHoraUltimoEnvioNFSe = empresaAtiva.DataHoraUltimoEnvioNFSe;
                    GravarConfiguracaoAtomica(dados);

                    DataHoraUltimoEnvioNFSe = dados.DataHoraUltimoEnvioNFSe;
                    AACBSIdentidadeTentativas = dados.AACBSIdentidadeTentativas;
                    if (anterior == null)
                    {
                        Empresas.Configuracoes.Add(this);
                    }
                    else if (anterior == empresaSubstituida && anterior.Servico != Servico)
                    {
                        ConfiguracaoAusente = anterior.ConfiguracaoAusente;
                        Empresas.Configuracoes[indice] = this;
                    }
                    else if (!ReferenceEquals(this, anterior))
                    {
                        this.CopyObjectTo(anterior);
                    }

                    if (!somenteEmpresaAlterada && anterior != null && Empresas.Configuracoes[indice].ConfiguracaoAusente)
                    {
                        Empresas.RestabelecerLockDaEmpresa(Empresas.Configuracoes[indice], reativarEmpresa: true);
                    }
                }
            }
        }

        internal void RestaurarIdentificacaoPorArquivo(Empresa anterior)
        {
            lock (configuracaoLock)
            {
                if (Empresas.MesmoArquivoConfiguracao(anterior, this))
                {
                    // O XML da empresa já foi salvo. Nome e CNPJ continuam vindo do índice.
                    CNPJ = anterior.CNPJ;
                    Nome = anterior.Nome;
                }
                else
                {
                    // A mudança de CNPJ gravou outro XML. O cadastro anterior segue no índice.
                    anterior.DataHoraUltimoEnvioNFSe = DataHoraUltimoEnvioNFSe;
                    anterior.CopyObjectTo(this);
                }
            }
        }

        internal void AplicarConfiguracaoRecarregada(Empresa dados)
        {
            lock (configuracaoLock)
            {
                if (DataHoraUltimoEnvioNFSe > dados.DataHoraUltimoEnvioNFSe)
                {
                    dados.DataHoraUltimoEnvioNFSe = DataHoraUltimoEnvioNFSe;
                }

                dados.CopyObjectTo(this);
            }

            InvalidarEstadoPinCertificado();
        }

        private static void GravarConfiguracaoAtomica(Empresa dados)
        {
            var destino = dados.NomeArquivoConfig;
            var temporario = destino + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                new ObjectXMLSerializer().Save(dados, temporario);
                using (var arquivo = new FileStream(temporario, FileMode.Open, FileAccess.Write, FileShare.None))
                {
                    arquivo.Flush(true);
                }

                if (File.Exists(destino))
                {
                    for (var tentativa = 0; ; tentativa++)
                    {
                        try
                        {
                            File.Replace(temporario, destino, null);
                            break;
                        }
                        catch (IOException ex) when (tentativa < 3 && ConflitoAoSubstituirConfiguracao(ex))
                        {
                            // Um leitor transitório pode ainda estar com o arquivo original aberto.
                            Thread.Sleep(30);
                        }
                    }
                }
                else
                {
                    File.Move(temporario, destino);
                }
            }
            finally
            {
                try
                {
                    File.Delete(temporario);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    Auxiliar.WriteLog("Não foi possível remover o arquivo temporário da configuração da empresa.", false, true);
                }
            }
        }

        private static bool ConflitoAoSubstituirConfiguracao(IOException ex)
        {
            // Estes erros Win32 conservam os nomes de ambos os arquivos.
            var codigo = ex.HResult & 0xFFFF;
            return codigo == 32 || codigo == 33 || codigo == 1175;
        }
        #endregion

        #region Envia arquivos para o FTP

        /// <summary>
        /// Copia o arquivo para o FTP
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="folderName"></param>
        public void SendFileToFTP(string fileName, string folderName)
        {
            //verifique se o arquivo existe e se o FTP da empresa está configurado e ativo
            if (File.Exists(fileName) && FTPIsAlive)
            {
                var t = new Thread(new ThreadStart(delegate ()
                {
                    var arqDestino = Path.Combine(Path.GetTempPath(), Path.GetFileName(fileName));
                    //Copia o arquivo para a pasta temp
                    var oArquivo = new FileInfo(fileName);
                    oArquivo.CopyTo(arqDestino, true);

                    var ftp = new FTP(FTPNomeDoServidor, FTPPorta, FTPNomeDoUsuario, FTPSenha);
                    try
                    {
                        //conecta ao ftp
                        ftp.Connect();
                        if (!ftp.IsConnected)
                        {
                            throw new Exception("FTP '" + FTPNomeDoServidor + "' não conectado");
                        }

                        ftp.PassiveMode = FTPPassivo;

                        //pega a pasta corrente no ftp
                        var vCorrente = ftp.GetWorkingDirectory();

                        //tenta mudar para a pasta de destino
                        if (!ftp.changeDir(folderName))
                        {
                            //como nao foi possivel mudar de pasta, a cria
                            ftp.makeDir(folderName);
                            if (!ftp.changeDir(folderName))
                            {
                                throw new Exception("Pasta '" + folderName + "' criada, mas não foi possível acessá-la");
                            }
                        }
                        //volta para a pasta corrente já que na "makeDir" a pasta se torna ativa na ultima pasta criada
                        ftp.ChangeDir(vCorrente);

                        //transfere o arquivo da pasta temp
                        var remote_filename = folderName + "/" + Path.GetFileName(fileName);
                        ftp.UploadFile(arqDestino, remote_filename, false);

                        if (ftp.GetFileSize(remote_filename) == 0)
                        {
                            throw new Exception("Arquivo '" + remote_filename + "' não encontrado no FTP");
                        }

                        Auxiliar.WriteLog("Arquivo '" + fileName + "' enviado ao FTP com o nome '" + remote_filename + "' com sucesso.", false);
                    }
                    catch (Exception ex)
                    {
                        Auxiliar.WriteLog($"Falha ao enviar o arquivo por FTP. ArquivoLocal={fileName}, PastaFTP={folderName}, " +
                            $"TipoExcecao={ex.GetType().FullName}, Erro={ex.Message}", false);
                        ///
                        /// gravado o log de ftp aqui, pq o 'chamador' nao o trataria
                        /// 
                        new Auxiliar().GravarArqErroERP(Path.ChangeExtension(fileName, ".ftp"), ex.Message);
                    }
                    finally
                    {
                        if (ftp.IsConnected)
                        {
                            ftp.Disconnect();
                        }

                        //exclui o arquivo transferido da pasta temporaria
                        Functions.DeletarArquivo(arqDestino);
                    }
                    doneThread_FTP(Thread.CurrentThread);
                }));

                threads.Add(t);
                t.IsBackground = true;
                //t.Name = name;
                t.Start();
                //Não retornar o Join pois causa travamento no envio de arquivos quando com certificado A3: Wandrey/André-28/03/2018
                //t.Join();
            }
        }

        /// <summary>
        /// Copia o arquivo para o FTP
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="folderName"></param>
        public void SendToFTP(string fileName, string folderName)
        {
            //verifique se o arquivo existe e se o FTP da empresa está configurado e ativo
            if (File.Exists(fileName) && FTPIsAlive)
            {
                var arqDestino = Path.Combine(Path.GetTempPath(), Path.GetFileName(fileName));
                //Copia o arquivo para a pasta temp
                var oArquivo = new FileInfo(fileName);
                oArquivo.CopyTo(arqDestino, true);

                var ftp = new FTP(FTPNomeDoServidor, FTPPorta, FTPNomeDoUsuario, FTPSenha);
                try
                {
                    //conecta ao ftp
                    ftp.Connect();
                    if (!ftp.IsConnected)
                    {
                        throw new Exception("FTP '" + FTPNomeDoServidor + "' não conectado");
                    }

                    ftp.PassiveMode = FTPPassivo;

                    //pega a pasta corrente no ftp
                    var vCorrente = ftp.GetWorkingDirectory();

                    //tenta mudar para a pasta de destino
                    if (!ftp.changeDir(folderName))
                    {
                        //como nao foi possivel mudar de pasta, a cria
                        ftp.makeDir(folderName);
                        if (!ftp.changeDir(folderName))
                        {
                            throw new Exception("Pasta '" + folderName + "' criada, mas não foi possível acessá-la");
                        }
                    }
                    //volta para a pasta corrente já que na "makeDir" a pasta se torna ativa na ultima pasta criada
                    ftp.ChangeDir(vCorrente);

                    //transfere o arquivo da pasta temp
                    var remote_filename = folderName + "/" + Path.GetFileName(fileName);
                    ftp.UploadFile(arqDestino, remote_filename, false);

                    if (ftp.GetFileSize(remote_filename) == 0)
                    {
                        throw new Exception("Arquivo '" + remote_filename + "' não encontrado no FTP");
                    }

                    Auxiliar.WriteLog("Arquivo '" + fileName + "' enviado ao FTP com o nome '" + remote_filename + "' com sucesso.", false);
                }
                catch (Exception ex)
                {
                    Auxiliar.WriteLog("Ocorreu um erro ao tentar conectar no FTP: " + ex.Message, false);
                    ///
                    /// gravado o log de ftp aqui, pq o 'chamador' nao o trataria
                    /// 
                    new Auxiliar().GravarArqErroERP(Path.ChangeExtension(fileName, ".ftp"), ex.Message);
                }
                finally
                {
                    if (ftp.IsConnected)
                    {
                        ftp.Disconnect();
                    }
                }
            }
        }

        public void SalvarConfiguracoesNFSeSoftplan(string usuario, string senha, string clientID, string clientSecret, string cnpj, DateTime? tokenValidade, string token)
        {
            try
            {
                cnpj = cnpj.RemoveChars('/', '-', ',', '.'); // Functions.OnlyNumbers(cnpj, ".-/").ToString();

                if (File.Exists($@"{Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), cnpj, "ConfiguracaoNFSeSoftplan.xml")}"))
                {

                    File.Delete($@"{Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), cnpj, "ConfiguracaoNFSeSoftplan.xml")}");
                }

                var xmlConfiguracao = new XmlDocument();
                var declaration = xmlConfiguracao.CreateXmlDeclaration("1.0", "UTF-8", "");
                xmlConfiguracao.AppendChild(declaration);

                var configuracao = xmlConfiguracao.CreateElement("Configuracao");
                xmlConfiguracao.AppendChild(configuracao);

                var usuarioConfiguracao = xmlConfiguracao.CreateNode(XmlNodeType.Element, "Usuario", "");
                var senhaConfiguracao = xmlConfiguracao.CreateNode(XmlNodeType.Element, "Senha", "");
                var clientIDConfiguracao = xmlConfiguracao.CreateNode(XmlNodeType.Element, "ClientID", "");
                var clientSecretConfiguracao = xmlConfiguracao.CreateNode(XmlNodeType.Element, "ClientSecret", "");
                var tokenConfiguracao = xmlConfiguracao.CreateNode(XmlNodeType.Element, "TokenNFSe", "");
                var tokenExpireConfiguracao = xmlConfiguracao.CreateNode(XmlNodeType.Element, "TokenNFSeExpire", "");

                usuarioConfiguracao.InnerText = usuario;
                senhaConfiguracao.InnerText = Criptografia.criptografaSenha(senha);
                clientIDConfiguracao.InnerText = clientID;
                clientSecretConfiguracao.InnerText = clientSecret;
                tokenConfiguracao.InnerText = token;

                configuracao.AppendChild(usuarioConfiguracao);
                configuracao.AppendChild(senhaConfiguracao);
                configuracao.AppendChild(clientIDConfiguracao);
                configuracao.AppendChild(clientSecretConfiguracao);
                configuracao.AppendChild(tokenConfiguracao);

                if (tokenValidade.HasValue)
                {
                    tokenExpireConfiguracao.InnerText = tokenValidade.Value.ToString();
                    configuracao.AppendChild(tokenExpireConfiguracao);
                }

                xmlConfiguracao.Save($@"{Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), cnpj, "ConfiguracaoNFSeSoftplan.xml")}");
            }
            catch
            {
                throw;
            }
        }

        public Empresa RecuperarConfiguracaoNFSeSoftplan(string cnpj)
        {
            var result = new Empresa();

            try
            {
                cnpj = cnpj.RemoveChars('/', '-', ',', '.'); // Functions.OnlyNumbers(cnpj, ".-/").ToString();

                if (File.Exists($@"{Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), cnpj, "ConfiguracaoNFSeSoftplan.xml")}"))
                {
                    var xmlConfiguracao = new XmlDocument();
                    xmlConfiguracao.Load($@"{Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), cnpj, "ConfiguracaoNFSeSoftplan.xml")}");

                    result.ClientID = xmlConfiguracao.GetElementsByTagName("ClientID")[0].InnerText;
                    result.ClientSecret = xmlConfiguracao.GetElementsByTagName("ClientSecret")[0].InnerText;
                    result.UsuarioWS = xmlConfiguracao.GetElementsByTagName("Usuario")[0].InnerText;
                    result.SenhaWS = Criptografia.descriptografaSenha(xmlConfiguracao.GetElementsByTagName("Senha")[0].InnerText);
                    result.TokenNFse = xmlConfiguracao.GetElementsByTagName("TokenNFSe")[0].InnerText;
                    if (xmlConfiguracao.GetElementsByTagName("TokenNFSeExpire")[0] != null)
                    {
                        DateTime tokenExpire;
                        if (DateTime.TryParse(xmlConfiguracao.GetElementsByTagName("TokenNFSeExpire")[0].InnerText, out tokenExpire))
                        {
                            result.TokenNFSeExpire = tokenExpire;
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return result;
        }

        private void doneThread_FTP(Thread thread)
        {
            if (threads.Contains(thread))
            {
                threads.Remove(thread);
            }
        }

        #endregion
    }
}
