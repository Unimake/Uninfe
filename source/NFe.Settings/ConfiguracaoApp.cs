using NFe.Components;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using Unimake.Business.DFe.Security;

namespace NFe.Settings
{
    #region Classe ConfiguracaoApp

    /// <summary>
    /// Classe responsável por realizar algumas tarefas na parte de configurações da aplicação.
    /// Arquivo de configurações: UniNfeConfig.xml
    /// </summary>
    public class ConfiguracaoApp
    {
        #region NfeConfiguracoes

        /// <summary>
        /// Enumerador com as tags do xml nfe_Configuracoes
        /// </summary>
        private enum NfeConfiguracoes
        {
            Proxy = 0,
            ProxyServidor,
            ProxyUsuario,
            ProxySenha,
            ProxyPorta,
            SenhaConfig,
            ChecarConexaoInternet,
            GravarLogOperacaoRealizada,
            DetectarProxyAuto,
            ConfirmaSaida,
            ManterAtualizado,
            NaoMostrarNovamente,                                //Checkbox "Não mostrar novamente" do formulário sobre atualizar automaticamente
            AppID,                                              //EBank
            Secret,                                             //EBank
            ChecarCNPJCPFCertificado
        }

        #endregion NfeConfiguracoes

        #region Propriedades

        #region ChecarConexaoInternet

        public static bool ChecarConexaoInternet { get; set; }

        #endregion ChecarConexaoInternet

        #region GravarLogOperacoesRealizadas

        public static bool GravarLogOperacoesRealizadas { get; set; }

        #endregion GravarLogOperacoesRealizadas

        #region Propriedades para controle de servidor proxy

        public static bool Proxy { get; set; }
        public static bool DetectarConfiguracaoProxyAuto { get; set; }
        public static string ProxyServidor { get; set; }
        public static string ProxyUsuario { get; set; }
        public static string ProxySenha { get; set; }
        public static int ProxyPorta { get; set; }

        #endregion Propriedades para controle de servidor proxy

        #region Propriedades para tela de sobre

        public static string NomeEmpresa { get; set; } = "Unimake Software";
        public static string Site { get; set; } = "www.unimake.com.br";
        public static string SiteProduto { get; set; } = "www.uninfe.com.br";

        #endregion Propriedades para tela de sobre

        #region SenhaConfig

        public static string SenhaConfig { get; set; }
        public static string AppID { get; set; }
        public static string Secret { get; set; }

        #endregion SenhaConfig

        #region Prorpiedades utilizadas no inicio do sistema

        public static Stopwatch ExecutionTime { get; set; }
        public static bool ConfirmaSaida { get; set; }
        public static bool ManterAtualizado { get; set; }
        public static bool NaoMostrarNovamente { get; set; }

        /// <summary>
        /// UniNFe foi executado com o parâmetro /silent, ou seja, modo silencioso
        /// </summary>
        public static bool ExecutadoModoSilencioso { get; set; }

        #endregion Prorpiedades utilizadas no inicio do sistema

        #endregion Propriedades

        #region Métodos gerais

        public static void AplicarConfiguracaoProxy(Unimake.Business.DFe.Servicos.Configuracao configuracao)
        {
            if(!Proxy)
            {
                return;
            }

            configuracao.HasProxy = true;
            configuracao.ProxyAutoDetect = DetectarConfiguracaoProxyAuto;
            if(!DetectarConfiguracaoProxyAuto)
            {
                configuracao.ProxyServer = ProxyServidor;
                configuracao.ProxyPort = ProxyPorta;
            }
            configuracao.ProxyUser = ProxyUsuario;
            configuracao.ProxyPassword = ProxySenha;
        }

        public static bool ExtractResourceToDisk(System.Reflection.Assembly ass, string s, string fileoutput)
        {
            var extraido = false;
            using(var FileReader = new StreamReader(ass.GetManifestResourceStream(s)))
            {
                if(!Directory.Exists(Path.GetDirectoryName(fileoutput)))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(fileoutput));
                }

                using(var FileWriter = new StreamWriter(fileoutput))
                {
                    FileWriter.Write(FileReader.ReadToEnd());
                    FileWriter.Close();
                    extraido = true;
                }
            }
            return extraido;
        }

        #region StartVersoes

        public static void StartVersoes()
        {
            ConfiguracaoApp.CarregarDados();
        }

        #endregion StartVersoes

        #region CarregarDados()

        /// <summary>
        /// Carrega as configurações realizadas na Aplicação gravadas no XML UniNfeConfig.xml para
        /// propriedades, para facilitar a leitura das informações necessárias para as transações da NF-e.
        /// </summary>
        /// <remarks>
        /// Autor: Wandrey Mundin Ferreira
        /// </remarks>
        public static void CarregarDados()
        {
            //Carregar a lista de webservices disponíveis
            try
            {
                Functions.CarregarMunicipio();
            }
            catch(Exception ex)
            {
                Auxiliar.WriteLog(ex.Message, false, true);
            }

            CarregarConfiguracaoGeral();
        }

        private static void CarregarConfiguracaoGeral()
        {
            var vArquivoConfig = Propriedade.PastaExecutavel + "\\" + Propriedade.NomeArqConfig;
            XmlDocument doc = null;
            if(File.Exists(vArquivoConfig))
            {
                try
                {
                    doc = new XmlDocument();
                    doc.Load(vArquivoConfig);

                    XmlNodeList configList = null;

                    configList = doc.GetElementsByTagName(NFeStrConstants.nfe_configuracoes);

                    foreach(XmlNode nodeConfig in configList)
                    {
                        var elementConfig = (XmlElement)nodeConfig;

                        if(elementConfig.GetElementsByTagName(NfeConfiguracoes.DetectarProxyAuto.ToString())[0] != null)
                        {
                            ConfiguracaoApp.DetectarConfiguracaoProxyAuto = Convert.ToBoolean(elementConfig[NfeConfiguracoes.DetectarProxyAuto.ToString()].InnerText);
                        }

                        if(elementConfig.GetElementsByTagName(NfeConfiguracoes.Proxy.ToString())[0] != null)
                        {
                            ConfiguracaoApp.Proxy = Convert.ToBoolean(elementConfig[NfeConfiguracoes.Proxy.ToString()].InnerText);
                        }

                        if(elementConfig.GetElementsByTagName(NfeConfiguracoes.ProxyServidor.ToString())[0] != null)
                        {
                            ConfiguracaoApp.ProxyServidor = elementConfig[NfeConfiguracoes.ProxyServidor.ToString()].InnerText.Trim();
                        }

                        if(elementConfig.GetElementsByTagName(NfeConfiguracoes.ProxyUsuario.ToString())[0] != null)
                        {
                            ConfiguracaoApp.ProxyUsuario = elementConfig[NfeConfiguracoes.ProxyUsuario.ToString()].InnerText.Trim();
                        }

                        if(elementConfig.GetElementsByTagName(NfeConfiguracoes.ProxySenha.ToString())[0] != null)
                        {
                            ConfiguracaoApp.ProxySenha = Criptografia.descriptografaSenha(elementConfig[NfeConfiguracoes.ProxySenha.ToString()].InnerText.Trim());
                        }

                        if(elementConfig.GetElementsByTagName(NfeConfiguracoes.ProxyPorta.ToString())[0] != null)
                        {
                            ConfiguracaoApp.ProxyPorta = Convert.ToInt32(elementConfig[NfeConfiguracoes.ProxyPorta.ToString()].InnerText.Trim());
                        }

                        if(elementConfig.GetElementsByTagName(NfeConfiguracoes.SenhaConfig.ToString())[0] != null)
                        {
                            ConfiguracaoApp.SenhaConfig = elementConfig[NfeConfiguracoes.SenhaConfig.ToString()].InnerText.Trim();
                        }

                        if(elementConfig.GetElementsByTagName(NfeConfiguracoes.ChecarConexaoInternet.ToString())[0] != null)
                        {
                            ConfiguracaoApp.ChecarConexaoInternet = Convert.ToBoolean(elementConfig[NfeConfiguracoes.ChecarConexaoInternet.ToString()].InnerText);
                        }
                        else
                        {
                            ConfiguracaoApp.ChecarConexaoInternet = true;
                        }

                        if(elementConfig.GetElementsByTagName(NfeConfiguracoes.GravarLogOperacaoRealizada.ToString())[0] != null)
                        {
                            ConfiguracaoApp.GravarLogOperacoesRealizadas = Convert.ToBoolean(elementConfig[NfeConfiguracoes.GravarLogOperacaoRealizada.ToString()].InnerText);
                        }

                        if(elementConfig.GetElementsByTagName(NfeConfiguracoes.ManterAtualizado.ToString())[0] != null)
                        {
                            ConfiguracaoApp.ManterAtualizado = Convert.ToBoolean(elementConfig[NfeConfiguracoes.ManterAtualizado.ToString()].InnerText);
                        }

                        if(elementConfig.GetElementsByTagName(NfeConfiguracoes.NaoMostrarNovamente.ToString())[0] != null)
                        {
                            ConfiguracaoApp.NaoMostrarNovamente = Convert.ToBoolean(elementConfig[NfeConfiguracoes.NaoMostrarNovamente.ToString()].InnerText);
                        }

                        if(elementConfig.GetElementsByTagName(NfeConfiguracoes.ConfirmaSaida.ToString())[0] != null)
                        {
                            ConfiguracaoApp.ConfirmaSaida = Convert.ToBoolean(elementConfig[NfeConfiguracoes.ConfirmaSaida.ToString()].InnerText);
                        }
                        else
                        {
                            ConfiguracaoApp.ConfirmaSaida = true;
                        }
                    }
                }
                catch(Exception ex)
                {
                    ///
                    /// danasa 8-2009
                    /// como reportar ao usuario que houve erro de leitura do arquivo de configuracao?
                    /// tem um usuário que postou um erro de leitura deste arquivo e não sabia como resolver.
                    ///
                    ///
                    /// danasa 8-2009
                    ///
                    if(!Propriedade.ServicoRodando || Propriedade.ExecutandoPeloUniNFe)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                finally
                {
                    if(doc != null)
                    {
                        doc = null;
                    }
                }
            }
            else
            {
                ChecarConexaoInternet = true;
            }
        }

        #endregion CarregarDados()

        #region Gravar XML com as empresas cadastradas

        public void GravarArqEmpresas()
        {
            var empresasele = new XElement("Empresa");
            var xml = new XDocument(new XDeclaration("1.0", "utf-8", null));

            foreach(var empresa in Empresas.Configuracoes)
            {
                empresasele.Add(new XElement(NFeStrConstants.Registro,
                                new XAttribute(TpcnResources.CNPJ.ToString(), empresa.CNPJ),
                                new XAttribute(NFeStrConstants.Servico, ((int)empresa.Servico).ToString()),
                                new XElement(NFeStrConstants.Nome, empresa.Nome.Trim())));
            }
            xml.Add(empresasele);
            xml.Save(Propriedade.NomeArqEmpresas);
        }

        #endregion Gravar XML com as empresas cadastradas

        #region GravarConfigGeral()

        /// <summary>
        /// Gravar as configurações gerais
        /// </summary>
        /// <remarks>
        /// Autor: Wandrey Mundin Ferreira
        /// Data: 30/07/2010
        /// </remarks>
        public void GravarConfigGeral(bool configuracaoPorArquivo = false)
        {
            var xml = new XDocument(new XDeclaration("1.0", "utf-8", null));
            var elementos = new XElement(NFeStrConstants.nfe_configuracoes);
            elementos.Add(new XElement(NfeConfiguracoes.DetectarProxyAuto.ToString(), ConfiguracaoApp.DetectarConfiguracaoProxyAuto.ToString()));
            elementos.Add(new XElement(NfeConfiguracoes.Proxy.ToString(), ConfiguracaoApp.Proxy.ToString()));
            elementos.Add(new XElement(NfeConfiguracoes.ProxyServidor.ToString(), ConfiguracaoApp.ProxyServidor));
            elementos.Add(new XElement(NfeConfiguracoes.ProxyUsuario.ToString(), ConfiguracaoApp.ProxyUsuario));
            elementos.Add(new XElement(NfeConfiguracoes.ProxyPorta.ToString(), ConfiguracaoApp.ProxyPorta.ToString()));
            elementos.Add(new XElement(NfeConfiguracoes.ProxySenha.ToString(), Criptografia.criptografaSenha(ConfiguracaoApp.ProxySenha)));
            elementos.Add(new XElement(NfeConfiguracoes.ChecarConexaoInternet.ToString(), ConfiguracaoApp.ChecarConexaoInternet.ToString()));
            elementos.Add(new XElement(NfeConfiguracoes.GravarLogOperacaoRealizada.ToString(), ConfiguracaoApp.GravarLogOperacoesRealizadas.ToString()));
            elementos.Add(new XElement(NfeConfiguracoes.ConfirmaSaida.ToString(), ConfiguracaoApp.ConfirmaSaida.ToString()));
            elementos.Add(new XElement(NfeConfiguracoes.ManterAtualizado.ToString(), ConfiguracaoApp.ManterAtualizado.ToString()));
            elementos.Add(new XElement(NfeConfiguracoes.NaoMostrarNovamente.ToString(), ConfiguracaoApp.NaoMostrarNovamente.ToString()));
            if(!string.IsNullOrEmpty(ConfiguracaoApp.SenhaConfig))
            {
                if(!configuracaoPorArquivo)
                {
                    ConfiguracaoApp.SenhaConfig = Functions.GerarMD5(ConfiguracaoApp.SenhaConfig);
                }

                elementos.Add(new XElement(NfeConfiguracoes.SenhaConfig.ToString(), ConfiguracaoApp.SenhaConfig));
            }
            xml.Add(elementos);
            xml.Save(Propriedade.PastaExecutavel + "\\" + Propriedade.NomeArqConfig);
        }

        #endregion GravarConfigGeral()

        #region ValidarConfig()

        internal class xValid
        {
            public bool valid;
            public string folder;
            public string msg1;
            public string msg2;

            public xValid(string _folder, string _msg1, string _msg2, bool _valid)
            {
                valid = _valid;
                msg1 = _msg1;
                msg2 = _msg2 + " - '" + (!string.IsNullOrEmpty(_folder) ? "VAZIO" : _folder) + "'";
                folder = _folder;
            }
        }

        private static IEnumerable<string> ObterPastasExclusivas(Empresa empresa)
        {
            yield return empresa.PastaXmlEnvio;
            yield return empresa.PastaXmlRetorno;
            yield return empresa.PastaXmlErro;
            yield return empresa.PastaValidar;
            yield return empresa.PastaXmlEnviado;
            if(empresa.Servico != TipoAplicativo.Nfse)
            {
                yield return empresa.PastaXmlEmLote;
                yield return empresa.PastaBackup;
                yield return empresa.PastaDownloadNFeDest;
            }
        }

        private static void RegistrarPastasDasOutrasEmpresas(HashSet<string> pastas, List<Empresa> empresas, Empresa empresaValidada)
        {
            foreach(var empresa in empresas)
            {
                if(empresa == empresaValidada)
                {
                    continue;
                }

                foreach(var pasta in ObterPastasExclusivas(empresa))
                {
                    var caminho = NormalizarPastaDaOutraEmpresa(pasta);
                    if(!string.IsNullOrEmpty(caminho))
                    {
                        pastas.Add(caminho.ToLower());
                    }
                }
            }
        }

        private static string NormalizarPastaDaOutraEmpresa(string pasta)
        {
            try
            {
                return FixAbsolutePath(RemoveEndSlash(pasta));
            }
            catch(Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is IOException)
            {
                // Só caminhos válidos de outros cadastros podem conflitar com a empresa alterada.
                return string.Empty;
            }
        }

        private static string ObterErroPastasAACBS(List<Empresa> empresas, Empresa empresaValidada, bool somenteEmpresaAlterada)
        {
            if(somenteEmpresaAlterada)
            {
                empresas = empresas.ConvertAll(empresa =>
                {
                    if(empresa == empresaValidada)
                    {
                        return empresa;
                    }

                    var referencia = empresa.CapturarConfiguracaoAACBS();
                    referencia.PastaXmlEnvio = NormalizarPastaDaOutraEmpresa(referencia.PastaXmlEnvio);
                    referencia.PastaValidar = NormalizarPastaDaOutraEmpresa(referencia.PastaValidar);
                    referencia.PastaXmlEmLote = referencia.Servico == TipoAplicativo.Nfse
                        ? string.Empty
                        : NormalizarPastaDaOutraEmpresa(referencia.PastaXmlEmLote);
                    return referencia;
                });
            }

            foreach(var envio in empresas)
            {
                if(!envio.AACBSHabilitado)
                {
                    continue;
                }

                foreach(var outra in empresas)
                {
                    if((empresaValidada == null || envio == empresaValidada || outra == empresaValidada) &&
                        envio.EnvioAACBSConflitaComPastaReservada(outra))
                    {
                        return "A pasta de envio do AACBS ou seu Temp coincide com uma pasta de Validação, Lote ou Contingência.\r\n" +
                            "Pasta de envio: " + envio.PastaXmlEnvio;
                    }
                }
            }

            return null;
        }

        private static bool AlterouOrigemAACBS(Empresa empresa, Empresa anterior)
        {
            bool PastaAlterada(string atual, string antiga) =>
                (!string.IsNullOrWhiteSpace(atual) || !string.IsNullOrWhiteSpace(antiga)) &&
                !CaminhosIguais(atual, antiga);

            return empresa == null || anterior == null ||
                empresa.AACBSHabilitado != anterior.AACBSHabilitado ||
                PastaAlterada(empresa.PastaXmlEnvio, anterior.PastaXmlEnvio) ||
                PastaAlterada(empresa.PastaValidar, anterior.PastaValidar) ||
                PastaAlterada(empresa.PastaXmlEmLote, anterior.PastaXmlEmLote);
        }

        /// <summary>
        /// Verifica se algumas das informações das configurações tem algum problema ou falha
        /// </summary>
        /// <param name="validarCertificado">Se valida se tem certificado informado ou não nas configurações</param>
        public void ValidarConfig(bool validarCertificado, Empresa empresaValidada)
        {
            var anterior = empresaValidada == null
                ? null
                : Empresas.FindConfEmpresa(empresaValidada.CNPJ, empresaValidada.Servico);
            ValidarConfig(validarCertificado, empresaValidada, anterior);
        }

        internal void ValidarConfig(bool validarCertificado, Empresa empresaValidada, Empresa anterior,
            bool somenteEmpresaAlterada = false)
        {
            var empresas = Empresas.Configuracoes;
            var indiceEmpresaValidada = -1;
            if(empresaValidada != null)
            {
                empresas = new List<Empresa>(empresas);
                indiceEmpresaValidada = empresas.IndexOf(anterior);
                if(indiceEmpresaValidada < 0)
                {
                    indiceEmpresaValidada = empresas.Count;
                    empresas.Add(empresaValidada);
                }
                else
                {
                    empresas[indiceEmpresaValidada] = empresaValidada;
                }
            }

            var erro = string.Empty;
            var validou = true;

            var pastas = new HashSet<string>();
            IEnumerable<Empresa> empresasParaValidarPastas = empresas;
            if(somenteEmpresaAlterada)
            {
                RegistrarPastasDasOutrasEmpresas(pastas, empresas, empresaValidada);
                empresasParaValidarPastas = new[] { empresaValidada };
            }

            foreach(var emp in empresasParaValidarPastas)
            {
                #region Remover End Slash e Corrigir caminho absoluto

                emp.RemoveEndSlash();
                emp.FixAbsolutePath();

                #endregion Remover End Slash e Corrigir caminho absoluto

                #region Verificar a duplicação de nome de pastas que não pode existir

                foreach(var pasta in ObterPastasExclusivas(emp))
                {
                    if(!string.IsNullOrEmpty(pasta) && !pastas.Add(pasta.ToLower()))
                    {
                        erro = "Não é permitido a utilização de pastas idênticas na mesma ou entre empresas.\r\nPasta utilizada: \r\n" + pasta;
                        break;
                    }
                }

                if(IsPastaEnviadoPath(emp.PastaXmlRetorno, emp.PastaXmlEnviado))
                {
                    erro += "\r\nNão é permitido informar o conteúdo da pasta enviados na pasta de retorno.";
                }

                if(emp.Servico != TipoAplicativo.Nfse && !string.IsNullOrWhiteSpace(emp.PastaXmlEnviado))
                {
                    if(IsPastaEnviadoPath(emp.PastaXmlErro, emp.PastaXmlEnviado))
                    {
                        erro += "\r\nNão é permitido informar o conteúdo da pasta enviados na pasta de xml com erros.";
                    }
                }

                if(erro != "")
                {
                    erro += "\r\nNa empresa: " + emp.Nome + "\r\n" + emp.CNPJ;
                    validou = false;
                    break;
                }

                #endregion Verificar a duplicação de nome de pastas que não pode existir
            }

            // Conflitos já presentes continuam bloqueados no despacho AACBS. Um ajuste de
            // outra configuração fiscal pode ser salvo sem alterar a origem da integração.
            if(validou && AlterouOrigemAACBS(empresaValidada, anterior))
            {
                erro = ObterErroPastasAACBS(empresas, empresaValidada, somenteEmpresaAlterada);
                validou = erro == null;
            }

            if(validou)
            {
                var empFrom = 0;
                var empTo = empresas.Count;

                if(empresaValidada != null)
                {
                    // Ao salvar uma empresa, valide seus dados antes de publicar a nova configuração.
                    empFrom = indiceEmpresaValidada;
                    empTo = empFrom + 1;

                    if(empresaValidada.Servico == TipoAplicativo.NFCe)
                    {
                        if(!string.IsNullOrEmpty(empresaValidada.IdentificadorCSC) && string.IsNullOrEmpty(empresaValidada.TokenCSC))
                        {
                            throw new Exception("É obrigatório informar o IDToken quando informado o CSC.");
                        }
                        else if(string.IsNullOrEmpty(empresaValidada.IdentificadorCSC) && !string.IsNullOrEmpty(empresaValidada.TokenCSC))
                        {
                            throw new Exception("É obrigatório informar o CSC quando informado o IDToken.");
                        }
                    }
                }

                for(var i = empFrom; i < empTo; i++)
                {
                    var empresa = empresas[i];

                    var xNomeCNPJ = "\r\n" + empresa.Nome + "\r\n" + empresa.CNPJ;

                    #region Verificar se tem alguma pasta em branco

                    var _xValids = new List<xValid>();

                    switch(empresa.Servico)
                    {
                        case TipoAplicativo.Nfse:
                            _xValids.Add(new xValid(empresa.PastaXmlEnvio, "Informe a pasta de envio dos arquivos XML.", "A pasta de envio dos arquivos XML informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaXmlRetorno, "Informe a pasta de envio dos arquivos XML.", "A pasta de retorno dos arquivos XML informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaXmlErro, "Informe a pasta para arquivamento temporário dos arquivos XML que apresentaram erros.", "A pasta para arquivamento temporário dos arquivos XML com erro informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaValidar, "Informe a pasta onde será gravado os arquivos XML somente para ser validado pela aplicação.", "A pasta para validação de XML´s informada não existe.", true));
                            if(empresa.PastaXmlEnviado != "")
                            {
                                _xValids.Add(new xValid(empresa.PastaXmlEnviado, "Informe a pasta para arquivamento dos arquivos XML enviados.", "A pasta para arquivamento dos arquivos XML enviados informada não existe.", true));
                            }
                            break;

                        case TipoAplicativo.EFDReinf:
                        case TipoAplicativo.eSocial:
                        case TipoAplicativo.EFDReinfeSocial:
                            _xValids.Add(new xValid(empresa.PastaXmlEnvio, "Informe a pasta de envio dos arquivos XML.", "A pasta de envio dos arquivos XML informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaXmlRetorno, "Informe a pasta de envio dos arquivos XML.", "A pasta de retorno dos arquivos XML informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaXmlErro, "Informe a pasta para arquivamento temporário dos arquivos XML que apresentaram erros.", "A pasta para arquivamento temporário dos arquivos XML com erro informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaValidar, "Informe a pasta onde será gravado os arquivos XML somente para ser validado pela aplicação.", "A pasta para validação de XML´s informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaXmlEnviado, "Informe a pasta para arquivamento dos arquivos XML enviados.", "A pasta para arquivamento dos arquivos XML enviados informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaBackup, "", "A pasta para backup dos XML enviados informada não existe.", false));
                            break;

                        case TipoAplicativo.NF3e:
                        case TipoAplicativo.NFCom:
                        case TipoAplicativo.NFGas:
                        case TipoAplicativo.NFeABI:
                        case TipoAplicativo.BPe:
                        case TipoAplicativo.CIOT:
                            _xValids.Add(new xValid(empresa.PastaXmlEnvio, "Informe a pasta de envio dos arquivos XML.", "A pasta de envio dos arquivos XML informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaXmlRetorno, "Informe a pasta de envio dos arquivos XML.", "A pasta de retorno dos arquivos XML informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaXmlErro, "Informe a pasta para arquivamento temporário dos arquivos XML que apresentaram erros.", "A pasta para arquivamento temporário dos arquivos XML com erro informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaValidar, "Informe a pasta onde será gravado os arquivos XML somente para ser validado pela aplicação.", "A pasta para validação de XML´s informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaXmlEnviado, "Informe a pasta para arquivamento dos arquivos XML enviados.", "A pasta para arquivamento dos arquivos XML enviados informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaBackup, "", "A pasta para backup dos XML enviados informada não existe.", false));
                            _xValids.Add(new xValid(empresa.PastaDanfeMon, "", "A pasta informada para gravação do XML da NFe para o DANFeMon não existe.", false));
                            _xValids.Add(new xValid(empresa.PastaExeUniDanfe, "", "A pasta do executável do UniDANFe informada não existe.", false));
                            _xValids.Add(new xValid(empresa.PastaConfigUniDanfe, "", "A pasta do arquivo de configurações do UniDANFe informada não existe.", false));
                            break;

                        case TipoAplicativo.Nfe:
                        case TipoAplicativo.Cte:
                        case TipoAplicativo.MDFe:
                        case TipoAplicativo.NFCe:
                        case TipoAplicativo.Todos:
                        case TipoAplicativo.Nulo:
                        default:
                            _xValids.Add(new xValid(empresa.PastaXmlEnvio, "Informe a pasta de envio dos arquivos XML.", "A pasta de envio dos arquivos XML informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaXmlRetorno, "Informe a pasta de envio dos arquivos XML.", "A pasta de retorno dos arquivos XML informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaXmlErro, "Informe a pasta para arquivamento temporário dos arquivos XML que apresentaram erros.", "A pasta para arquivamento temporário dos arquivos XML com erro informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaValidar, "Informe a pasta onde será gravado os arquivos XML somente para ser validado pela aplicação.", "A pasta para validação de XML´s informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaXmlEmLote, "Informe a pasta de envio dos arquivos XML em lote.", "A pasta de envio das notas fiscais eletrônicas em lote informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaXmlEnviado, "Informe a pasta para arquivamento dos arquivos XML enviados.", "A pasta para arquivamento dos arquivos XML enviados informada não existe.", true));
                            _xValids.Add(new xValid(empresa.PastaBackup, "", "A pasta para backup dos XML enviados informada não existe.", false));
                            _xValids.Add(new xValid(empresa.PastaDownloadNFeDest, "", "A pasta para arquivamento das NFe de destinatários informada não existe.", false));
                            _xValids.Add(new xValid(empresa.PastaDanfeMon, "", "A pasta informada para gravação do XML da NFe para o DANFeMon não existe.", false));
                            _xValids.Add(new xValid(empresa.PastaExeUniDanfe, "", "A pasta do executável do UniDANFe informada não existe.", false));
                            _xValids.Add(new xValid(empresa.PastaConfigUniDanfe, "", "A pasta do arquivo de configurações do UniDANFe informada não existe.", false));
                            break;
                    }

                    foreach(var val in _xValids)
                    {
                        if(val.valid && string.IsNullOrEmpty(val.folder))
                        {
                            erro = val.msg1 + xNomeCNPJ;
                            validou = false;
                            break;
                        }
                        else
                            if(!string.IsNullOrEmpty(val.folder))
                            {
                                if(!Directory.Exists(val.folder))
                                {
                                    if(empresa.CriaPastasAutomaticamente)
                                    {
                                        Directory.CreateDirectory(val.folder);
                                    }
                                    else
                                    {
                                        erro = val.msg2 + xNomeCNPJ;
                                        validou = false;
                                        break;
                                    }
                                }
                            }
                    }

#if f
                    List<string> diretorios = new List<string>();
                    List<string> mensagens = new List<string>();

                    diretorios.Add(empresa.PastaXmlEnvio); mensagens.Add("Informe a pasta de envio dos arquivos XML.");
                    diretorios.Add(empresa.PastaXmlRetorno); mensagens.Add("Informe a pasta de retorno dos arquivos XML.");
                    diretorios.Add(empresa.PastaXmlErro); mensagens.Add("Informe a pasta para arquivamento temporário dos arquivos XML que apresentaram erros.");
                    diretorios.Add(empresa.PastaValidar); mensagens.Add("Informe a pasta onde será gravado os arquivos XML somente para ser validado pela Aplicação.");
                    if (empresa.Servico != TipoAplicativo.Nfse)
                    {
                        diretorios.Add(empresa.PastaXmlEmLote); mensagens.Add("Informe a pasta de envio dos arquivos XML em lote.");
                        diretorios.Add(empresa.PastaXmlEnviado); mensagens.Add("Informe a pasta para arquivamento dos arquivos XML enviados.");
                    }

                    for (int b = 0; b < diretorios.Count; b++)
                    {
                        if (diretorios[b].Equals(string.Empty))
                        {
                            erro = mensagens[b] + xNomeCNPJ;
                            validou = false;
                            break;
                        }
                    }
#endif
                    ///
                    /// informacoes do FTP
                    /// danasa 7/7/2011
                    if(empresa.FTPIsAlive && validou)
                    {
                        if(empresa.Servico != TipoAplicativo.Nfse)
                        {
                            if(string.IsNullOrEmpty(empresa.FTPPastaAutorizados))
                            {
                                erro = "Informe a pasta do FTP de destino dos autorizados" + xNomeCNPJ;
                                validou = false;
                            }
                        }
                        else
                            if(string.IsNullOrEmpty(empresa.FTPPastaRetornos))
                            {
                                erro = "Informe a pasta do FTP de destino dos retornos" + xNomeCNPJ;
                                validou = false;
                            }
                    }

                    #endregion Verificar se tem alguma pasta em branco

                    #region Verificar se o certificado foi informado

                    if(validarCertificado && empresa.UsaCertificado && validou)
                    {
                        if(empresa.CertificadoInstalado && empresa.CertificadoDigitalThumbPrint.Equals(string.Empty))
                        {
                            erro = "Selecione o certificado digital a ser utilizado na autenticação dos serviços." + xNomeCNPJ;
                            validou = false;
                        }
                        if(!empresa.CertificadoInstalado && validou)
                        {
                            if(empresa.CertificadoArquivo.Equals(string.Empty))
                            {
                                erro = "Informe o local de armazenamento do certificado digital a ser utilizado na autenticação dos serviços." + xNomeCNPJ;
                                validou = false;
                            }
                            else if(!File.Exists(empresa.CertificadoArquivo))
                            {
                                erro = "Arquivo do certificado digital a ser utilizado na autenticação dos serviços não foi encontrado." + xNomeCNPJ;
                                validou = false;
                            }
                            else if(empresa.CertificadoSenha.Equals(string.Empty))
                            {
                                erro = "Informe a senha do certificado digital a ser utilizado na autenticação dos serviços." + xNomeCNPJ;
                                validou = false;
                            }
                            else
                            {
                                try
                                {
                                    using(var fs = new FileStream(empresa.CertificadoArquivo, FileMode.Open, FileAccess.Read))
                                    {
                                        var buffer = new byte[fs.Length];
                                        fs.Read(buffer, 0, buffer.Length);
                                        empresa.X509Certificado = new X509Certificate2(buffer, empresa.CertificadoSenha);
                                    }
                                }
                                catch(System.Security.Cryptography.CryptographicException ex)
                                {
                                    erro = ex.Message + "." + xNomeCNPJ;
                                    validou = false;
                                }
                                catch(Exception ex)
                                {
                                    erro = ex.Message + "." + xNomeCNPJ;
                                    validou = false;
                                }
                            }
                        }
                    }

                    #endregion Verificar se o certificado foi informado

                    #region Verificar se as pastas informadas existem

                    if(validou)
                    {
                        // O cadastro guarda a pasta-base, mesmo quando o usuário seleciona a subpasta dados.
                        var pastaConfigUniDanfe = empresa.PastaConfigUniDanfe.Replace("\r\n", "").Trim();
                        while(pastaConfigUniDanfe.EndsWith(@"\dados", StringComparison.OrdinalIgnoreCase))
                        {
                            var pastaBase = Path.GetDirectoryName(pastaConfigUniDanfe);
                            if(string.IsNullOrEmpty(pastaBase))
                                break;

                            pastaConfigUniDanfe = pastaBase;
                        }
                        empresa.PastaConfigUniDanfe = pastaConfigUniDanfe;

                        if(empresa.PastaXmlEnvio.ToLower().EndsWith("geral"))
                        {
                            erro = "Pasta de envio não pode terminar com a subpasta 'geral'." + xNomeCNPJ;
                            validou = false;
                        }
                        else if(empresa.PastaXmlEmLote.ToLower().EndsWith("geral"))
                        {
                            erro = "Pasta de envio em lote não pode terminar com a subpasta 'geral'." + xNomeCNPJ;
                            validou = false;
                        }
                        else if(empresa.PastaValidar.ToLower().EndsWith("geral"))
                        {
                            erro = "Pasta de validação não pode terminar com a subpasta 'geral'." + xNomeCNPJ;
                            validou = false;
                        }
                        else if(empresa.PastaXmlEnvio.ToLower().EndsWith("temp"))
                        {
                            erro = "Pasta de envio não pode terminar com a subpasta 'temp'." + xNomeCNPJ;
                            validou = false;
                        }
                        else if(empresa.PastaXmlEmLote.ToLower().EndsWith("temp"))
                        {
                            erro = "Pasta de envio em lote não pode terminar com a subpasta 'temp'." + xNomeCNPJ;
                            validou = false;
                        }
                        else if(empresa.PastaValidar.ToLower().EndsWith("temp"))
                        {
                            erro = "Pasta de validação não pode terminar com a subpasta 'temp'." + xNomeCNPJ;
                            validou = false;
                        }
                        else if(empresa.PastaXmlErro.ToLower().EndsWith("temp"))
                        {
                            erro = "Pasta de XML's com erro na tentativa de envio não pode terminar com a subpasta 'temp'." + xNomeCNPJ;
                            validou = false;
                        }

#if f

                        if (validou)
                        {
                            diretorios.Clear(); mensagens.Clear();
                            diretorios.Add(empresa.PastaXmlEnvio.Trim()); mensagens.Add("A pasta de envio dos arquivos XML informada não existe.");
                            diretorios.Add(empresa.PastaXmlRetorno.Trim()); mensagens.Add("A pasta de retorno dos arquivos XML informada não existe.");
                            diretorios.Add(empresa.PastaXmlErro.Trim()); mensagens.Add("A pasta para arquivamento temporário dos arquivos XML com erro informada não existe.");
                            diretorios.Add(empresa.PastaValidar.Trim()); mensagens.Add("A pasta para validação de XML´s informada não existe.");
                            if (empresa.Servico != TipoAplicativo.Nfse)
                            {
                                diretorios.Add(empresa.PastaXmlEnviado.Trim()); mensagens.Add("A pasta para arquivamento dos arquivos XML enviados informada não existe.");
                                diretorios.Add(empresa.PastaBackup.Trim()); mensagens.Add("A pasta para backup dos XML enviados informada não existe.");
                                diretorios.Add(empresa.PastaDownloadNFeDest.Trim()); mensagens.Add("A pasta para arquivamento das NFe de destinatários informada não existe.");
                                diretorios.Add(empresa.PastaXmlEmLote.Trim()); mensagens.Add("A pasta de envio das notas fiscais eletrônicas em lote informada não existe.");
                                diretorios.Add(empresa.PastaDanfeMon.Trim()); mensagens.Add("A pasta informada para gravação do XML da NFe para o DANFeMon não existe.");
                                diretorios.Add(empresa.PastaExeUniDanfe.Trim()); mensagens.Add("A pasta do executável do UniDANFe informada não existe.");
                                diretorios.Add(empresa.PastaConfigUniDanfe.Trim()); mensagens.Add("A pasta do arquivo de configurações do UniDANFe informada não existe.");
                            }

                            for (int b = 0; b < diretorios.Count; b++)
                            {
                                if (!string.IsNullOrEmpty(diretorios[b]))
                                {
                                    if (!Directory.Exists(diretorios[b]))
                                    {
                                        if (empresa.CriaPastasAutomaticamente)
                                        {
                                            Directory.CreateDirectory(diretorios[b]);
                                        }
                                        else
                                        {
                                            erro = mensagens[b].Trim() + xNomeCNPJ;
                                            validou = false;
                                            break;
                                        }
                                    }
                                }
                            }
                        }
#endif

                        #region Criar pasta Temp dentro da pasta de envio, envio em lote e validar

                        //Criar pasta Temp dentro da pasta de envio, envio em Lote e Validar. Wandrey 03/08/2011
                        if(validou)
                        {
                            if(Directory.Exists(empresa.PastaXmlEnvio.Trim()))
                            {
                                if(!Directory.Exists(empresa.PastaXmlEnvio.Trim() + "\\Temp"))
                                {
                                    Directory.CreateDirectory(empresa.PastaXmlEnvio.Trim() + "\\Temp");
                                }
                            }

                            if(Directory.Exists(empresa.PastaXmlEmLote.Trim()))
                            {
                                if(!Directory.Exists(empresa.PastaXmlEmLote.Trim() + "\\Temp"))
                                {
                                    Directory.CreateDirectory(empresa.PastaXmlEmLote.Trim() + "\\Temp");
                                }
                            }

                            if(Directory.Exists(empresa.PastaValidar.Trim()))
                            {
                                if(!Directory.Exists(empresa.PastaValidar.Trim() + "\\Temp"))
                                {
                                    Directory.CreateDirectory(empresa.PastaValidar.Trim() + "\\Temp");
                                }
                            }
                        }

                        #endregion Criar pasta Temp dentro da pasta de envio, envio em lote e validar
                    }

                    #endregion Verificar se as pastas informadas existem

                    #region Verificar se as pastas configuradas do unidanfe estão corretas

                    if(validou)
                    {
                        if(empresa.PastaExeUniDanfe.Trim() != string.Empty)
                        {
                            if(!File.Exists(empresa.PastaExeUniDanfe + "\\unidanfe.exe"))
                            {
                                erro = "O executável do UniDANFe não foi localizado na pasta informada." + xNomeCNPJ;
                                validou = false;
                            }
                        }

                        if(validou && empresa.PastaConfigUniDanfe.Trim() != string.Empty)
                        {
                            //Verificar a existência o arquivo de configuração
                            if(!File.Exists(Path.Combine(empresa.PastaConfigUniDanfe, "dados", "ConfigUD.tps")))
                            {
                                erro = "O arquivo de configuração do UniDANFe não foi localizado na pasta informada." + xNomeCNPJ;
                                validou = false;
                            }
                        }
                    }

                    #endregion Verificar se as pastas configuradas do unidanfe estão corretas

                    #region Verificar se o IDToken informado é menor que 6 caracteres

                    if(!string.IsNullOrEmpty(empresa.TokenCSC) && empresa.TokenCSC.Length < 6)
                    {
                        erro = "O IDToken deve ter 6 caracteres." + xNomeCNPJ;
                        validou = false;
                    }

                    #endregion Verificar se o IDToken informado é menor que 6 caracteres
                }
            }

            #region Ticket: #110

            /* Validar se já existe uma instancia utilizando estes diretórios
             * Marcelo
             * 03/06/2013
             */
            if(validou)
            {
                //Se encontrar algum arquivo de lock nos diretórios, não permitir que seja executado
                try
                {
                    Empresas.CanRun(empresaValidada);
                }
                catch(Components.Exceptions.AppJaExecutando ex)
                {
                    erro = ex.Message;
                }

                validou = string.IsNullOrEmpty(erro);
            }

            #endregion Ticket: #110

            if(!validou)
            {
                throw new Exception(erro);
            }
        }

        #endregion ValidarConfig()

        #region ReconfigurarUniNFe()

        /// <summary>
        /// Método responsável por reconfigurar automaticamente o UniNFe a partir de um XML com as
        /// informações necessárias.
        /// O Método grava um arquivo na pasta de retorno do UniNFe com a informação se foi bem
        /// sucedida a reconfiguração ou não.
        /// </summary>
        /// <param name="cArquivoXml">Nome e pasta do arquivo de configurações gerado pelo ERP para atualização das configurações do uninfe</param>
        public void ReconfigurarUniNFe(string cArquivoXml) => ReconfigurarUniNFe(cArquivoXml, out _, out _);

        internal void ReconfigurarUniNFe(string cArquivoXml, out bool reiniciarMonitores, out Empresa empresaRecarregada,
            Action<Empresa> antesDeReativarEmpresa = null)
        {
            reiniciarMonitores = true;
            empresaRecarregada = null;
            var empOrigem = Empresas.FindEmpresaByThread();
            var emp = empOrigem;

            var cStat = "";
            var xMotivo = "";
            var lErro = false;
            var lEncontrouTag = false;
            var alterandoCadastro = false;
            var extensao = Path.GetExtension(cArquivoXml);
            var formatoTxt = string.Equals(extensao, ".txt", StringComparison.OrdinalIgnoreCase);
            var restaurarEmpresas = !string.Equals(extensao, ".xml", StringComparison.OrdinalIgnoreCase);
            var alterouConfiguracaoGeral = false;
            var reativouEmpresa = false;
            Empresa empresaDaPasta = null;
            Empresa empresaParaRetorno = null;
            Empresa empresaAlterada = null;

            try
            {
                var cadastradas = Empresas.Configuracoes;
                if(!restaurarEmpresas && empOrigem >= 0 && empOrigem < cadastradas.Count)
                {
                    empresaDaPasta = cadastradas[empOrigem];
                }

                /*
                    Bug #171857 - Problema ao tentar alterar as configurações do uninfe através do arquivo de configuração (altConfUniNFe)
                                  "Quando a senha do certificado possui um '&' gera erro"
                */

                AjusteEComercial(cArquivoXml);

                if(!formatoTxt && ExcluirEmpresa(cArquivoXml, ref restaurarEmpresas))
                {
                    cStat = "1";
                    xMotivo = "Empresa excluída com sucesso";
                    lErro = false;

                    ConfiguracaoApp.CarregarDados();
                    Empresas.CarregaConfiguracao();
                }
                else
                {
                    // Mantém o cadastro estável entre a captura do rascunho e a gravação das mudanças do ERP.
                    Monitor.Enter(Empresa.BloqueioGravacaoConfiguracao, ref alterandoCadastro);
                    emp = CadastrarEmpresa(cArquivoXml, emp, ref restaurarEmpresas);
                    var empresaAnterior = Empresas.Configuracoes[emp];
                    var empresa = empresaAnterior.CapturarConfiguracaoAACBS();
                    var somenteEmpresaAlterada = !restaurarEmpresas;
                    empresaAlterada = somenteEmpresaAlterada ? empresaAnterior : null;

                    ///
                    /// danasa - 12/2019
                    /// Salva o serviço porque se o usuario informar novamente a tag->Servico
                    /// e esta tag for diferente da tag->Servico da chave, evitamos erro
                    ///
                    var currServico = empresa.Servico;
                    var checarCNPJCPFCertificado = false;

                    if(formatoTxt)
                    {
                        #region Formato TXT

                        var cLinhas = Functions.LerArquivo(cArquivoXml);

                        lEncontrouTag = Functions.PopulateClasse(empresa, cLinhas);

                        foreach(var texto in cLinhas)
                        {
                            var dados = texto.Split('|');
                            var nElementos = dados.GetLength(0);
                            if(nElementos <= 1)
                            {
                                continue;
                            }

                            switch(dados[0].ToLower())
                            {
                                case "proxy": //Se a tag <Proxy> existir ele pega o novo conteúdo
                                    ConfiguracaoApp.Proxy = (nElementos == 2 ? Convert.ToBoolean(dados[1].Trim()) : false);
                                    lEncontrouTag = true;
                                    break;

                                case "proxyservidor": //Se a tag <ProxyServidor> existir ele pega o novo conteúdo
                                    ConfiguracaoApp.ProxyServidor = (nElementos == 2 ? dados[1].Trim() : "");
                                    lEncontrouTag = true;
                                    break;

                                case "proxyusuario": //Se a tag <ProxyUsuario> existir ele pega o novo conteúdo
                                    ConfiguracaoApp.ProxyUsuario = (nElementos == 2 ? dados[1].Trim() : "");
                                    lEncontrouTag = true;
                                    break;

                                case "proxysenha": //Se a tag <ProxySenha> existir ele pega o novo conteúdo
                                    ConfiguracaoApp.ProxySenha = (nElementos == 2 ? dados[1].Trim() : "");
                                    lEncontrouTag = true;
                                    break;

                                case "proxyporta": //Se a tag <ProxyPorta> existir ele pega o novo conteúdo
                                    ConfiguracaoApp.ProxyPorta = (nElementos == 2 ? Convert.ToInt32("0" + dados[1].Trim()) : 0);
                                    lEncontrouTag = true;
                                    break;

                                case "checarconexaointernet": //Se a tag <ChecarConexaoInternet> existir ele pega o novo conteúdo
                                    ConfiguracaoApp.ChecarConexaoInternet = (nElementos == 2 ? Convert.ToBoolean(dados[1].Trim()) : true);
                                    lEncontrouTag = true;
                                    break;

                                case "gravarlogoperacaorealizada":
                                    ConfiguracaoApp.GravarLogOperacoesRealizadas = (nElementos == 2 ? Convert.ToBoolean(dados[1].Trim()) : true);
                                    lEncontrouTag = true;
                                    break;

                                case "senhaconfig": //Se a tag <senhaconfig> existir ele pega o novo conteúdo
                                    ConfiguracaoApp.SenhaConfig = Functions.GerarMD5((nElementos == 2 ? dados[1].Trim() : ""));
                                    lEncontrouTag = true;
                                    break;

                                case "checarcnpjcpfcertificado":
                                    checarCNPJCPFCertificado = (nElementos == 2 ? Convert.ToBoolean(dados[1].Trim()) : false);
                                    lEncontrouTag = true;
                                    break;
                            }
                        }

                        #endregion Formato TXT
                    }
                    else
                    {
                        #region Formato XML

                        var doc = new XmlDocument();
                        try
                        {
                            doc.Load(cArquivoXml);
                        }
                        catch
                        {
                            doc.LoadXml(System.IO.File.ReadAllText(cArquivoXml, System.Text.Encoding.UTF8));
                        }

                        var ConfUniNfeList = doc.GetElementsByTagName("altConfUniNFe");

                        foreach(XmlNode ConfUniNfeNode in ConfUniNfeList)
                        {
                            var ConfUniNfeElemento = (XmlElement)ConfUniNfeNode;
                            lEncontrouTag = Functions.PopulateClasse(empresa, ConfUniNfeElemento);

                            //Se a tag <Proxy> existir ele pega o novo conteúdo
                            if(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.Proxy.ToString()).Count != 0)
                            {
                                ConfiguracaoApp.Proxy = Convert.ToBoolean(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.Proxy.ToString())[0].InnerText);
                                lEncontrouTag = alterouConfiguracaoGeral = true;
                            }
                            //Se a tag <ProxyServidor> existir ele pega o novo conteúdo
                            if(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.ProxyServidor.ToString()).Count != 0)
                            {
                                ConfiguracaoApp.ProxyServidor = ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.ProxyServidor.ToString())[0].InnerText;
                                lEncontrouTag = alterouConfiguracaoGeral = true;
                            }
                            //Se a tag <ProxyUsuario> existir ele pega o novo conteúdo
                            if(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.ProxyUsuario.ToString()).Count != 0)
                            {
                                ConfiguracaoApp.ProxyUsuario = ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.ProxyUsuario.ToString())[0].InnerText;
                                lEncontrouTag = alterouConfiguracaoGeral = true;
                            }
                            //Se a tag <ProxySenha> existir ele pega o novo conteúdo
                            if(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.ProxySenha.ToString()).Count != 0)
                            {
                                ConfiguracaoApp.ProxySenha = ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.ProxySenha.ToString())[0].InnerText;
                                lEncontrouTag = alterouConfiguracaoGeral = true;
                            }
                            //Se a tag <ProxyPorta> existir ele pega o novo conteúdo
                            if(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.ProxyPorta.ToString()).Count != 0)
                            {
                                ConfiguracaoApp.ProxyPorta = Convert.ToInt32("0" + ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.ProxyPorta.ToString())[0].InnerText);
                                lEncontrouTag = alterouConfiguracaoGeral = true;
                            }
                            //Se a tag <ChecarConexaoInternet> existir ele pega o novo conteúdo
                            if(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.ChecarConexaoInternet.ToString()).Count != 0)
                            {
                                ConfiguracaoApp.ChecarConexaoInternet = Convert.ToBoolean(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.ChecarConexaoInternet.ToString())[0].InnerText);
                                lEncontrouTag = alterouConfiguracaoGeral = true;
                            }
                            if(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.GravarLogOperacaoRealizada.ToString()).Count != 0)
                            {
                                ConfiguracaoApp.GravarLogOperacoesRealizadas = Convert.ToBoolean(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.GravarLogOperacaoRealizada.ToString())[0].InnerText);
                                lEncontrouTag = alterouConfiguracaoGeral = true;
                            }
                            //Se a tag <SenhaConfig> existir ele pega no novo conteúdo
                            if(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.SenhaConfig.ToString()).Count != 0)
                            {
                                if(!string.IsNullOrEmpty(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.SenhaConfig.ToString())[0].InnerText))
                                {
                                    ConfiguracaoApp.SenhaConfig = Functions.GerarMD5(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.SenhaConfig.ToString())[0].InnerText);
                                }
                                else
                                {
                                    ConfiguracaoApp.SenhaConfig = "";
                                }
                                lEncontrouTag = alterouConfiguracaoGeral = true;
                            }
                            //Se a tag <ConfirmaSaida> existir ele pega novo conteúdo
                            if(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.ConfirmaSaida.ToString()).Count != 0)
                            {
                                ConfiguracaoApp.Proxy = Convert.ToBoolean(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.ConfirmaSaida.ToString())[0].InnerText);
                                lEncontrouTag = alterouConfiguracaoGeral = true;
                            }
                            if(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.AppID.ToString()).Count != 0)
                            {
                                ConfiguracaoApp.Secret = ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.AppID.ToString())[0].InnerText;
                                lEncontrouTag = true;
                            }
                            if(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.Secret.ToString()).Count != 0)
                            {
                                ConfiguracaoApp.Secret = ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.Secret.ToString())[0].InnerText;
                                lEncontrouTag = true;
                            }

                            if(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.ChecarCNPJCPFCertificado.ToString()).Count != 0)
                            {
                                checarCNPJCPFCertificado = Convert.ToBoolean(ConfUniNfeElemento.GetElementsByTagName(NfeConfiguracoes.ChecarCNPJCPFCertificado.ToString())[0].InnerText);
                            }
                        }

                        #endregion Formato XML
                    }
                    empresa.Servico = currServico;

                    if(lEncontrouTag)
                    {
                        if(ConfiguracaoApp.Proxy &&
                            (ConfiguracaoApp.ProxyPorta == 0 ||
                            string.IsNullOrEmpty(ConfiguracaoApp.ProxyServidor) ||
                            string.IsNullOrEmpty(ConfiguracaoApp.ProxyUsuario) ||
                            string.IsNullOrEmpty(ConfiguracaoApp.ProxySenha)))
                        {
                            throw new Exception(NFeStrConstants.proxyError);
                        }
                        Empresas.ValidarArquivoConfiguracaoExclusivo(empresa, empresaAnterior);
                        empresa.RemoveEndSlash();
                        empresa.FixAbsolutePath();
                        empresa.CriarPastasDaEmpresa();

                        //Se o certificado digital for o instalado no windows, vamos tentar buscar ele no repositório para ver se existe.
                        if(empresa.CertificadoInstalado)
                        {
                            empresa.X509Certificado = empresa.BuscaConfiguracaoCertificado();
                            if(empresa.X509Certificado == null)
                            {
                                throw new Exception("Certificado digital válido, com chave privada para assinatura, não foi localizado no repositório do Windows.");
                            }

                            empresa.CertificadoDigitalThumbPrint = empresa.X509Certificado.Thumbprint;
                        }
                        else
                        {
                            empresa.X509Certificado = empresa.BuscaConfiguracaoCertificado();
                        }

                        if(!string.IsNullOrEmpty(ConfiguracaoApp.AppID) || !string.IsNullOrEmpty(ConfiguracaoApp.Secret))
                        {
                            empresa.AppID = ConfiguracaoApp.AppID;
                            empresa.Secret = ConfiguracaoApp.Secret;
                        }

                        if(checarCNPJCPFCertificado)
                        {
                            var certificadoSubject = string.Empty;
                            var cmp = new ConfiguracaoApp();

                            if(!cmp.EhIgualDocumento(empresa.X509Certificado.Subject, empresa.CNPJ))
                            {
                                throw new Exception(
                                    "CNPJ/CPF do certificado configurado é diferente do CNPJ/CPF cadastrado. " +
                                    "Configuração abortada.");
                            }
                        }

                        ///
                        /// salva a configuracao da empresa
                        ///

                        var mudouIdentificacao = empresa.CNPJ != empresaAnterior.CNPJ || empresa.Nome != empresaAnterior.Nome;
                        var configuracaoAnterior = somenteEmpresaAlterada && mudouIdentificacao
                            ? empresaAnterior.CapturarConfiguracaoAACBS()
                            : null;
                        if(somenteEmpresaAlterada && empresaAnterior.ConfiguracaoAusente)
                        {
                            antesDeReativarEmpresa?.Invoke(empresaAnterior);
                        }

                        empresa.SalvarConfiguracao(false, true, empresaAnterior, preservarConfiguracaoAACBS: true,
                            somenteEmpresaAlterada: somenteEmpresaAlterada);

                        /// salva o arquivo da lista de empresas
                        try
                        {
                            GravarArqEmpresas();
                        }
                        catch when(configuracaoAnterior != null)
                        {
                            // O retorno ainda usa a configuração publicada na tentativa de gravação.
                            empresaParaRetorno = empresa;
                            empresaAnterior.RestaurarIdentificacaoPorArquivo(configuracaoAnterior);
                            throw;
                        }

                        /// salva as configuracoes gerais
                        GravarConfigGeral(true);

                        if(somenteEmpresaAlterada && empresaAnterior.ConfiguracaoAusente)
                        {
                            Empresas.RestabelecerLockDaEmpresa(empresaAnterior, reativarEmpresa: true);
                            reativouEmpresa = !empresaAnterior.ConfiguracaoAusente;
                        }

                        cStat = "1";
                        xMotivo = "Configuração do " + Propriedade.NomeAplicacao + " alterada com sucesso";
                        lErro = false;
                    }
                    else
                    {
                        cStat = "2";
                        xMotivo = "Ocorreu uma falha ao tentar alterar a configuracao do " + Propriedade.NomeAplicacao + ": Nenhuma tag padrão de configuração foi localizada no XML";
                        lErro = true;
                    }
                }
            }
            catch(Exception ex)
            {
                // Se o XML está incompleto, a pasta identifica o cadastro a recuperar após o retorno.
                if(ex is XmlException && !restaurarEmpresas && empresaAlterada == null)
                {
                    empresaAlterada = empresaDaPasta;
                }

                cStat = "2";
                xMotivo = "Ocorreu uma falha ao tentar alterar a configuracao do " + Propriedade.NomeAplicacao + ": " + ex.Message;
                lErro = true;
            }
            finally
            {
                if(alterandoCadastro)
                {
                    Monitor.Exit(Empresa.BloqueioGravacaoConfiguracao);
                }
            }

            try
            {
                //Gravar o XML de retorno com a informação do sucesso ou não na reconfiguração
                var arqInfo = new FileInfo(cArquivoXml);
                var pastaRetorno = string.Empty;
                if(arqInfo.DirectoryName.ToLower().Trim() == Propriedade.PastaGeralTemporaria.ToLower().Trim())
                {
                    pastaRetorno = Propriedade.PastaGeralRetorno;
                }
                else
                {
                    pastaRetorno = (empresaParaRetorno ?? Empresas.Configuracoes[emp]).PastaXmlRetorno;
                    ///
                    /// se der erro na atualizacao e se for solicitada a alteracao da pasta de retorno,
                    /// verificamos se ainda assim ela existe
                    ///
                    /// Nao existindo, gravamos o retorno na pasta de retorno do UniNFe
                    ///
                    if(!Directory.Exists(pastaRetorno) && lErro)
                    {
                        pastaRetorno = Propriedade.PastaGeralRetorno;
                    }
                }

                string nomeArqRetorno;
                var EXT = Propriedade.Extensao(Propriedade.TipoEnvio.AltCon);
                if(formatoTxt)
                {
                    nomeArqRetorno = Functions.ExtrairNomeArq(cArquivoXml, EXT.EnvioTXT) + EXT.RetornoTXT;
                }
                else
                {
                    nomeArqRetorno = Functions.ExtrairNomeArq(cArquivoXml, EXT.EnvioXML) + EXT.RetornoXML;
                }

                var cArqRetorno = pastaRetorno + "\\" + nomeArqRetorno;

                try
                {
                    var oArqRetorno = new FileInfo(cArqRetorno);
                    if(oArqRetorno.Exists == true)
                    {
                        oArqRetorno.Delete();
                    }

                    if(formatoTxt)
                    {
                        File.WriteAllText(cArqRetorno, "cStat|" + cStat + "\r\nxMotivo|" + xMotivo + "\r\n");
                    }
                    else
                    {
                        var thumbprint = emp >= 0 && emp < Empresas.Configuracoes.Count
                            ? (empresaParaRetorno ?? Empresas.Configuracoes[emp]).CertificadoDigitalThumbPrint
                            : null;
                        var xml = new XDocument(new XDeclaration("1.0", "utf-8", null),
                                                new XElement("retAltConfUniNFe",
                                                    new XElement(TpcnResources.cStat.ToString(), cStat),
                                                    new XElement(TpcnResources.xMotivo.ToString(), xMotivo),
                                                    new XElement("CertificadoDigitalThumbPrint", thumbprint)));
                        xml.Save(cArqRetorno);
                    }
                }
                catch(Exception ex)
                {
                    //Ocorreu erro na hora de gerar o arquivo de erro para o ERP
                    ///
                    /// danasa 8-2009
                    ///
                    var oAux = new Auxiliar();
                    oAux.GravarArqErroERP(Path.GetFileNameWithoutExtension(cArqRetorno) + ".err",
                        xMotivo + Environment.NewLine + ex.Message, empOrigem == emp ? empresaParaRetorno : null);
                }
            }
            finally
            {
                reiniciarMonitores = restaurarEmpresas || (!lErro && !reativouEmpresa);
                empresaRecarregada = reiniciarMonitores ? null : empresaAlterada;

                // A alteração por XML de empresa existente preserva o cadastro ativo ao descartar o rascunho.
                if(lErro && restaurarEmpresas)
                {
                    ConfiguracaoApp.CarregarDados();
                    Empresas.CarregaConfiguracao();

                    #region Ticket: #110

                    Empresas.CreateLockFile(true);

                    #endregion Ticket: #110
                }
                else if(lErro && empresaAlterada != null)
                {
                    lock(Empresa.BloqueioGravacaoConfiguracao)
                    {
                        try
                        {
                            if(alterouConfiguracaoGeral)
                            {
                                CarregarConfiguracaoGeral();
                            }

                            if(empresaAlterada.ConfiguracaoAusente)
                            {
                                antesDeReativarEmpresa?.Invoke(empresaAlterada);
                            }

                            Empresas.RecarregarEmpresa(empresaAlterada);
                        }
                        catch(Exception ex)
                        {
                            Auxiliar.WriteLog("Não foi possível recarregar a configuração da empresa alterada. " + ex.Message, false, true);
                        }

                        try
                        {
                            Empresas.RestabelecerLockDaEmpresa(empresaAlterada);
                        }
                        catch(Exception ex)
                        {
                            Auxiliar.WriteLog("Não foi possível restabelecer o lock da empresa alterada. " + ex.Message, false, true);
                        }
                    }
                }

                try
                {
                    //Deletar o arquivo de configurações automáticas gerado pelo ERP
                    Functions.DeletarArquivo(cArquivoXml);
                }
                catch
                {
                    //Não vou fazer nada, so trato a exceção para evitar fechar o aplicativo. Wandrey 09/03/2010
                }
            }
        }

        /// <summary>
        /// Ajusta o arquivo de configuração do UniNFe para evitar erro de "&" no arquivo XML
        /// </summary>
        /// <param name="cArquivoXml">Caminho do arquivo xml</param>
        private static void AjusteEComercial(string cArquivoXml)
        {
            var conteudoCorrigido = default(string);

            using(var reader = new StreamReader(cArquivoXml))
            {
                var conteudo = reader.ReadToEnd();
                conteudoCorrigido = conteudo.Replace("&", "&amp;");
            }

            using(var writer = new StreamWriter(cArquivoXml))
            {
                writer.Write(conteudoCorrigido);
            }
        }

        #endregion ReconfigurarUniNFe()

        #region ExcluirEmpresa

        /// <summary>
        /// Excluir a empresa e suas configurações
        /// </summary>
        /// <param name="arquivoXml">Nome e pasta do arquivo de configurações gerado pelo ERP para atualização das configurações do uninfe</param>
        /// <returns>
        /// S - Excluido com sucesso.
        /// E - Erro durante a exclusão.
        /// N - Não teve solicitação de exclusão no XML.
        /// </returns>
        private bool ExcluirEmpresa(string arquivoXml, ref bool restaurarEmpresas)
        {
            var retorna = false;

            try
            {
                var doc2 = new XmlDocument();
                doc2.Load(arquivoXml);

                var altConfUniNFeList = doc2.GetElementsByTagName("altConfUniNFe");
                if(altConfUniNFeList.Count > 0)
                {
                    var altConfUniNFeElement = (XmlElement)altConfUniNFeList[0];

                    if(altConfUniNFeElement.GetElementsByTagName("DadosEmpresa").Count > 0)
                    {
                        var dadosEmpresaElement = (XmlElement)altConfUniNFeElement.GetElementsByTagName("DadosEmpresa")[0];
                        if(dadosEmpresaElement.GetElementsByTagName("ExcluirEmpresa").Count > 0)
                        {
                            var excluir = Convert.ToBoolean(dadosEmpresaElement.GetElementsByTagName("ExcluirEmpresa")[0].InnerText);
                            if(excluir)
                            {
                                try
                                {
                                    var cnpj = dadosEmpresaElement.GetAttribute("CNPJ");
                                    var servico = dadosEmpresaElement.GetAttribute("Servico");
                                    var _empresa = Empresas.FindConfEmpresa(cnpj, EnumHelper.StringToEnum<TipoAplicativo>(servico));
                                    if(_empresa != null)
                                    {
                                        restaurarEmpresas = true;
                                        Empresas.Configuracoes.Remove(_empresa);
                                        new ConfiguracaoApp().GravarArqEmpresas();

                                        retorna = true;
                                    }
                                    else
                                    {
                                        throw new Exception("Empresa não localizada (" + cnpj + "). Exclusão não foi efetuada.");
                                    }
                                }
                                catch
                                {
                                    throw;
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return retorna;
        }

        #endregion ExcluirEmpresa

        #region RemoveEndSlash

        /// <summary>
        /// Remover barra invertida no final do caminho da pasta.
        /// </summary>
        /// <param name="value">Pasta para analisar e remover barra no final do caminho</param>
        /// <returns>Pasta sem a barra no final</returns>
        public static string RemoveEndSlash(string value) => RemoveEndSlash(value, preservarRaiz: false);

        /// <summary>Normaliza o caminho e, quando solicitado, preserva a barra que identifica a raiz.</summary>
        internal static string RemoveEndSlash(string value, bool preservarRaiz)
        {
            if(!string.IsNullOrEmpty(value))
            {
                value = new DirectoryInfo(value).FullName;
                if(!preservarRaiz || value.Length > Path.GetPathRoot(value).Length)
                {
                    value = value.TrimEnd('\\');
                }
            }
            else
            {
                value = string.Empty;
            }

            return value.Replace("\r\n", "").Trim();
        }

        #endregion RemoveEndSlash

        #region FixAbsolutePath()

        /// <summary>
        /// Pasta para analisar o caminho absoluto
        /// </summary>
        /// <param name="pasta">Pasta a ser analisada</param>
        /// <returns>Retorna o caminho completo, com a unidade, se for o caso.</returns>
        public static string FixAbsolutePath(string pasta)
        {
            // Se o caminho for nulo ou vazio, retorna como está
            if(string.IsNullOrWhiteSpace(pasta))
            {
                return pasta;
            }

            // Verifica se o caminho é absoluto ou é um caminho de rede UNC
            if(Path.IsPathRooted(pasta) || pasta.StartsWith(@"\\"))
            {
                // Retorna o caminho como está, pois já é válido
                return Path.GetFullPath(pasta);
            }

            // Se não for absoluto nem UNC, assume que o caminho é relativo e adiciona "C:\"
            pasta = Path.Combine(@"C:\", pasta.TrimStart('\\'));

            // Retorna o caminho corrigido como absoluto
            return Path.GetFullPath(pasta);
        }

        internal static bool CaminhosIguais(string primeiro, string segundo)
        {
            if(string.IsNullOrWhiteSpace(primeiro) || string.IsNullOrWhiteSpace(segundo))
            {
                return false;
            }

            var caminho1 = Path.GetFullPath(primeiro).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            var caminho2 = Path.GetFullPath(segundo).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            return string.Equals(caminho1, caminho2, StringComparison.OrdinalIgnoreCase);
        }

        #endregion FixAbsolutePath()

        #region CadastrarEmpresa()

        private int CadastrarEmpresa(string arqXML, int emp, ref bool restaurarEmpresas)
        {
            var cnpj = "";
            var nomeEmp = "";
            var servico = "";
            var temEmpresa = false;

            if(Path.GetExtension(arqXML).ToLower() == ".xml")
            {
                var doc = new XmlDocument();
                doc.Load(arqXML);

                var dadosEmpresa = (XmlElement)doc.GetElementsByTagName("DadosEmpresa")[0];

                if(dadosEmpresa != null)
                {
                    #region Nome da empresa

                    if(dadosEmpresa.GetElementsByTagName("Nome")[0] != null)
                    {
                        nomeEmp = dadosEmpresa.GetElementsByTagName("Nome")[0].InnerText;
                        temEmpresa = true;
                    }
                    else if(dadosEmpresa.GetElementsByTagName("nome")[0] != null)
                    {
                        nomeEmp = dadosEmpresa.GetElementsByTagName("nome")[0].InnerText;
                        temEmpresa = true;
                    }

                    #endregion Nome da empresa

                    #region CNPJ

                    if(!string.IsNullOrEmpty(dadosEmpresa.GetAttribute(TpcnResources.CNPJ.ToString())))
                    {
                        cnpj = dadosEmpresa.GetAttribute(TpcnResources.CNPJ.ToString());
                        temEmpresa = true;
                    }
                    else if(!string.IsNullOrEmpty(dadosEmpresa.GetAttribute("cnpj")))
                    {
                        cnpj = dadosEmpresa.GetAttribute("cnpj");
                        temEmpresa = true;
                    }
                    else if(!string.IsNullOrEmpty(dadosEmpresa.GetAttribute("Cnpj")))
                    {
                        cnpj = dadosEmpresa.GetAttribute("Cnpj");
                        temEmpresa = true;
                    }

                    #endregion CNPJ

                    #region Servico

                    if(!string.IsNullOrEmpty(dadosEmpresa.GetAttribute("Servico")))
                    {
                        servico = dadosEmpresa.GetAttribute("Servico");
                        temEmpresa = true;
                    }
                    else if(!string.IsNullOrEmpty(dadosEmpresa.GetAttribute("servico")))
                    {
                        servico = dadosEmpresa.GetAttribute("servico");
                        temEmpresa = true;
                    }

                    #endregion Servico
                }
            }
            else
            {
                var cLinhas = Functions.LerArquivo(arqXML);

                foreach(var texto in cLinhas)
                {
                    var dados = texto.Split('|');
                    var nElementos = dados.GetLength(0);
                    if(nElementos <= 1)
                    {
                        continue;
                    }

                    switch(dados[0].ToLower())
                    {
                        case "nome":
                            nomeEmp = dados[1].Trim();
                            temEmpresa = true;
                            break;

                        case "cnpj":
                            cnpj = dados[1].Trim();
                            temEmpresa = true;
                            break;

                        case "servico":
                            servico = dados[1].Trim();
                            temEmpresa = true;
                            break;
                    }
                }
            }

            if(temEmpresa)
            {
                if(string.IsNullOrEmpty(cnpj) || string.IsNullOrEmpty(nomeEmp) || string.IsNullOrEmpty(servico))
                {
                    throw new Exception("Não foi possível localizar os dados da empresa no arquivo de configuração. (CNPJ/Nome ou Tipo de Serviço)");
                }

                if(char.IsLetter(servico, 0))
                {
                    var lista = EnumHelper.ToStrings(typeof(TipoAplicativo));
                    if(!lista.Contains(servico))
                    {
                        throw new Exception(string.Format("Serviço deve ser ({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14} ou {15})",
                                                          EnumHelper.GetDescription(TipoAplicativo.Nfe),
                                                          EnumHelper.GetDescription(TipoAplicativo.Cte),
                                                          EnumHelper.GetDescription(TipoAplicativo.Nfse),
                                                          EnumHelper.GetDescription(TipoAplicativo.MDFe),
                                                          EnumHelper.GetDescription(TipoAplicativo.NFCe),
                                                          EnumHelper.GetDescription(TipoAplicativo.EFDReinf),
                                                          EnumHelper.GetDescription(TipoAplicativo.eSocial),
                                                          EnumHelper.GetDescription(TipoAplicativo.EFDReinfeSocial),
                                                          EnumHelper.GetDescription(TipoAplicativo.GNREeDARE),
                                                          EnumHelper.GetDescription(TipoAplicativo.Todos),
                                                          EnumHelper.GetDescription(TipoAplicativo.NF3e),
                                                          EnumHelper.GetDescription(TipoAplicativo.NFCom),
                                                          EnumHelper.GetDescription(TipoAplicativo.NFGas),
                                                          EnumHelper.GetDescription(TipoAplicativo.NFeABI),
                                                          EnumHelper.GetDescription(TipoAplicativo.BPe),
                                                          EnumHelper.GetDescription(TipoAplicativo.CIOT)));
                    }

                    ///
                    /// veio como 'NFe, NFCe, CTe, MDFe ou NFSe
                    /// converte para numero correspondente
                    servico = ((int)EnumHelper.StringToEnum<TipoAplicativo>(servico)).ToString();
                }
                else
                {
                    if(Array.IndexOf("0,1,2,3,4,6,7,8,9,10,11,12,13,14,15,16,17".Split(','), servico) < 0)
                    {
                        throw new Exception(string.Format("Serviço deve ser ({0} p/{1}, {2} p/{3}, {4} p/{5}, {6} p/{7}, {8} p/{9}, {10} p/{11}, {12} p/{13}, {14} p/{15}, {16} p/{17}, {18} p/{19}, {20} p/{21}, {22} p/{23}, {24} p/{25}, {26} p/{27}, {28} p/{29} ou {30} p/{31})",
                            (int)TipoAplicativo.Nfe, EnumHelper.GetDescription(TipoAplicativo.Nfe),
                            (int)TipoAplicativo.Cte, EnumHelper.GetDescription(TipoAplicativo.Cte),
                            (int)TipoAplicativo.Nfse, EnumHelper.GetDescription(TipoAplicativo.Nfse),
                            (int)TipoAplicativo.MDFe, EnumHelper.GetDescription(TipoAplicativo.MDFe),
                            (int)TipoAplicativo.NFCe, EnumHelper.GetDescription(TipoAplicativo.NFCe),
                            (int)TipoAplicativo.EFDReinf, EnumHelper.GetDescription(TipoAplicativo.EFDReinf),
                            (int)TipoAplicativo.eSocial, EnumHelper.GetDescription(TipoAplicativo.eSocial),
                            (int)TipoAplicativo.EFDReinfeSocial, EnumHelper.GetDescription(TipoAplicativo.EFDReinfeSocial),
                            (int)TipoAplicativo.GNREeDARE, EnumHelper.GetDescription(TipoAplicativo.GNREeDARE),
                            (int)TipoAplicativo.Todos, EnumHelper.GetDescription(TipoAplicativo.Todos),
                            (int)TipoAplicativo.NF3e, EnumHelper.GetDescription(TipoAplicativo.NF3e),
                            (int)TipoAplicativo.NFCom, EnumHelper.GetDescription(TipoAplicativo.NFCom),
                            (int)TipoAplicativo.NFGas, EnumHelper.GetDescription(TipoAplicativo.NFGas),
                            (int)TipoAplicativo.NFeABI, EnumHelper.GetDescription(TipoAplicativo.NFeABI),
                            (int)TipoAplicativo.BPe, EnumHelper.GetDescription(TipoAplicativo.BPe),
                            (int)TipoAplicativo.CIOT, EnumHelper.GetDescription(TipoAplicativo.CIOT)));
                    }
                }
                var tipoServico = (TipoAplicativo)Convert.ToInt16(servico);
                if(Empresas.FindConfEmpresa(cnpj.Trim(), tipoServico) == null)
                {
                    var empresa = new Empresa
                    {
                        CNPJ = cnpj.Trim(),
                        Nome = nomeEmp,
                        Servico = tipoServico,
                        AACBSIdentidadeTentativas = Guid.NewGuid().ToString("N")
                    };
                    Empresas.ValidarArquivoConfiguracaoExclusivo(empresa);
                    restaurarEmpresas = true;
                    Empresas.Configuracoes.Add(empresa);

                    //GravarArqEmpresas();  //tirado daqui pq ele somente grava quando a empresa for gravada com sucesso
                }

                return Empresas.FindConfEmpresaIndex(cnpj.Trim(), tipoServico);
            }
            else
            {
                return emp;
            }
        }

        #endregion CadastrarEmpresa()

        #region CertificadosInstalados()

        public void CertificadosInstalados(string arquivo)
        {
            var lConsultar = false;
            var lErro = false;
            var arqRet = Functions.ExtrairNomeArq(arquivo, Propriedade.Extensao(Propriedade.TipoEnvio.ConsCertificado).EnvioXML) +
                                  Propriedade.Extensao(Propriedade.TipoEnvio.ConsCertificado).RetornoXML;
            var tmp_arqRet = Path.Combine(Propriedade.PastaGeralTemporaria, arqRet);
            var cStat = "";
            var xMotivo = "";

            try
            {
                var doc = new XmlDocument();
                doc.Load(arquivo);

                foreach(XmlElement item in doc.DocumentElement)
                {
                    lConsultar = doc.DocumentElement.GetElementsByTagName("xServ")[0].InnerText.Equals("CONS-CERTIFICADO", StringComparison.InvariantCultureIgnoreCase);
                }

                if(lConsultar)
                {
                    using(var store = new X509Store("MY", StoreLocation.CurrentUser))
                    {
                        store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);
                        var collection = store.Certificates;
                        var collection1 = collection.Find(X509FindType.FindByTimeValid, DateTime.Now, false);
                        var collection2 = collection1.Find(X509FindType.FindByKeyUsage, X509KeyUsageFlags.DigitalSignature, false);

                        #region Cria XML de retorno

                        if(File.Exists(tmp_arqRet))
                        {
                            File.Delete(tmp_arqRet);
                        }

                        var RetCertificados = new XmlDocument();

                        XmlNode raiz = RetCertificados.CreateElement("Certificados");
                        RetCertificados.AppendChild(raiz);

                        RetCertificados.Save(tmp_arqRet);

                        #endregion Cria XML de retorno

                        #region Monta XML de Retorno com dados do Certificados Instalados

                        for(var i = 0; i < collection2.Count; i++)
                        {
                            if(!collection2[i].HasPrivateKey)
                            {
                                continue;
                            }

                            #region layout retorno

                            /*layout de retorno - Renan Borges
                            <Certificados>
                            <ThumbPrint ID="999...">
                            <Subject>XX...</Subject>
                            <ValidadeInicial>dd/dd/dddd</ValidadeInicial>
                            <ValidadeFinal>dd/dd/dddd</ValidadeFinal>
                            <A3>true</A3>
                            </Certificados>
                            */

                            #endregion layout retorno

                            var _X509Cert = collection2[i];

                            var docGerar = new XmlDocument();
                            docGerar.Load(tmp_arqRet);

                            XmlNode Registro = docGerar.CreateElement("ThumbPrint");
                            var IdThumbPrint = docGerar.CreateAttribute(TpcnResources.ID.ToString());
                            IdThumbPrint.Value = _X509Cert.Thumbprint.ToString();
                            Registro.Attributes.Append(IdThumbPrint);

                            XmlNode Subject = docGerar.CreateElement("Subject");
                            XmlNode ValidadeInicial = docGerar.CreateElement("ValidadeInicial");
                            XmlNode ValidadeFinal = docGerar.CreateElement("ValidadeFinal");
                            XmlNode A3 = docGerar.CreateElement("A3");
                            XmlNode SerialNumber = docGerar.CreateElement("SerialNumber");

                            Subject.InnerText = _X509Cert.Subject.ToString();
                            ValidadeInicial.InnerText = _X509Cert.NotBefore.ToShortDateString();
                            ValidadeFinal.InnerText = _X509Cert.NotAfter.ToShortDateString();
                            A3.InnerText = _X509Cert.IsA3().ToString().ToLower();
                            SerialNumber.InnerText = _X509Cert.SerialNumber;

                            docGerar.SelectSingleNode("Certificados").AppendChild(Registro);
                            Registro.AppendChild(Subject);
                            Registro.AppendChild(ValidadeInicial);
                            Registro.AppendChild(ValidadeFinal);
                            Registro.AppendChild(A3);
                            Registro.AppendChild(SerialNumber);

                            docGerar.Save(tmp_arqRet);
                        }

                        #endregion Monta XML de Retorno com dados do Certificados Instalados

                        #region Monta XML de retorno com os certificados do tipo A1 que estão configurados no UniNFe com base no arquivo .PFX

                        foreach(var item in Empresas.Configuracoes)
                        {
                            if(item.UsaCertificado && !item.CertificadoInstalado)
                            {
                                if(!string.IsNullOrWhiteSpace(item.CertificadoArquivo))
                                {
                                    if(item.X509Certificado == null)
                                    {
                                        continue;
                                    }

                                    var docGerar = new XmlDocument();
                                    docGerar.Load(tmp_arqRet);
                                    var _X509Cert = item.X509Certificado;

                                    docGerar.Load(tmp_arqRet);

                                    XmlNode Registro = docGerar.CreateElement("ThumbPrint");
                                    var IdThumbPrint = docGerar.CreateAttribute(TpcnResources.ID.ToString());
                                    IdThumbPrint.Value = _X509Cert.Thumbprint.ToString();
                                    Registro.Attributes.Append(IdThumbPrint);

                                    XmlNode Subject = docGerar.CreateElement("Subject");
                                    XmlNode ValidadeInicial = docGerar.CreateElement("ValidadeInicial");
                                    XmlNode ValidadeFinal = docGerar.CreateElement("ValidadeFinal");
                                    XmlNode A3 = docGerar.CreateElement("A3");
                                    XmlNode SerialNumber = docGerar.CreateElement("SerialNumber");
                                    XmlNode PastaCertificado = docGerar.CreateElement("PastaCertificado");

                                    Subject.InnerText = _X509Cert.Subject.ToString();
                                    ValidadeInicial.InnerText = _X509Cert.NotBefore.ToShortDateString();
                                    ValidadeFinal.InnerText = _X509Cert.NotAfter.ToShortDateString();
                                    A3.InnerText = _X509Cert.IsA3().ToString().ToLower();
                                    SerialNumber.InnerText = _X509Cert.SerialNumber;
                                    PastaCertificado.InnerText = item.CertificadoArquivo.Trim();

                                    docGerar.SelectSingleNode("Certificados").AppendChild(Registro);
                                    Registro.AppendChild(Subject);
                                    Registro.AppendChild(ValidadeInicial);
                                    Registro.AppendChild(ValidadeFinal);
                                    Registro.AppendChild(A3);
                                    Registro.AppendChild(SerialNumber);
                                    Registro.AppendChild(PastaCertificado);

                                    docGerar.Save(tmp_arqRet);
                                }
                            }
                        }

                        #endregion Monta XML de retorno com os certificados do tipo A1 que estão configurados no UniNFe com base no arquivo .PFX
                    }
                }
            }
            catch(Exception ex)
            {
                cStat = "2";
                xMotivo = "Não foi possível realizar a consulta dos certificados digitais instalados no computador onde o " + Propriedade.NomeAplicacao + " está instalado. (Erro: " + ex.GetAllMessages() + ")";
                lErro = true;
                File.Delete(tmp_arqRet);
            }
            finally
            {
                var cArqRetorno = Propriedade.PastaGeralRetorno + "\\" + arqRet;

                #region XML de Retorno para ERP

                try
                {
                    var oArqRetorno = new FileInfo(cArqRetorno);
                    if(oArqRetorno.Exists == true)
                    {
                        oArqRetorno.Delete();
                    }

                    if(!lConsultar && !lErro)
                    {
                        cStat = "3";
                        xMotivo = "Não foi possível realizar a consulta dos certificados digitais instalados no computador onde o " + Propriedade.NomeAplicacao + " está instalado. (xServ não identificado)";
                    }

                    if(lErro || !lConsultar)
                    {
                        File.Delete(tmp_arqRet);

                        var xml = new XDocument(new XDeclaration("1.0", "utf-8", null),
                                                new XElement("retCadConfUniNFe",
                                                    new XElement(TpcnResources.cStat.ToString(), cStat),
                                                    new XElement(TpcnResources.xMotivo.ToString(), xMotivo)));
                        xml.Save(cArqRetorno);
                    }
                    else
                    {
                        if(File.Exists(cArqRetorno))
                        {
                            File.Delete(cArqRetorno);
                        }

                        if(File.Exists(arquivo))
                        {
                            File.Delete(arquivo);
                        }

                        File.Move(tmp_arqRet, Propriedade.PastaGeralRetorno + "\\" + arqRet);
                    }
                }
                catch(Exception ex)
                {
                    //Ocorreu erro na hora de gerar o arquivo de erro para o ERP
                    var oAux = new Auxiliar();
                    oAux.GravarArqErroERP(Path.GetFileNameWithoutExtension(cArqRetorno) + ".err", xMotivo + Environment.NewLine + ex.Message);
                }

                #endregion XML de Retorno para ERP
            }
        }

        #endregion CertificadosInstalados()



        private bool IsPastaEnviadoPath(string pasta, string PastaEnviado)
        {
            if(pasta.Trim().ToLower() == PastaEnviado.Trim().ToLower() ||
                pasta.Trim().ToLower() == (PastaEnviado + "\\" + PastaEnviados.Autorizados.ToString()).Trim().ToLower() ||
                pasta.Trim().ToLower() == (PastaEnviado + "\\" + PastaEnviados.Denegados.ToString()).Trim().ToLower() ||
                pasta.Trim().ToLower() == (PastaEnviado + "\\" + PastaEnviados.EmProcessamento.ToString()).Trim().ToLower())
            {
                return true;
            }

            if(PastaEnviado.Trim().ToLower().Contains(pasta.Trim().ToLower()))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Classe para armazenar documentos extraídos do certificado
        /// </summary>
        private class DocumentosCertificado
        {
            public string CPF { get; set; }
            public string CNPJ { get; set; }

            public bool TemDocumento => !string.IsNullOrEmpty(CPF) || !string.IsNullOrEmpty(CNPJ);
        }

        /// <summary>
        /// Verifica se CNPJ do certificado é o mesmo da empresa e exibe aviso
        /// </summary>
        /// <param name="certificado">Certificado a ser verificado</param>
        /// <param name="docCadastroEmpresa"> CNPJ ou CPF da empresa cadastrado</param>
        public bool EhIgualDocumento(string certificado, string docCadastroEmpresa)
        {
            if(certificado == null || string.IsNullOrEmpty(docCadastroEmpresa))
            {
                throw new Exception("Ocorreu um erro ao tentar ler o certificado ou a documentação da empresa");
            }

            try
            {
                var docsCertificado = ExtrairCNPJCPFCertificado(certificado);

                if(!docsCertificado.TemDocumento)
                {
                    throw new Exception("O certificado digital não contém CNPJ ou CPF válido.");
                }

                var docCadastro = Regex.Replace(docCadastroEmpresa, @"[^a-zA-Z0-9]", "");

                if(docCadastro.Length == 14)
                {
                    if(!string.IsNullOrEmpty(docsCertificado.CNPJ))
                    {
                        return CNPJMesmaRaiz(docsCertificado.CNPJ, docCadastro);
                    }
                }
                else if(docCadastro.Length == 11)
                {
                    if(!string.IsNullOrEmpty(docsCertificado.CPF))
                    {
                        return docsCertificado.CPF == docCadastro;
                    }
                }

                return false;
            }
            catch(Exception ex)
            {
                throw new Exception("Ocorreu um erro ao tentar ler o conteúdo do CNPJ/CPF: " + ex.Message);
            }
        }

        /// <summary>
        /// Extrair CNPJ ou CPF do certificado
        /// </summary>
        /// <param name="certificado">Subject do certificado</param>
        /// <returns>Objeto contendo CPF ou CNPJ encontrado</returns>
        private DocumentosCertificado ExtrairCNPJCPFCertificado(string certificado)
        {
            var resultado = new DocumentosCertificado();

            if(string.IsNullOrEmpty(certificado))
            {
                return resultado;
            }

            try
            {
                // O CN pode identificar o titular com "nome:documento", mesmo quando há números no OU.
                var nomeTitular = ObterNomeComumPrincipal(certificado);
                var documentoTitular = Regex.Match(nomeTitular,
                    @":(?:(?<cpf>[0-9]{10,11})|(?<cnpj>[a-zA-Z0-9]{12}[0-9]{2}|[0-9]{13}))\s*$");
                if(documentoTitular.Success)
                {
                    if(documentoTitular.Groups["cpf"].Success)
                    {
                        resultado.CPF = documentoTitular.Groups["cpf"].Value.PadLeft(11, '0');
                    }
                    else
                    {
                        resultado.CNPJ = documentoTitular.Groups["cnpj"].Value.PadLeft(14, '0').ToUpper();
                    }
                    return resultado;
                }

                var cnpjMatch = Regex.Match(certificado, @"(?<![a-zA-Z0-9])([a-zA-Z0-9]{12}\d{2})(?![a-zA-Z0-9])");
                if(cnpjMatch.Success)
                {
                    resultado.CNPJ = cnpjMatch.Groups[1].Value.ToUpper();
                    return resultado;
                }

                var cnpjSemZeroInicialMatch = Regex.Match(certificado, @"(?<![a-zA-Z0-9])(\d{13})(?![a-zA-Z0-9])");
                if(cnpjSemZeroInicialMatch.Success)
                {
                    resultado.CNPJ = cnpjSemZeroInicialMatch.Groups[1].Value.PadLeft(14, '0');
                    return resultado;
                }

                var cpfMatch = Regex.Match(certificado, @"(?<![a-zA-Z0-9])(\d{11})(?![a-zA-Z0-9])");
                if(cpfMatch.Success)
                {
                    resultado.CPF = cpfMatch.Groups[1].Value;
                    return resultado;
                }

                var cpfSemZeroInicialMatch = Regex.Match(certificado, @"(?<![a-zA-Z0-9])(\d{10})(?![a-zA-Z0-9])");
                if(cpfSemZeroInicialMatch.Success)
                {
                    resultado.CPF = cpfSemZeroInicialMatch.Groups[1].Value.PadLeft(11, '0');
                    return resultado;
                }
            }
            catch
            {
                // Caso erro, retorna objeto vazio
            }

            return resultado;
        }

        private static string ObterNomeComumPrincipal(string certificado)
        {
            try
            {
                // Subject já apresenta o CN principal primeiro. Preserve essa ordem ao interpretar o texto.
                var assunto = new X500DistinguishedName(certificado, X500DistinguishedNameFlags.None);
                var nomesComuns = X509Name.GetInstance(assunto.RawData).GetValueList(X509Name.CN);
                return nomesComuns.Count > 0 ? nomesComuns[0] : string.Empty;
            }
            catch(CryptographicException)
            {
                // A busca legada também aceita textos que não são nomes distintos X.500.
                return string.Empty;
            }
        }

        /// <summary>
        /// Verifica se os CNPJs possuem a mesma raiz (8 primeiros dígitos)
        /// </summary>
        /// <param name="cnpj1">Primeiro CNPJ</param>
        /// <param name="cnpj2">Segundo CNPJ</param>
        /// <returns>True se mesma raiz, false se contrário</returns>
        private bool CNPJMesmaRaiz(string cnpj1, string cnpj2)
        {
            if(string.IsNullOrEmpty(cnpj1) || string.IsNullOrEmpty(cnpj2))
            {
                return false;
            }

            cnpj1 = Regex.Replace(cnpj1, @"[^a-zA-Z0-9]", "");
            cnpj2 = Regex.Replace(cnpj2, @"[^a-zA-Z0-9]", "");

            if(cnpj1.Length != 14 || cnpj2.Length != 14)
            {
                return false;
            }

            return cnpj1.Substring(0, 8) == cnpj2.Substring(0, 8);
        }

        #endregion Métodos gerais
    }

    #endregion Classe ConfiguracaoApp
}
