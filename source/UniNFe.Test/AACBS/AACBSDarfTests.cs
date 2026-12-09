using NFe.Components;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Xunit;

namespace UniNFe.Test.AACBS
{
    [Collection("AACBS Serial")]
    public sealed class AACBSDarfTests : AACBSTestFixture
    {
        private static readonly XNamespace Ns = AACBSModelosTests.Ns;
        private const string SufixoDownload = "-ped-aacbs-baixar-arquivo.xml";
        private const string PedidoDownload = "erp-ret" + SufixoDownload;
        private const string ErroDownload = "erp-ret-ret-ped-aacbs-baixar-arquivo.err";
        private const string DadosEstruturados = "<dadosInvalidos>" +
            "<item tipo=\"texto\"><campo>chaveDFE</campo><valor>  EXEMPLO  </valor></item>" +
            "<item tipo=\"numero\"><campo>valorDarfParcial</campo><valor>-1.20e+3</valor></item>" +
            "</dadosInvalidos>";

        [Theory]
        [InlineData("rad", "gerar-darf-adquirente")]
        [InlineData("pcont", "gerar-darf-contribuinte")]
        public void AberturasDarfAceitamPrefixoXmlEPreservamOTexto(string familia, string operacao)
        {
            var sufixo = "-ped-aacbs-" + operacao + ".xml";
            var documento = XElement.Parse(LerModelo(familia + "-0001", sufixo));
            documento.Attribute("xmlns").Remove();
            documento.SetAttributeValue(XNamespace.Xmlns + "a", Ns.NamespaceName);
            var pedido = documento.ToString(SaveOptions.DisableFormatting);
            var retorno = LerModelo(familia + "-0001", sufixo, true);
            using (var contexto = new Contexto("erp-ret" + sufixo, pedido))
            {
                contexto.Responder = () => retorno;
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Equal(pedido, Assert.Single(contexto.Chamadas).Xml);
                Assert.Equal(retorno, File.ReadAllText(Assert.Single(Directory.GetFiles(contexto.PastaRetorno))));
            }
        }

        [Theory]
        [InlineData(1)]
        [InlineData(99)]
        public void RadAceitaLimitesDoLoteEPreservaAsChavesComoTexto(int quantidade)
        {
            var chaves = Enumerable.Range(1, quantidade).Select(i => "CHAVE-SINTETICA-" + i.ToString("D27", CultureInfo.InvariantCulture) + " ");
            var parcial = new XElement(Ns + "valorDarfParcial", Enumerable.Repeat(0, quantidade).Select(valor => new XElement(Ns + "item", valor)));
            var pedido = new XElement(Ns + "gerarDarfAdquirente", new XAttribute("versao", "1.00"),
                new XElement(Ns + "cnpj", "00000001"),
                new XElement(Ns + "chaveDFE", chaves.Select(chave => new XElement(Ns + "item", chave))),
                new XElement(Ns + "opcaoPagamento", "PAGAMENTO_PARCIAL"), parcial);
            var entrada = pedido.ToString(SaveOptions.DisableFormatting);
            var retorno = LerModelo("rad-parcial-0001", "-ped-aacbs-gerar-darf-adquirente.xml", true);
            using (var contexto = new Contexto("erp-ped-aacbs-gerar-darf-adquirente.xml", entrada))
            {
                contexto.Responder = () => retorno;
                ProcessarArquivo(contexto.ArquivoEnvio);

                var chamada = Assert.Single(contexto.Chamadas);
                Assert.Equal(Servicos.AACBSGerarDarfAdquirente, chamada.Servico);
                Assert.Equal(entrada, chamada.Xml);
                var pedidoExecutado = XElement.Parse(chamada.Xml);
                Assert.Equal(chaves, pedidoExecutado.Element(Ns + "chaveDFE").Elements().Select(item => item.Value));
                Assert.Equal(quantidade, pedidoExecutado.Element(Ns + "valorDarfParcial").Elements().Count());
                Assert.Equal(retorno, File.ReadAllText(Assert.Single(Directory.GetFiles(contexto.PastaRetorno))));
            }
        }

        [Theory]
        [InlineData("rad", "gerar-darf-adquirente", "cnpj-longo")]
        [InlineData("pcont", "gerar-darf-contribuinte", "cnpj-diferente")]
        [InlineData("rad", "gerar-darf-adquirente", "lote-vazio")]
        [InlineData("rad", "gerar-darf-adquirente", "lote-grande")]
        [InlineData("rad", "gerar-darf-adquirente", "chave-curta")]
        [InlineData("rad", "gerar-darf-adquirente", "chave-duplicada")]
        [InlineData("rad", "gerar-darf-adquirente", "parcial-ausente")]
        [InlineData("rad", "gerar-darf-adquirente", "parcial-divergente")]
        [InlineData("pcont", "gerar-darf-contribuinte", "parcial-ausente")]
        [InlineData("pcont", "gerar-darf-contribuinte", "opcao-invalida")]
        [InlineData("pcont", "gerar-darf-contribuinte", "valor-fora-da-precisao")]
        [InlineData("pcont", "gerar-darf-contribuinte", "pa-invalido")]
        [InlineData("pcont", "gerar-darf-contribuinte", "versao-invalida")]
        public void AberturasInvalidasSaoRecusadasAntesDaReserva(string familia, string operacao, string alteracao)
        {
            var sufixo = "-ped-aacbs-" + operacao + ".xml";
            var pedido = XElement.Parse(LerModelo(familia + "-parcial-0001", sufixo));
            switch (alteracao)
            {
                case "cnpj-longo": pedido.SetElementValue(Ns + "cnpj", CnpjMatriz); break;
                case "cnpj-diferente": pedido.SetElementValue(Ns + "cnpj", "00000002"); break;
                case "lote-vazio": pedido.Element(Ns + "chaveDFE").RemoveNodes(); break;
                case "lote-grande":
                    var lote = Enumerable.Range(1, 100).Select(i => new XElement(Ns + "item", i.ToString("D44", CultureInfo.InvariantCulture)));
                    pedido.Element(Ns + "chaveDFE").ReplaceNodes(lote);
                    pedido.Element(Ns + "valorDarfParcial").ReplaceNodes(Enumerable.Repeat(0, 100).Select(valor => new XElement(Ns + "item", valor)));
                    break;
                case "chave-curta": pedido.Element(Ns + "chaveDFE").Elements().First().Value = "EXEMPLO"; break;
                case "chave-duplicada":
                    var chaves = pedido.Element(Ns + "chaveDFE").Elements().ToArray();
                    chaves[1].Value = chaves[0].Value;
                    break;
                case "parcial-ausente": pedido.Element(Ns + "valorDarfParcial").Remove(); break;
                case "parcial-divergente": pedido.Element(Ns + "valorDarfParcial").Elements().Last().Remove(); break;
                case "opcao-invalida": pedido.SetElementValue(Ns + "opcaoPagamento", "PAGAMENTO_INDEFINIDO"); break;
                case "valor-fora-da-precisao": pedido.SetElementValue(Ns + "valorDarfParcial", "0.001"); break;
                case "pa-invalido": pedido.SetElementValue(Ns + "pa", "13/2028"); break;
                case "versao-invalida": pedido.SetAttributeValue("versao", "2.00"); break;
            }

            using (var contexto = new Contexto("erp-ret" + sufixo, pedido.ToString(SaveOptions.DisableFormatting)))
            {
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal("erp-ret-ret-ped-aacbs-" + operacao + ".err", Path.GetFileName(arquivo));
                Assert.Contains("Categoria|Arquivo", File.ReadAllText(arquivo));
                Assert.Empty(Directory.GetFiles(contexto.Empresa.PastaXmlErro, "*.tentativa", SearchOption.AllDirectories));
            }
        }

        [Theory]
        [InlineData("rad", "gerar-darf-adquirente", "retGerarDarfAdquirente", false)]
        [InlineData("rad", "gerar-darf-adquirente", "retGerarDarfAdquirente", true)]
        [InlineData("pcont", "gerar-darf-contribuinte", "retGerarDarfContribuinte", false)]
        [InlineData("pcont", "gerar-darf-contribuinte", "retGerarDarfContribuinte", true)]
        public void RejeicaoDeAberturaDarfPreservaDadosInvalidosERetomaSemNovoPost(
            string familia, string operacao, string raiz, bool grupoVazio)
        {
            var sufixo = "-ped-aacbs-" + operacao + ".xml";
            var pedido = LerModelo(familia + "-0001", sufixo);
            var retorno = Xml(raiz, "<codigoErro>DADOS_DE_ENTRADA_INVALIDOS</codigoErro><mensagemErro> Falha sintética </mensagemErro>" +
                (grupoVazio ? "<dadosInvalidos />" : DadosEstruturados));
            using (var contexto = new Contexto("erp" + sufixo, pedido))
            {
                contexto.Responder = () => retorno;
                ProcessarArquivo(contexto.ArquivoEnvio);

                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal("erp-ret" + sufixo, Path.GetFileName(arquivo));
                Assert.Equal(retorno, File.ReadAllText(arquivo));
                File.Delete(arquivo);
                File.WriteAllText(contexto.ArquivoEnvio, pedido);

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Single(contexto.Chamadas);
                Assert.Equal(retorno, File.ReadAllText(arquivo));
            }
        }

        [Theory]
        [InlineData("rad", "ERRO")]
        [InlineData("pcont", "EXPIRADA")]
        public void SituacaoDarfEntregaErroEstruturadoSemDispararOutraOperacao(string familia, string situacao)
        {
            const string sufixo = "-ped-aacbs-consultar-situacao-solicitacao.xml";
            var pedido = LerModelo(familia + "-0002", sufixo);
            var retorno = Situacao(situacao,
                "<codigoErro>ERRO_SINTETICO</codigoErro><mensagemErro> Falha sintética </mensagemErro>" + DadosEstruturados);
            using (var contexto = new Contexto("erp" + sufixo, pedido))
            {
                contexto.Responder = () => retorno;
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Equal(Servicos.AACBSConsultarSituacaoSolicitacao, Assert.Single(contexto.Chamadas).Servico);
                Assert.Equal(retorno, File.ReadAllText(Assert.Single(Directory.GetFiles(contexto.PastaRetorno))));
            }
        }

        [Theory]
        [InlineData("rad", "retArquivoDarfAdquirente")]
        [InlineData("pcont", "retArquivoDarfContribuinte")]
        public void ErroFiscalNoDownloadDarfContinuaXmlComListaTextual(string familia, string ramo)
        {
            var pedido = LerModelo(familia + "-0004", SufixoDownload);
            var tiquete = XElement.Parse(pedido).Element(Ns + "tiqueteSolicitacao").Value;
            var retorno = Xml("retBaixarArquivoRetorno", Xml(ramo,
                "<tiqueteSolicitacao>" + tiquete + "</tiqueteSolicitacao><cdRetorno>DADOS_DE_ENTRADA_INVALIDOS</cdRetorno>" +
                "<mensagem> Dados sintéticos inválidos </mensagem><dadosInvalidos><item>campo</item><item>valorDarfParcial</item><item>campo</item></dadosInvalidos>"));
            using (var contexto = new Contexto(PedidoDownload, pedido))
            {
                contexto.Responder = () => retorno;
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Equal(Servicos.AACBSBaixarArquivoRetorno, Assert.Single(contexto.Chamadas).Servico);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal("erp-ret-ret" + SufixoDownload, Path.GetFileName(arquivo));
                Assert.Equal(retorno, File.ReadAllText(arquivo));
            }
        }

        [Theory]
        [InlineData("rad", true, false, true)]
        [InlineData("rad", false, true, true)]
        [InlineData("rad", true, true, true)]
        [InlineData("pcont", true, false, false)]
        [InlineData("pcont", false, true, false)]
        public void ArquivoDarfExigeSomenteOsGruposDeSucessoDaSuaFamilia(
            string familia, bool removerGuia, bool removerPagamento, bool valido)
        {
            var modelo = familia + "-0004";
            var pedido = LerModelo(modelo, SufixoDownload);
            var envelope = XElement.Parse(LerModelo(modelo, SufixoDownload, true));
            var ramo = Assert.Single(envelope.Elements());
            if (removerGuia) ramo.Element(Ns + "darf").Remove();
            if (removerPagamento) ramo.Element(Ns + "informacoesPagamento").Remove();
            var retorno = envelope.ToString(SaveOptions.DisableFormatting);
            using (var contexto = new Contexto(PedidoDownload, pedido))
            {
                contexto.Responder = () => retorno;
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Single(contexto.Chamadas);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                if (valido)
                {
                    Assert.Equal(retorno, File.ReadAllText(arquivo));
                }
                else
                {
                    Assert.Equal(ErroDownload, Path.GetFileName(arquivo));
                    Assert.Contains("Categoria|Retorno", File.ReadAllText(arquivo));
                }
            }
        }

        [Theory]
        [InlineData("rad")]
        [InlineData("pcont")]
        public void FalhaSimuladaDeExpiracaoArquivaPedidoSemRenovarLinkOuReabrir(string familia)
        {
            var modelo = familia + "-0004";
            var xml = XElement.Parse(LerModelo(modelo, SufixoDownload));
            xml.SetElementValue(Ns + "urlAssinadaExpiraEm", "2020-02-29T23:59:59-03:00");
            var pedido = xml.ToString(SaveOptions.DisableFormatting);
            using (var contexto = new Contexto(PedidoDownload, pedido))
            {
                contexto.Responder = () => throw new InvalidOperationException("AACBS: a URL assinada está expirada.");
                ProcessarArquivo(contexto.ArquivoEnvio);

                var chamada = Assert.Single(contexto.Chamadas);
                Assert.Equal(Servicos.AACBSBaixarArquivoRetorno, chamada.Servico);
                Assert.Equal(pedido, chamada.Xml);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(ErroDownload, Path.GetFileName(arquivo));
                var erro = File.ReadAllText(arquivo);
                Assert.DoesNotContain("ResultadoIndeterminado|", erro);
                Assert.DoesNotContain("EXPIRADA", erro);
                Assert.DoesNotContain(xml.Element(Ns + "urlAssinada").Value, erro);
                Assert.Equal(pedido, File.ReadAllText(Path.Combine(contexto.Empresa.PastaXmlErro, PedidoDownload)));
            }
        }

        [Fact]
        public void UrlAssinadaLongaSemExpiracaoAtravessaOFluxoComoXmlOriginal()
        {
            const string modelo = "pcont-0004";
            var xml = XElement.Parse(LerModelo(modelo, SufixoDownload));
            xml.Element(Ns + "urlAssinadaExpiraEm").Remove();
            var url = xml.Element(Ns + "urlAssinada").Value;
            Assert.True(url.Length > 255);
            Assert.Contains("/a%2Fb/", url);
            Assert.Contains("?teste=a%2Bb&v=2", url);
            var pedido = xml.ToString(SaveOptions.DisableFormatting);
            var retorno = LerModelo(modelo, SufixoDownload, true);
            using (var contexto = new Contexto(PedidoDownload, pedido))
            {
                contexto.Responder = () => retorno;
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Equal(pedido, Assert.Single(contexto.Chamadas).Xml);
                Assert.Equal(retorno, File.ReadAllText(Assert.Single(Directory.GetFiles(contexto.PastaRetorno))));
            }
        }

        private static string LerModelo(string modelo, string sufixo, bool retorno = false) => File.ReadAllText(
            AACBSModelosTests.Caminho(modelo + (retorno ? "-ret" : string.Empty) + sufixo, retorno));
    }
}
