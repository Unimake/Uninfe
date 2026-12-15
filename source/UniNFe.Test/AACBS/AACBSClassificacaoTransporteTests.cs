using NFe.Components;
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
        [InlineData("debitos", HttpStatusCode.NotFound)]
        [InlineData("creditos", HttpStatusCode.Gone)]
        public void DownloadIndisponivelInformaPossivelLacunaSemPublicarApuracaoVazia(string familia, HttpStatusCode status)
        {
            var extensao = AACBSArquivos.Extensao(Servicos.AACBSBaixarArquivoRetorno);
            var nome = familia + "-0004" + extensao.EnvioXML;
            var pedido = File.ReadAllText(AACBSModelosTests.Caminho(nome));
            using (var contexto = new Contexto(nome, pedido))
            {
                contexto.Responder = () =>
                {
                    InformarTransporte("Servico");
                    InformarRespostaHttp(status);
                    throw new InvalidOperationException("Falha sintética de leitura do armazenamento.");
                };

                ProcessarArquivo(contexto.ArquivoEnvio);

                var retorno = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.EndsWith(extensao.RetornoERR, retorno);
                var erro = File.ReadAllText(retorno);
                Assert.Contains("lacuna no período", erro);
                Assert.Contains("mesmo tíquete", erro);
                Assert.Contains("HttpStatusCode|" + (int)status, erro);
                Assert.Equal(Servicos.AACBSBaixarArquivoRetorno, Assert.Single(contexto.Chamadas).Servico);
            }
        }

        [Theory]
        [InlineData("debitos", "consultar-debitos", true, "Autenticação")]
        [InlineData("debitos", "consultar-debitos", false, "Transporte")]
        [InlineData("rad", "gerar-darf-adquirente", true, "Autenticação")]
        [InlineData("rad", "gerar-darf-adquirente", false, "Transporte")]
        [InlineData("pcont", "gerar-darf-contribuinte", true, "Autenticação")]
        [InlineData("pcont", "gerar-darf-contribuinte", false, "Transporte")]
        [InlineData("pagamentos", "consultar-pagamentos", true, "Autenticação")]
        [InlineData("pagamentos", "consultar-pagamentos", false, "Transporte")]
        [InlineData("recolhimentos", "consultar-recolhimentos", true, "Autenticação")]
        [InlineData("recolhimentos", "consultar-recolhimentos", false, "Transporte")]
        public void ClassificaFalhaSemPrefixoPelaUltimaEtapaDoTransporte(string familia, string operacao, bool falhouNaAutenticacao, string categoria)
        {
            const string dadoProtegido = "DADO-SENSIVEL-SINTETICO";
            var sufixo = "-ped-aacbs-" + operacao + ".xml";
            var pedido = File.ReadAllText(AACBSModelosTests.Caminho(familia + "-0001" + sufixo));
            using (var contexto = new Contexto("id" + sufixo, pedido))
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
                var logs = Directory.GetFiles(Propriedade.PastaLog, "*.log");
                Assert.NotEmpty(logs);
                Assert.All(logs, log => Assert.DoesNotContain(dadoProtegido, File.ReadAllText(log)));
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
        [InlineData("creditos", "consultar-creditos", HttpStatusCode.BadRequest, "invalid_client", "invalid_client")]
        [InlineData("creditos", "consultar-creditos", HttpStatusCode.Unauthorized, "DADO-SENSIVEL-SINTETICO", null)]
        [InlineData("rad", "gerar-darf-adquirente", HttpStatusCode.BadRequest, "invalid_client", "invalid_client")]
        [InlineData("pcont", "gerar-darf-contribuinte", HttpStatusCode.Unauthorized, "DADO-SENSIVEL-SINTETICO", null)]
        [InlineData("pagamentos", "consultar-pagamentos", HttpStatusCode.BadRequest, "invalid_client", "invalid_client")]
        [InlineData("recolhimentos", "consultar-recolhimentos", HttpStatusCode.Unauthorized, "DADO-SENSIVEL-SINTETICO", null)]
        public void FalhaOAuthTipadaPublicaDiagnosticoSeguroEPreservaOErroNaReapresentacao(
            string familia, string operacao, HttpStatusCode status, string codigoRecebido, string codigoEsperado)
        {
            var sufixo = "-ped-aacbs-" + operacao;
            var nomeEnvio = "id" + sufixo + ".xml";
            var nomeRetorno = "id-ret" + sufixo + ".err";
            var pedido = File.ReadAllText(AACBSModelosTests.Caminho(familia + "-0001" + sufixo + ".xml"));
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

        [Theory]
        [InlineData("debitos")]
        [InlineData("pagamentos")]
        [InlineData("recolhimentos")]
        public void FalhaLocalAposOAuthNaoUsaStatusDaAutenticacao(string familia)
        {
            const string dadoProtegido = "https://example.com/a%2Fb?token=SEGREDO-SINTETICO";
            var sufixo = "-ped-aacbs-consultar-" + familia + ".xml";
            var pedido = File.ReadAllText(AACBSModelosTests.Caminho(familia + "-0001" + sufixo));
            using (var contexto = new Contexto("id" + sufixo, pedido))
            {
                contexto.Responder = () =>
                {
                    InformarTransporte("Autenticacao");
                    InformarRespostaHttp(HttpStatusCode.OK);
                    InformarTransporte("Servico");
                    InformarRespostaHttp(HttpStatusCode.BadRequest);
                    throw new InvalidOperationException("Falha sintética no serviço fiscal. " + dadoProtegido);
                };

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Single(contexto.Chamadas);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno, "*.err"));
                var erro = File.ReadAllText(arquivo);
                Assert.Contains("Categoria|Serviço", erro);
                Assert.DoesNotContain("HttpStatusCode|", erro);
                Assert.DoesNotContain("CodigoOAuth|", erro);
                Assert.DoesNotContain(dadoProtegido, erro);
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
