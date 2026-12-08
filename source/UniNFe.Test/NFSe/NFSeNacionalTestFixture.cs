using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using NFe.Components;
using NFe.Service;
using NFe.Service.NFSe;
using NFe.Settings;
using UniNFe.Test.Abstractions;
using Unimake.Business.DFe.Servicos;
using Xunit;

namespace UniNFe.Test.NFSe
{
    [CollectionDefinition("NFSe Nacional Serial", DisableParallelization = true)]
    public class NFSeNacionalCollection : ICollectionFixture<NFSeNacionalTestFixture>
    {
    }

    public class NFSeNacionalTestFixture : TaskTestFixtureBase
    {
        internal void Executar(NFSeNacionalTestContext contexto) =>
            Executar(contexto.ArquivoEnvio, (xml, configuracao) => NFSeNacionalTestContext.XmlAutorizado);

        internal void ExecutarPelaEntradaDeArquivos(string arquivo) =>
            ExecutarEmThread("0", () => new Processar().ProcessaArquivo(0, arquivo, false));

        internal void Executar(TaskAbst tarefa) => ExecutarEmThread("0", tarefa.Execute);

        internal void Executar(string arquivo, Func<XmlDocument, Configuracao, string> simularEnvio,
            Action<string, DateTime, Empresa> simularUniDanfe = null) => ExecutarEmThread("0", () =>
        {
            var tarefa = new TaskNFSeRecepcionarLoteRps(arquivo)
            {
                GerarNfse = simularEnvio
            };
            if (simularUniDanfe != null)
            {
                tarefa.ExecutarUniDanfe = simularUniDanfe;
            }
            tarefa.Execute();
        });
    }

    internal sealed class NFSeNacionalTestContext : TaskTestContextBase, IDisposable
    {
        private const string NomePedido = "nfse-nacional-teste";
        private const string NamespaceNFSe = "http://www.sped.fazenda.gov.br/nfse";
        private const string Chave = "00000000000000000000000000000000000000000000000001";
        private const string NomePastaEnviados = "e";
        private static readonly string CaminhoRelativoAutorizado = Path.Combine(NomePastaEnviados, "Autorizados", "202611", Chave + "-procnfse.xml");
        internal const string Dps = "<DPS xmlns=\"" + NamespaceNFSe + "\" versao=\"1.01\">" +
            "<infDPS Id=\"DPS355030829999999900019100001000000000000001\"><tpAmb>2</tpAmb>" +
            "<dhEmi>2026-11-19T00:00:00-03:00</dhEmi><verAplic>1.00</verAplic><serie>1</serie><nDPS>1</nDPS>" +
            "<dCompet>2026-11-19</dCompet><tpEmit>1</tpEmit><cLocEmi>3550308</cLocEmi>" +
            "<prest><CNPJ>99999999000191</CNPJ><regTrib><opSimpNac>1</opSimpNac><regEspTrib>0</regEspTrib></regTrib></prest>" +
            "<serv><locPrest><cLocPrestacao>3550308</cLocPrestacao></locPrest>" +
            "<cServ><cTribNac>010101</cTribNac><xDescServ>SERVICO TESTE</xDescServ></cServ></serv>" +
            "<valores><vServPrest><vServ>10.00</vServ></vServPrest><trib><tribMun><tribISSQN>1</tribISSQN>" +
            "<tpRetISSQN>1</tpRetISSQN></tribMun><totTrib><indTotTrib>0</indTotTrib></totTrib></trib></valores></infDPS></DPS>";
        internal const string XmlAutorizado = "<NFSe xmlns=\"" + NamespaceNFSe + "\" versao=\"1.01\">" +
            "<infNFSe Id=\"NFS" + Chave + "\"><cStat>100</cStat>" + Dps + "</infNFSe></NFSe>";

        private readonly bool gravarLogOriginal = ConfiguracaoApp.GravarLogOperacoesRealizadas;

        internal NFSeNacionalTestContext(int municipio = 1001058) : base(NomePedido + Propriedade.ExtEnvio.EnvLoteRps, Dps, DefinirPastaTemporaria())
        {
            ConfiguracaoApp.GravarLogOperacoesRealizadas = true;
            Propriedade.PastaExecutavel = PastaTemporaria;
            Directory.CreateDirectory(Propriedade.PastaLog);
            Empresa = new Empresa
            {
                CNPJ = "99999999000191",
                Servico = TipoAplicativo.Nfse,
                UnidadeFederativaCodigo = municipio,
                AmbienteCodigo = 2,
                PastaXmlEnvio = PastaTemporaria,
                PastaXmlRetorno = PastaRetorno,
                PastaXmlEnviado = Path.Combine(PastaTemporaria, NomePastaEnviados),
                PastaXmlErro = Path.Combine(PastaTemporaria, "erro"),
                PastaXmlEmLote = Path.Combine(PastaTemporaria, "lote"),
                PastaValidar = Path.Combine(PastaTemporaria, "validar"),
                diretorioSalvarComo = "AM"
            };
            Directory.CreateDirectory(Empresa.PastaXmlErro);
            DefinirConfiguracoesEmpresas(new List<Empresa> { Empresa });
        }

        internal Empresa Empresa { get; }
        internal string ArquivoRetorno => Path.Combine(PastaRetorno, NomePedido + Propriedade.ExtRetorno.RetEnvLoteRps);
        internal string ArquivoRetornoErro => Path.Combine(PastaRetorno, NomePedido + Propriedade.ExtRetorno.RetEnvLoteRps_ERR);
        internal string ArquivoAutorizado => Path.Combine(PastaTemporaria, CaminhoRelativoAutorizado);

        internal string CriarPedido(string nome, string sufixo, string xml)
        {
            var arquivo = Path.Combine(PastaTemporaria, nome + sufixo);
            File.WriteAllText(arquivo, xml);
            return arquivo;
        }

        internal string LerLogs() => string.Join("\n", Directory.GetFiles(Propriedade.PastaLog, "*.log").Select(File.ReadAllText));

        public new void Dispose()
        {
            ConfiguracaoApp.GravarLogOperacoesRealizadas = gravarLogOriginal;
            base.Dispose();
        }

        private static string DefinirPastaTemporaria()
        {
            // O teste de falha de publicação usa o caminho do XML como diretório para bloquear a gravação.
            const int LimiteCaminhoDiretorioWindows = 248;
            var id = Guid.NewGuid().ToString("N");
            var pasta = Path.Combine(Path.GetTempPath(), "UniNFe.Test", id);
            return Path.Combine(pasta, CaminhoRelativoAutorizado).Length < LimiteCaminhoDiretorioWindows
                ? pasta
                : Path.Combine(Path.GetTempPath(), "unf-" + id.Substring(0, 20));
        }
    }
}
