using NFe.Components;
using NFe.Service;
using NFe.Service.AACBS;
using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Xunit;

namespace UniNFe.Test.AACBS
{
    [Collection("AACBS Serial")]
    public class AACBSIntegracaoDominiosTests : AACBSTestFixture
    {
        private static readonly XNamespace Ns = AACBSModelosTests.NamespaceAACBS;
        private const string Identificador = "erp-ped-dominios-env-ret";
        private const string NomePedido = Identificador + "-ped-aacbs-baixar-arquivo.xml";
        private const string NomeRetorno = Identificador + "-ret-ped-aacbs-baixar-arquivo.xml";
        private const string NomeErro = Identificador + "-ret-ped-aacbs-baixar-arquivo.err";
        private const string ChaveControle = "CHAVE-CONTROLE-SINTETICA";
        private const string ChaveConsulta = "CHAVE-CONSULTA-SINTETICA";

        [TeoriaDominiosAtuaisAACBS]
        [InlineData("Debitos", 23, 83)]
        [InlineData("Debitos", 56, 98)]
        [InlineData("Creditos", 23, 83)]
        [InlineData("Creditos", 32, 98)]
        [InlineData("Creditos", 52, 83)]
        public void DownloadEntregaXmlIntegralComCodigosAtuais(string familia, int origem, int documento)
        {
            var entrada = LerPedido(familia);
            var retorno = MontarRetorno(familia, origem, documento);
            using (var contexto = new Contexto(NomePedido, entrada))
            {
                contexto.Responder = () => retorno;

                ProcessarArquivo(contexto.ArquivoEnvio);

                var chamada = Assert.Single(contexto.Chamadas);
                Assert.Equal(Servicos.AACBSBaixarArquivoRetorno, chamada.Servico);
                Assert.Equal(entrada, chamada.Xml);
                var entregue = ConferirArquivoEntregue(contexto, retorno);
                var itens = XDocument.Parse(entregue).Root.Element(Ns + ("retArquivo" + familia))
                    .Element(Ns + "apuracao").Element(Ns + "item")
                    .Element(Ns + familia.ToLowerInvariant()).Elements(Ns + "item").ToArray();
                Assert.Equal(new[] { 0, origem }, itens.Select(item => (int)item.Element(Ns + "origem")).ToArray());
                Assert.Equal(new[] { 55, documento }, itens.Select(item => (int)item.Element(Ns + "documento")).ToArray());
                Assert.False(File.Exists(contexto.ArquivoEnvio));
            }
        }

        [TeoriaDominiosAtuaisAACBS]
        [InlineData("Debitos", 0, 64)]
        [InlineData("Debitos", 0, 94)]
        [InlineData("Creditos", 31, 55)]
        [InlineData("Creditos", 56, 55)]
        [InlineData("Creditos", 0, 64)]
        [InlineData("Creditos", 0, 94)]
        public void DownloadRejeitaEnvelopeInteiroComItemForaDoDominio(string familia, int origem, int documento)
        {
            using (var contexto = new Contexto(NomePedido, LerPedido(familia)))
            {
                contexto.Responder = () => MontarRetorno(familia, origem, documento);

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Equal(Servicos.AACBSBaixarArquivoRetorno, Assert.Single(contexto.Chamadas).Servico);
                ConferirErroSemDadosDoPedidoOuRetorno(contexto, "Retorno");
                Assert.False(File.Exists(contexto.ArquivoEnvio));
            }
        }

        [TeoriaDominiosAtuaisAACBS]
        [InlineData("Debitos", 56, 98, false)]
        [InlineData("Debitos", 56, 98, true)]
        [InlineData("Creditos", 23, 83, false)]
        [InlineData("Creditos", 23, 83, true)]
        public void ReconciliacaoEntregaCodigosAtuaisAposFalhaLocalDePublicacao(
            string familia, int origem, int documento, bool usarCopia)
        {
            var retorno = MontarRetorno(familia, origem, documento);
            using (var contexto = new Contexto(NomePedido, LerPedido(familia)))
            {
                var pedido = MoverPedidoParaTemp(contexto);
                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedido, AACBSTentativa.ExtensaoEntrega);
                var copia = Path.ChangeExtension(registro, AACBSTentativa.ExtensaoCopia);
                Directory.Delete(contexto.PastaRetorno);
                File.WriteAllText(contexto.PastaRetorno, "Bloqueio sintético da pasta Retorno");
                contexto.Responder = () =>
                {
                    if (usarCopia)
                    {
                        // Impede a criação do registro para exercitar a cópia de recuperação.
                        Directory.CreateDirectory(registro);
                    }
                    return retorno;
                };

                ProcessarArquivo(pedido);

                Assert.Equal(Servicos.AACBSBaixarArquivoRetorno, Assert.Single(contexto.Chamadas).Servico);
                Assert.True(File.Exists(pedido));
                if (usarCopia)
                {
                    Assert.Equal(retorno, File.ReadAllText(copia));
                    Directory.Delete(registro);
                }
                else
                {
                    Assert.Equal(AACBSTentativa.Resposta, (int)File.ReadAllBytes(registro)[0]);
                    Assert.False(File.Exists(copia));
                }
                File.Delete(contexto.PastaRetorno);
                Directory.CreateDirectory(contexto.PastaRetorno);

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Single(contexto.Chamadas);
                ConferirArquivoEntregue(contexto, retorno);
                Assert.False(File.Exists(pedido));
                Assert.False(File.Exists(registro));
                Assert.False(File.Exists(copia));
            }
        }

        [TeoriaDominiosAtuaisAACBS]
        [InlineData("Debitos", 0, 94, false)]
        [InlineData("Debitos", 0, 94, true)]
        [InlineData("Creditos", 31, 55, false)]
        [InlineData("Creditos", 31, 55, true)]
        public void ReconciliacaoRejeitaRespostaPersistidaComCodigoRemovidoSemNovaExecucao(
            string familia, int origem, int documento, bool usarCopia)
        {
            var retorno = MontarRetorno(familia, origem, documento);
            using (var contexto = new Contexto(NomePedido, LerPedido(familia)))
            {
                var pedido = MoverPedidoParaTemp(contexto);
                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedido, AACBSTentativa.ExtensaoEntrega);
                if (usarCopia)
                {
                    File.WriteAllText(Path.ChangeExtension(registro, AACBSTentativa.ExtensaoCopia), retorno);
                }
                else
                {
                    using (var tentativa = new FileStream(registro, FileMode.CreateNew))
                    {
                        AACBSTentativa.Guardar(tentativa, AACBSTentativa.Resposta, retorno);
                    }
                }

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Empty(contexto.Chamadas);
                ConferirErroSemDadosDoPedidoOuRetorno(contexto, usarCopia ? "Retorno" : "Tentativa");
                Assert.False(File.Exists(pedido));
            }
        }

        private static string LerPedido(string familia) =>
            File.ReadAllText(AACBSModelosTests.Caminho(familia.ToLowerInvariant() + "-0004-ped-aacbs-baixar-arquivo.xml"));

        private static string MoverPedidoParaTemp(Contexto contexto)
        {
            var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", NomePedido);
            File.Move(contexto.ArquivoEnvio, pedido);
            return pedido;
        }

        private static string MontarRetorno(string familia, int origem, int documento)
        {
            var grupo = familia.ToLowerInvariant();
            var modelo = AACBSModelosTests.Caminho(grupo + "-0004-ret-ped-aacbs-baixar-arquivo.xml", true);
            var xml = XDocument.Load(modelo);
            var apuracao = xml.Root.Element(Ns + ("retArquivo" + familia)).Element(Ns + "apuracao");
            apuracao.ReplaceNodes(new XElement(Ns + "item",
                new XElement(Ns + "pa", "02/2028"),
                new XElement(Ns + grupo,
                    Item(familia, 0, 55, ChaveControle),
                    Item(familia, origem, documento, ChaveConsulta))));
            return xml.ToString();
        }

        private static XElement Item(string familia, int origem, int documento, string chave)
        {
            var saldo = familia == "Debitos"
                ? new XElement(Ns + "saldoDevedor", "12.34")
                : new XElement(Ns + "apropriacao",
                    new XElement(Ns + "utilizacao",
                        new XElement(Ns + "naoUtilizado",
                            new XElement(Ns + "saldoCredor", "12.34"))));
            return new XElement(Ns + "item",
                new XElement(Ns + "origem", origem),
                new XElement(Ns + "documento", documento),
                new XElement(Ns + "chave", chave),
                new XElement(Ns + "emissao", "2028-02-29T12:00:00Z"),
                new XElement(Ns + "registro", "2028-02-29T12:00:00.0100+00:00"),
                new XElement(Ns + "atualizacao", "2028-02-29T23:59:59.123456799-03:00"),
                new XElement(Ns + "cbs", new XElement(Ns + "apurado", "12.34"), saldo));
        }

        private static string ConferirArquivoEntregue(Contexto contexto, string esperado)
        {
            var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
            Assert.Equal(NomeRetorno, Path.GetFileName(arquivo));
            var entregue = File.ReadAllText(arquivo);
            Assert.Equal(esperado, entregue);
            return entregue;
        }

        private static void ConferirErroSemDadosDoPedidoOuRetorno(Contexto contexto, string categoria)
        {
            var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
            Assert.Equal(NomeErro, Path.GetFileName(arquivo));
            var erro = File.ReadAllText(arquivo);
            Assert.Contains("Categoria|" + categoria, erro);
            var logs = string.Join(Environment.NewLine, Directory.GetFiles(Propriedade.PastaLog, "*.log").Select(File.ReadAllText));
            Assert.Contains("AACBS", logs);
            foreach (var dado in new[] { "<retBaixarArquivoRetorno", ChaveControle, ChaveConsulta, "example.com", ClientID, ClientSecret })
            {
                Assert.DoesNotContain(dado, erro);
                Assert.DoesNotContain(dado, logs);
            }
        }
    }
}
