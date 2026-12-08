using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NFe.Components;
using NFe.Service.NFSe;
using NFe.Settings;
using Xunit;

namespace UniNFe.Test.NFSe
{
    [Collection("NFSe Nacional Serial")]
    public class NFSeNacionalArquivamentoTests
    {
        private readonly NFSeNacionalTestFixture fixture;

        public NFSeNacionalArquivamentoTests(NFSeNacionalTestFixture fixture)
        {
            this.fixture = fixture;
        }

        [Theory]
        [InlineData(null, 1)]
        [InlineData("1", 1)]
        [InlineData("0", 0)]
        public void DeveRespeitarEstadoPersistidoAoReservarUniDanfe(string estado, int acionamentosEsperados)
        {
            using (var contexto = new NFSeNacionalTestContext())
            {
                var empresa = contexto.Empresa;
                var pasta = Path.Combine(empresa.PastaXmlEnviado, "UniDANFE", empresa.CNPJ + "-2");
                Directory.CreateDirectory(pasta);
                Directory.CreateDirectory(Path.GetDirectoryName(contexto.ArquivoAutorizado));
                File.WriteAllText(contexto.ArquivoAutorizado, NFSeNacionalTestContext.XmlAutorizado);

                var registro = Path.Combine(pasta, "nfse-teste.pendente");
                File.WriteAllText(registro, contexto.ArquivoAutorizado + Environment.NewLine +
                    "2026-11-19T00:00:00.0000000" + Environment.NewLine + estado);
                var acionamentos = 0;
                void Acionar(string arquivo, DateTime emissao, Empresa cadastro)
                {
                    Assert.Equal(contexto.ArquivoAutorizado, arquivo);
                    Assert.Equal(new DateTime(2026, 11, 19), emissao);
                    Assert.Same(empresa, cadastro);
                    acionamentos++;
                }

                UniDanfeNfsePendente.Reprocessar(empresa, Acionar);
                UniDanfeNfsePendente.Reprocessar(empresa, Acionar);

                Assert.Equal(acionamentosEsperados, acionamentos);
                Assert.False(File.Exists(registro));
                Assert.Equal(estado == "0", File.Exists(Path.ChangeExtension(registro, ".executando")));
            }
        }

        [Fact]
        public void DeveRecuperarUniDanfeDoXmlArquivadoSemRetransmitirOuDuplicarAcionamento()
        {
            using (var contexto = new NFSeNacionalTestContext(3550308))
            {
                var transmissoes = 0;
                var tentativas = 0;
                var acionamentos = 0;
                void Acionar(string arquivo, DateTime emissao, Empresa empresa)
                {
                    Assert.Equal(contexto.ArquivoAutorizado, arquivo);
                    Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(arquivo));
                    Assert.Equal(new DateTime(2026, 11, 19), emissao);
                    Assert.Same(contexto.Empresa, empresa);
                    if (Interlocked.Increment(ref tentativas) == 1)
                        throw new IOException("Falha simulada ao iniciar o UniDANFE.");

                    Interlocked.Increment(ref acionamentos);
                }

                fixture.Executar(contexto.ArquivoEnvio, (xml, configuracao) =>
                {
                    transmissoes++;
                    return NFSeNacionalTestContext.XmlAutorizado;
                }, Acionar);

                Assert.False(File.Exists(contexto.ArquivoEnvio));
                Assert.False(File.Exists(contexto.ArquivoRetornoErro));
                Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoRetorno));
                Assert.Equal(1, tentativas);
                Assert.Equal(0, acionamentos);
                var registro = Assert.Single(Directory.GetFiles(contexto.Empresa.PastaXmlEnviado, "*.executando", SearchOption.AllDirectories));

                Parallel.Invoke(
                    () => UniDanfeNfsePendente.Reprocessar(contexto.Empresa, Acionar),
                    () => UniDanfeNfsePendente.Reprocessar(contexto.Empresa, Acionar));
                UniDanfeNfsePendente.Reprocessar(contexto.Empresa, Acionar);

                Assert.Equal(1, transmissoes);
                Assert.Equal(2, tentativas);
                Assert.Equal(1, acionamentos);
                Assert.False(File.Exists(registro));
                Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoAutorizado));
            }
        }

        [Fact]
        public void DeveRecuperarFalhaConfirmadaMesmoSemPoderRenomearRegistro()
        {
            using (var contexto = new NFSeNacionalTestContext(3550308))
            {
                var tentativas = 0;
                var transmissoes = 0;
                string bloqueio = null;
                void Acionar(string arquivo, DateTime emissao, Empresa empresa)
                {
                    Assert.Equal(contexto.ArquivoAutorizado, arquivo);
                    if (++tentativas == 1)
                    {
                        var registro = Assert.Single(Directory.GetFiles(contexto.Empresa.PastaXmlEnviado, "*.executando", SearchOption.AllDirectories));
                        bloqueio = Path.ChangeExtension(registro, ".pendente");
                        Directory.CreateDirectory(bloqueio);
                        throw new IOException("Falha simulada com caminho de devolução ocupado.");
                    }
                }

                fixture.Executar(contexto.ArquivoEnvio, (xml, configuracao) =>
                {
                    transmissoes++;
                    return NFSeNacionalTestContext.XmlAutorizado;
                }, Acionar);

                Assert.True(Directory.Exists(bloqueio));
                Assert.Equal(1, tentativas);
                Assert.False(File.Exists(contexto.ArquivoEnvio));

                // Sem configuração do executável, a rotina de produção conserva a tentativa pendente.
                UniDanfeNfsePendente.Reprocessar(contexto.Empresa);
                Assert.Single(Directory.GetFiles(contexto.Empresa.PastaXmlEnviado, "*.executando", SearchOption.AllDirectories));
                UniDanfeNfsePendente.Reprocessar(contexto.Empresa, Acionar);
                UniDanfeNfsePendente.Reprocessar(contexto.Empresa, Acionar);

                Assert.Equal(1, transmissoes);
                Assert.Equal(2, tentativas);
                Assert.Empty(Directory.GetFiles(contexto.Empresa.PastaXmlEnviado, "*.executando", SearchOption.AllDirectories));
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void DeveRecuperarUniDanfeQuandoFilasNaoAceitamPendencia(bool bloquearRecuperacao)
        {
            using (var contexto = new NFSeNacionalTestContext(3550308))
            {
                Directory.CreateDirectory(contexto.Empresa.PastaXmlEnviado);
                var filaBloqueada = Path.Combine(contexto.Empresa.PastaXmlEnviado, "UniDANFE");
                File.WriteAllText(filaBloqueada, "Caminho indisponível para criar a fila principal");
                var pastaAutorizados = Path.Combine(contexto.Empresa.PastaXmlEnviado, "Autorizados");
                var id = UniDanfeNfsePendente.IdentificarRegistro(contexto.ArquivoAutorizado);
                var bloqueioRecuperacao = Path.Combine(pastaAutorizados, ".danfe-" + contexto.Empresa.CNPJ + "-2-" + id + ".pendente");
                if (bloquearRecuperacao)
                    Directory.CreateDirectory(bloqueioRecuperacao);

                var transmissoes = 0;
                var acionamentos = 0;
                void Acionar(string arquivo, DateTime emissao, Empresa empresa)
                {
                    Assert.Equal(contexto.ArquivoAutorizado, arquivo);
                    Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(arquivo));
                    Assert.Equal(new DateTime(2026, 11, 19), emissao);
                    Assert.Same(contexto.Empresa, empresa);
                    Interlocked.Increment(ref acionamentos);
                }

                fixture.Executar(contexto.ArquivoEnvio, (xml, configuracao) =>
                {
                    transmissoes++;
                    return NFSeNacionalTestContext.XmlAutorizado;
                }, Acionar);

                Assert.False(File.Exists(contexto.ArquivoEnvio));
                Assert.False(File.Exists(contexto.ArquivoRetornoErro));
                Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoRetorno));
                Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoAutorizado));
                var pastaRegistro = bloquearRecuperacao ? Path.Combine(contexto.PastaRetorno, "UniDANFE") : pastaAutorizados;
                Assert.Single(Directory.GetFiles(pastaRegistro, "*.pendente"));
                Assert.Equal(0, acionamentos);

                Parallel.Invoke(
                    () => UniDanfeNfsePendente.Reprocessar(contexto.Empresa, Acionar),
                    () => UniDanfeNfsePendente.Reprocessar(contexto.Empresa, Acionar));
                File.Delete(filaBloqueada);
                if (bloquearRecuperacao)
                    Directory.Delete(bloqueioRecuperacao);
                UniDanfeNfsePendente.Reprocessar(contexto.Empresa, Acionar);

                Assert.Equal(1, transmissoes);
                Assert.Equal(1, acionamentos);
                Assert.Empty(Directory.GetFiles(contexto.Empresa.PastaXmlEnviado, "*.pendente", SearchOption.AllDirectories));
                Assert.Empty(Directory.GetFiles(pastaRegistro, "*.pendente"));
            }
        }

        [Fact]
        public void DeveAguardarPublicacaoDoXmlParaAcionarUniDanfeDeRegistroLegado()
        {
            using (var contexto = new NFSeNacionalTestContext())
            {
                var empresa = contexto.Empresa;
                var pasta = Path.Combine(empresa.PastaXmlEnviado, "UniDANFE", empresa.CNPJ + "-2");
                Directory.CreateDirectory(pasta);
                File.WriteAllText(Path.Combine(pasta, "legado.pendente"), contexto.ArquivoAutorizado + Environment.NewLine +
                    "2026-11-19T00:00:00.0000000" + Environment.NewLine + "1");
                var acionamentos = 0;
                void Acionar(string arquivo, DateTime emissao, Empresa cadastro)
                {
                    Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(arquivo));
                    acionamentos++;
                }

                UniDanfeNfsePendente.Reprocessar(empresa, Acionar);
                Assert.Equal(0, acionamentos);

                Directory.CreateDirectory(Path.GetDirectoryName(contexto.ArquivoAutorizado));
                var copiaLegada = Path.ChangeExtension(contexto.ArquivoAutorizado, ".udtmp");
                File.WriteAllText(copiaLegada, NFSeNacionalTestContext.XmlAutorizado);
                UniDanfeNfsePendente.Reprocessar(empresa, Acionar);
                UniDanfeNfsePendente.Reprocessar(empresa, Acionar);
                Assert.Equal(1, acionamentos);
                Assert.False(File.Exists(copiaLegada));
            }
        }

        [Theory]
        [InlineData(258, false)]
        [InlineData(259, true)]
        public void DevePublicarXmlComCaminhoProximoDoLimiteWindows(int comprimento, bool recuperar)
        {
            using (var contexto = new NFSeNacionalTestContext())
            {
                var empresa = contexto.Empresa;
                var emissao = new DateTime(2026, 11, 19);
                var relativo = Path.Combine("Autorizados", empresa.DiretorioSalvarComo.ToString(emissao),
                    Path.GetFileName(contexto.ArquivoAutorizado));
                var comprimentoPasta = comprimento - contexto.PastaTemporaria.Length - relativo.Length - 2;
                empresa.PastaXmlEnviado = Path.Combine(contexto.PastaTemporaria, new string('x', comprimentoPasta));
                var destino = Path.Combine(empresa.PastaXmlEnviado, relativo);
                var preparado = UniDanfeNfsePendente.CaminhoXmlPreparado(destino);
                Assert.Equal(comprimento, destino.Length);
                Assert.True(preparado.Length < destino.Length);

                var xml = NFSeNacionalTestContext.XmlAutorizado;
                var transmissoes = 0;
                if (recuperar)
                {
                    var pendente = UniDanfeNfsePendente.Preparar(destino, xml, emissao, empresa, solicitarImpressao: false, out _);
                    Assert.True(File.Exists(pendente));
                    Assert.False(File.Exists(destino));
                    UniDanfeNfsePendente.Reprocessar(empresa);
                }
                else
                {
                    fixture.Executar(contexto.ArquivoEnvio, (documento, configuracao) =>
                    {
                        transmissoes++;
                        return xml;
                    });
                }

                Assert.Equal(xml, File.ReadAllText(destino));
                Assert.Equal(recuperar ? 0 : 1, transmissoes);
                Assert.False(File.Exists(preparado));
                Assert.Empty(Directory.GetFiles(empresa.PastaXmlEnviado, "*.lock", SearchOption.AllDirectories));
                Assert.Empty(Directory.GetFiles(empresa.PastaXmlEnviado, "*.pendente", SearchOption.AllDirectories));
                Assert.Empty(Directory.GetFiles(empresa.PastaXmlEnviado, "*.executando", SearchOption.AllDirectories));
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void DeveRecuperarXmlDiretamenteDaPendenciaAntesDePrepararCopia(bool solicitarImpressao)
        {
            using (var contexto = new NFSeNacionalTestContext())
            {
                var empresa = contexto.Empresa;
                var destino = contexto.ArquivoAutorizado;
                var preparado = UniDanfeNfsePendente.CaminhoXmlPreparado(destino);
                var xml = "<!-- NFS-e autorizada na simulação -->" + NFSeNacionalTestContext.XmlAutorizado;
                var pendente = UniDanfeNfsePendente.Preparar(destino, xml, new DateTime(2026, 11, 19), empresa, solicitarImpressao, out _);
                Assert.True(File.Exists(pendente));
                Assert.False(File.Exists(preparado));
                Assert.False(File.Exists(destino));

                var acionamentos = 0;
                void Acionar(string arquivo, DateTime emissao, Empresa cadastro)
                {
                    Assert.Equal(destino, arquivo);
                    Assert.Equal(xml, File.ReadAllText(arquivo));
                    Interlocked.Increment(ref acionamentos);
                }
                var imprimir = solicitarImpressao ? (Action<string, DateTime, Empresa>)Acionar : null;
                Parallel.Invoke(
                    () => UniDanfeNfsePendente.Reprocessar(empresa, imprimir),
                    () => UniDanfeNfsePendente.Reprocessar(empresa, imprimir));
                UniDanfeNfsePendente.Reprocessar(empresa, imprimir);

                Assert.Equal(xml, File.ReadAllText(destino));
                Assert.Equal(solicitarImpressao ? 1 : 0, acionamentos);
                Assert.False(File.Exists(preparado));
                Assert.False(File.Exists(pendente));
                Assert.False(File.Exists(Path.ChangeExtension(pendente, ".executando")));
            }
        }

        [Theory]
        [InlineData(false, false)]
        [InlineData(true, false)]
        [InlineData(true, true)]
        public void DevePublicarXmlPreparadoSemRetransmitir(bool usarUniDanfe, bool desativarDuranteRecuperacao)
        {
            using (var contexto = new NFSeNacionalTestContext(3550308))
            {
                var destino = contexto.ArquivoAutorizado;
                var preparado = UniDanfeNfsePendente.CaminhoXmlPreparado(destino);
                Directory.CreateDirectory(destino);
                contexto.Empresa.PastaExeUniDanfe = usarUniDanfe ? contexto.PastaTemporaria : string.Empty;

                var transmissoes = 0;
                var acionamentos = 0;
                void Acionar(string arquivo, DateTime emissao, Empresa cadastro)
                {
                    Assert.Equal(destino, arquivo);
                    Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(arquivo));
                    Interlocked.Increment(ref acionamentos);
                }
                var imprimir = usarUniDanfe ? (Action<string, DateTime, Empresa>)Acionar : null;

                fixture.Executar(contexto.ArquivoEnvio, (xml, configuracao) =>
                {
                    transmissoes++;
                    return NFSeNacionalTestContext.XmlAutorizado;
                }, imprimir);

                Assert.False(File.Exists(contexto.ArquivoEnvio));
                Assert.False(File.Exists(contexto.ArquivoRetornoErro));
                Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoRetorno));
                Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(preparado));
                UniDanfeNfsePendente.Reprocessar(contexto.Empresa, imprimir);
                Assert.Equal(0, acionamentos);
                Assert.True(File.Exists(preparado));

                Directory.Delete(destino);
                if (desativarDuranteRecuperacao)
                    contexto.Empresa.PastaExeUniDanfe = string.Empty;

                var imprimirNaRecuperacao = desativarDuranteRecuperacao ? null : imprimir;
                Parallel.Invoke(
                    () => UniDanfeNfsePendente.Reprocessar(contexto.Empresa, imprimirNaRecuperacao),
                    () => UniDanfeNfsePendente.Reprocessar(contexto.Empresa, imprimirNaRecuperacao));

                Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(destino));
                if (desativarDuranteRecuperacao)
                {
                    Assert.Equal(0, acionamentos);
                    Assert.Single(Directory.GetFiles(contexto.Empresa.PastaXmlEnviado, "*.executando", SearchOption.AllDirectories));
                    contexto.Empresa.PastaExeUniDanfe = contexto.PastaTemporaria;
                }

                UniDanfeNfsePendente.Reprocessar(contexto.Empresa, imprimir);

                Assert.Equal(1, transmissoes);
                Assert.Equal(usarUniDanfe ? 1 : 0, acionamentos);
                Assert.False(File.Exists(preparado));
                Assert.Empty(Directory.GetFiles(contexto.Empresa.PastaXmlEnviado, "*.pendente", SearchOption.AllDirectories));
                Assert.Empty(Directory.GetFiles(contexto.Empresa.PastaXmlEnviado, "*.executando", SearchOption.AllDirectories));
            }
        }

        [Fact]
        public void DevePreservarPendenciaDeRetornoQuandoPastaEnviadosMudar()
        {
            using (var contexto = new NFSeNacionalTestContext())
            {
                var empresa = contexto.Empresa;
                var pastaOriginal = empresa.PastaXmlEnviado;
                Directory.CreateDirectory(pastaOriginal);
                File.WriteAllText(Path.Combine(pastaOriginal, "UniDANFE"), "Fila principal indisponível.");

                var destino = contexto.ArquivoAutorizado;
                var id = UniDanfeNfsePendente.IdentificarRegistro(destino);
                var nomePendencia = ".danfe-" + empresa.CNPJ + "-2-" + id + ".pendente";
                Directory.CreateDirectory(Path.Combine(pastaOriginal, "Autorizados", nomePendencia));

                var xml = NFSeNacionalTestContext.XmlAutorizado;
                var pendente = UniDanfeNfsePendente.Preparar(destino, xml, new DateTime(2026, 11, 19), empresa, solicitarImpressao: false, out _);
                Assert.Equal(Path.Combine(contexto.PastaRetorno, "UniDANFE", nomePendencia), pendente);

                Directory.Move(pastaOriginal, Path.Combine(contexto.PastaTemporaria, "historico"));
                empresa.PastaXmlEnviado = pastaOriginal + "-nova";
                Directory.CreateDirectory(empresa.PastaXmlEnviado);
                UniDanfeNfsePendente.Reprocessar(empresa);

                var emExecucao = Path.ChangeExtension(pendente, ".executando");
                Assert.True(File.Exists(emExecucao));
                Assert.False(Directory.Exists(pastaOriginal));
                Assert.Empty(Directory.GetFiles(empresa.PastaXmlEnviado, "*.xml", SearchOption.AllDirectories));

                empresa.PastaXmlEnviado = pastaOriginal;
                UniDanfeNfsePendente.Reprocessar(empresa);
                Assert.Equal(xml, File.ReadAllText(destino));
                Assert.False(File.Exists(emExecucao));
            }
        }

        [Fact]
        public void LimpezaDeRetornoPreservaRegistrosDeRecuperacaoAntigos()
        {
            using (var contexto = new NFSeNacionalTestContext())
            {
                var empresa = contexto.Empresa;
                empresa.DiasLimpeza = 2;
                empresa.PastaXmlEnviado = Path.Combine(empresa.PastaXmlErro, "enviados");
                var fila = Path.Combine(contexto.PastaRetorno, "UniDANFE");
                Directory.CreateDirectory(fila);
                var filaPrincipal = Path.Combine(empresa.PastaXmlEnviado, "UniDANFE", empresa.CNPJ + "-2");
                Directory.CreateDirectory(filaPrincipal);
                var autorizados = Path.Combine(empresa.PastaXmlEnviado, "Autorizados");
                Directory.CreateDirectory(autorizados);
                var prefixo = ".danfe-" + empresa.CNPJ + "-2-";
                var pendente = Path.Combine(fila, prefixo + "publicar.pendente");
                var executando = Path.Combine(fila, prefixo + "imprimir.executando");
                var pendentePrincipal = Path.Combine(filaPrincipal, "registro.pendente");
                var pendenteEmAutorizados = Path.Combine(autorizados, prefixo + "imprimir.executando");
                var retorno = contexto.ArquivoRetorno;
                var auxiliar = Path.Combine(fila, prefixo + "temporario.tmp");
                const string conteudo = "registro offline";
                foreach (var arquivo in new[] { pendente, executando, pendentePrincipal, pendenteEmAutorizados, retorno, auxiliar })
                {
                    File.WriteAllText(arquivo, conteudo);
                    File.SetLastWriteTime(arquivo, DateTime.Today.AddDays(-3));
                }

                new NFe.Service.Processar().Limpar(0, contexto.PastaRetorno, string.Empty, empresa.DiasLimpeza);
                new NFe.Service.Processar().Limpar(0, empresa.PastaXmlErro, string.Empty, empresa.DiasLimpeza);

                Assert.Equal(conteudo, File.ReadAllText(pendente));
                Assert.Equal(conteudo, File.ReadAllText(executando));
                Assert.Equal(conteudo, File.ReadAllText(pendentePrincipal));
                Assert.Equal(conteudo, File.ReadAllText(pendenteEmAutorizados));
                Assert.False(File.Exists(retorno));
                Assert.False(File.Exists(auxiliar));
            }
        }

        [Fact]
        public void DeveArquivarNfseMesmoSeFalharAoRemoverArquivoFtp()
        {
            using (var contexto = new NFSeNacionalTestContext())
            {
                var arquivoFtp = Path.ChangeExtension(contexto.ArquivoRetorno, ".ftp");
                using (File.Open(arquivoFtp, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
                {
                    fixture.Executar(contexto);
                    Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoRetorno));
                    Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoAutorizado));
                    Assert.True(File.Exists(contexto.ArquivoRetornoErro));
                    Assert.False(File.Exists(contexto.ArquivoEnvio));

                    var log = contexto.LerLogs();
                    var gravacao = "XML autorizado gravado em Enviados. cStat=100, ArquivoAutorizado=" + contexto.ArquivoAutorizado;
                    var falhaFtp = "Falha ao remover o arquivo de erro do FTP. ArquivoLocal=" + contexto.ArquivoRetorno;
                    Assert.Contains(gravacao, log);
                    Assert.Contains(falhaFtp, log);
                    Assert.Contains("ArquivoErroFTP=" + arquivoFtp, log);
                    Assert.Contains("ExcecaoCompleta|System.IO.IOException", log);
                    Assert.True(log.IndexOf(falhaFtp, StringComparison.Ordinal) < log.IndexOf(gravacao, StringComparison.Ordinal));
                }
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task DeveArquivarNfseEnquantoLogEstaBloqueado(bool bloquearArquivoFtp)
        {
            using (var contexto = new NFSeNacionalTestContext())
            using (var bloqueioFtp = bloquearArquivoFtp
                ? File.Open(Path.ChangeExtension(contexto.ArquivoRetorno, ".ftp"), FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None)
                : null)
            {
                Functions.WriteLog("Preparação", false, true, contexto.Empresa.CNPJ + "_" + contexto.Empresa.Servico);
                var arquivoLog = Directory.GetFiles(Propriedade.PastaLog, "*.log")[0];
                Task processamento = null;
                try
                {
                    using (File.Open(arquivoLog, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                    {
                        processamento = Task.Run(() => fixture.Executar(contexto));
                        Assert.True(fixture.AguardarArquivo(contexto.ArquivoAutorizado, TimeSpan.FromSeconds(10)));
                    }
                }
                finally
                {
                    if (processamento != null)
                    {
                        await processamento;
                    }
                }

                Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoAutorizado));
            }
        }

        [Fact]
        public void DeveRegistrarPastaEnviadosNaoConfiguradaEGravarRetorno()
        {
            using (var contexto = new NFSeNacionalTestContext())
            {
                contexto.Empresa.PastaXmlEnviado = string.Empty;

                fixture.Executar(contexto);

                Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoRetorno));
                Assert.False(File.Exists(contexto.ArquivoAutorizado));
                Assert.False(File.Exists(contexto.ArquivoRetornoErro));
                Assert.False(File.Exists(contexto.ArquivoEnvio));
                var log = contexto.LerLogs();
                Assert.Contains("pasta Enviados (PastaXmlEnviado) não está configurada", log);
                Assert.Contains("ArquivoEntrada=" + contexto.ArquivoEnvio, log);
                Assert.Contains("ArquivoRetorno=" + contexto.ArquivoRetorno, log);
            }
        }

        [Fact]
        public void DeveRegistrarDestinoEExcecaoQuandoFalharAGravacaoEmEnviados()
        {
            using (var contexto = new NFSeNacionalTestContext())
            {
                File.WriteAllText(contexto.Empresa.PastaXmlEnviado, "DIRETORIO INDISPONIVEL");

                var transmissoes = 0;
                fixture.Executar(contexto.ArquivoEnvio, (xml, configuracao) =>
                {
                    transmissoes++;
                    return NFSeNacionalTestContext.XmlAutorizado;
                });

                Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoRetorno));
                Assert.False(File.Exists(contexto.ArquivoAutorizado));
                Assert.False(File.Exists(contexto.ArquivoRetornoErro));
                Assert.False(File.Exists(contexto.ArquivoEnvio));
                var log = contexto.LerLogs();
                Assert.Contains("Erro ao salvar o XML da NFSe autorizado", log);
                Assert.Contains("ArquivoAutorizado=" + contexto.ArquivoAutorizado, log);
                Assert.Contains("ExcecaoCompleta|System.IO.", log);

                var fila = Path.Combine(contexto.PastaRetorno, "UniDANFE");
                Assert.Single(Directory.GetFiles(fila, "*.pendente"));
                File.Delete(contexto.Empresa.PastaXmlEnviado);
                UniDanfeNfsePendente.Reprocessar(contexto.Empresa);
                UniDanfeNfsePendente.Reprocessar(contexto.Empresa);

                Assert.Equal(1, transmissoes);
                Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoAutorizado));
                Assert.Empty(Directory.GetFiles(fila));
            }
        }
    }
}
