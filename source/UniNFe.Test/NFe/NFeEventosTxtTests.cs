using NFe.Service;
using System;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using UniNFe.Test.Abstractions;
using Unimake.Business.DFe.Servicos;
using Unimake.Business.DFe.Utility;
using Unimake.Business.DFe.Xml.NFe;
using Xunit;

namespace UniNFe.Test.Autorizacao
{
    [Collection("NFe Eventos Serial")]
    public class NFeEventosTxtTests : TaskTestFixtureBase
    {
        private const string ChaveNormal = "51261200000000000191550010000000011000000011";
        private const string ChaveSvcAn = "51261200000000000191550010000000016000000012";

        [Theory]
        [InlineData("110110", "xCorrecao|Correcao sintetica para o teste", "-03:00")]
        [InlineData("110110", "xCorrecao|Correcao sintetica para o teste", "-04:00")]
        [InlineData("110110", "xCorrecao|Correcao sintetica para o teste", "-05:00")]
        [InlineData("110111", "nProt|151260000000001\r\nxJust|Cancelamento sintetico para o teste", "-03:00")]
        [InlineData("110111", "nProt|151260000000001\r\nxJust|Cancelamento sintetico para o teste", "-05:00")]
        [InlineData("210210", "", "-03:00")]
        [InlineData("210240", "xJust|Operacao sintetica nao realizada", "-03:00")]
        [InlineData("210240", "xJust|Operacao sintetica nao realizada", "+12:00")]
        [InlineData("110751", "verAplic|TESTE\r\ncancConciliacaoFinanceira.nProtEvento|151260000000001", "-03:00")]
        public void ConverteEDesserializaEventosComOsDoisFormatosDeDataHora(string tipo, string campos, string fuso)
        {
            var dataHora = "2026-12-01T22:09:07" + fuso;
            using (var contexto = new NFeEventosProxyTestContext("<pedido/>", 51))
            {
                var xml = Converter(contexto, tipo, ChaveNormal, dataHora, campos);
                var xmlDataSeparada = Converter(contexto, tipo, ChaveNormal, dataHora.Replace('T', '|'), campos);

                Assert.Equal(xml.OuterXml, xmlDataSeparada.OuterXml);
                Assert.Empty(xml.GetElementsByTagName("tpEmis"));
                Assert.Equal(dataHora, xml.GetElementsByTagName("dhEvento")[0].InnerText);
                var lote = XMLUtility.Deserializar<EnvEvento>(xml);
                var evento = Assert.Single(lote.Evento);
                Assert.Equal(tipo, ((int)evento.InfEvento.TpEvento).ToString());
                Assert.Equal(dataHora, lote.GerarXML().GetElementsByTagName("dhEvento")[0].InnerText);
            }
        }

        [Theory]
        [InlineData("110110", "xCorrecao|Correcao sintetica para o teste", "2026-12-01T22:09:07-0300", "2026-12-01T22:09:07-03:00")]
        [InlineData("110111", "nProt|151260000000001\r\nxJust|Cancelamento sintetico para o teste", "2026-12-01T22:09:07-3:00", "2026-12-01T22:09:07-03:00")]
        [InlineData("210210", "", "2026-12-01|22:09:07-03:30", null)]
        [InlineData("210210", "", "2026-12-01T22:09:07-12:00", null)]
        [InlineData("210210", "", "2026-12-01T22:09:07+13:00", null)]
        [InlineData("210210", "", "2026-12-01T22:09:07-11:00", "2026-12-01T22:09:07-11:00")]
        [InlineData("210210", "", "2026-12-01T22:09:07", null)]
        [InlineData("210210", "", "2026-12-01", null)]
        public void NormalizaFusosLegadosConformeSchemaSemAlterarOInstante(string tipo, string campos, string entrada, string dataEsperada)
        {
            using (var contexto = new NFeEventosProxyTestContext("<pedido/>", 51))
            {
                var xml = Converter(contexto, tipo, ChaveNormal, entrada, campos);
                var dataGerada = xml.GetElementsByTagName("dhEvento")[0].InnerText;
                var formato = CultureInfo.InvariantCulture;
                var instanteInformado = DateTimeOffset.Parse(entrada.Replace('|', 'T'), formato);

                Assert.Equal(instanteInformado, DateTimeOffset.Parse(dataGerada, formato));
                if (dataEsperada != null)
                {
                    Assert.Equal(dataEsperada, dataGerada);
                }

                const string recurso = "Unimake.Business.DFe.Xml.Schemas.NFe.tiposBasico_v1.03.xsd";
                using (var stream = typeof(EnvEvento).Assembly.GetManifestResourceStream(recurso))
                using (var leitor = XmlReader.Create(stream))
                {
                    var schemas = new XmlSchemaSet();
                    schemas.Add(null, leitor);
                    schemas.Compile();
                    var nomeTipo = new XmlQualifiedName("TDateTimeUTC", "http://www.portalfiscal.inf.br/nfe");
                    var tipoData = (XmlSchemaSimpleType)schemas.GlobalTypes[nomeTipo];
                    Assert.Equal(dataGerada, tipoData.Datatype.ParseValue(dataGerada, new NameTable(), null));
                }
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void MantemRoteamentoDoCancelamentoParaSvcAn(bool emissaoExplicita)
        {
            using (var contexto = new NFeEventosProxyTestContext("<pedido/>", 51))
            {
                var chave = emissaoExplicita ? ChaveNormal : ChaveSvcAn;
                var campos = "nProt|151260000000001\r\nxJust|Cancelamento sintetico para o teste";
                if (emissaoExplicita)
                {
                    campos += "\r\ntpEmis|6";
                }

                var xml = Converter(contexto, "110111", chave, "2026-12-01T22:09:07-03:00", campos);
                Assert.Equal(emissaoExplicita ? 1 : 0, xml.GetElementsByTagName("tpEmis").Count);

                File.WriteAllText(contexto.ArquivoEnvio, xml.OuterXml);
                var configuracao = new NFeEventosProxyTestFixture().Executar(contexto);
                Assert.NotNull(configuracao);
                Assert.Equal(TipoEmissao.ContingenciaSVCAN, configuracao.TipoEmissao);
            }
        }

        private XmlDocument Converter(NFeEventosProxyTestContext contexto, string tipo, string chave, string dataHora, string campos)
        {
            var arquivoTxt = Path.Combine(contexto.Empresa.PastaValidar, "evento-ped-eve.txt");
            var arquivoXml = Path.ChangeExtension(arquivoTxt, ".xml");
            File.Delete(arquivoXml);
            File.WriteAllLines(arquivoTxt, new[]
            {
                "IdLote|1", "evento|1", $"Id|ID{tipo}{chave}01", "cOrgao|51", "tpAmb|2",
                "CNPJ|00000000000191", $"chNfe|{chave}", $"dhEvento|{dataHora}|", $"tpEvento|{tipo}",
                "nSeqEvento|1", "verEvento|1.00", campos
            });

            ExecutarEmThread("0", () => new TaskNFeEventos(arquivoTxt).Execute());
            return CarregarXml(arquivoXml);
        }
    }
}
