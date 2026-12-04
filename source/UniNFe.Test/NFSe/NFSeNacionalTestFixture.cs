using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NFe.Components;
using NFe.Service.NFSe;
using NFe.Settings;
using UniNFe.Test.Abstractions;
using Xunit;

namespace UniNFe.Test.NFSe
{
    [CollectionDefinition("NFSe Nacional Serial", DisableParallelization = true)]
    public class NFSeNacionalCollection : ICollectionFixture<NFSeNacionalTestFixture>
    {
    }

    public class NFSeNacionalTestFixture : TaskTestFixtureBase
    {
        internal void Executar(NFSeNacionalTestContext contexto) => ExecutarEmThread("0", () =>
        {
            var tarefa = new TaskNFSeRecepcionarLoteRps(contexto.ArquivoEnvio)
            {
                GerarNfse = (xml, configuracao) => NFSeNacionalTestContext.XmlAutorizado
            };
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
        private const string Dps = "<DPS xmlns=\"" + NamespaceNFSe + "\" versao=\"1.01\">" +
            "<infDPS><tpAmb>2</tpAmb><dhEmi>2026-11-19T00:00:00-03:00</dhEmi></infDPS></DPS>";
        internal const string XmlAutorizado = "<NFSe xmlns=\"" + NamespaceNFSe + "\" versao=\"1.01\">" +
            "<infNFSe Id=\"NFS" + Chave + "\"><cStat>100</cStat>" + Dps + "</infNFSe></NFSe>";

        private readonly bool gravarLogOriginal = ConfiguracaoApp.GravarLogOperacoesRealizadas;

        internal NFSeNacionalTestContext() : base(NomePedido + Propriedade.ExtEnvio.EnvLoteRps, Dps, DefinirPastaTemporaria())
        {
            ConfiguracaoApp.GravarLogOperacoesRealizadas = true;
            Propriedade.PastaExecutavel = PastaTemporaria;
            Directory.CreateDirectory(Propriedade.PastaLog);
            Empresa = new Empresa
            {
                CNPJ = "99999999000191",
                Servico = TipoAplicativo.Nfse,
                UnidadeFederativaCodigo = 1001058,
                AmbienteCodigo = 2,
                PastaXmlRetorno = PastaRetorno,
                PastaXmlEnviado = Path.Combine(PastaTemporaria, NomePastaEnviados),
                PastaXmlErro = Path.Combine(PastaTemporaria, "erro"),
                diretorioSalvarComo = "AM"
            };
            Directory.CreateDirectory(Empresa.PastaXmlErro);
            DefinirConfiguracoesEmpresas(new List<Empresa> { Empresa });
        }

        internal Empresa Empresa { get; }
        internal string ArquivoRetorno => Path.Combine(PastaRetorno, NomePedido + Propriedade.ExtRetorno.RetEnvLoteRps);
        internal string ArquivoRetornoErro => Path.Combine(PastaRetorno, NomePedido + Propriedade.ExtRetorno.RetEnvLoteRps_ERR);
        internal string ArquivoAutorizado => Path.Combine(PastaTemporaria, CaminhoRelativoAutorizado);

        internal string LerLogs() => string.Join("\n", Directory.GetFiles(Propriedade.PastaLog, "*.log").Select(File.ReadAllText));

        public new void Dispose()
        {
            ConfiguracaoApp.GravarLogOperacoesRealizadas = gravarLogOriginal;
            base.Dispose();
        }

        private static string DefinirPastaTemporaria()
        {
            const int LimiteCaminhoWindows = 260;
            var subpasta = Path.Combine("UniNFe.Test", Guid.NewGuid().ToString("N"));
            var pasta = Path.Combine(Path.GetTempPath(), subpasta);
            return Path.Combine(pasta, CaminhoRelativoAutorizado).Length < LimiteCaminhoWindows
                ? pasta
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, subpasta);
        }
    }
}
