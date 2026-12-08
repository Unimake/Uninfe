using NFe.Components;
using NFe.Service;
using NFe.Service.AACBS;
using NFe.Settings;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using UniNFe.Test.Abstractions;
using Unimake.Business.DFe.Servicos;
using Xunit;

namespace UniNFe.Test.AACBS
{
    [CollectionDefinition("AACBS Serial", DisableParallelization = true)]
    public class AACBSSerialCollection
    {
    }

    public abstract class AACBSTestFixture : TaskTestFixtureBase
    {
        internal const string CnpjMatriz = "00000001000136";
        internal const string ClientID = "id-sintetico-aacbs";
        internal const string ClientSecret = "segredo-sintetico-aacbs";

        internal static string Xml(string raiz, string conteudo) =>
            "<" + raiz + " xmlns=\"" + AACBSModelosTests.NamespaceAACBS +
            "\" versao=\"1.00\">" + conteudo + "</" + raiz + ">";

        internal static string Abertura() => Xml("consultarDebitos", "<cnpj>00000001</cnpj>");

        internal static string PedidoSituacao() =>
            Xml("consultarSituacaoSolicitacao", "<tiqueteSolicitacao>TÍQUETE SINTÉTICO</tiqueteSolicitacao>");

        internal static string Situacao(string valor, string complemento = "") =>
            Xml("retConsultarSituacaoSolicitacao", "<situacao>" + valor + "</situacao>" + complemento);

        internal void ProcessarArquivo(string caminho, int indice = 0) =>
            ExecutarEmThread(indice.ToString(CultureInfo.InvariantCulture),
                () => new Processar().ProcessaArquivo(indice, caminho));

        internal sealed class Contexto : TaskTestContextBase, IDisposable
        {
            private static readonly PropertyInfo PropriedadePastaGeral = typeof(Propriedade)
                .GetProperty("_pastaGeral", BindingFlags.Static | BindingFlags.NonPublic);

            private readonly object pastaGeralAnterior = PropriedadePastaGeral.GetValue(null);
            private readonly bool proxyAnterior = ConfiguracaoApp.Proxy;
            private readonly bool proxyAutoAnterior = ConfiguracaoApp.DetectarConfiguracaoProxyAuto;
            private readonly bool conexaoAnterior = ConfiguracaoApp.ChecarConexaoInternet;
            private readonly string servidorAnterior = ConfiguracaoApp.ProxyServidor;
            private readonly int portaAnterior = ConfiguracaoApp.ProxyPorta;
            private readonly string usuarioAnterior = ConfiguracaoApp.ProxyUsuario;
            private readonly string senhaAnterior = ConfiguracaoApp.ProxySenha;
            private readonly Func<Servicos, string, Configuracao, string> executorAnterior = TaskAACBS.ExecutarServico;

            internal Contexto(string nome, string conteudo, TipoAplicativo tipo = TipoAplicativo.Nfe) : base(nome, conteudo)
            {
                Propriedade.PastaExecutavel = PastaTemporaria;
                Directory.CreateDirectory(Propriedade.PastaLog);
                PropriedadePastaGeral.SetValue(null, Path.Combine(PastaTemporaria, "Geral"));
                Empresa = CriarEmpresa(PastaTemporaria, PastaRetorno, tipo);
                DefinirConfiguracoesEmpresas(new List<Empresa> { Empresa });
                ConfiguracaoApp.ChecarConexaoInternet = false;
                ConfiguracaoApp.Proxy = false;
                ConfiguracaoApp.DetectarConfiguracaoProxyAuto = false;
                TaskAACBS.ExecutarServico = (servico, xml, configuracao) =>
                {
                    Chamadas.Add(new Chamada(servico, xml, configuracao));
                    return Responder();
                };
            }

            internal Empresa Empresa { get; }
            internal List<Chamada> Chamadas { get; } = new List<Chamada>();
            internal Func<string> Responder { get; set; } = () => throw new InvalidOperationException("Transporte sintético inesperado.");

            internal Empresa AdicionarEmpresa(TipoAplicativo tipo)
            {
                var pasta = Path.Combine(PastaTemporaria, "OutraEmpresa");
                var empresa = CriarEmpresa(pasta, Path.Combine(pasta, "retorno"), tipo);
                Empresas.Configuracoes.Add(empresa);
                return empresa;
            }

            internal static Empresa CriarEmpresa(string envio, string retorno, TipoAplicativo tipo)
            {
                var empresa = new Empresa
                {
                    CNPJ = CnpjMatriz,
                    Servico = tipo,
                    AmbienteCodigo = 2,
                    UnidadeFederativaCodigo = 41,
                    PastaXmlEnvio = envio,
                    PastaXmlRetorno = retorno,
                    PastaXmlErro = Path.Combine(envio, "Erro"),
                    PastaXmlEmLote = Path.Combine(envio, "Lote"),
                    PastaValidar = Path.Combine(envio, "Validar"),
                    PastaXmlEnviado = Path.Combine(envio, "Enviados"),
                    AACBSHabilitado = true,
                    AACBSCnpjMatriz = CnpjMatriz,
                    AACBSClientID = ClientID,
                    AACBSClientSecret = ClientSecret,
                    AACBSAmbiente = 1
                };
                foreach (var pasta in new[] { envio, retorno, empresa.PastaXmlErro, empresa.PastaXmlEmLote,
                    empresa.PastaValidar, empresa.PastaContingencia, empresa.PastaXmlEnviado, Path.Combine(envio, "Temp") })
                {
                    Directory.CreateDirectory(pasta);
                }
                return empresa;
            }

            public new void Dispose()
            {
                TaskAACBS.ExecutarServico = executorAnterior;
                PropriedadePastaGeral.SetValue(null, pastaGeralAnterior);
                ConfiguracaoApp.ChecarConexaoInternet = conexaoAnterior;
                ConfiguracaoApp.Proxy = proxyAnterior;
                ConfiguracaoApp.DetectarConfiguracaoProxyAuto = proxyAutoAnterior;
                ConfiguracaoApp.ProxyServidor = servidorAnterior;
                ConfiguracaoApp.ProxyPorta = portaAnterior;
                ConfiguracaoApp.ProxyUsuario = usuarioAnterior;
                ConfiguracaoApp.ProxySenha = senhaAnterior;
                base.Dispose();
            }
        }

        internal sealed class Chamada
        {
            internal Chamada(Servicos servico, string xml, Configuracao configuracao)
            {
                Servico = servico;
                Xml = xml;
                Configuracao = configuracao;
            }

            internal Servicos Servico { get; }
            internal string Xml { get; }
            internal Configuracao Configuracao { get; }
        }
    }
}
