using System.Xml.Linq;
using Unimake.Business.DFe;
using Unimake.Business.DFe.Utility;
using Unimake.Business.DFe.Xml.AACBS;
using Xunit;

namespace UniNFe.Test.AACBS
{
    public sealed class AACBSCompatibilidadeNiPacoteTests
    {
        private static readonly XNamespace Namespace = "http://www.unimake.com.br/dfe/aacbs";

        [Theory]
        [InlineData("retArquivoPagamentos", "00000001")]
        [InlineData("retArquivoPagamentos", "00000001000002")]
        [InlineData("retArquivoRecolhimentos", "00000001")]
        [InlineData("retArquivoRecolhimentos", "00000001000002")]
        public void RetornoPreservaNiNoArquivoENoEnvelope(string raiz, string ni)
        {
            var arquivo = new XElement(Namespace + raiz,
                new XAttribute("versao", "1.00"),
                new XElement(Namespace + "tiqueteSolicitacao", "TIQUETE-SINTETICO-01"),
                new XElement(Namespace + "ni", ni),
                new XElement(Namespace + "niConsumidor", "00000001000001"),
                new XElement(Namespace + "geradoEm", "2028-02-29T23:59:59.123456799-03:00"),
                new XElement(Namespace + "apuracao"));
            var envelope = new XElement(Namespace + "retBaixarArquivoRetorno",
                new XAttribute("versao", "1.00"), arquivo);

            ValidarSchema(arquivo, esperado: true);
            ValidarSchema(envelope, esperado: true);

            var retorno = XMLUtility.Deserializar<RetBaixarArquivoRetorno>(envelope.ToString());
            if (raiz == "retArquivoPagamentos")
            {
                Assert.Equal(ni, XMLUtility.Deserializar<RetArquivoPagamentos>(arquivo.ToString()).Ni);
                Assert.Equal(ni, retorno.ArquivoPagamentos.Ni);
            }
            else
            {
                Assert.Equal(ni, XMLUtility.Deserializar<RetArquivoRecolhimentos>(arquivo.ToString()).Ni);
                Assert.Equal(ni, retorno.ArquivoRecolhimentos.Ni);
            }
            Assert.Equal(ni, XElement.Parse(retorno.GerarXML().OuterXml).Element(Namespace + raiz)
                .Element(Namespace + "ni").Value);
        }

        [Theory]
        [InlineData("consultarPagamentos", null)]
        [InlineData("consultarRecolhimentos", null)]
        [InlineData("baixarArquivoRetorno", "PAGAMENTOS")]
        [InlineData("baixarArquivoRetorno", "RECOLHIMENTOS")]
        public void PedidoContinuaComIdentificacaoDeOitoDigitos(string raiz, string familia)
        {
            var pedido = new XElement(Namespace + raiz,
                new XAttribute("versao", "1.00"),
                new XElement(Namespace + "cnpj", "00000001"));
            if (familia != null)
            {
                pedido.AddFirst(new XElement(Namespace + "tipoConsulta", familia));
                pedido.Add(new XElement(Namespace + "tiqueteSolicitacao", "TIQUETE-SINTETICO-01"),
                    new XElement(Namespace + "urlAssinada", "https://example.com/arquivo?assinatura=a%2Bb&v=2"));
            }

            ValidarSchema(pedido, esperado: true);

            foreach (var invalido in new[] { "00000001000002", "0000000\u0661" })
            {
                pedido.Element(Namespace + "cnpj").Value = invalido;
                ValidarSchema(pedido, esperado: false);
            }
        }

        [Theory]
        [InlineData("pagamentos", "retArquivoPagamentos")]
        [InlineData("recolhimentos", "retArquivoRecolhimentos")]
        public void ArquivoPreenchidoSerializaEValidaIndividualmenteNoPacote(string familia, string raiz)
        {
            var caminho = AACBSModelosTests.Caminho(familia + "-0004-ret-ped-aacbs-baixar-arquivo.xml", true);
            var envelope = XElement.Load(caminho);
            var arquivo = new XElement(Assert.Single(envelope.Elements()));
            Assert.Equal(Namespace + raiz, arquivo.Name);
            ValidarSchema(arquivo, esperado: true);

            var texto = arquivo.ToString();
            var serializado = familia == "pagamentos"
                ? XMLUtility.Deserializar<RetArquivoPagamentos>(texto).GerarXML().OuterXml
                : XMLUtility.Deserializar<RetArquivoRecolhimentos>(texto).GerarXML().OuterXml;
            var arquivoSerializado = XElement.Parse(serializado);
            ValidarSchema(arquivoSerializado, esperado: true);
            Assert.Equal(arquivo.Element(Namespace + "ni").Value, arquivoSerializado.Element(Namespace + "ni").Value);
            Assert.Equal(arquivo.Element(Namespace + "tiqueteSolicitacao").Value,
                arquivoSerializado.Element(Namespace + "tiqueteSolicitacao").Value);
        }

        private static void ValidarSchema(XElement elemento, bool esperado)
        {
            var documento = new System.Xml.XmlDocument();
            documento.LoadXml(elemento.ToString());
            var validador = new ValidarSchema();
            validador.Validar(documento, "AACBS." + elemento.Name.LocalName + "_v1.00.xsd", Namespace.NamespaceName);
            Assert.True(esperado == validador.Success, validador.ErrorMessage);
        }
    }
}
