using System;
using System.IO;
using System.Net;
using System.Reflection;
using Unimake.Business.DFe.Servicos.AACBS;
using Unimake.Business.DFe.Utility;
using Xunit;

namespace UniNFe.Test.AACBS
{
    [Collection("AACBS Serial")]
    public sealed class AACBSClassificacaoTransporteTests : AACBSTestFixture
    {
        [Theory]
        [InlineData(true, "Autenticação")]
        [InlineData(false, "Transporte")]
        public void ClassificaFalhaSemPrefixoPelaUltimaEtapaDoTransporte(bool falhouNaAutenticacao, string categoria)
        {
            const string dadoProtegido = "DADO-SENSIVEL-SINTETICO";
            using (var contexto = new Contexto("id-ped-aacbs-consultar-debitos.xml", Abertura()))
            {
                contexto.Responder = () =>
                {
                    InformarTransporte("Autenticacao");
                    InformarRespostaHttp(HttpStatusCode.OK);
                    if (!falhouNaAutenticacao)
                    {
                        InformarTransporte("Servico");
                    }

                    throw new TimeoutException("AACBS: tempo limite durante a leitura da resposta. " + dadoProtegido);
                };

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Single(contexto.Chamadas);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(".err", Path.GetExtension(arquivo));
                var erro = File.ReadAllText(arquivo);
                Assert.Contains("Categoria|" + categoria, erro);
                Assert.Equal(!falhouNaAutenticacao, erro.Contains("ResultadoIndeterminado|true"));
                if (falhouNaAutenticacao)
                {
                    Assert.Contains("HttpStatusCode|200", erro);
                }
                else
                {
                    Assert.DoesNotContain("HttpStatusCode|", erro);
                }
                Assert.DoesNotContain(dadoProtegido, erro);
            }
        }

        [Fact]
        public void RejeicaoOAuthLegadaPublicaStatusSemExporAMensagemOriginal()
        {
            const string dadoProtegido = "DADO-SENSIVEL-SINTETICO";
            using (var contexto = new Contexto("id-ped-aacbs-consultar-debitos.xml", Abertura()))
            {
                contexto.Responder = () =>
                {
                    InformarTransporte("Autenticacao");
                    InformarRespostaHttp(HttpStatusCode.Unauthorized);
                    throw new InvalidOperationException("AACBS Autenticar: " + dadoProtegido);
                };

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Single(contexto.Chamadas);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno, "*.err"));
                var erro = File.ReadAllText(arquivo);
                Assert.Contains("Categoria|Autenticação", erro);
                Assert.Contains("HttpStatusCode|401", erro);
                Assert.DoesNotContain("CodigoOAuth|", erro);
                Assert.DoesNotContain("ResultadoIndeterminado|", erro);
                Assert.DoesNotContain(dadoProtegido, erro);
            }
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest, "invalid_client", "invalid_client")]
        [InlineData(HttpStatusCode.Unauthorized, "DADO-SENSIVEL-SINTETICO", null)]
        public void FalhaOAuthTipadaPublicaDiagnosticoSeguroEPreservaOErroNaReapresentacao(
            HttpStatusCode status, string codigoRecebido, string codigoEsperado)
        {
            const string nomeEnvio = "id-ped-aacbs-consultar-creditos.xml";
            const string nomeRetorno = "id-ret-ped-aacbs-consultar-creditos.err";
            var pedido = Xml("consultarCreditos", "<cnpj>00000001</cnpj>");
            var construtor = typeof(AACBSAutenticacaoException).GetConstructor(
                BindingFlags.Instance | BindingFlags.NonPublic, null, new[] { typeof(string), typeof(HttpStatusCode) }, null);
            Assert.NotNull(construtor);
            var falha = (AACBSAutenticacaoException)construtor.Invoke(new object[] { codigoRecebido, status });

            using (var contexto = new Contexto(nomeEnvio, pedido))
            {
                contexto.Responder = () =>
                {
                    // O retorno do emissor na exceção tem precedência sobre a observação de transporte.
                    InformarTransporte("Autenticacao");
                    InformarRespostaHttp(HttpStatusCode.OK);
                    throw falha;
                };

                ProcessarArquivo(contexto.ArquivoEnvio);

                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(nomeRetorno, Path.GetFileName(arquivo));
                Assert.False(File.Exists(contexto.ArquivoEnvio));
                var erro = File.ReadAllText(arquivo);
                Assert.Contains("Categoria|Autenticação", erro);
                Assert.Contains("HttpStatusCode|" + (int)status, erro);
                Assert.DoesNotContain("HttpStatusCode|200", erro);
                Assert.DoesNotContain("ResultadoIndeterminado|", erro);
                if (codigoEsperado == null)
                {
                    Assert.DoesNotContain("CodigoOAuth|", erro);
                    Assert.DoesNotContain(codigoRecebido, erro);
                }
                else
                {
                    Assert.Contains("CodigoOAuth|" + codigoEsperado, File.ReadAllLines(arquivo));
                }

                File.Delete(arquivo);
                File.WriteAllText(contexto.ArquivoEnvio, pedido);
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Single(contexto.Chamadas);
                Assert.Equal(erro, File.ReadAllText(arquivo));
            }
        }

        [Fact]
        public void FalhaLocalAposOAuthNaoUsaStatusDaAutenticacao()
        {
            using (var contexto = new Contexto("id-ped-aacbs-consultar-debitos.xml", Abertura()))
            {
                contexto.Responder = () =>
                {
                    InformarTransporte("Autenticacao");
                    InformarRespostaHttp(HttpStatusCode.OK);
                    throw new InvalidOperationException("Falha sintética ao preparar a operação fiscal.");
                };

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Single(contexto.Chamadas);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno, "*.err"));
                var erro = File.ReadAllText(arquivo);
                Assert.Contains("Categoria|Serviço", erro);
                Assert.DoesNotContain("HttpStatusCode|", erro);
            }
        }

        private static void InformarTransporte(string etapa)
        {
            // Reproduz a observação que a DLL registra antes do envio, sem executar o transporte.
            var informar = typeof(SessaoObservacaoDisponibilidade).GetMethod("InformarTransporte", BindingFlags.Static | BindingFlags.NonPublic);
            informar.Invoke(null, new object[] { "https://example.invalid/" + etapa, "REST", etapa });
        }

        private static void InformarRespostaHttp(HttpStatusCode codigo)
        {
            var informar = typeof(SessaoObservacaoDisponibilidade).GetMethod("InformarRespostaHttp", BindingFlags.Static | BindingFlags.NonPublic);
            informar.Invoke(null, new object[] { codigo });
        }
    }
}
