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
            yield return new object[] { "pagamentos-0001", "consultar-pagamentos", "consultarPagamentos", "retConsultarPagamentos", Propriedade.TipoEnvio.AACBSConsultarPagamentos, typeof(Modelos.ConsultarPagamentos), typeof(Modelos.RetConsultarPagamentos) };
            yield return new object[] { "recolhimentos-0001", "consultar-recolhimentos", "consultarRecolhimentos", "retConsultarRecolhimentos", Propriedade.TipoEnvio.AACBSConsultarRecolhimentos, typeof(Modelos.ConsultarRecolhimentos), typeof(Modelos.RetConsultarRecolhimentos) };
            foreach (var variante in new[] { "-0001", "-parcial-0001" })
            {
                yield return new object[] { "rad" + variante, "gerar-darf-adquirente", "gerarDarfAdquirente", "retGerarDarfAdquirente", Propriedade.TipoEnvio.AACBSGerarDarfAdquirente, typeof(Modelos.GerarDarfAdquirente), typeof(Modelos.RetGerarDarfAdquirente) };
                yield return new object[] { "pcont" + variante, "gerar-darf-contribuinte", "gerarDarfContribuinte", "retGerarDarfContribuinte", Propriedade.TipoEnvio.AACBSGerarDarfContribuinte, typeof(Modelos.GerarDarfContribuinte), typeof(Modelos.RetGerarDarfContribuinte) };
            }
            foreach (var familia in new[] { "debitos", "creditos", "rad", "pcont", "pagamentos", "recolhimentos" })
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
        [InlineData("debitos", "DEBITOS", "retArquivoDebitos", "00000001", false, "?teste=a%2Bb&v=2")]
        [InlineData("creditos", "CREDITOS", "retArquivoCreditos", "00000001000136", true, "?teste=a%2Bb&v=2")]
        [InlineData("pagamentos", "PAGAMENTOS", "retArquivoPagamentos", "00000001000136", true, "?teste=a%2Bb&v=1")]
        [InlineData("recolhimentos", "RECOLHIMENTOS", "retArquivoRecolhimentos", "00000001000136", true, "?teste=a%2Bb&v=1")]
        public void ModelosReconstroemOFluxoDoTiqueteEArquivoFiscal(
            string prefixo, string familia, string raizArquivo, string ni, bool preenchido, string queryEsperada)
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
            Assert.Contains(queryEsperada, url);
            Assert.Equal((string)retornoLink.Element(Ns + "urlAssinadaExpiraEm"), (string)baixar.Element(Ns + "urlAssinadaExpiraEm"));
        }

        [Theory]
        [InlineData("rad", "gerar-darf-adquirente", "DARF_ADQUIRENTE", "retArquivoDarfAdquirente", "dataMaximaPagamento", -1)]
        [InlineData("pcont", "gerar-darf-contribuinte", "DARF_CONTRIBUINTE", "retArquivoDarfContribuinte", "dataVencimento", 120)]
        public void ModelosDarfReconstroemOFluxoSemCamposDeApuracao(
            string prefixo, string operacao, string familia, string raizArquivo, string campoData, int estimativa)
        {
            var abertura = Ler(prefixo + "-0001-ped-aacbs-" + operacao + ".xml");
            var recibo = Ler(prefixo + "-0001-ret-ped-aacbs-" + operacao + ".xml", true);
            var situacao = Ler(prefixo + "-0002-ped-aacbs-consultar-situacao-solicitacao.xml");
            var retornoSituacao = Ler(prefixo + "-0002-ret-ped-aacbs-consultar-situacao-solicitacao.xml", true);
            var link = Ler(prefixo + "-0003-ped-aacbs-consultar-link-download.xml");
            var retornoLink = Ler(prefixo + "-0003-ret-ped-aacbs-consultar-link-download.xml", true);
            var download = Ler(prefixo + "-0004-ped-aacbs-baixar-arquivo.xml");
            var fiscal = Assert.Single(Ler(prefixo + "-0004-ret-ped-aacbs-baixar-arquivo.xml", true).Elements());

            Assert.Equal("00000001", (string)abertura.Element(Ns + "cnpj"));
            Assert.Equal((string)abertura.Element(Ns + "cnpj"), (string)download.Element(Ns + "cnpj"));
            Assert.Equal("PAGAMENTO_TOTAL", (string)abertura.Element(Ns + "opcaoPagamento"));
            Assert.Null(abertura.Element(Ns + "valorDarfParcial"));
            Assert.Equal(new[] { Ns + "tiqueteSolicitacao", Ns + "tEASegundos" }, recibo.Elements().Select(xml => xml.Name));
            Assert.Equal(estimativa, (int)recibo.Element(Ns + "tEASegundos"));
            var tiquete = (string)recibo.Element(Ns + "tiqueteSolicitacao");
            Assert.All(new[] { situacao, link, download, fiscal }, xml =>
                Assert.Equal(tiquete, (string)xml.Element(Ns + "tiqueteSolicitacao")));
            Assert.Equal("CONCLUIDA", (string)retornoSituacao.Element(Ns + "situacao"));
            Assert.Equal(familia, (string)download.Element(Ns + "tipoConsulta"));
            Assert.Equal(Ns + raizArquivo, fiscal.Name);
            Assert.Equal("DARF_GERADO", (string)fiscal.Element(Ns + "cdRetorno"));
            Assert.Null(fiscal.Element(Ns + "ni"));
            Assert.Null(fiscal.Element(Ns + "apuracao"));
            Assert.NotNull(fiscal.Element(Ns + "informacoesPagamento").Element(Ns + campoData));
            var url = (string)retornoLink.Element(Ns + "urlAssinada");
            Assert.Equal(url, (string)download.Element(Ns + "urlAssinada"));
            Assert.Equal("example.com", new Uri(url).Host);
            Assert.Equal((string)retornoLink.Element(Ns + "urlAssinadaExpiraEm"), (string)download.Element(Ns + "urlAssinadaExpiraEm"));
        }

        [Fact]
        public void ModelosParciaisPreservamAOrdemDoRadEOValorEscalarDoPcont()
        {
            var rad = Ler("rad-parcial-0001-ped-aacbs-gerar-darf-adquirente.xml");
            var radTotal = Ler("rad-0001-ped-aacbs-gerar-darf-adquirente.xml");
            var pcont = Ler("pcont-parcial-0001-ped-aacbs-gerar-darf-contribuinte.xml");
            Assert.All(new[] { rad, pcont }, xml => Assert.Equal("PAGAMENTO_PARCIAL", (string)xml.Element(Ns + "opcaoPagamento")));
            var chaves = rad.Element(Ns + "chaveDFE").Elements().Select(item => (string)item).ToArray();
            Assert.Equal(2, chaves.Length);
            Assert.Equal(2, chaves.Distinct().Count());
            Assert.All(chaves, chave => Assert.Equal(44, chave.Length));
            Assert.Equal(chaves, radTotal.Element(Ns + "chaveDFE").Elements().Select(item => (string)item));
            Assert.Equal(new[] { 0m, 9999999999999999.99m }, rad.Element(Ns + "valorDarfParcial").Elements().Select(item => (decimal)item));
            Assert.Equal("02/2028", (string)pcont.Element(Ns + "pa"));
            Assert.Equal(0m, (decimal)pcont.Element(Ns + "valorDarfParcial"));
            Assert.False(pcont.Element(Ns + "valorDarfParcial").HasElements);
        }

        [Fact]
        public void NoveOperacoesESeusModelosTemContratoAACBS()
        {
            var operacoes = Enum.GetValues(typeof(Servicos)).Cast<Servicos>()
                .Where(servico => servico.ToString().StartsWith("AACBS", StringComparison.Ordinal)).ToArray();
            Assert.Equal(9, operacoes.Length);
            Assert.Equal(9, operacoes.Distinct().Count());
            Assert.DoesNotContain(Enum.GetNames(typeof(TipoAplicativo)), nome => nome.Contains("AACBS"));
            var pedidos = Pedidos().ToArray();
            Assert.Equal(26, pedidos.Length);
            Assert.Equal(9, pedidos.Select(pedido => (Propriedade.TipoEnvio)pedido[4]).Distinct().Count());
            foreach (var retorno in new[] { false, true })
            {
                var esperados = pedidos.Select(pedido => pedido[0] + (retorno ? "-ret" : string.Empty) + "-ped-aacbs-" + pedido[1] + ".xml");
                var encontrados = Directory.GetFiles(Path.GetDirectoryName(Caminho("arquivo.xml", retorno)), "*.xml")
                    .Select(Path.GetFileName);
                Assert.Equal(esperados.OrderBy(nome => nome), encontrados.OrderBy(nome => nome));
            }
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
