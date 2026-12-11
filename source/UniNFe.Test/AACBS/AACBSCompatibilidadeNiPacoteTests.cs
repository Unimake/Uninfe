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
        [InlineData("consultarPagamentos")]
        [InlineData("consultarRecolhimentos")]
        public void PedidoContinuaComIdentificacaoDeOitoDigitos(string raiz)
        {
            var pedido = new XElement(Namespace + raiz,
                new XAttribute("versao", "1.00"),
                new XElement(Namespace + "cnpj", "00000001"));

            ValidarSchema(pedido, esperado: true);

            pedido.Element(Namespace + "cnpj").Value = "00000001000002";
            ValidarSchema(pedido, esperado: false);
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
