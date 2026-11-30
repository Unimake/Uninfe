using NFe.Components;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Unimake.Business.DFe;
using Unimake.Business.DFe.Servicos;
using Xunit;
using Modelos = Unimake.Business.DFe.Xml.AACBS;

namespace UniNFe.Test.AACBS
{
    public class AACBSModelosTests
    {
        internal const string NamespaceAACBS = "http://www.unimake.com.br/dfe/aacbs";
        internal static readonly XNamespace Ns = NamespaceAACBS;

        public static IEnumerable<object[]> Pedidos()
        {
            yield return new object[] { "debitos-0001", "consultar-debitos", "consultarDebitos", "retConsultarDebitos", Propriedade.TipoEnvio.AACBSConsultarDebitos, typeof(Modelos.ConsultarDebitos), typeof(Modelos.RetConsultarDebitos) };
            yield return new object[] { "creditos-0001", "consultar-creditos", "consultarCreditos", "retConsultarCreditos", Propriedade.TipoEnvio.AACBSConsultarCreditos, typeof(Modelos.ConsultarCreditos), typeof(Modelos.RetConsultarCreditos) };
            foreach (var familia in new[] { "debitos", "creditos" })
            {
                yield return new object[] { familia + "-0002", "consultar-situacao-solicitacao", "consultarSituacaoSolicitacao", "retConsultarSituacaoSolicitacao", Propriedade.TipoEnvio.AACBSConsultarSituacaoSolicitacao, typeof(Modelos.ConsultarSituacaoSolicitacao), typeof(Modelos.RetConsultarSituacaoSolicitacao) };
                yield return new object[] { familia + "-0003", "consultar-link-download", "consultarLinkDownload", "retConsultarLinkDownload", Propriedade.TipoEnvio.AACBSConsultarLinkDownload, typeof(Modelos.ConsultarLinkDownload), typeof(Modelos.RetConsultarLinkDownload) };
                yield return new object[] { familia + "-0004", "baixar-arquivo", "baixarArquivoRetorno", "retBaixarArquivoRetorno", Propriedade.TipoEnvio.AACBSBaixarArquivoRetorno, typeof(Modelos.BaixarArquivoRetorno), typeof(Modelos.RetBaixarArquivoRetorno) };
            }
        }

        [Theory]
        [MemberData(nameof(Pedidos))]
        public void ModelosPublicadosCorrespondemAoContratoEValidamNoPacote(
            string identificador, string sufixo, string raiz, string raizRetorno,
            Propriedade.TipoEnvio tipo, Type tipoPedido, Type tipoRetorno)
        {
            var extensao = Propriedade.Extensao(tipo);
            Assert.Equal("-ped-aacbs-" + sufixo + ".xml", extensao.EnvioXML);
            Assert.Equal("-ret-ped-aacbs-" + sufixo + ".xml", extensao.RetornoXML);
            Assert.Equal("-ret-ped-aacbs-" + sufixo + ".err", extensao.RetornoERR);
            Assert.True(string.IsNullOrEmpty(extensao.EnvioTXT));
            Assert.True(string.IsNullOrEmpty(extensao.RetornoTXT));

            ValidarModelo(identificador + extensao.EnvioXML, false, raiz, tipoPedido);
            ValidarModelo(identificador + extensao.RetornoXML, true, raizRetorno, tipoRetorno);
        }

        [Theory]
        [InlineData("debitos", "DEBITOS", "retArquivoDebitos", "00000001", false)]
        [InlineData("creditos", "CREDITOS", "retArquivoCreditos", "00000001000136", true)]
        public void ModelosReconstroemOFluxoDoTiqueteEArquivoFiscal(
            string prefixo, string familia, string raizArquivo, string ni, bool preenchido)
        {
            var abertura = Ler(prefixo + "-0001-ped-aacbs-consultar-" + prefixo + ".xml");
            var retornoAbertura = Ler(prefixo + "-0001-ret-ped-aacbs-consultar-" + prefixo + ".xml", true);
            var situacao = Ler(prefixo + "-0002-ped-aacbs-consultar-situacao-solicitacao.xml");
            var retornoSituacao = Ler(prefixo + "-0002-ret-ped-aacbs-consultar-situacao-solicitacao.xml", true);
            var link = Ler(prefixo + "-0003-ped-aacbs-consultar-link-download.xml");
            var retornoLink = Ler(prefixo + "-0003-ret-ped-aacbs-consultar-link-download.xml", true);
            var baixar = Ler(prefixo + "-0004-ped-aacbs-baixar-arquivo.xml");
            var retornoBaixar = Ler(prefixo + "-0004-ret-ped-aacbs-baixar-arquivo.xml", true);
            var fiscal = Assert.Single(retornoBaixar.Elements());

            var tiquete = (string)retornoAbertura.Element(Ns + "tiqueteSolicitacao");
            Assert.All(new[] { situacao, link, baixar, fiscal }, xml =>
                Assert.Equal(tiquete, (string)xml.Element(Ns + "tiqueteSolicitacao")));
            Assert.Equal("CONCLUIDA", (string)retornoSituacao.Element(Ns + "situacao"));
            Assert.Equal((string)abertura.Element(Ns + "cnpj"), (string)baixar.Element(Ns + "cnpj"));
            Assert.Equal("00000001", (string)abertura.Element(Ns + "cnpj"));
            Assert.Equal(familia, (string)baixar.Element(Ns + "tipoConsulta"));
            Assert.Equal(Ns + raizArquivo, fiscal.Name);
            Assert.Equal(ni, (string)fiscal.Element(Ns + "ni"));
            Assert.Equal(preenchido, fiscal.Element(Ns + "apuracao").Elements().Any());
            var url = (string)retornoLink.Element(Ns + "urlAssinada");
            Assert.Equal(url, (string)baixar.Element(Ns + "urlAssinada"));
            Assert.Equal("example.com", new Uri(url).Host);
            Assert.Contains("?teste=a%2Bb&v=2", url);
        }

        [Fact]
        public void SomenteCincoOperacoesDeNegocioTemContratoAACBS()
        {
            var operacoes = Enum.GetValues(typeof(Servicos)).Cast<Servicos>()
                .Where(servico => servico.ToString().StartsWith("AACBS", StringComparison.Ordinal)).ToArray();
            Assert.Equal(5, operacoes.Length);
            Assert.Equal(5, operacoes.Distinct().Count());
            Assert.DoesNotContain(Enum.GetNames(typeof(TipoAplicativo)), nome => nome.Contains("AACBS"));
            Assert.Equal(8, Directory.GetFiles(Path.GetDirectoryName(Caminho("arquivo.xml")), "*.xml").Length);
            Assert.Equal(8, Directory.GetFiles(Path.GetDirectoryName(Caminho("arquivo.xml", true)), "*.xml").Length);
        }

        internal static string Caminho(string nome, bool retorno = false)
        {
            var pasta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AACBS", "Modelos");
            return Path.Combine(retorno ? Path.Combine(pasta, "Retornos") : pasta, nome);
        }

        private static XElement Ler(string nome, bool retorno = false) => XDocument.Load(Caminho(nome, retorno)).Root;

        private static void ValidarModelo(string nome, bool retorno, string raiz, Type tipo)
        {
            var xml = new XmlDocument { PreserveWhitespace = true };
            xml.Load(Caminho(nome, retorno));
            Assert.Equal("utf-8", Assert.IsType<XmlDeclaration>(xml.FirstChild).Encoding);
            Assert.Equal(raiz, xml.DocumentElement.LocalName);
            Assert.Equal(NamespaceAACBS, xml.DocumentElement.NamespaceURI);
            Assert.Equal("1.00", xml.DocumentElement.GetAttribute("versao"));

            var validacao = new ValidarEstruturaXML().ValidarServico(xml, new Configuracao
            {
                TipoDFe = TipoDFe.AACBS,
                CodigoUF = (int)UFBrasil.AN,
                TipoAmbiente = TipoAmbiente.Producao,
                SchemaVersao = "1.00",
                BuscarConfiguracaoPastaBase = false
            });
            Assert.True(validacao.Validado, validacao.MensagemRetorno);
            using (var reader = new XmlNodeReader(xml))
            {
                var modelo = Assert.IsAssignableFrom<Modelos.AACBSBase>(new XmlSerializer(tipo).Deserialize(reader));
                Assert.Equal("1.00", modelo.Versao);
            }
        }
    }
}
