using NFe.Components;
using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Unimake.Business.DFe.Utility;
using Unimake.Business.DFe.Xml.AACBS;
using Xunit;

namespace UniNFe.Test.AACBS
{
    [Collection("AACBS Serial")]
    public sealed class AACBSPagamentosRecolhimentosTests : AACBSTestFixture
    {
        private static readonly XNamespace Ns = AACBSModelosTests.Ns;
        private const string SufixoSituacao = "-ped-aacbs-consultar-situacao-solicitacao.xml";
        private const string SufixoLink = "-ped-aacbs-consultar-link-download.xml";
        private const string SufixoDownload = "-ped-aacbs-baixar-arquivo.xml";
        private const string PedidoDownload = "erp" + SufixoDownload;
        private const string ErroDownload = "erp-ret-ped-aacbs-baixar-arquivo.err";

        [Theory]
        [InlineData("pagamentos", Servicos.AACBSConsultarPagamentos, "TÍQUETE-SINTÉTICO-PAGAMENTOS-01", true)]
        [InlineData("recolhimentos", Servicos.AACBSConsultarRecolhimentos, "TÍQUETE-SINTÉTICO-RECOLHIMENTOS-01", false)]
        public void ErpAvancaOPedidoPorQuatroArquivosSemEncadeamentoAutomatico(
            string familia, Servicos abertura, string tiqueteEsperado, bool comExpiracao)
        {
            var sufixoAbertura = "-ped-aacbs-consultar-" + familia + ".xml";
            var pedido = LerModelo(familia + "-0001", sufixoAbertura);
            using (var contexto = new Contexto("erp" + sufixoAbertura, pedido))
            {
                var recibo = ProcessarEtapa(contexto, contexto.ArquivoEnvio, sufixoAbertura,
                    LerModelo(familia + "-0001", sufixoAbertura, true), abertura);
                var tiquete = recibo.Element(Ns + "tiqueteSolicitacao").Value;
                Assert.Equal(tiqueteEsperado, tiquete);
                Assert.Equal(60, (int)recibo.Element(Ns + "tEASegundos"));

                var caminho = GravarPedido(contexto, "consultarSituacaoSolicitacao", SufixoSituacao,
                    new XElement(Ns + "tiqueteSolicitacao", tiquete));
                var situacao = ProcessarEtapa(contexto, caminho, SufixoSituacao,
                    LerModelo(familia + "-0002", SufixoSituacao, true), abertura, Servicos.AACBSConsultarSituacaoSolicitacao);
                Assert.Equal("CONCLUIDA", (string)situacao.Element(Ns + "situacao"));

                caminho = GravarPedido(contexto, "consultarLinkDownload", SufixoLink, new XElement(Ns + "tiqueteSolicitacao", tiquete));
                var retornoLink = XElement.Parse(LerModelo(familia + "-0003", SufixoLink, true));
                if (!comExpiracao)
                {
                    retornoLink.Element(Ns + "urlAssinadaExpiraEm").Remove();
                    var urlAssinada = retornoLink.Element(Ns + "urlAssinada");
                    urlAssinada.Value += "&simulacao=" + new string('a', 256);
                }
                var link = ProcessarEtapa(contexto, caminho, SufixoLink, retornoLink.ToString(), abertura,
                    Servicos.AACBSConsultarSituacaoSolicitacao, Servicos.AACBSConsultarLinkDownload);
                var url = link.Element(Ns + "urlAssinada").Value;
                Assert.Contains("%2F", url);
                Assert.Contains("%2B", url);
                Assert.Contains("&", url);
                Assert.True(url.Length > 255);
                var expiracao = (string)link.Element(Ns + "urlAssinadaExpiraEm");
                Assert.Equal(comExpiracao ? "2028-03-02T12:00:00-03:00" : null, expiracao);

                caminho = GravarPedido(contexto, "baixarArquivoRetorno", SufixoDownload,
                    new XElement(Ns + "tipoConsulta", familia.ToUpperInvariant()),
                    new XElement(Ns + "cnpj", XElement.Parse(pedido).Element(Ns + "cnpj").Value),
                    new XElement(Ns + "tiqueteSolicitacao", tiquete),
                    new XElement(Ns + "urlAssinada", url),
                    expiracao == null ? null : new XElement(Ns + "urlAssinadaExpiraEm", expiracao));
                var arquivo = ProcessarEtapa(contexto, caminho, SufixoDownload,
                    LerModelo(familia + "-0004", SufixoDownload, true), abertura,
                    Servicos.AACBSConsultarSituacaoSolicitacao, Servicos.AACBSConsultarLinkDownload, Servicos.AACBSBaixarArquivoRetorno);
                var download = XMLUtility.Deserializar<BaixarArquivoRetorno>(contexto.Chamadas.Last().Xml);
                Assert.Equal(url, download.UrlAssinada);
                Assert.Equal(expiracao, download.UrlAssinadaExpiraEmField);
                Assert.Equal(tiquete, Assert.Single(arquivo.Elements()).Element(Ns + "tiqueteSolicitacao").Value);
            }
        }

        [Theory]
        [InlineData("pagamentos", "00000001", false)]
        [InlineData("pagamentos", "00000001", true)]
        [InlineData("pagamentos", "00000001000136", false)]
        [InlineData("pagamentos", "00000001000136", true)]
        [InlineData("recolhimentos", "00000001", false)]
        [InlineData("recolhimentos", "00000001", true)]
        [InlineData("recolhimentos", "00000001000136", false)]
        [InlineData("recolhimentos", "00000001000136", true)]
        public void DownloadPreservaNiApuracaoVaziaOuPreenchidaEmXmlENoObjeto(string familia, string ni, bool preenchido)
        {
            var modelo = familia + "-0004";
            var envelope = XElement.Parse(LerModelo(modelo, SufixoDownload, true));
            var ramo = Assert.Single(envelope.Elements());
            ramo.SetElementValue(Ns + "ni", ni);
            if (!preenchido)
            {
                ramo.Element(Ns + "apuracao").RemoveNodes();
            }
            using (var contexto = new Contexto(PedidoDownload, LerModelo(modelo, SufixoDownload)))
            {
                var xml = ProcessarEtapa(contexto, contexto.ArquivoEnvio, SufixoDownload, envelope.ToString(),
                    Servicos.AACBSBaixarArquivoRetorno);
                var fiscal = Assert.Single(xml.Elements());
                Assert.Equal(ramo.Name, fiscal.Name);
                Assert.Equal(ni, (string)fiscal.Element(Ns + "ni"));
                Assert.Equal(preenchido, fiscal.Element(Ns + "apuracao").HasElements);
                var tipado = XMLUtility.Deserializar<RetBaixarArquivoRetorno>(xml.ToString());
                if (familia == "pagamentos")
                {
                    Assert.Null(tipado.ArquivoRecolhimentos);
                    ConferirPagamentos(tipado.ArquivoPagamentos, ni, preenchido);
                }
                else
                {
                    Assert.Null(tipado.ArquivoPagamentos);
                    ConferirRecolhimentos(tipado.ArquivoRecolhimentos, ni, preenchido);
                }
            }
        }

        [Theory]
        [InlineData("pagamentos", "tiquete")]
        [InlineData("pagamentos", "espaco")]
        [InlineData("pagamentos", "sem-ramo")]
        [InlineData("pagamentos", "dois-ramos")]
        [InlineData("recolhimentos", "tiquete")]
        [InlineData("recolhimentos", "espaco")]
        [InlineData("recolhimentos", "sem-ramo")]
        [InlineData("recolhimentos", "dois-ramos")]
        public void DownloadDescartaRespostaNovaComTiqueteDiferenteOuRamoInvalido(string familia, string alteracao)
        {
            var modelo = familia + "-0004";
            var pedido = XElement.Parse(LerModelo(modelo, SufixoDownload));
            var envelope = XElement.Parse(LerModelo(modelo, SufixoDownload, true));
            var ramo = Assert.Single(envelope.Elements());
            var tiquete = pedido.Element(Ns + "tiqueteSolicitacao");
            switch (alteracao)
            {
                case "tiquete":
                    ramo.SetElementValue(Ns + "tiqueteSolicitacao", "OUTRO-TÍQUETE-SINTÉTICO-01");
                    break;
                case "espaco":
                    tiquete.Value = " " + tiquete.Value + " ";
                    break;
                case "sem-ramo":
                    ramo.Remove();
                    break;
                case "dois-ramos":
                    envelope.Add(new XElement(ramo));
                    break;
            }
            using (var contexto = new Contexto(PedidoDownload, pedido.ToString()))
            {
                contexto.Responder = () => envelope.ToString();

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Equal(Servicos.AACBSBaixarArquivoRetorno, Assert.Single(contexto.Chamadas).Servico);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(ErroDownload, Path.GetFileName(arquivo));
                var erro = File.ReadAllText(arquivo);
                Assert.Contains("Categoria|Retorno", erro);
                Assert.DoesNotContain("OUTRO-TÍQUETE-SINTÉTICO-01", erro);
                Assert.DoesNotContain(tiquete.Value.Trim(), erro);
            }
        }

        [Theory]
        [InlineData("pagamentos")]
        [InlineData("recolhimentos")]
        public void DownloadPreservaEspacosDoTiqueteQuandoPedidoERespostaCoincidem(string familia)
        {
            var modelo = familia + "-0004";
            var pedido = XElement.Parse(LerModelo(modelo, SufixoDownload));
            var envelope = XElement.Parse(LerModelo(modelo, SufixoDownload, true));
            var tiquete = "  " + pedido.Element(Ns + "tiqueteSolicitacao").Value + " ";
            pedido.SetElementValue(Ns + "tiqueteSolicitacao", tiquete);
            Assert.Single(envelope.Elements()).SetElementValue(Ns + "tiqueteSolicitacao", tiquete);
            using (var contexto = new Contexto(PedidoDownload, pedido.ToString()))
            {
                var xml = ProcessarEtapa(contexto, contexto.ArquivoEnvio, SufixoDownload, envelope.ToString(),
                    Servicos.AACBSBaixarArquivoRetorno);
                Assert.Equal(tiquete, (string)Assert.Single(xml.Elements()).Element(Ns + "tiqueteSolicitacao"));
            }
        }

        [Theory]
        [InlineData("pagamentos")]
        [InlineData("recolhimentos")]
        public void FalhaSimuladaDeExpiracaoNaoDisparaOutraOperacao(string familia)
        {
            var pedido = XElement.Parse(LerModelo(familia + "-0004", SufixoDownload));
            pedido.SetElementValue(Ns + "urlAssinadaExpiraEm", "2020-02-29T23:59:59-03:00");
            var entrada = pedido.ToString();
            using (var contexto = new Contexto(PedidoDownload, entrada))
            {
                contexto.Responder = () => throw new InvalidOperationException("AACBS: a URL assinada está expirada.");

                ProcessarArquivo(contexto.ArquivoEnvio);

                var chamada = Assert.Single(contexto.Chamadas);
                Assert.Equal(Servicos.AACBSBaixarArquivoRetorno, chamada.Servico);
                Assert.Equal(entrada, chamada.Xml);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(ErroDownload, Path.GetFileName(arquivo));
                var erro = File.ReadAllText(arquivo);
                Assert.DoesNotContain("ResultadoIndeterminado|", erro);
                Assert.DoesNotContain((string)pedido.Element(Ns + "urlAssinada"), erro);
            }
        }

        private static void ConferirPagamentos(RetArquivoPagamentos arquivo, string ni, bool preenchido)
        {
            Assert.Equal(ni, arquivo.Ni);
            Assert.Equal(CnpjMatriz, arquivo.NiConsumidor);
            Assert.Equal("2028-03-01T10:30:00.1234567-03:00", arquivo.GeradoEmField);
            if (!preenchido)
            {
                Assert.Empty(arquivo.Apuracao);
                return;
            }
            var apuracao = Assert.Single(arquivo.Apuracao);
            Assert.Equal("2028-02-29", apuracao.DataArrecadacao);
            Assert.Collection(apuracao.Pagamentos,
                rad =>
                {
                    Assert.Equal(1, rad.Tipo);
                    Assert.Equal("00000000000000001", rad.NumeroDarf);
                    Assert.Equal(CnpjMatriz, rad.NiAdquirente);
                    var composicao = Assert.Single(rad.Composicao);
                    Assert.Equal("2028-03-20T00:00:00.0100-03:00", composicao.Vencimento);
                    Assert.Equal(9.99m, composicao.Principal);
                    Assert.Equal(0.00m, composicao.Multa);
                    Assert.Equal(0.01m, composicao.Juros);
                    Assert.Equal(10.00m, composicao.Total);
                },
                pcont =>
                {
                    Assert.Equal(2, pcont.Tipo);
                    Assert.Equal("00000000000000002", pcont.NumeroDarf);
                    Assert.Equal(CnpjMatriz, pcont.NiContribuinte);
                    var composicao = Assert.Single(pcont.Composicao);
                    Assert.Equal("2028-03-20", composicao.Vencimento);
                    Assert.Equal(10.34m, composicao.Principal);
                });
        }

        private static void ConferirRecolhimentos(RetArquivoRecolhimentos arquivo, string ni, bool preenchido)
        {
            Assert.Equal(ni, arquivo.Ni);
            Assert.Equal(CnpjMatriz, arquivo.NiConsumidor);
            Assert.Equal("2028-03-01T10:30:00.1234567-03:00", arquivo.GeradoEmField);
            if (!preenchido)
            {
                Assert.Empty(arquivo.Apuracao);
                return;
            }
            var apuracao = Assert.Single(arquivo.Apuracao);
            Assert.Equal("2028-02-29", apuracao.DataArrecadacao);
            var recolhimento = Assert.Single(apuracao.Pagamentos);
            Assert.Equal(1, recolhimento.Tipo);
            Assert.Equal("00000000000000003", recolhimento.NumeroDarf);
            var composicao = Assert.Single(recolhimento.Composicao);
            Assert.Equal("2028-03-20", composicao.Vencimento);
            Assert.Equal(CnpjMatriz, composicao.NiFornecedor);
            Assert.Equal(12.34m, composicao.Principal);
        }

        private static string LerModelo(string modelo, string sufixo, bool retorno = false) =>
            File.ReadAllText(AACBSModelosTests.Caminho(modelo + (retorno ? "-ret" : string.Empty) + sufixo, retorno));

        private static string GravarPedido(Contexto contexto, string raiz, string sufixo, params XElement[] campos)
        {
            var caminho = Path.Combine(contexto.Empresa.PastaXmlEnvio, "erp" + sufixo);
            var pedido = new XElement(Ns + raiz, new XAttribute("versao", "1.00"), campos);
            File.WriteAllText(caminho, pedido.ToString());
            return caminho;
        }

        private XElement ProcessarEtapa(Contexto contexto, string caminho, string sufixo, string resposta, params Servicos[] operacoes)
        {
            var pedido = File.ReadAllText(caminho);
            contexto.Responder = () => resposta;

            ProcessarArquivo(caminho);

            Assert.Equal(operacoes, contexto.Chamadas.Select(chamada => chamada.Servico));
            Assert.Equal(pedido, contexto.Chamadas.Last().Xml);
            Assert.False(File.Exists(caminho));
            Assert.Empty(Directory.GetFiles(contexto.PastaRetorno, "*.err"));
            Assert.Equal(operacoes.Length, Directory.GetFiles(contexto.PastaRetorno, "*.xml").Length);
            var xml = File.ReadAllText(Path.Combine(contexto.PastaRetorno, "erp-ret" + sufixo));
            Assert.Equal(resposta, xml);
            return XElement.Parse(xml);
        }
    }
}
