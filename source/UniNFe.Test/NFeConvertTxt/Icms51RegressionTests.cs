using System;
using System.IO;
using System.Xml;
using Xunit;

namespace UniNFe.Test.NFeConvertTxt
{
    [Collection("NFeConvertTxt")]
    public sealed class Icms51RegressionTests
    {
        [Fact]
        public void N07ComDiferimentoIntegralDeveGerarIcms51NoLegadoENaDll()
        {
            var arquivo = Path.Combine(AppContext.BaseDirectory, "NFeConvertTxt", "Fixtures", "000035333-icms51-diferimento-nfe.txt");
            var fixture = new NFeConvertTxtFixture();

            using (var legado = fixture.Converter(arquivo))
            {
                Assert.True(legado.Sucesso, legado.MensagemErro);
                Assert.Equal(string.Empty, legado.MensagemErro);
                var xmlLegado = new XmlDocument();
                xmlLegado.Load(Assert.Single(legado.Arquivos).Caminho);
                VerificarIcms51(xmlLegado);

                var resultadoDll = new Unimake.Business.DFe.Xml.NFe.NFeTxtConverter().Converter(arquivo);
                Assert.True(resultadoDll.Sucesso, resultadoDll.MensagemErro);
                var xmlDll = new XmlDocument();
                xmlDll.LoadXml(Assert.Single(resultadoDll.Documentos).Xml);
                VerificarIcms51(xmlDll);

                var diferenca = NFeConvertTxtXmlComparer.Comparar(xmlLegado.OuterXml, xmlDll.OuterXml);
                Assert.True(diferenca == null, diferenca);
            }
        }

        private static void VerificarIcms51(XmlDocument xml)
        {
            var icms51 = xml.SelectSingleNode("//*[local-name()='det']/*[local-name()='imposto']/*[local-name()='ICMS']/*[local-name()='ICMS51']");
            Assert.NotNull(icms51);
            Assert.Equal("51", icms51.SelectSingleNode("*[local-name()='CST']")?.InnerText);
            Assert.Equal("27.00", icms51.SelectSingleNode("*[local-name()='vICMSOp']")?.InnerText);
            Assert.Equal("100.0000", icms51.SelectSingleNode("*[local-name()='pDif']")?.InnerText);
            Assert.Equal("27.00", icms51.SelectSingleNode("*[local-name()='vICMSDif']")?.InnerText);
            Assert.Equal("0.00", icms51.SelectSingleNode("*[local-name()='vICMS']")?.InnerText);
        }
    }
}
