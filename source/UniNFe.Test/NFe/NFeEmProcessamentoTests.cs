using NFe.Components;
using NFe.Service;
using NFe.Settings;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace UniNFe.Test.Autorizacao
{
    [Collection("NFe Recepcao Serial")]
    public class NFeEmProcessamentoTests
    {
        private readonly NFeRecepcaoTestFixture fixture;

        public NFeEmProcessamentoTests(NFeRecepcaoTestFixture fixture) => this.fixture = fixture;

        [Theory]
        [InlineData("")]
        [InlineData("<?xml version=\"1.0\"?>\r\n<!-- Sem elemento raiz -->")]
        public void XmlSemRaizEstavelEIsoladoSemGerarRetorno(string conteudo)
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                new FluxoNfe(0).CriarXml();
                var entrada = CriarEntrada(contexto, conteudo);
                var destino = Path.Combine(contexto.Empresa.PastaXmlErro, Path.GetFileName(entrada));
                var rotina = new NFeEmProcessamento();

                fixture.VarrerEmProcessamento(rotina);

                Assert.True(File.Exists(entrada));
                Assert.Empty(Directory.GetFiles(contexto.PastaRetorno));

                fixture.VarrerEmProcessamento(rotina);

                Assert.False(File.Exists(entrada));
                Assert.Equal(conteudo, File.ReadAllText(destino));
                Assert.Empty(Directory.GetFiles(contexto.PastaRetorno));
                var log = contexto.LerLogs();
                Assert.Contains("ExcecaoCompleta|System.Xml.XmlException", log);
                Assert.Contains("ArquivoMovidoPara|" + destino, log);
            }
        }

        [Fact]
        public void ColisaoNaPastaDeErrosPreservaOsDoisArquivos()
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                new FluxoNfe(0).CriarXml();
                var entrada = CriarEntrada(contexto, string.Empty);
                var destino = Path.Combine(contexto.Empresa.PastaXmlErro, Path.GetFileName(entrada));
                File.WriteAllText(destino, "Conteúdo que já estava na pasta de erros");
                var rotina = new NFeEmProcessamento();

                fixture.VarrerEmProcessamento(rotina);
                fixture.VarrerEmProcessamento(rotina);

                Assert.False(File.Exists(entrada));
                Assert.Equal("Conteúdo que já estava na pasta de erros", File.ReadAllText(destino));
                Assert.Equal(0L, new FileInfo(Assert.Single(Directory.GetFiles(contexto.Empresa.PastaXmlErro, "nota-nfe.*.xml"))).Length);
                Assert.Empty(Directory.GetFiles(contexto.PastaRetorno));
            }
        }

        [Fact]
        public void SubstituicaoPorOutroArquivoVazioReiniciaAConfirmacao()
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                new FluxoNfe(0).CriarXml();
                var entrada = CriarEntrada(contexto, string.Empty);
                var rotina = new NFeEmProcessamento();
                fixture.VarrerEmProcessamento(rotina);

                var substituto = entrada + ".tmp";
                File.WriteAllBytes(substituto, Array.Empty<byte>());
                File.SetLastWriteTimeUtc(substituto, File.GetLastWriteTimeUtc(entrada));
                File.Replace(substituto, entrada, null);
                fixture.VarrerEmProcessamento(rotina);

                Assert.True(File.Exists(entrada));
                Assert.Empty(Directory.GetFiles(contexto.Empresa.PastaXmlErro));
                Assert.Empty(Directory.GetFiles(contexto.PastaRetorno));
            }
        }

        [Theory]
        [InlineData("<DocumentosNFe><Documento ChaveNFe=\"NFe11111111111111111111111111111111111111111111\"><ArqNFe>NOTA-NFE.XML</ArqNFe></Documento></DocumentosNFe>", "", "Recuperacao|Arquivo vinculado ao fluxo fiscal")]
        [InlineData("<DocumentosNFe", "", "EtapaRecuperacao|verificação do controle de fluxo fiscal")]
        [InlineData(null, "", "EtapaRecuperacao|verificação do controle de fluxo fiscal")]
        [InlineData("<DocumentosNFe/>", "<NFe><infNFe>", "A segunda leitura encontrou um elemento XML.")]
        [InlineData("<DocumentosNFe/>", "<!-- comentário interrompido", "LinhaConfirmacaoXML|1")]
        [InlineData("<DocumentosNFe/>", "<![CDATA[trecho sem raiz]]>", "TipoNoXML|CDATA")]
        public void MantemArquivoEEmiteRetornoQuandoNaoHaConfirmacaoSegura(string controle, string conteudo, string motivoEsperado)
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                if (controle != null)
                {
                    File.WriteAllText(Path.Combine(contexto.Empresa.PastaEmpresa, "fluxonfe.xml"), controle);
                }
                var entrada = CriarEntrada(contexto, conteudo);
                var rotina = new NFeEmProcessamento();

                fixture.VarrerEmProcessamento(rotina);
                fixture.VarrerEmProcessamento(rotina);

                Assert.True(File.Exists(entrada));
                Assert.Empty(Directory.GetFiles(contexto.Empresa.PastaXmlErro));
                Assert.NotEmpty(File.ReadAllText(Path.Combine(contexto.PastaRetorno, "nota-nfe.err")));
                File.Delete(entrada);
                Assert.Contains(motivoEsperado, contexto.LerLogs());
            }
        }

        [Theory]
        [InlineData(FileAttributes.ReparsePoint, 1, 1, "AtributosEntrada|ReparsePoint")]
        [InlineData(FileAttributes.Normal, 1, 0, "identidade válida")]
        [InlineData(FileAttributes.Normal, 0, 1, "VinculosEntrada|0")]
        [InlineData(FileAttributes.Normal, 2, 1, "VinculosEntrada|2")]
        public void IdentidadeDoArquivoInformaOMotivoParaImpedirMovimentacao(FileAttributes atributos, uint vinculos, uint id, string motivo)
        {
            var arquivo = new XMLSemRaiz.Arquivo { Atributos = atributos, TotalVinculos = vinculos, IdBaixo = id };

            Assert.Contains(motivo, arquivo.ObterImpedimentoDeMovimentacao());
        }

        [Fact]
        public void VinculoCriadoEntreVarredurasImpedeMovimentacao()
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                new FluxoNfe(0).CriarXml();
                var entrada = CriarEntrada(contexto, string.Empty);
                var rotina = new NFeEmProcessamento();
                fixture.VarrerEmProcessamento(rotina);

                File.WriteAllText(Path.Combine(contexto.Empresa.PastaEmpresa, "fluxonfe.xml"),
                    "<DocumentosNFe><Documento ChaveNFe=\"NFe11111111111111111111111111111111111111111111\">" +
                    "<ArqNFe>nota-nfe.xml</ArqNFe></Documento></DocumentosNFe>");
                fixture.VarrerEmProcessamento(rotina);

                Assert.True(File.Exists(entrada));
                Assert.Empty(Directory.GetFiles(contexto.Empresa.PastaXmlErro));
                Assert.True(File.Exists(Path.Combine(contexto.PastaRetorno, "nota-nfe.err")));
            }
        }

        [Fact]
        public void OrigemCompartilhadaPorOutroCaminhoPreservaEmissaoDaOutraEmpresa()
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                new FluxoNfe(0).CriarXml();
                var entrada = CriarEntrada(contexto, string.Empty);
                var outra = new Empresa
                {
                    CNPJ = "99999999000272",
                    Servico = TipoAplicativo.Nfe,
                    PastaXmlEnviado = @"\\?\" + contexto.Empresa.PastaXmlEnviado
                };
                Empresas.Configuracoes.Add(outra);
                Directory.CreateDirectory(outra.PastaEmpresa);
                var controle = Path.Combine(outra.PastaEmpresa, "fluxonfe.xml");
                var fluxo = "<DocumentosNFe><Documento ChaveNFe=\"NFe11111111111111111111111111111111111111111111\">" +
                    "<ArqNFe>nota-nfe.xml</ArqNFe></Documento></DocumentosNFe>";
                File.WriteAllText(controle, fluxo);
                var rotina = new NFeEmProcessamento();

                fixture.VarrerEmProcessamento(rotina);
                fixture.VarrerEmProcessamento(rotina);

                Assert.True(File.Exists(entrada));
                Assert.Equal(fluxo, File.ReadAllText(controle));
                Assert.Empty(Directory.GetFiles(contexto.Empresa.PastaXmlErro));
                Assert.True(File.Exists(Path.Combine(contexto.PastaRetorno, "nota-nfe.err")));
                Assert.Contains("também é utilizado por outra empresa", contexto.LerLogs());
            }
        }

        [Fact]
        public void DestinoQueApontaParaEmProcessamentoPreservaEntradaERetorno()
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                new FluxoNfe(0).CriarXml();
                var entrada = CriarEntrada(contexto, string.Empty);
                contexto.Empresa.PastaXmlErro = @"\\?\" + contexto.PastaEmProcessamento;
                var rotina = new NFeEmProcessamento();

                fixture.VarrerEmProcessamento(rotina);
                fixture.VarrerEmProcessamento(rotina);

                Assert.Equal(entrada, Assert.Single(Directory.GetFiles(contexto.PastaEmProcessamento)));
                Assert.True(File.Exists(Path.Combine(contexto.PastaRetorno, "nota-nfe.err")));
                var log = contexto.LerLogs();
                Assert.Contains("apontam para o mesmo diretório físico", log);
                Assert.DoesNotContain("ArquivoMovidoPara|", log);
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void DestinoQueApontaParaEmProcessamentoDeOutraEmpresaPreservaEntradaERetorno(bool usarAlias)
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                new FluxoNfe(0).CriarXml();
                var entrada = CriarEntrada(contexto, string.Empty);
                var outra = new Empresa
                {
                    CNPJ = "99999999000272",
                    Servico = TipoAplicativo.Nfe,
                    PastaXmlEnviado = Path.Combine(contexto.PastaTemporaria, "enviados-outra-empresa")
                };
                Empresas.Configuracoes.Add(outra);
                var emProcessamento = Path.Combine(outra.PastaXmlEnviado, PastaEnviados.EmProcessamento.ToString());
                Directory.CreateDirectory(emProcessamento);
                contexto.Empresa.PastaXmlErro = usarAlias ? @"\\?\" + emProcessamento : emProcessamento;
                var rotina = new NFeEmProcessamento();

                fixture.VarrerEmProcessamento(rotina);
                fixture.VarrerEmProcessamento(rotina);

                Assert.True(File.Exists(entrada));
                Assert.Empty(Directory.GetFiles(emProcessamento));
                Assert.True(File.Exists(Path.Combine(contexto.PastaRetorno, "nota-nfe.err")));
                var log = contexto.LerLogs();
                Assert.Contains("aponta para o diretório físico de EmProcessamento de outra empresa", log);
                Assert.DoesNotContain("ArquivoMovidoPara|", log);
            }
        }

        [Fact]
        public async Task DestinoMonitoradoERejeitadoMesmoComFluxoFiscalOcupado()
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            using (var concluiuVarredura = new ManualResetEventSlim())
            {
                new FluxoNfe(0).CriarXml();
                var entrada = CriarEntrada(contexto, string.Empty);
                contexto.Empresa.PastaXmlErro = contexto.Empresa.PastaXmlEnvio;
                var rotina = new NFeEmProcessamento();

                Task varredura;
                bool concluiu;
                lock (Smf.Fluxo)
                {
                    varredura = Task.Run(() =>
                    {
                        try
                        {
                            fixture.VarrerEmProcessamento(rotina);
                        }
                        finally
                        {
                            concluiuVarredura.Set();
                        }
                    });
                    concluiu = concluiuVarredura.Wait(TimeSpan.FromSeconds(5));
                }

                await varredura;
                Assert.True(concluiu);
                Assert.True(File.Exists(entrada));
                Assert.True(File.Exists(Path.Combine(contexto.PastaRetorno, "nota-nfe.err")));
            }
        }

        [Theory]
        [InlineData("Envio")]
        [InlineData("Lote")]
        [InlineData("Validacao")]
        [InlineData("Contingencia")]
        [InlineData("Geral")]
        public void PastaMonitoradaPorOutroCaminhoNaoRecebeXmlRecuperado(string tipoPasta)
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                new FluxoNfe(0).CriarXml();
                var entrada = CriarEntrada(contexto, string.Empty);
                var outra = new Empresa
                {
                    CNPJ = "99999999000272",
                    Servico = TipoAplicativo.Nfe,
                    PastaXmlEnvio = Path.Combine(contexto.PastaTemporaria, "envio-outra"),
                    PastaXmlEmLote = Path.Combine(contexto.PastaTemporaria, "lote-outra"),
                    PastaValidar = Path.Combine(contexto.PastaTemporaria, "validar-outra")
                };
                Empresas.Configuracoes.Add(outra);
                var pasta = new System.Collections.Generic.Dictionary<string, string>
                {
                    { "Envio", outra.PastaXmlEnvio },
                    { "Lote", outra.PastaXmlEmLote },
                    { "Validacao", outra.PastaValidar },
                    { "Contingencia", outra.PastaContingencia },
                    { "Geral", Propriedade.PastaGeral }
                }[tipoPasta];
                Directory.CreateDirectory(pasta);
                contexto.Empresa.PastaXmlErro = @"\\?\" + pasta;
                var rotina = new NFeEmProcessamento();

                fixture.VarrerEmProcessamento(rotina);
                fixture.VarrerEmProcessamento(rotina);

                Assert.True(File.Exists(entrada));
                Assert.Empty(Directory.GetFiles(pasta));
                Assert.True(File.Exists(Path.Combine(contexto.PastaRetorno, "nota-nfe.err")));
                var log = contexto.LerLogs();
                Assert.Contains("monitorad", log);
                Assert.DoesNotContain("ArquivoMovidoPara|", log);
            }
        }

        [Fact]
        public void OrigemMonitoradaPorOutraEmpresaFicaACargoDoMonitor()
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                new FluxoNfe(0).CriarXml();
                var entrada = CriarEntrada(contexto, string.Empty);
                Empresas.Configuracoes.Add(new Empresa
                {
                    CNPJ = "99999999000272",
                    Servico = TipoAplicativo.Nfe,
                    PastaXmlEnvio = @"\\?\" + contexto.PastaEmProcessamento
                });
                var rotina = new NFeEmProcessamento();

                fixture.VarrerEmProcessamento(rotina);
                fixture.VarrerEmProcessamento(rotina);

                Assert.True(File.Exists(entrada));
                Assert.Empty(Directory.GetFiles(contexto.Empresa.PastaXmlErro));
                Assert.Empty(Directory.GetFiles(contexto.PastaRetorno));
                var log = contexto.LerLogs();
                Assert.Contains("O retorno cabe ao monitor", log);
                Assert.DoesNotContain("ArquivoMovidoPara|", log);
            }
        }

        [Theory]
        [InlineData("Envio")]
        [InlineData("Validacao")]
        [InlineData("Lote")]
        public void DestinoAninhadoEmTempSujeitoALimpezaPreservaEntradaERetorno(string tipoPasta)
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                new FluxoNfe(0).CriarXml();
                var entrada = CriarEntrada(contexto, string.Empty);
                File.SetLastWriteTimeUtc(entrada, DateTime.UtcNow.AddDays(-20));
                var outra = new Empresa
                {
                    CNPJ = "99999999000272",
                    Servico = TipoAplicativo.Nfe,
                    PastaXmlEnvio = Path.Combine(contexto.PastaTemporaria, "envio-outra"),
                    PastaValidar = Path.Combine(contexto.PastaTemporaria, "validar-outra"),
                    PastaXmlEmLote = Path.Combine(contexto.PastaTemporaria, "lote-outra")
                };
                Empresas.Configuracoes.Add(outra);
                var pastaBase = new System.Collections.Generic.Dictionary<string, string>
                {
                    { "Envio", outra.PastaXmlEnvio },
                    { "Validacao", outra.PastaValidar },
                    { "Lote", outra.PastaXmlEmLote }
                }[tipoPasta];
                var destino = Path.Combine(pastaBase, "Temp", "arquivo", "erros");
                Directory.CreateDirectory(destino);
                contexto.Empresa.PastaXmlErro = @"\\?\" + destino;
                contexto.Empresa.DiasLimpeza = 0;
                var rotina = new NFeEmProcessamento();

                fixture.VarrerEmProcessamento(rotina);
                fixture.VarrerEmProcessamento(rotina);

                Assert.True(File.Exists(entrada));
                Assert.Empty(Directory.GetFiles(destino));
                Assert.True(File.Exists(Path.Combine(contexto.PastaRetorno, "nota-nfe.err")));
                var log = contexto.LerLogs();
                Assert.Contains("árvore Temp sujeita à limpeza", log);
                Assert.DoesNotContain("ArquivoMovidoPara|", log);
            }
        }

        [Fact]
        public void LimpezaDaPropriaPastaDeErrosPermiteRecuperacao()
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                new FluxoNfe(0).CriarXml();
                var entrada = CriarEntrada(contexto, string.Empty);
                contexto.Empresa.DiasLimpeza = 10;
                var rotina = new NFeEmProcessamento();

                fixture.VarrerEmProcessamento(rotina);
                fixture.VarrerEmProcessamento(rotina);

                Assert.False(File.Exists(entrada));
                Assert.True(File.Exists(Path.Combine(contexto.Empresa.PastaXmlErro, Path.GetFileName(entrada))));
                Assert.Empty(Directory.GetFiles(contexto.PastaRetorno));
            }
        }

        [Theory]
        [InlineData("Retorno", 10, true)]
        [InlineData("Erros", 10, true)]
        [InlineData("Log", 0, true)]
        [InlineData("Retorno", 0, false)]
        [InlineData("Erros", 0, false)]
        [InlineData("Duplicados", 0, false)]
        public void DestinoEmOutraArvoreRespeitaLimpezaAtiva(string tipoPasta, int diasLimpeza, bool bloqueado)
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                new FluxoNfe(0).CriarXml();
                var entrada = CriarEntrada(contexto, string.Empty);
                File.SetLastWriteTimeUtc(entrada, DateTime.UtcNow.AddDays(-80));
                var outra = new Empresa
                {
                    CNPJ = "99999999000272",
                    Servico = TipoAplicativo.Nfe,
                    DiasLimpeza = diasLimpeza,
                    PastaXmlRetorno = Path.Combine(contexto.PastaTemporaria, "retorno-outra"),
                    PastaXmlErro = Path.Combine(contexto.PastaTemporaria, "erros-outra")
                };
                Empresas.Configuracoes.Add(outra);
                var raiz = new System.Collections.Generic.Dictionary<string, string>
                {
                    { "Retorno", outra.PastaXmlRetorno },
                    { "Erros", outra.PastaXmlErro },
                    { "Log", Propriedade.PastaLog },
                    { "Duplicados", Propriedade.PastaGeralDuplicados }
                }[tipoPasta];
                var destino = tipoPasta == "Duplicados" ? raiz : Path.Combine(raiz, "arquivo", "erros");
                Directory.CreateDirectory(destino);
                contexto.Empresa.PastaXmlErro = @"\\?\" + destino;
                contexto.Empresa.DiasLimpeza = 0;
                var rotina = new NFeEmProcessamento();

                fixture.VarrerEmProcessamento(rotina);
                fixture.VarrerEmProcessamento(rotina);

                Assert.Equal(bloqueado, File.Exists(entrada));
                Assert.Equal(!bloqueado, File.Exists(Path.Combine(destino, Path.GetFileName(entrada))));
                Assert.Equal(bloqueado, File.Exists(Path.Combine(contexto.PastaRetorno, "nota-nfe.err")));
                var log = contexto.LerLogs();
                if (bloqueado)
                {
                    Assert.Contains("PastaEmLimpeza|" + raiz, log);
                    Assert.DoesNotContain("ArquivoMovidoPara|", log);
                }
                else
                {
                    Assert.Contains("ArquivoMovidoPara|", log);
                }
            }
        }

        [Fact]
        public void PastaDeErrosIndisponivelNaConfirmacaoPreservaEntradaERetorno()
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                new FluxoNfe(0).CriarXml();
                var entrada = CriarEntrada(contexto, string.Empty);
                var rotina = new NFeEmProcessamento();
                fixture.VarrerEmProcessamento(rotina);

                Directory.Delete(contexto.Empresa.PastaXmlErro);
                fixture.VarrerEmProcessamento(rotina);

                Assert.True(File.Exists(entrada));
                Assert.True(File.Exists(Path.Combine(contexto.PastaRetorno, "nota-nfe.err")));
                Assert.Contains("EtapaRecuperacao|identificação da pasta de XMLs com erro", contexto.LerLogs());
            }
        }

        [Fact]
        public void ArquivoEmUsoInterrompeASequenciaDeConfirmacao()
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                new FluxoNfe(0).CriarXml();
                var entrada = CriarEntrada(contexto, string.Empty);
                var rotina = new NFeEmProcessamento();
                fixture.VarrerEmProcessamento(rotina);

                using (File.Open(entrada, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    fixture.VarrerEmProcessamento(rotina);
                }
                fixture.VarrerEmProcessamento(rotina);

                Assert.True(File.Exists(entrada));
                Assert.Empty(Directory.GetFiles(contexto.Empresa.PastaXmlErro));
                Assert.Empty(Directory.GetFiles(contexto.PastaRetorno));
            }
        }

        [Fact]
        public void LimpezaAceitaRaizConfiguradaEIgnoraSubpastaComPontoDeReanalise()
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                var raiz = contexto.PastaRetorno;
                var pastaNormal = Path.Combine(raiz, "normal", "filha");
                var pontoDeReanalise = Path.Combine(raiz, "normal", "vinculo");
                Directory.CreateDirectory(pastaNormal);
                Directory.CreateDirectory(pontoDeReanalise);
                var arquivoRaiz = Path.Combine(raiz, "antigo.xml");
                var arquivoNormal = Path.Combine(pastaNormal, "normal.xml");
                var arquivoVinculado = Path.Combine(pontoDeReanalise, "arquivado.xml");
                File.WriteAllText(arquivoRaiz, "");
                File.WriteAllText(arquivoNormal, "");
                File.WriteAllText(arquivoVinculado, "");

                // Simula os atributos fornecidos pelo Windows sem exigir permissão para criar uma junção.
                var arquivos = Processar.EnumerarArquivosParaLimpeza(raiz, pasta =>
                {
                    var atributos = File.GetAttributes(pasta);
                    return pasta == raiz || pasta == pontoDeReanalise ? atributos | FileAttributes.ReparsePoint : atributos;
                });

                Assert.Equal(2, arquivos.Count);
                Assert.Contains(arquivoRaiz, arquivos);
                Assert.Contains(arquivoNormal, arquivos);
                Assert.DoesNotContain(arquivoVinculado, arquivos);
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void LimpezaContinuaQuandoSubpastaDesaparece(bool removerDepoisDeLerAtributos)
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                var raiz = contexto.PastaRetorno;
                var removida = Directory.CreateDirectory(Path.Combine(raiz, "removida")).FullName;
                var mantida = Directory.CreateDirectory(Path.Combine(raiz, "mantida")).FullName;
                var arquivo = Path.Combine(mantida, "antigo.xml");
                File.WriteAllText(arquivo, string.Empty);

                var arquivos = Processar.EnumerarArquivosParaLimpeza(raiz, pasta =>
                {
                    if (pasta != removida)
                    {
                        return File.GetAttributes(pasta);
                    }

                    if (removerDepoisDeLerAtributos)
                    {
                        var atributos = File.GetAttributes(pasta);
                        Directory.Delete(pasta);
                        return atributos;
                    }

                    Directory.Delete(pasta);
                    return File.GetAttributes(pasta);
                });

                Assert.False(Directory.Exists(removida));
                Assert.Equal(arquivo, Assert.Single(arquivos));
            }
        }

        [Fact]
        public void LimpezaMantemFalhasDaRaizEAcessoAosDiretorios()
        {
            using (var contexto = new NFeRecepcaoTestContext(quantidade: 0))
            {
                var raiz = contexto.PastaRetorno;
                Directory.CreateDirectory(Path.Combine(raiz, "sem-acesso"));

                Assert.Throws<UnauthorizedAccessException>(() => Processar.EnumerarArquivosParaLimpeza(raiz,
                    pasta => throw new UnauthorizedAccessException()));
                Assert.Throws<DirectoryNotFoundException>(() => Processar.EnumerarArquivosParaLimpeza(
                    Path.Combine(raiz, "raiz-ausente"), File.GetAttributes));
            }
        }

        private static string CriarEntrada(NFeRecepcaoTestContext contexto, string conteudo)
        {
            var entrada = Path.Combine(contexto.PastaEmProcessamento, "nota" + Propriedade.ExtEnvio.NFe);
            File.WriteAllText(entrada, conteudo);
            File.SetLastWriteTimeUtc(entrada, DateTime.UtcNow.AddMinutes(-10));
            return entrada;
        }
    }
}
