using NFe.Components;
using NFe.Service;
using NFe.Settings;
using NFe.Threadings;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using UniNFe.Test.Abstractions;
using Xunit;

namespace UniNFe.Test.Certificados
{
    [Collection("Certificados Serial")]
    public class AlteracaoConfiguracaoXmlTests
    {
        [Fact]
        public void RenovaCertificadoDaEmpresaComPfxIlegivelEmOutroCadastro()
        {
            using (var contexto = new Contexto())
            {
                var outra = contexto.CriarEmpresaComPfxIlegivel();
                Assert.Throws<CryptographicException>(() => outra.BuscaConfiguracaoCertificado());
                var arquivoDaOutra = File.ReadAllBytes(outra.NomeArquivoConfig);
                var novoPfx = contexto.GravarPfx("novo", out var thumbprint);

                var retorno = new Fixture().Processar(contexto, false,
                    new XElement("CertificadoArquivo", novoPfx),
                    new XElement("CertificadoDigitalThumbPrint", thumbprint));

                Assert.True((string)retorno.Element("cStat") == "1", (string)retorno.Element("xMotivo"));
                Assert.Contains("alterada com sucesso", (string)retorno.Element("xMotivo"));
                Assert.Equal(thumbprint, (string)retorno.Element("CertificadoDigitalThumbPrint"));
                Assert.Equal(thumbprint, contexto.Empresa.X509Certificado.Thumbprint);
                Assert.Equal(novoPfx, (string)XElement.Load(contexto.Empresa.NomeArquivoConfig).Element("CertificadoArquivo"));
                Assert.Same(outra, Empresas.Configuracoes[1]);
                Assert.Equal(arquivoDaOutra, File.ReadAllBytes(outra.NomeArquivoConfig));
                Assert.Empty(Directory.GetFiles(outra.PastaXmlRetorno));
            }
        }

        [Fact]
        public void PfxInvalidoDaEmpresaRetornaErroEPreservaCadastrosAtivos()
        {
            using (var contexto = new Contexto())
            {
                var outra = contexto.CriarEmpresaComPfxIlegivel();
                var certificadoAnterior = contexto.Empresa.X509Certificado;
                var empresaAnterior = File.ReadAllBytes(contexto.Empresa.NomeArquivoConfig);
                var checarInternet = ConfiguracaoApp.ChecarConexaoInternet;
                new ConfiguracaoApp().GravarConfigGeral(true);
                var rascunho = contexto.Empresa.CapturarConfiguracaoAACBS();
                rascunho.CertificadoSenha = outra.CertificadoSenha;
                var erroEsperado = Assert.Throws<CryptographicException>(() => rascunho.BuscaConfiguracaoCertificado());

                var retorno = new Fixture().Processar(contexto, false,
                    new XElement("CertificadoSenha", rascunho.CertificadoSenha),
                    new XElement("ChecarConexaoInternet", !checarInternet));

                Assert.Equal("2", (string)retorno.Element("cStat"));
                var motivo = (string)retorno.Element("xMotivo");
                Assert.True(motivo.Contains(erroEsperado.Message.Trim()), motivo);
                Assert.Equal(certificadoAnterior.Thumbprint, (string)retorno.Element("CertificadoDigitalThumbPrint"));
                Assert.Same(contexto.Empresa, Empresas.Configuracoes[0]);
                Assert.Equal(certificadoAnterior.Thumbprint, contexto.Empresa.X509Certificado.Thumbprint);
                Assert.Equal(empresaAnterior, File.ReadAllBytes(contexto.Empresa.NomeArquivoConfig));
                Assert.Equal(checarInternet, ConfiguracaoApp.ChecarConexaoInternet);
                Assert.Same(outra, Empresas.Configuracoes[1]);
                Assert.Empty(Directory.GetFiles(outra.PastaXmlRetorno));
                Assert.False(File.Exists(Empresas.GetLockFile(outra.PastaBase)));
            }
        }

        [Fact]
        public void PedidoRejeitadoRecarregaPfxRenovadoNoMesmoCaminhoApenasDaEmpresaAlvo()
        {
            using (var contexto = new Contexto())
            {
                var empresa = contexto.Empresa;
                var outra = contexto.CriarEmpresaComPfxIlegivel();
                var thumbprintAnterior = empresa.X509Certificado.Thumbprint;
                var senhaPersistida = empresa.CertificadoSenha;
                var configEmpresa = File.ReadAllBytes(empresa.NomeArquivoConfig);
                var configOutra = File.ReadAllBytes(outra.NomeArquivoConfig);
                var novoPfx = contexto.GravarPfx("renovado", out var thumbprintNovo);
                File.Copy(novoPfx, empresa.CertificadoArquivo, true);

                var retorno = new Fixture().Processar(contexto, false,
                    new XElement("CertificadoSenha", outra.CertificadoSenha));

                Assert.Equal("2", (string)retorno.Element("cStat"));
                Assert.Equal(thumbprintAnterior, (string)retorno.Element("CertificadoDigitalThumbPrint"));
                Assert.Same(empresa, Empresas.Configuracoes[0]);
                Assert.Equal(thumbprintNovo, empresa.X509Certificado.Thumbprint);
                Assert.Equal(senhaPersistida, empresa.CertificadoSenha);
                Assert.Equal(configEmpresa, File.ReadAllBytes(empresa.NomeArquivoConfig));
                Assert.Same(outra, Empresas.Configuracoes[1]);
                Assert.Equal(configOutra, File.ReadAllBytes(outra.NomeArquivoConfig));
                Assert.Empty(Directory.GetFiles(outra.PastaXmlRetorno));
                Assert.False(File.Exists(Empresas.GetLockFile(outra.PastaBase)));
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void XmlIncompletoRecuperaApenasEmpresaIdentificadaPelaPasta(bool pastaGeral)
        {
            using (var contexto = new Contexto())
            {
                var empresa = contexto.Empresa;
                var outra = contexto.CriarEmpresaComPfxIlegivel();
                var thumbprintAnterior = empresa.X509Certificado.Thumbprint;
                var arquivoDaOutra = File.ReadAllBytes(outra.NomeArquivoConfig);
                var novoPfx = contexto.GravarPfx("renovado-xml-incompleto", out var thumbprintNovo);
                File.Copy(novoPfx, empresa.CertificadoArquivo, true);

                var retorno = new Fixture().ProcessarXml(contexto, pastaGeral,
                    "<altConfUniNFe><DiasLimpeza>8</DiasLimpeza>");

                Assert.Equal("2", (string)retorno.Element("cStat"));
                Assert.Same(empresa, Empresas.Configuracoes[0]);
                var lockEmpresa = Empresas.GetLockFile(empresa.PastaBase);
                if (pastaGeral)
                {
                    Assert.Equal(thumbprintAnterior, empresa.X509Certificado.Thumbprint);
                    Assert.False(File.Exists(lockEmpresa));
                }
                else
                {
                    Assert.Equal(thumbprintAnterior, (string)retorno.Element("CertificadoDigitalThumbPrint"));
                    Assert.Equal(thumbprintNovo, empresa.X509Certificado.Thumbprint);
                    var conteudoLock = File.ReadAllText(lockEmpresa);
                    Assert.Contains("Estação: " + Environment.MachineName, conteudoLock);
                    using (var processo = Process.GetCurrentProcess())
                    {
                        Assert.Contains("ProcessoId: " + processo.Id + Environment.NewLine, conteudoLock);
                    }
                }

                Assert.Same(outra, Empresas.Configuracoes[1]);
                Assert.Equal(arquivoDaOutra, File.ReadAllBytes(outra.NomeArquivoConfig));
                Assert.Empty(Directory.GetFiles(outra.PastaXmlRetorno));
                Assert.False(File.Exists(Empresas.GetLockFile(outra.PastaBase)));
            }
        }

        [Fact]
        public void XmlValidoRejeitadoRecuperaEmpresaExplicitaEmVezDaEmpresaDaPasta()
        {
            using (var contexto = new Contexto())
            {
                var origem = contexto.Empresa;
                var destino = contexto.CriarEmpresa("00000000000200");
                destino.UsaCertificado = true;
                destino.CertificadoArquivo = origem.CertificadoArquivo;
                destino.CertificadoSenha = origem.CertificadoSenha;
                destino.SalvarConfiguracao(false, false);
                var certificadoDaOrigem = origem.X509Certificado;
                var novoPfx = contexto.GravarPfx("renovado-destino-explicito", out var thumbprintNovo);
                File.Copy(novoPfx, destino.CertificadoArquivo, true);

                var retorno = new Fixture().Processar(contexto, false, destino.PastaXmlRetorno,
                    new XElement("DadosEmpresa",
                        new XAttribute("CNPJ", destino.CNPJ),
                        new XAttribute("Servico", (int)destino.Servico),
                        new XElement("Nome", destino.Nome)),
                    new XElement("CertificadoSenha", "senha-incorreta"));

                Assert.Equal("2", (string)retorno.Element("cStat"));
                using (var certificadoDoDestino = destino.X509Certificado)
                {
                    Assert.Equal(thumbprintNovo, certificadoDoDestino.Thumbprint);
                }
                Assert.True(File.Exists(Empresas.GetLockFile(destino.PastaBase)));
                Assert.Same(certificadoDaOrigem, origem.X509Certificado);
                Assert.Empty(Directory.GetFiles(origem.PastaXmlRetorno));
                Assert.False(File.Exists(Empresas.GetLockFile(origem.PastaBase)));
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ConfiguracaoAusenteSuspendeSoEmpresaAlvoAteSerSalva(bool salvarPelaTela)
        {
            using (var contexto = new Contexto())
            {
                var empresa = contexto.Empresa;
                var outra = contexto.CriarEmpresa("00000000000200");
                Empresas.RestabelecerLockDaEmpresa(outra);
                var arquivoLockOutra = Empresas.GetLockFile(outra.PastaBase);
                var lockOutra = File.ReadAllBytes(arquivoLockOutra);
                var arquivoLockEmpresa = Empresas.GetLockFile(empresa.PastaBase);
                File.Delete(empresa.NomeArquivoConfig);

                var fixture = new Fixture();
                var retorno = fixture.ProcessarXml(contexto, false, "<altConfUniNFe><DiasLimpeza>8</DiasLimpeza>");

                Assert.Equal("2", (string)retorno.Element("cStat"));
                Assert.Same(empresa, Empresas.Configuracoes[0]);
                Assert.Same(outra, Empresas.Configuracoes[1]);
                Assert.True(empresa.ConfiguracaoAusente);
                Assert.Null(empresa.X509Certificado);
                Assert.False(File.Exists(arquivoLockEmpresa));
                Assert.False(outra.ConfiguracaoAusente);
                Assert.Equal(lockOutra, File.ReadAllBytes(arquivoLockOutra));
                Assert.Empty(Directory.GetFiles(outra.PastaXmlRetorno));

                // A tela relê a lista após salvar, inclusive enquanto outro cadastro está indisponível.
                Empresas.CarregaConfiguracao();
                Assert.Same(empresa, Empresas.Configuracoes[0]);
                Assert.Equal(outra.CNPJ, Empresas.Configuracoes[1].CNPJ);
                Assert.Equal(lockOutra, File.ReadAllBytes(arquivoLockOutra));

                var pedidoFiscal = Path.Combine(empresa.PastaXmlEnvio, "Temp",
                    "consulta" + Propriedade.Extensao(Propriedade.TipoEnvio.PedSta).EnvioXML);
                File.WriteAllText(pedidoFiscal, "<consStatServ versao=\"4.00\" xmlns=\"http://www.portalfiscal.inf.br/nfe\" />");
                fixture.ExecutarArquivo(0, pedidoFiscal);
                var erroFiscal = Path.Combine(empresa.PastaXmlRetorno, "consulta" + Propriedade.ExtRetorno.Sta_ERR);
                Assert.Contains(Empresa.MensagemConfiguracaoAusente, File.ReadAllText(erroFiscal));

                if (salvarPelaTela)
                {
                    var rascunho = empresa.CapturarConfiguracaoAACBS();
                    rascunho.DiasLimpeza = 8;
                    rascunho.SalvarConfiguracao(true, true, empresa);
                    var app = new ConfiguracaoApp();
                    app.GravarArqEmpresas();
                    Empresas.CarregaConfiguracao();
                }
                else
                {
                    var retornoReparo = fixture.Processar(contexto, false, new XElement("DiasLimpeza", 8));
                    Assert.Equal("1", (string)retornoReparo.Element("cStat"));
                }

                var reparada = Empresas.Configuracoes[0];
                Assert.Equal(empresa.CNPJ, reparada.CNPJ);
                Assert.False(reparada.ConfiguracaoAusente);
                Assert.NotNull(reparada.X509Certificado);
                Assert.Equal(8, reparada.DiasLimpeza);
                Assert.True(File.Exists(arquivoLockEmpresa));
                Assert.Equal(outra.CNPJ, Empresas.Configuracoes[1].CNPJ);
                Assert.Equal(lockOutra, File.ReadAllBytes(arquivoLockOutra));
            }
        }

        [Fact]
        public void EncerramentoRemoveLockProprioDaEmpresaSuspensa()
        {
            using (var contexto = new Contexto())
            {
                var empresa = contexto.Empresa;
                Empresas.RestabelecerLockDaEmpresa(empresa);
                var arquivoLock = Empresas.GetLockFile(empresa.PastaBase);
                File.Delete(empresa.NomeArquivoConfig);

                var retorno = new Fixture().ProcessarXml(contexto, false, "<altConfUniNFe><DiasLimpeza>8</DiasLimpeza>");

                Assert.Equal("2", (string)retorno.Element("cStat"));
                Assert.True(empresa.ConfiguracaoAusente);
                Assert.True(File.Exists(arquivoLock));
                Assert.True(Empresas.ClearLockFiles(false));
                Assert.False(File.Exists(arquivoLock));
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void EncerramentoPreservaLockDeOutraInstanciaNaEmpresaSuspensa(bool mesmaEstacao)
        {
            using (var contexto = new Contexto())
            {
                var empresa = contexto.Empresa;
                var outra = contexto.CriarEmpresa("00000000000200");
                Empresas.RestabelecerLockDaEmpresa(outra);
                var arquivoLockOutra = Empresas.GetLockFile(outra.PastaBase);
                var arquivoLock = Empresas.GetLockFile(empresa.PastaBase);
                File.Delete(empresa.NomeArquivoConfig);

                var retorno = new Fixture().ProcessarXml(contexto, false, "<altConfUniNFe><DiasLimpeza>8</DiasLimpeza>");

                Assert.Equal("2", (string)retorno.Element("cStat"));
                Assert.True(empresa.ConfiguracaoAusente);
                Assert.False(File.Exists(arquivoLock));

                var idAtual = Process.GetCurrentProcess().Id;
                var estacao = mesmaEstacao ? Environment.MachineName : Environment.MachineName + "-TESTE";
                var idDono = mesmaEstacao ? idAtual + 1 : idAtual;
                var dadosLock = new[] { "Estação: " + estacao, "ProcessoId: " + idDono };
                File.WriteAllLines(arquivoLock, dadosLock);

                Assert.True(Empresas.ClearLockFiles(false));

                Assert.True(File.Exists(arquivoLock));
                Assert.Equal(dadosLock, File.ReadAllLines(arquivoLock));
                Assert.False(File.Exists(arquivoLockOutra));
                Assert.Same(outra, Empresas.Configuracoes[1]);
            }
        }

        [Fact]
        public void FalhaNoMonitorSuspendeApenasEmpresaAlvoEPreservaOutraEmpresa()
        {
            using (var contexto = new Contexto())
            using (var monitor = new MonitorConfiguracao())
            {
                var empresa = contexto.Empresa;
                var outra = contexto.CriarEmpresa("00000000000200");
                var lockOutra = Empresas.GetLockFile(outra.PastaBase);
                File.WriteAllText(lockOutra, "Estação: OUTRA-ESTACAO-TESTE");
                var conteudoLock = File.ReadAllBytes(lockOutra);
                File.Delete(empresa.NomeArquivoConfig);
                new MonitoraPasta();
                var monitorOutra = MonitoraPasta.fsw[1];

                var retorno = Fixture.ProcessarNoMonitor(empresa, "<altConfUniNFe><DiasLimpeza>8</DiasLimpeza>");

                Assert.Equal("2", (string)retorno.Element("cStat"));
                Assert.True(empresa.ConfiguracaoAusente);
                Assert.Same(empresa, Empresas.Configuracoes[0]);
                Assert.Same(outra, Empresas.Configuracoes[1]);
                Assert.Same(monitorOutra, MonitoraPasta.fsw[1]);
                Assert.False(File.Exists(Empresas.GetLockFile(empresa.PastaBase)));
                Assert.Equal(conteudoLock, File.ReadAllBytes(lockOutra));
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void MonitorDaEmpresaSuspensaDeixaPedidoNaOrigemEnquantoHouverLockAlheio(bool mesmaEstacao)
        {
            using (var contexto = new Contexto())
            using (var monitor = new MonitorConfiguracao())
            {
                var empresa = contexto.Empresa;
                File.Delete(empresa.NomeArquivoConfig);
                var falha = new Fixture().ProcessarXml(contexto, false, "<altConfUniNFe><DiasLimpeza>8</DiasLimpeza>");
                Assert.Equal("2", (string)falha.Element("cStat"));
                Assert.True(empresa.ConfiguracaoAusente);

                var arquivoLock = Empresas.GetLockFile(empresa.PastaBase);
                var idAtual = Process.GetCurrentProcess().Id;
                var estacaoDona = mesmaEstacao ? Environment.MachineName : "OUTRA-ESTACAO-TESTE";
                File.WriteAllLines(arquivoLock, new[] { "Estação: " + estacaoDona, "ProcessoId: " + (mesmaEstacao ? idAtual + 1 : idAtual) });
                var conteudoLock = File.ReadAllBytes(arquivoLock);
                new MonitoraPasta();

                var retorno = Fixture.ProcessarNoMonitor(empresa, "<altConfUniNFe><DiasLimpeza>8</DiasLimpeza></altConfUniNFe>", arquivo =>
                {
                    Assert.False(SpinWait.SpinUntil(() => !File.Exists(arquivo), TimeSpan.FromSeconds(3)));
                    Assert.False(File.Exists(Path.Combine(empresa.PastaXmlEnvio, "Temp", Path.GetFileName(arquivo))));
                    Assert.Equal(conteudoLock, File.ReadAllBytes(arquivoLock));
                    File.Delete(arquivoLock);
                });

                Assert.Equal("1", (string)retorno.Element("cStat"));
                Assert.False(Empresas.Configuracoes[0].ConfiguracaoAusente);
                Assert.True(File.Exists(arquivoLock));
            }
        }

        [Fact]
        public void RecargaDaTelaIgnoraPastasDaEmpresaSuspensaAoSalvarOutraEmpresa()
        {
            using (var contexto = new Contexto())
            {
                var empresa = contexto.Empresa;
                var outra = contexto.CriarEmpresa("00000000000200");
                File.Delete(empresa.NomeArquivoConfig);
                var falha = new Fixture().ProcessarXml(contexto, false, "<altConfUniNFe><DiasLimpeza>8</DiasLimpeza>");
                Assert.Equal("2", (string)falha.Element("cStat"));
                Assert.True(empresa.ConfiguracaoAusente);

                var autorizados = Path.Combine(empresa.PastaXmlEnviado, "Autorizados");
                Directory.Delete(autorizados);
                File.WriteAllText(autorizados, "arquivo no lugar da pasta da empresa suspensa");
                var arquivoLock = Empresas.GetLockFile(empresa.PastaBase);
                File.WriteAllText(arquivoLock, "Estação: OUTRA-ESTACAO-TESTE");
                var conteudoLock = File.ReadAllBytes(arquivoLock);

                var rascunho = outra.CapturarConfiguracaoAACBS();
                rascunho.CertificadoArquivo = empresa.CertificadoArquivo;
                rascunho.CertificadoSenha = empresa.CertificadoSenha;
                rascunho.DiasLimpeza = 8;
                rascunho.SalvarConfiguracao(true, true, outra);
                new ConfiguracaoApp().GravarArqEmpresas();
                Empresas.CarregaConfiguracao();

                Assert.Same(empresa, Empresas.Configuracoes[0]);
                Assert.True(empresa.ConfiguracaoAusente);
                Assert.Equal(outra.CNPJ, Empresas.Configuracoes[1].CNPJ);
                Assert.Equal(8, Empresas.Configuracoes[1].DiasLimpeza);
                Assert.True(File.Exists(autorizados));
                Assert.Equal(conteudoLock, File.ReadAllBytes(arquivoLock));
            }
        }

        [Fact]
        public void RecargaDaTelaMantemSuspensaEmpresaCujoReparoNaoObteveLock()
        {
            using (var contexto = new Contexto())
            using (var donoLock = Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "cmd.exe"), "/d /q")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true,
                RedirectStandardOutput = true
            }))
            {
                try
                {
                    var empresa = contexto.Empresa;
                    var outra = contexto.CriarEmpresa("00000000000200");
                    File.Delete(empresa.NomeArquivoConfig);
                    var fixture = new Fixture();
                    var falha = fixture.ProcessarXml(contexto, false, "<altConfUniNFe><DiasLimpeza>8</DiasLimpeza>");
                    Assert.Equal("2", (string)falha.Element("cStat"));
                    Assert.True(empresa.ConfiguracaoAusente);

                    var arquivoLock = Empresas.GetLockFile(empresa.PastaBase);
                    File.WriteAllLines(arquivoLock, new[]
                    {
                        "Estação: " + Environment.MachineName,
                        "Processo: " + donoLock.ProcessName,
                        "ProcessoId: " + donoLock.Id
                    });
                    var lockOriginal = File.ReadAllBytes(arquivoLock);

                    var retorno = fixture.Processar(contexto, true, new XElement("DiasLimpeza", 8));

                    Assert.Equal("2", (string)retorno.Element("cStat"));
                    Assert.Contains("Já existe uma instância", (string)retorno.Element("xMotivo"));
                    Assert.True(empresa.ConfiguracaoAusente);
                    Assert.Equal("8", (string)XElement.Load(empresa.NomeArquivoConfig).Element("DiasLimpeza"));
                    Assert.Equal(lockOriginal, File.ReadAllBytes(arquivoLock));

                    var rascunho = outra.CapturarConfiguracaoAACBS();
                    rascunho.CertificadoArquivo = empresa.CertificadoArquivo;
                    rascunho.CertificadoSenha = empresa.CertificadoSenha;
                    rascunho.DiasLimpeza = 12;
                    rascunho.SalvarConfiguracao(true, true, outra);
                    new ConfiguracaoApp().GravarArqEmpresas();
                    Empresas.CarregaConfiguracao();

                    var suspensaNaRecarga = Empresas.Configuracoes[0].ConfiguracaoAusente;
                    Assert.Equal(outra.CNPJ, Empresas.Configuracoes[1].CNPJ);
                    Assert.Equal(12, Empresas.Configuracoes[1].DiasLimpeza);
                    Assert.True(Empresas.ClearLockFiles(false));
                    Assert.False(donoLock.HasExited);
                    Assert.True(suspensaNaRecarga);
                    Assert.Equal(lockOriginal, File.ReadAllBytes(arquivoLock));
                }
                finally
                {
                    donoLock.StandardInput.Close();
                    Assert.True(donoLock.WaitForExit(5000));
                }
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void RecargaDaTelaReativaEmpresaComConfiguracaoValidaAoConfirmarOuAdquirirLock(bool temLockProprio)
        {
            using (var contexto = new Contexto())
            {
                var empresa = contexto.Empresa;
                var configuracao = File.ReadAllBytes(empresa.NomeArquivoConfig);
                var arquivoLock = Empresas.GetLockFile(empresa.PastaBase);
                byte[] lockProprio = null;
                if (temLockProprio)
                {
                    Empresas.RestabelecerLockDaEmpresa(empresa);
                    lockProprio = File.ReadAllBytes(arquivoLock);
                }

                File.Delete(empresa.NomeArquivoConfig);
                var falha = new Fixture().ProcessarXml(contexto, false, "<altConfUniNFe><DiasLimpeza>8</DiasLimpeza>");
                Assert.Equal("2", (string)falha.Element("cStat"));
                Assert.True(empresa.ConfiguracaoAusente);
                File.WriteAllBytes(empresa.NomeArquivoConfig, configuracao);

                Empresas.CarregaConfiguracao();

                var reativada = Assert.Single(Empresas.Configuracoes);
                Assert.Equal(empresa.CNPJ, reativada.CNPJ);
                Assert.False(reativada.ConfiguracaoAusente);
                Assert.NotNull(reativada.X509Certificado);
                Assert.True(File.Exists(arquivoLock));
                if (temLockProprio)
                {
                    Assert.Equal(lockProprio, File.ReadAllBytes(arquivoLock));
                }
                else
                {
                    Assert.Contains("ProcessoId: " + Process.GetCurrentProcess().Id + Environment.NewLine, File.ReadAllText(arquivoLock));
                }
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void RecargaDaTelaSincronizaApenasMonitorDaEmpresaReativadaEmOutraPasta(bool salvarEmpresaSuspensa)
        {
            using (var contexto = new Contexto())
            using (var monitor = new MonitorConfiguracao())
            {
                var empresa = contexto.Empresa;
                var outra = contexto.CriarEmpresa("00000000000200");
                var configuracao = XElement.Load(empresa.NomeArquivoConfig);
                var envioAnterior = empresa.PastaXmlEnvio;
                var novoEnvio = Path.Combine(contexto.PastaTemporaria, "pasta-restaurada", "envio");
                var lockAnterior = Empresas.GetLockFile(empresa.PastaBase);
                Empresas.RestabelecerLockDaEmpresa(outra);
                var lockOutra = Empresas.GetLockFile(outra.PastaBase);
                var conteudoLockOutra = File.ReadAllBytes(lockOutra);

                File.Delete(empresa.NomeArquivoConfig);
                var falha = new Fixture().ProcessarXml(contexto, false, "<altConfUniNFe><DiasLimpeza>8</DiasLimpeza>");
                Assert.Equal("2", (string)falha.Element("cStat"));
                Assert.True(empresa.ConfiguracaoAusente);
                File.WriteAllText(lockAnterior, "Estação: OUTRA-ESTACAO-TESTE");
                var conteudoLockAnterior = File.ReadAllBytes(lockAnterior);
                new MonitoraPasta();
                var monitorAnterior = MonitoraPasta.fsw[0];
                var monitorOutra = MonitoraPasta.fsw[1];
                var monitorGeral = MonitoraPasta.fsw[2];

                var extensao = Propriedade.Extensao(Propriedade.TipoEnvio.AltCon);
                var nomePedidoAnterior = "instancia-alheia" + extensao.EnvioXML;
                var entradaAnterior = Path.Combine(envioAnterior, nomePedidoAnterior);
                var xmlAnterior = "<altConfUniNFe><DiasLimpeza>15</DiasLimpeza></altConfUniNFe>";
                File.WriteAllText(entradaAnterior, xmlAnterior);
                var editada = salvarEmpresaSuspensa ? empresa : outra;
                var rascunho = editada.CapturarConfiguracaoAACBS();
                if (salvarEmpresaSuspensa)
                {
                    Directory.CreateDirectory(novoEnvio);
                    rascunho.PastaXmlEnvio = novoEnvio;
                }
                else
                {
                    configuracao.SetElementValue("PastaXmlEnvio", novoEnvio);
                    configuracao.Save(empresa.NomeArquivoConfig);
                }

                var diasLimpezaOutra = outra.DiasLimpeza;
                rascunho.CertificadoArquivo = empresa.CertificadoArquivo;
                rascunho.CertificadoSenha = empresa.CertificadoSenha;
                rascunho.DiasLimpeza = 12;
                ThreadService.RecarregarConfiguracaoDaTela(() =>
                {
                    rascunho.SalvarConfiguracao(true, true, editada);
                    new ConfiguracaoApp().GravarArqEmpresas();
                });

                var reativada = Empresas.Configuracoes[0];
                Assert.Equal(empresa.CNPJ, reativada.CNPJ);
                Assert.False(reativada.ConfiguracaoAusente);
                Assert.Equal(novoEnvio, reativada.PastaXmlEnvio);
                Assert.Equal(salvarEmpresaSuspensa ? diasLimpezaOutra : 12, Empresas.Configuracoes[1].DiasLimpeza);
                Assert.True(monitorAnterior.StopWatch);
                Assert.NotSame(monitorAnterior, MonitoraPasta.fsw[0]);
                Assert.Same(monitorOutra, MonitoraPasta.fsw[1]);
                Assert.Same(monitorGeral, MonitoraPasta.fsw[2]);

                var retorno = Fixture.ProcessarNoMonitor(reativada, "<altConfUniNFe><DiasLimpeza>8</DiasLimpeza>");

                Assert.Equal("2", (string)retorno.Element("cStat"));
                Assert.Equal(xmlAnterior, File.ReadAllText(entradaAnterior));
                Assert.False(File.Exists(Path.Combine(envioAnterior, "Temp", nomePedidoAnterior)));
                Assert.False(File.Exists(Path.Combine(reativada.PastaXmlRetorno, "instancia-alheia" + extensao.RetornoXML)));
                Assert.True(File.Exists(Empresas.GetLockFile(reativada.PastaBase)));
                Assert.Equal(conteudoLockAnterior, File.ReadAllBytes(lockAnterior));
                Assert.Equal(conteudoLockOutra, File.ReadAllBytes(lockOutra));
                Assert.Same(monitorOutra, MonitoraPasta.fsw[1]);
                Assert.Same(monitorGeral, MonitoraPasta.fsw[2]);
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ReativacaoPelaGeralTrocaSoMonitorDaEmpresaEPreservaPedidoDaPastaAntiga(bool recarregarPelaTela)
        {
            using (var contexto = new Contexto())
            using (var monitor = new MonitorConfiguracao())
            using (var retornoPublicado = new ManualResetEventSlim())
            using (var podeLiberarPedido = new ManualResetEventSlim())
            {
                var empresa = contexto.Empresa;
                var outra = contexto.CriarEmpresa("00000000000200");
                var envioAnterior = empresa.PastaXmlEnvio;
                var novoEnvio = Path.Combine(contexto.PastaTemporaria, "pasta-erp", "envio");
                var lockAnterior = Empresas.GetLockFile(empresa.PastaBase);
                Empresas.RestabelecerLockDaEmpresa(outra);
                var lockOutra = Empresas.GetLockFile(outra.PastaBase);
                File.AppendAllText(lockOutra, "Marcador do lock da outra empresa");
                var lockOutraAntes = File.ReadAllBytes(lockOutra);

                File.Delete(empresa.NomeArquivoConfig);
                var falha = new Fixture().ProcessarXml(contexto, false, "<altConfUniNFe><DiasLimpeza>8</DiasLimpeza>");
                Assert.Equal("2", (string)falha.Element("cStat"));
                Assert.True(empresa.ConfiguracaoAusente);
                File.WriteAllText(lockAnterior, "Estação: OUTRA-ESTACAO-TESTE");
                var lockAnteriorAntes = File.ReadAllBytes(lockAnterior);
                new MonitoraPasta();
                var monitorAnterior = MonitoraPasta.fsw[0];
                var monitorOutra = MonitoraPasta.fsw[1];
                var monitorGeral = MonitoraPasta.fsw[2];

                var extensao = Propriedade.Extensao(Propriedade.TipoEnvio.AltCon);
                var nomePedido = "monitor" + extensao.EnvioXML;
                var pedidoAlheio = "instancia-alheia" + extensao.EnvioXML;
                var arquivoAlheio = Path.Combine(envioAnterior, pedidoAlheio);
                var xmlAlheio = "<altConfUniNFe><DiasLimpeza>15</DiasLimpeza></altConfUniNFe>";
                var xmlReativacao = new XElement("altConfUniNFe",
                    new XElement("DadosEmpresa", new XAttribute("CNPJ", empresa.CNPJ),
                        new XAttribute("Servico", (int)empresa.Servico), new XElement("Nome", empresa.Nome)),
                    new XElement("PastaXmlEnvio", novoEnvio));

                ThreadItem.ThreadEndedHandler aoFinalizar = item =>
                {
                    if (item.FileInfo.Name == nomePedido)
                    {
                        retornoPublicado.Set();
                        podeLiberarPedido.Wait(TimeSpan.FromSeconds(10));
                    }
                };
                var cicloDeVida = typeof(ThreadService).GetField("CicloDeVida", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
                var cicloReservado = false;
                ThreadItem.OnEnded += aoFinalizar;
                try
                {
                    if (recarregarPelaTela)
                    {
                        Monitor.Enter(cicloDeVida, ref cicloReservado);
                    }

                    var retorno = Fixture.ProcessarNoMonitor(empresa, xmlReativacao.ToString(), arquivo =>
                    {
                        try
                        {
                            if (cicloReservado)
                            {
                                var caminhoRetorno = Path.Combine(Propriedade.PastaGeralRetorno, "monitor" + extensao.RetornoXML);
                                Assert.True(new Fixture().AguardarArquivo(caminhoRetorno, TimeSpan.FromSeconds(5)));
                                ThreadService.RecarregarConfiguracaoDaTela();
                                Assert.NotSame(empresa, Empresas.Configuracoes[0]);
                                Monitor.Exit(cicloDeVida);
                                cicloReservado = false;
                            }

                            Assert.True(retornoPublicado.Wait(TimeSpan.FromSeconds(5)));
                            File.WriteAllText(arquivoAlheio, xmlAlheio);
                            Assert.False(SpinWait.SpinUntil(() => !File.Exists(arquivoAlheio), TimeSpan.FromSeconds(3)));
                        }
                        finally
                        {
                            podeLiberarPedido.Set();
                        }
                    }, pastaGeral: true);

                    Assert.Equal("1", (string)retorno.Element("cStat"));
                }
                finally
                {
                    if (cicloReservado)
                    {
                        Monitor.Exit(cicloDeVida);
                    }

                    podeLiberarPedido.Set();
                    ThreadItem.OnEnded -= aoFinalizar;
                }

                var reativada = Empresas.Configuracoes[0];
                if (!recarregarPelaTela)
                {
                    Assert.Same(empresa, reativada);
                    Assert.Same(outra, Empresas.Configuracoes[1]);
                }

                Assert.Equal(empresa.CNPJ, reativada.CNPJ);
                Assert.False(reativada.ConfiguracaoAusente);
                Assert.Equal(novoEnvio, reativada.PastaXmlEnvio);
                Assert.True(monitorAnterior.StopWatch);
                Assert.NotSame(monitorAnterior, MonitoraPasta.fsw[0]);
                Assert.Equal(outra.CNPJ, Empresas.Configuracoes[1].CNPJ);
                Assert.Same(monitorOutra, MonitoraPasta.fsw[1]);
                Assert.Same(monitorGeral, MonitoraPasta.fsw[2]);
                Assert.Equal(lockOutraAntes, File.ReadAllBytes(lockOutra));
                Assert.Equal(lockAnteriorAntes, File.ReadAllBytes(lockAnterior));
                Assert.True(File.Exists(Empresas.GetLockFile(reativada.PastaBase)));
                Assert.Equal(xmlAlheio, File.ReadAllText(arquivoAlheio));
                Assert.False(File.Exists(Path.Combine(envioAnterior, "Temp", pedidoAlheio)));

                var novoRetorno = Fixture.ProcessarNoMonitor(reativada, "<altConfUniNFe><DiasLimpeza>8</DiasLimpeza>");
                Assert.Equal("2", (string)novoRetorno.Element("cStat"));
                Assert.Same(monitorOutra, MonitoraPasta.fsw[1]);
                Assert.Same(monitorGeral, MonitoraPasta.fsw[2]);
            }
        }

        [Fact]
        public void ConflitoDePastasSoBloqueiaQuandoEnvolveEmpresaAlterada()
        {
            using (var contexto = new Contexto())
            {
                var outra = contexto.CriarEmpresa("00000000000200");
                var terceira = contexto.CriarEmpresa("00000000000300");
                terceira.PastaXmlEnvio = outra.PastaXmlEnvio + "\\";
                terceira.SalvarConfiguracao(false, false);
                var pastaConflitante = terceira.PastaXmlEnvio;
                var fixture = new Fixture();
                var checarInternet = !ConfiguracaoApp.ChecarConexaoInternet;

                var sucesso = fixture.Processar(contexto, true,
                    new XElement("DiasLimpeza", 8),
                    new XElement("ChecarConexaoInternet", checarInternet));

                Assert.True((string)sucesso.Element("cStat") == "1", (string)sucesso.Element("xMotivo"));
                Assert.Equal(8, contexto.Empresa.DiasLimpeza);
                Assert.Equal(checarInternet, ConfiguracaoApp.ChecarConexaoInternet);
                var configuracaoGeral = XElement.Load(Path.Combine(Propriedade.PastaExecutavel, Propriedade.NomeArqConfig));
                Assert.Equal(checarInternet, bool.Parse((string)configuracaoGeral.Element("ChecarConexaoInternet")));
                Assert.Equal(pastaConflitante, terceira.PastaXmlEnvio);

                var arquivoDaEmpresa = File.ReadAllBytes(contexto.Empresa.NomeArquivoConfig);
                var erro = fixture.Processar(contexto, true,
                    new XElement("PastaXmlErro", outra.PastaXmlEnvio));

                Assert.Equal("2", (string)erro.Element("cStat"));
                var motivo = (string)erro.Element("xMotivo");
                Assert.Contains("pastas idênticas", motivo);
                Assert.Contains(outra.PastaXmlEnvio, motivo);
                Assert.Equal(arquivoDaEmpresa, File.ReadAllBytes(contexto.Empresa.NomeArquivoConfig));
                Assert.Same(contexto.Empresa, Empresas.Configuracoes[0]);
                Assert.Same(outra, Empresas.Configuracoes[1]);
                Assert.Same(terceira, Empresas.Configuracoes[2]);
            }
        }

        [Fact]
        public void ProxyGeralIncompletoContinuaRejeitandoPedidoComOsMesmosValores()
        {
            using (var contexto = new Contexto())
            {
                ConfiguracaoApp.Proxy = true;
                ConfiguracaoApp.ProxyPorta = 0;
                var configAnterior = File.ReadAllBytes(contexto.Empresa.NomeArquivoConfig);

                var retorno = new Fixture().Processar(contexto, false,
                    new XElement("Proxy", true), new XElement("DiasLimpeza", 8));

                Assert.Equal("2", (string)retorno.Element("cStat"));
                Assert.Contains(NFeStrConstants.proxyError, (string)retorno.Element("xMotivo"));
                Assert.Equal(configAnterior, File.ReadAllBytes(contexto.Empresa.NomeArquivoConfig));
            }
        }

        [Fact]
        public void PedidoSemAlteracoesGeraisGravaIndiceEConfiguracaoGeralNoSucesso()
        {
            using (var contexto = new Contexto())
            {
                File.Delete(Propriedade.NomeArqEmpresas);
                var configGeral = Path.Combine(Propriedade.PastaExecutavel, Propriedade.NomeArqConfig);

                var retorno = new Fixture().Processar(contexto, false, new XElement("DiasLimpeza", 8));

                Assert.Equal("1", (string)retorno.Element("cStat"));
                var registro = Assert.Single(XElement.Load(Propriedade.NomeArqEmpresas).Elements("Registro"));
                Assert.Equal(contexto.Empresa.CNPJ, (string)registro.Attribute("CNPJ"));
                Assert.Equal(ConfiguracaoApp.ChecarConexaoInternet,
                    bool.Parse((string)XElement.Load(configGeral).Element("ChecarConexaoInternet")));
            }
        }

        [Theory]
        [InlineData("CNPJ", "00000000000400")]
        [InlineData("Nome", "NOVO NOME TESTE")]
        public void FalhaAoGravarIndiceRecuperaIdentificacaoEPreservaPastaDoRetorno(string campo, string valor)
        {
            using (var contexto = new Contexto())
            {
                var outra = contexto.CriarEmpresaComPfxIlegivel();
                var empresa = contexto.Empresa;
                var cnpj = empresa.CNPJ;
                var nome = empresa.Nome;
                var pastaAnterior = empresa.PastaXmlRetorno;
                var novaPasta = Path.Combine(contexto.PastaTemporaria, "novo-retorno");
                var indiceAnterior = File.ReadAllBytes(Propriedade.NomeArqEmpresas);
                using (File.Open(Propriedade.NomeArqEmpresas, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    var retorno = new Fixture().Processar(contexto, false, novaPasta,
                        new XElement(campo, valor), new XElement("PastaXmlRetorno", novaPasta));

                    Assert.Equal("2", (string)retorno.Element("cStat"));
                }

                Assert.Equal(indiceAnterior, File.ReadAllBytes(Propriedade.NomeArqEmpresas));
                Assert.Same(empresa, Empresas.Configuracoes[0]);
                Assert.Equal(cnpj, empresa.CNPJ);
                Assert.Equal(nome, empresa.Nome);
                Assert.Equal(campo == "CNPJ" ? pastaAnterior : novaPasta, empresa.PastaXmlRetorno);
                Assert.Empty(Directory.GetFiles(pastaAnterior));
                Assert.Same(outra, Empresas.Configuracoes[1]);
                Assert.Empty(Directory.GetFiles(outra.PastaXmlRetorno));
            }
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void VerificacaoAacbsConsideraApenasPastasValidasEAplicaveisDaOutraEmpresa(bool caminhoInvalido)
        {
            using (var contexto = new Contexto())
            {
                var outra = contexto.CriarEmpresa("00000000000200");
                var pastaNova = Path.Combine(contexto.PastaTemporaria, "aacbs", "envio");
                contexto.Empresa.AACBSHabilitado = true;
                if (caminhoInvalido)
                {
                    outra.PastaValidar += "\\legado|invalido";
                }
                else
                {
                    outra.PastaXmlEmLote = pastaNova;
                }

                var fixture = new Fixture();
                var retorno = fixture.Processar(contexto, false, new XElement("PastaXmlEnvio", pastaNova));

                Assert.True((string)retorno.Element("cStat") == "1", (string)retorno.Element("xMotivo"));
                Assert.Equal(pastaNova, contexto.Empresa.PastaXmlEnvio);
                Assert.Equal(caminhoInvalido ? string.Empty : pastaNova, outra.PastaXmlEmLote);
                if (caminhoInvalido)
                {
                    Assert.EndsWith("legado|invalido", outra.PastaValidar);
                }

                outra.PastaValidar = Path.Combine(outra.PastaEmpresa, "validacao");
                var pastaReservada = Path.Combine(outra.PastaValidar, "Temp");
                var conflito = fixture.Processar(contexto, false, new XElement("PastaXmlEnvio", pastaReservada));

                Assert.Equal("2", (string)conflito.Element("cStat"));
                Assert.Contains("A pasta de envio do AACBS ou seu Temp coincide", (string)conflito.Element("xMotivo"));
                Assert.Equal(pastaNova, contexto.Empresa.PastaXmlEnvio);
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task GravacaoDaTelaPrevaleceDurantePedidoDoErp(bool informaOpcoesGerais)
        {
            using (var contexto = new Contexto())
            {
                ConfiguracaoApp.ChecarConexaoInternet = informaOpcoesGerais;
                var empresa = contexto.Empresa;
                var pastaErro = Path.Combine(contexto.PastaTemporaria, "novo-erro");
                var arquivoGeral = Path.Combine(Propriedade.PastaExecutavel, Propriedade.NomeArqConfig);
                var log = Path.Combine(Propriedade.PastaLog, $"uninfe_{empresa.CNPJ}_{empresa.Servico}_{DateTime.Now:yyyy-MMM-dd}.log");
                var campos = new List<XElement> { new XElement("PastaXmlErro", pastaErro) };
                if (informaOpcoesGerais)
                {
                    ConfiguracaoApp.ProxyServidor = "proxy.exemplo.invalid";
                    ConfiguracaoApp.ProxyPorta = 8080;
                    ConfiguracaoApp.ProxyUsuario = "usuario-teste";
                    ConfiguracaoApp.ProxySenha = "senha-teste";
                    campos.Add(new XElement("ChecarConexaoInternet", false));
                    campos.Add(new XElement("Proxy", true));
                }

                Task<XElement> pedido = null;
                XElement retorno = null;

                try
                {
                    // A verificação de locks escreve neste log depois de preparar as pastas do pedido.
                    using (File.Open(log, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
                    {
                        pedido = Task.Run(() => new Fixture().Processar(contexto, false, campos.ToArray()));
                        Assert.True(SpinWait.SpinUntil(() => Directory.Exists(pastaErro) || pedido.IsCompleted, TimeSpan.FromSeconds(5)));
                        Assert.True(Directory.Exists(pastaErro));
                        Assert.False(pedido.IsCompleted);

                        ConfiguracaoApp.ChecarConexaoInternet = true;
                        ConfiguracaoApp.Proxy = false;
                        ConfiguracaoApp.ProxyPorta = 0;
                        ConfiguracaoApp.ProxyServidor = string.Empty;
                        ConfiguracaoApp.ProxyUsuario = string.Empty;
                        ConfiguracaoApp.ProxySenha = string.Empty;
                        new ConfiguracaoApp().GravarConfigGeral();
                        Assert.True(bool.Parse((string)XElement.Load(arquivoGeral).Element("ChecarConexaoInternet")));
                    }
                }
                finally
                {
                    if (pedido != null)
                    {
                        retorno = await pedido;
                    }
                }

                Assert.Equal("1", (string)retorno.Element("cStat"));
                Assert.Equal(pastaErro, empresa.PastaXmlErro);
                Assert.True(ConfiguracaoApp.ChecarConexaoInternet);
                Assert.False(ConfiguracaoApp.Proxy);
                var geral = XElement.Load(arquivoGeral);
                Assert.True(bool.Parse((string)geral.Element("ChecarConexaoInternet")));
                Assert.False(bool.Parse((string)geral.Element("Proxy")));
                Assert.Equal(0, (int)geral.Element("ProxyPorta"));
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void FalhaDoXmlDeRetornoGravaErrNaPastaUsadaPeloPedido(bool pastaGeral)
        {
            using (var contexto = new Contexto())
            {
                var empresa = contexto.Empresa;
                var cnpj = empresa.CNPJ;
                var pastaAnterior = empresa.PastaXmlRetorno;
                var novaPasta = Path.Combine(contexto.PastaTemporaria, "novo-retorno");
                var arquivoXml = Fixture.CaminhoRetorno(pastaGeral ? Propriedade.PastaGeralRetorno : novaPasta);
                var arquivoErr = Path.ChangeExtension(arquivoXml, ".err");
                Directory.CreateDirectory(arquivoXml);

                using (File.Open(Propriedade.NomeArqEmpresas, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    new Fixture().Executar(contexto, pastaGeral, new XElement("CNPJ", "00000000000400"),
                        new XElement("PastaXmlRetorno", novaPasta));
                }

                Assert.True(File.Exists(arquivoErr), arquivoErr);
                Assert.Contains("Ocorreu uma falha ao tentar alterar a configuracao", File.ReadAllText(arquivoErr));
                Assert.Empty(Directory.GetFiles(pastaAnterior));
                Assert.Equal(cnpj, empresa.CNPJ);
                Assert.Equal(pastaAnterior, empresa.PastaXmlRetorno);
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void FalhaAoGravarIndiceRestabeleceLockDaPastaPersistidaDaEmpresa(bool viaMonitor)
        {
            using (var contexto = new Contexto())
            using (var monitor = viaMonitor ? new MonitorConfiguracao() : null)
            {
                var outra = contexto.CriarEmpresaComPfxIlegivel();
                var arquivoOutra = Empresas.GetLockFile(outra.PastaBase);
                Empresas.CreateLockFile();
                File.WriteAllText(arquivoOutra, "Estação: OUTRA-ESTACAO");
                var lockOutra = File.ReadAllBytes(arquivoOutra);
                var novaBase = Path.Combine(contexto.PastaTemporaria, "nova-base");
                var novoEnvio = Path.Combine(novaBase, "envio");
                if (viaMonitor)
                {
                    new MonitoraPasta();
                }

                var monitorAlvo = viaMonitor ? MonitoraPasta.fsw[0] : null;
                var monitorOutra = viaMonitor ? MonitoraPasta.fsw[1] : null;
                var pastaEnvio = new XElement("PastaXmlEnvio", novoEnvio);

                using (File.Open(Propriedade.NomeArqEmpresas, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    var retorno = viaMonitor
                        ? Fixture.ProcessarNoMonitor(contexto.Empresa, new XElement("altConfUniNFe", pastaEnvio).ToString())
                        : new Fixture().Processar(contexto, false, pastaEnvio);
                    Assert.Equal("2", (string)retorno.Element("cStat"));
                }

                Assert.Equal(novoEnvio, contexto.Empresa.PastaXmlEnvio);
                if (viaMonitor)
                {
                    Assert.True(monitorAlvo.StopWatch);
                    Assert.NotSame(monitorAlvo, MonitoraPasta.fsw[0]);
                    Assert.Same(monitorOutra, MonitoraPasta.fsw[1]);
                    Assert.Same(outra, Empresas.Configuracoes[1]);
                }

                var lockNovo = File.ReadAllText(Empresas.GetLockFile(novaBase));
                Assert.Contains("Estação: " + Environment.MachineName, lockNovo);
                using (var processo = Process.GetCurrentProcess())
                {
                    Assert.Contains("ProcessoId: " + processo.Id + Environment.NewLine, lockNovo);
                }
                Assert.Equal(lockOutra, File.ReadAllBytes(arquivoOutra));
                Assert.Empty(Directory.GetFiles(outra.PastaXmlRetorno));
            }
        }

        private sealed class Contexto : TaskTestContextBase
        {
            private const string SenhaPfx = "senha-teste";
            private static readonly PropertyInfo PastaGeral = typeof(Propriedade)
                .GetProperty("_pastaGeral", BindingFlags.Static | BindingFlags.NonPublic);

            private readonly string pastaGeralAnterior;
            private readonly bool checarInternetAnterior = ConfiguracaoApp.ChecarConexaoInternet;
            private readonly bool proxyAnterior = ConfiguracaoApp.Proxy;
            private readonly int portaProxyAnterior = ConfiguracaoApp.ProxyPorta;
            private readonly string servidorProxyAnterior = ConfiguracaoApp.ProxyServidor;
            private readonly string usuarioProxyAnterior = ConfiguracaoApp.ProxyUsuario;
            private readonly string senhaProxyAnterior = ConfiguracaoApp.ProxySenha;
            private readonly string senhaConfigAnterior = ConfiguracaoApp.SenhaConfig;
            private readonly bool existeErroDiretorioAnterior = Empresas.ExisteErroDiretorio;
            private readonly string erroCaminhoDiretorioAnterior = Empresas.ErroCaminhoDiretorio;

            internal Contexto() : base("uninfe" + Propriedade.Extensao(Propriedade.TipoEnvio.AltCon).EnvioXML, "<altConfUniNFe/>")
            {
                pastaGeralAnterior = (string)PastaGeral.GetValue(null);
                PastaGeral.SetValue(null, Path.Combine(PastaTemporaria, "Geral"));
                Propriedade.PastaExecutavel = PastaTemporaria;
                ConfiguracaoApp.Proxy = false;
                DefinirConfiguracoesEmpresas(new List<Empresa>());
                Directory.CreateDirectory(Propriedade.PastaLog);
                Directory.CreateDirectory(Propriedade.PastaGeralTemporaria);
                Directory.CreateDirectory(Propriedade.PastaGeralRetorno);

                Empresa = CriarEmpresa("00000000000100");
                Empresa.UsaCertificado = true;
                Empresa.CertificadoArquivo = GravarPfx("atual", out var thumbprint);
                Empresa.CertificadoSenha = SenhaPfx;
                Empresa.CertificadoDigitalThumbPrint = thumbprint;
                Empresa.X509Certificado = Empresa.BuscaConfiguracaoCertificado();
                Empresa.SalvarConfiguracao(false, false);
            }

            internal Empresa Empresa { get; }

            internal Empresa CriarEmpresa(string cnpj)
            {
                var pasta = Path.Combine(PastaTemporaria, cnpj, "nfse");
                var empresa = new Empresa
                {
                    CNPJ = cnpj,
                    Nome = "EMPRESA TESTE " + cnpj,
                    Servico = TipoAplicativo.Nfse,
                    AmbienteCodigo = 1,
                    CertificadoInstalado = false,
                    PastaXmlEnvio = Path.Combine(pasta, "envio"),
                    PastaXmlRetorno = Path.Combine(pasta, "retorno"),
                    PastaXmlErro = Path.Combine(pasta, "erro"),
                    PastaValidar = Path.Combine(pasta, "validar"),
                    PastaXmlEnviado = Path.Combine(pasta, "enviados"),
                    CriaPastasAutomaticamente = true
                };
                empresa.SalvarConfiguracao(false, false);
                new ConfiguracaoApp().GravarArqEmpresas();
                return empresa;
            }

            internal Empresa CriarEmpresaComPfxIlegivel()
            {
                var empresa = CriarEmpresa("00000000000200");
                empresa.UsaCertificado = true;
                empresa.CertificadoArquivo = Empresa.CertificadoArquivo;
                empresa.CertificadoSenha = "senha-incorreta";
                empresa.SalvarConfiguracao(false, false);
                return empresa;
            }

            internal string GravarPfx(string nome, out string thumbprint)
            {
                using (var rsa = RSA.Create(2048))
                {
                    var requisicao = new CertificateRequest("CN=UniNFe Teste " + nome, rsa,
                        HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                    var agora = DateTimeOffset.UtcNow;
                    using (var certificado = requisicao.CreateSelfSigned(agora.AddDays(-1), agora.AddDays(7)))
                    {
                        var arquivo = Path.Combine(PastaTemporaria, nome + ".pfx");
                        File.WriteAllBytes(arquivo, certificado.Export(X509ContentType.Pfx, SenhaPfx));
                        thumbprint = certificado.Thumbprint;
                        return arquivo;
                    }
                }
            }

            public new void Dispose()
            {
                PastaGeral.SetValue(null, pastaGeralAnterior);
                ConfiguracaoApp.ChecarConexaoInternet = checarInternetAnterior;
                ConfiguracaoApp.Proxy = proxyAnterior;
                ConfiguracaoApp.ProxyPorta = portaProxyAnterior;
                ConfiguracaoApp.ProxyServidor = servidorProxyAnterior;
                ConfiguracaoApp.ProxyUsuario = usuarioProxyAnterior;
                ConfiguracaoApp.ProxySenha = senhaProxyAnterior;
                ConfiguracaoApp.SenhaConfig = senhaConfigAnterior;
                Empresas.ExisteErroDiretorio = existeErroDiretorioAnterior;
                Empresas.ErroCaminhoDiretorio = erroCaminhoDiretorioAnterior;
                Empresa.X509Certificado?.Dispose();
                base.Dispose();
            }
        }

        private sealed class MonitorConfiguracao : IDisposable
        {
            private static readonly FieldInfo PreparandoAtualizacao = typeof(ThreadService)
                .GetField("preparandoAtualizacao", BindingFlags.Static | BindingFlags.NonPublic);

            private readonly bool preparandoAnterior = (bool)PreparandoAtualizacao.GetValue(null);
            private readonly bool encerramentoAnterior = ControleEncerramento.Solicitado;
            private readonly bool encerrarAppAnterior = Propriedade.EncerrarApp;
            private readonly List<NFe.Threadings.FileSystemWatcher> monitoresAnteriores = MonitoraPasta.fsw;
            private readonly List<Thread> threadsAnteriores = ThreadService.Threads;
            private readonly ThreadControlEvents eventos;

            internal MonitorConfiguracao()
            {
                PreparandoAtualizacao.SetValue(null, false);
                ControleEncerramento.Reiniciar();
                Propriedade.EncerrarApp = false;
                MonitoraPasta.fsw = new List<NFe.Threadings.FileSystemWatcher>();
                ThreadService.Threads = new List<Thread>();
                eventos = new ThreadControlEvents();
            }

            public void Dispose()
            {
                ThreadService.PararParaAtualizacao();
                eventos.Dispose();
                MonitoraPasta.fsw = monitoresAnteriores;
                ThreadService.Threads = threadsAnteriores;
                PreparandoAtualizacao.SetValue(null, preparandoAnterior);
                Propriedade.EncerrarApp = encerrarAppAnterior;
                if (!encerramentoAnterior)
                {
                    ControleEncerramento.Reiniciar();
                }
            }
        }

        private sealed class Fixture : TaskTestFixtureBase
        {
            internal static string CaminhoRetorno(string pasta) =>
                Path.Combine(pasta, "uninfe" + Propriedade.Extensao(Propriedade.TipoEnvio.AltCon).RetornoXML);

            internal XElement Processar(Contexto contexto, bool pastaGeral, params XElement[] campos) =>
                Processar(contexto, pastaGeral,
                    pastaGeral ? Propriedade.PastaGeralRetorno : contexto.Empresa.PastaXmlRetorno, campos);

            internal XElement Processar(Contexto contexto, bool pastaGeral, string pastaRetorno, params XElement[] campos)
            {
                var arquivoRetorno = CaminhoRetorno(pastaRetorno);
                if (File.Exists(arquivoRetorno))
                {
                    File.Delete(arquivoRetorno);
                }

                Executar(contexto, pastaGeral, campos);

                return LerRetorno(arquivoRetorno);
            }

            internal XElement ProcessarXml(Contexto contexto, bool pastaGeral, string xml)
            {
                Executar(contexto, pastaGeral, arquivo => File.WriteAllText(arquivo, xml));
                var pastaRetorno = pastaGeral ? Propriedade.PastaGeralRetorno : contexto.Empresa.PastaXmlRetorno;
                return LerRetorno(CaminhoRetorno(pastaRetorno));
            }

            internal static XElement ProcessarNoMonitor(Empresa empresa, string xml, Action<string> aposGravar = null,
                bool pastaGeral = false)
            {
                var extensao = Propriedade.Extensao(Propriedade.TipoEnvio.AltCon);
                var nome = "monitor" + extensao.EnvioXML;
                var entrada = Path.Combine(pastaGeral ? Propriedade.PastaGeral : empresa.PastaXmlEnvio, nome);
                using (var concluido = new ManualResetEventSlim())
                {
                    ThreadItem.ThreadReleasedHandler aoLiberar = item =>
                    {
                        if (item.FileInfo.Name == nome)
                        {
                            concluido.Set();
                        }
                    };
                    ThreadItem.OnReleased += aoLiberar;
                    try
                    {
                        File.WriteAllText(entrada, xml);
                        aposGravar?.Invoke(entrada);
                        Assert.True(concluido.Wait(TimeSpan.FromSeconds(12)), entrada);
                        Assert.False(File.Exists(entrada));
                        var pastaRetorno = pastaGeral ? Propriedade.PastaGeralRetorno : empresa.PastaXmlRetorno;
                        return LerRetorno(Path.Combine(pastaRetorno, "monitor" + extensao.RetornoXML));
                    }
                    finally
                    {
                        ThreadItem.OnReleased -= aoLiberar;
                    }
                }
            }

            private static XElement LerRetorno(string arquivoRetorno)
            {
                Assert.True(File.Exists(arquivoRetorno), arquivoRetorno);
                var retorno = XElement.Load(arquivoRetorno);
                Assert.Equal("retAltConfUniNFe", retorno.Name.LocalName);
                return retorno;
            }

            internal void Executar(Contexto contexto, bool pastaGeral, params XElement[] campos)
            {
                var empresa = contexto.Empresa;
                var pedido = new XElement("altConfUniNFe", campos);
                if (pastaGeral)
                {
                    pedido.AddFirst(new XElement("DadosEmpresa",
                        new XAttribute("CNPJ", empresa.CNPJ),
                        new XAttribute("Servico", (int)empresa.Servico),
                        new XElement("Nome", empresa.Nome)));
                }

                Executar(contexto, pastaGeral, arquivo => pedido.Save(arquivo));
            }

            private void Executar(Contexto contexto, bool pastaGeral, Action<string> gravarPedido)
            {
                var empresa = contexto.Empresa;
                var pastaEnvio = pastaGeral ? Propriedade.PastaGeralTemporaria : Path.Combine(empresa.PastaXmlEnvio, "Temp");
                var arquivoEnvio = Path.Combine(pastaEnvio, Path.GetFileName(contexto.ArquivoEnvio));
                gravarPedido(arquivoEnvio);

                var indice = pastaGeral ? -1 : 0;
                ExecutarArquivo(indice, arquivoEnvio);

                Assert.False(File.Exists(arquivoEnvio));
            }

            internal void ExecutarArquivo(int indice, string arquivo) =>
                ExecutarEmThread(indice.ToString(), () => new Processar().ProcessaArquivo(indice, arquivo));
        }
    }
}
