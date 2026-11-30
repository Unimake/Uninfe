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
        public void MarcadorNoIdentificadorPreservaSufixoDeOutroServico(string nome)
        {
            Assert.False(AACBSArquivos.IdentificarNome(nome));
            Assert.Equal(Servicos.Nulo, AACBSArquivos.IdentificarServico(nome));
        }

        [Theory]
        [InlineData("erp-ped-aacbs-ordem_2026.xml", false)]
        [InlineData("erp-ped-aacbs-autenticar.xml", true)]
        [InlineData("erp-ped-aacbs-consultar-pagamentos.xml", true)]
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
