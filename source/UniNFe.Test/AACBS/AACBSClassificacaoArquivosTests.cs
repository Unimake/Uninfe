using NFe.Components;
using NFe.Service;
using System.IO;
using System.Xml.Linq;
using Xunit;

namespace UniNFe.Test.AACBS
{
    [Collection("AACBS Serial")]
    public sealed class AACBSClassificacaoArquivosTests : AACBSTestFixture
    {
        [Theory]
        [InlineData("erp-ped-aacbs-consultar_creditos.txt")]
        [InlineData("erp-PED-AACBS-consultar.creditos.XML")]
        [InlineData("erp-ped-aacbs-.xml")]
        public void PedidoComOperacaoMalformadaRecebeRejeicaoLocalAACBS(string nome)
        {
            using (var contexto = new Contexto(nome, "CONTEÚDO SINTÉTICO"))
            {
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(Path.ChangeExtension(nome, ".err"), Path.GetFileName(arquivo));
                var erro = File.ReadAllText(arquivo);
                Assert.Contains("Categoria|Arquivo", erro);
                Assert.Contains("Pedido AACBS não suportado", erro);
                Assert.False(File.Exists(contexto.ArquivoEnvio));
                Assert.True(File.Exists(Path.Combine(contexto.Empresa.PastaXmlErro, nome)));
            }
        }

        [Theory]
        [InlineData("erp-ped-aacbs-consultar_creditos-ped-sta.xml")]
        [InlineData("erp-ped-aacbs-consultar.creditos-alt-con.txt")]
        [InlineData("erp-ped-aacbs--BoletoRegistrar.xml")]
        [InlineData("erp-ped-aacbs-gerar-darf-adquirente-ped-sta.xml")]
        [InlineData("erp-ped-aacbs-gerar-darf-contribuinte-alt-con.txt")]
        [InlineData("erp-ped-aacbs-consultar-pagamentos-ped-sta.xml")]
        [InlineData("erp-ped-aacbs-consultar-recolhimentos-alt-con.txt")]
        public void MarcadorNoIdentificadorPreservaSufixoDeOutroServico(string nome)
        {
            Assert.False(AACBSArquivos.IdentificarNome(nome));
            Assert.Equal(Servicos.Nulo, AACBSArquivos.IdentificarServico(nome));
        }

        [Fact]
        public void MarcadorNaPastaNaoClassificaPedidoLegadoComoDarf()
        {
            using (var contexto = new Contexto("erp-ped-sta.xml", "<consStatServ xmlns=\"http://www.portalfiscal.inf.br/nfe\" versao=\"4.00\" />"))
            {
                var pasta = Directory.CreateDirectory(Path.Combine(contexto.PastaTemporaria, "erp-ped-aacbs-gerar-darf-adquirente"));
                var arquivo = Path.Combine(pasta.FullName, Path.GetFileName(contexto.ArquivoEnvio));
                File.Move(contexto.ArquivoEnvio, arquivo);

                Assert.True(Processar.TentarClassificarAACBS(0, arquivo, out var ehAACBS));
                Assert.False(ehAACBS);
                Assert.Empty(contexto.Chamadas);
            }
        }

        [Theory]
        [InlineData("rad", "gerar-darf-adquirente")]
        [InlineData("pcont", "gerar-darf-contribuinte")]
        [InlineData("pagamentos", "consultar-pagamentos")]
        [InlineData("recolhimentos", "consultar-recolhimentos")]
        public void RaizDistingueReciboDePedidoComIdentificadorTerminadoEmRet(string familia, string operacao)
        {
            var sufixo = "-ped-aacbs-" + operacao + ".xml";
            var pedido = File.ReadAllText(AACBSModelosTests.Caminho(familia + "-0001" + sufixo));
            var recibo = File.ReadAllText(AACBSModelosTests.Caminho(familia + "-0001-ret" + sufixo, true));
            using (var contexto = new Contexto("erp-ret" + sufixo, pedido))
            {
                Assert.True(AACBSArquivos.TentarIdentificarRetornoXml(contexto.ArquivoEnvio, out var pedidoEhRetorno));
                Assert.False(pedidoEhRetorno);
                File.WriteAllText(contexto.ArquivoEnvio, recibo);
                Assert.True(AACBSArquivos.TentarIdentificarRetornoXml(contexto.ArquivoEnvio, out var reciboEhRetorno));
                Assert.True(reciboEhRetorno);

                var nomeDePedido = Path.Combine(contexto.PastaTemporaria, "erp" + sufixo);
                File.Move(contexto.ArquivoEnvio, nomeDePedido);
                ProcessarArquivo(nomeDePedido);

                Assert.Empty(contexto.Chamadas);
                Assert.Contains("Categoria|Arquivo", File.ReadAllText(Assert.Single(Directory.GetFiles(contexto.PastaRetorno, "*.err"))));
            }
        }

        [Theory]
        [InlineData("pagamentos", Servicos.AACBSConsultarPagamentos)]
        [InlineData("recolhimentos", Servicos.AACBSConsultarRecolhimentos)]
        public void ClassificaPorConteudoEDespachaIdentificadorComMarcadores(string familia, Servicos servico)
        {
            const string identificador = "erp-env-ped-ret";
            var sufixo = "-ped-aacbs-consultar-" + familia;
            var pedido = File.ReadAllText(AACBSModelosTests.Caminho(familia + "-0001" + sufixo + ".xml"));
            var recibo = File.ReadAllText(AACBSModelosTests.Caminho(familia + "-0001-ret" + sufixo + ".xml", true));
            using (var contexto = new Contexto(identificador + sufixo + ".xml", pedido))
            {
                var porConteudo = Path.Combine(contexto.Empresa.PastaXmlEnvio, "xml-sem-sufixo-aacbs.xml");
                File.Copy(contexto.ArquivoEnvio, porConteudo);
                Assert.Equal(Servicos.Nulo, AACBSArquivos.IdentificarServico(porConteudo));
                Assert.True(Processar.TentarClassificarAACBS(0, porConteudo, out var ehAACBS));
                Assert.True(ehAACBS);
                Assert.Equal(servico, AACBSArquivos.IdentificarServico(contexto.ArquivoEnvio));
                Assert.Equal(sufixo + ".xml", AACBSArquivos.Extensao(servico).EnvioXML);
                Assert.Equal("-ret" + sufixo + ".err", AACBSArquivos.Extensao(servico).RetornoERR);
                contexto.Responder = () => recibo;

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Equal(servico, Assert.Single(contexto.Chamadas).Servico);
                var retorno = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(identificador + "-ret" + sufixo + ".xml", Path.GetFileName(retorno));
                Assert.Equal(recibo, File.ReadAllText(retorno));
            }
        }

        [Theory]
        [InlineData("erp-ped-aacbs-ordem_2026.xml", false)]
        [InlineData("erp-ped-aacbs-autenticar.xml", true)]
        [InlineData("erp-ped-aacbs-consultar-pagamentos.xml", true)]
        [InlineData("erp-ped-aacbs-consultar-recolhimentos.xml", true)]
        [InlineData("erp-ped-aacbs-consultar-creditos.xml", true)]
        public void RaizLegadaValidaEmProducaoSoResolveCandidatosAmbiguos(string nome, bool esperadoAACBS)
        {
            var xml = "<gerarChave><UF>41</UF><tpEmis>1</tpEmis><nNF>104</nNF>" +
                "<cNF>12345678</cNF><serie>1</serie><AAMM>2811</AAMM><CNPJ>" + CnpjMatriz + "</CNPJ><mod>55</mod></gerarChave>";
            using (var contexto = new Contexto(nome, xml))
            {
                contexto.Empresa.AmbienteCodigo = 1;

                Assert.True(Processar.TentarClassificarAACBS(0, contexto.ArquivoEnvio, out var ehAACBS));
                Assert.Equal(esperadoAACBS, ehAACBS);
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                if (esperadoAACBS)
                {
                    Assert.Equal(".err", Path.GetExtension(arquivo));
                    Assert.Contains("Categoria|Arquivo", File.ReadAllText(arquivo));
                }
                else
                {
                    var retorno = XDocument.Load(arquivo).Root;
                    Assert.Equal("retGerarChave", retorno.Name.LocalName);
                    Assert.Equal(44, retorno.Element("chaveNFe").Value.Length);
                }
            }
        }
    }
}
