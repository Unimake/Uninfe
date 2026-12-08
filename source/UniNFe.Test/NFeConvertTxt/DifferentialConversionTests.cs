using System.IO;
using System;
using System.Reflection;
using System.Xml;
using NFe.ConvertTxt;
using Xunit;

namespace UniNFe.Test.NFeConvertTxt
{
    [Collection("NFeConvertTxt")]
    public sealed class DifferentialConversionTests
    {
        private readonly NFeConvertTxtFixture fixture = new NFeConvertTxtFixture();

        [Theory]
        [MemberData(nameof(NFeConvertTxtFixture.ArquivosNFe400), MemberType = typeof(NFeConvertTxtFixture))]
        public void XmlDaDllDeveSerEquivalenteAoGeradorLegado(string arquivoOrigem, bool sucessoEsperado)
        {
            if (!sucessoEsperado) return;
            using (var resultado = fixture.Converter(arquivoOrigem))
            {
                Assert.True(resultado.Sucesso, resultado.MensagemErro);
                Assert.NotNull(resultado.Nota);
                var pastaLegado = Path.Combine(Path.GetTempPath(), "UniNFe.Test", "NFeConvertTxt", Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(pastaLegado);
                string legado;
                try
                {
                    var geradorLegado = new NFeW { cMensagemErro = string.Empty };
                    typeof(NFeW).GetMethod("GerarXmlLegado", BindingFlags.Instance | BindingFlags.NonPublic)
                        .Invoke(geradorLegado, new object[] { resultado.Nota, pastaLegado, arquivoOrigem });
                    legado = File.ReadAllText(geradorLegado.cFileName);
                }
                finally
                {
                    if (Directory.Exists(pastaLegado)) Directory.Delete(pastaLegado, true);
                }
                var conversaoNova = new Unimake.Business.DFe.Xml.NFe.NFeTxtConverter().Converter(arquivoOrigem);
                Assert.True(conversaoNova.Sucesso, conversaoNova.MensagemErro);
                var novo = Assert.Single(conversaoNova.Documentos).Xml;
                if (string.Equals(Path.GetFileName(arquivoOrigem), "000177783-valores-liquidos-ipi-nfe.txt", StringComparison.OrdinalIgnoreCase))
                {
                    // I11A e W01A pertencem somente ao layout novo da DLL. O teste específico
                    // desta massa verifica os valores antes de comparar as tags comuns.
                    var xmlNovo = new XmlDocument();
                    xmlNovo.LoadXml(novo);
                    foreach (var tag in new[] { "vUnComLiq", "vProdLiq", "vProdLiqTot" })
                    {
                        XmlNode elemento;
                        while ((elemento = xmlNovo.SelectSingleNode("//*[local-name()='" + tag + "']")) != null)
                        {
                            elemento.ParentNode.RemoveChild(elemento);
                        }
                    }
                    novo = xmlNovo.OuterXml;
                }
                if (string.Equals(Path.GetFileName(arquivoOrigem), "NFe_Reforma_Tributaria-nfe.txt", StringComparison.OrdinalIgnoreCase))
                {
                    // A competência da transferência de crédito foi acrescentada ao schema atual.
                    // O gerador XML legado não a conhece; compare as tags comuns sem perder
                    // a verificação explícita de que a DLL gera o novo campo na ordem correta.
                    var xmlLegado = new XmlDocument();
                    xmlLegado.LoadXml(legado);
                    Assert.Null(xmlLegado.SelectSingleNode("//*[local-name()='gTransfCred']/*[local-name()='competApur']"));

                    var xmlNovo = new XmlDocument();
                    xmlNovo.LoadXml(novo);
                    var transferencia = xmlNovo.SelectSingleNode("//*[local-name()='gTransfCred']");
                    Assert.NotNull(transferencia);
                    var competencia = transferencia.SelectSingleNode("*[local-name()='competApur']");
                    Assert.NotNull(competencia);
                    Assert.Equal("2026-12", competencia.InnerText);
                    Assert.Equal("competApur", transferencia.FirstChild.LocalName);
                    transferencia.RemoveChild(competencia);
                    novo = xmlNovo.OuterXml;
                }
                var diferenca = NFeConvertTxtXmlComparer.CompararComTotaisOpcionais(legado, novo, File.ReadLines(arquivoOrigem));
                Assert.True(diferenca == null, Path.GetFileName(arquivoOrigem) + ": " + diferenca);
            }
        }
    }
}
