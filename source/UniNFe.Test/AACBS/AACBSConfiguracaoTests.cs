using NFe.Components;
using NFe.Components.Info;
using NFe.Settings;
using NFe.UI.Formularios;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using Xunit;
using TipoAmbiente = Unimake.Business.DFe.Servicos.TipoAmbiente;

namespace UniNFe.Test.AACBS
{
    [Collection("AACBS Serial")]
    public class AACBSConfiguracaoTests : AACBSTestFixture
    {
        [Theory]
        [InlineData(TipoAmbiente.Producao, TipoAmbiente.Homologacao)]
        [InlineData(TipoAmbiente.Homologacao, TipoAmbiente.Producao)]
        public void ConfiguracaoPersisteAmbienteEClientSecretProtegidoECarregaCadastrosAntigos(
            TipoAmbiente ambienteAACBS, TipoAmbiente ambienteFiscal)
        {
            using (var contexto = CriarContextoConfiguracao())
            {
                var empresa = contexto.Empresa;
                empresa.AACBSAmbiente = (int)ambienteAACBS;
                empresa.AmbienteCodigo = (int)ambienteFiscal;
                empresa.SalvarConfiguracao(false, false);
                var configuracao = XDocument.Load(empresa.NomeArquivoConfig);

                Assert.Null(configuracao.Root.Element(nameof(Empresa.AACBSClientSecret)));
                Assert.DoesNotContain(ClientSecret, configuracao.ToString());
                Assert.StartsWith(ProtecaoCredencialAACBS.Prefixo,
                    configuracao.Root.Element(nameof(Empresa.AACBSClientSecretProtegido)).Value);
                Assert.Equal(ClientSecret, empresa.AACBSClientSecret);
                Assert.Equal((int)ambienteAACBS, (int)configuracao.Root.Element(nameof(Empresa.AACBSAmbiente)));

                var recarregada = Recarregar(empresa);
                var credencial = recarregada.CriarConfiguracaoAACBS(out var cnpjBase);
                Assert.Equal("00000001", cnpjBase);
                Assert.Equal(ClientID, credencial.ClientID);
                Assert.Equal(ClientSecret, credencial.ClientSecret);
                Assert.Equal(ambienteAACBS, credencial.TipoAmbiente);
                Assert.Equal((int)ambienteFiscal, recarregada.AmbienteCodigo);

                configuracao.Root.Elements().Where(campo => Functions.PropriedadePrivadaAACBS(campo.Name.LocalName)).Remove();
                configuracao.Save(empresa.NomeArquivoConfig);
                var legada = Recarregar(empresa);
                Assert.False(legada.AACBSHabilitado);
                Assert.Null(legada.AACBSClientSecret);
                Assert.Equal(0, legada.AACBSAmbiente);
                Assert.Equal((int)ambienteFiscal, legada.AmbienteCodigo);
                Assert.False(legada.UsaCertificado);
                legada.SalvarConfiguracao(false, false);
            }
        }

        [Theory]
        [InlineData(null, 0)]
        [InlineData("0", 0)]
        [InlineData("17", 17)]
        [InlineData("invalido", 0)]
        public void AmbienteAusenteOuInvalidoBloqueiaAACBSEDeixaAbaSemSelecao(string valorPersistido, int ambienteEsperado)
        {
            using (var contexto = CriarContextoConfiguracao())
            {
                var empresa = contexto.Empresa;
                empresa.SalvarConfiguracao(false, false);
                var configuracao = XDocument.Load(empresa.NomeArquivoConfig);
                configuracao.Root.SetElementValue(nameof(Empresa.AACBSAmbiente), valorPersistido);
                configuracao.Save(empresa.NomeArquivoConfig);

                var recarregada = Recarregar(empresa);
                Assert.True(recarregada.AACBSHabilitado);
                Assert.Equal(ambienteEsperado, recarregada.AACBSAmbiente);
                Assert.Equal(2, recarregada.AmbienteCodigo);
                var erro = Assert.Throws<InvalidOperationException>(() => recarregada.CriarConfiguracaoAACBS(out _));
                Assert.Contains("Selecione Produção ou Produção Restrita (Piloto) na aba AACBS", erro.Message);
                Assert.DoesNotContain(ClientSecret, erro.Message);

                ExecutarEmSta(() =>
                {
                    using (var aba = new userConfiguracao_AACBS())
                    {
                        aba.Populate(recarregada);
                        var ambientes = (ComboBox)aba.Controls["cbAmbiente"];
                        Assert.Equal(-1, ambientes.SelectedIndex);
                        Assert.Contains("Selecione", aba.Controls["lblAviso"].Text);
                        Assert.False(aba.TemAlteracoes(recarregada));

                        ambientes.SelectedIndex = 1;
                        aba.Validar(recarregada);
                        Assert.Equal((int)TipoAmbiente.Homologacao, recarregada.AACBSAmbiente);
                    }
                });
            }
        }

        [Theory]
        [InlineData("dpapi:v1:bloco-invalido")]
        [InlineData("valor-sem-versao-sintetico")]
        public void SegredoIlegivelBloqueiaAIntegracaoEPersisteAoEditarOutroCampo(string valorPersistido)
        {
            using (var contexto = CriarContextoConfiguracao())
            {
                var empresa = contexto.Empresa;
                empresa.SalvarConfiguracao(false, false);
                var configuracao = XDocument.Load(empresa.NomeArquivoConfig);
                configuracao.Root.SetElementValue(nameof(Empresa.AACBSClientSecretProtegido), valorPersistido);
                configuracao.Save(empresa.NomeArquivoConfig);

                var recarregada = Recarregar(empresa);
                Assert.Null(recarregada.AACBSClientSecret);
                Assert.True(recarregada.AACBSClientSecretInvalido);
                var erro = Assert.Throws<InvalidOperationException>(() => recarregada.CriarConfiguracaoAACBS(out _));
                Assert.Contains("ClientSecret protegido", erro.Message);
                Assert.DoesNotContain(valorPersistido, erro.Message);

                Empresas.Configuracoes[0] = recarregada;
                var rascunho = new Empresa();
                recarregada.CopyObjectTo(rascunho);
                rascunho.DiasLimpeza = 8;
                rascunho.SalvarConfiguracao(false, false);

                var alterada = XDocument.Load(empresa.NomeArquivoConfig);
                Assert.Equal("8", alterada.Root.Element(nameof(Empresa.DiasLimpeza)).Value);
                Assert.Equal(valorPersistido, alterada.Root.Element(nameof(Empresa.AACBSClientSecretProtegido)).Value);
                Assert.True(Empresas.Configuracoes[0].AACBSClientSecretInvalido);
            }
        }

        [Fact]
        public void ProtecaoDpapiMantemPinEClientSecretSeparados()
        {
            var pinProtegido = ProtecaoPinCertificado.Proteger("PIN-Teste-123");
            var segredoProtegido = ProtecaoCredencialAACBS.Proteger(ClientSecret);

            Assert.False(ProtecaoCredencialAACBS.TryDesproteger(pinProtegido, out var segredo));
            Assert.Null(segredo);
            Assert.False(ProtecaoPinCertificado.TryDesproteger(segredoProtegido, out var pin, out var mensagem));
            Assert.Empty(pin);
            Assert.NotEmpty(mensagem);
        }

        [Fact]
        public void SalvarRascunhoPreservaHorarioAtualDoUltimoEnvioNFSe()
        {
            using (var contexto = CriarContextoConfiguracao())
            {
                var empresa = contexto.Empresa;
                var envioAnterior = new DateTime(2026, 1, 2, 10, 0, 0);
                empresa.DataHoraUltimoEnvioNFSe = envioAnterior;
                var rascunho = empresa.CapturarConfiguracaoAACBS();
                rascunho.DiasLimpeza = 8;
                var ultimoEnvio = envioAnterior.AddMinutes(1);
                empresa.DataHoraUltimoEnvioNFSe = ultimoEnvio;

                rascunho.SalvarConfiguracao(false, false, empresa);

                Assert.Same(empresa, Assert.Single(Empresas.Configuracoes));
                Assert.Equal(ultimoEnvio, empresa.DataHoraUltimoEnvioNFSe);
                Assert.Equal(8, empresa.DiasLimpeza);
                var salvo = (Empresa)new ObjectXMLSerializer().Load(typeof(Empresa), empresa.NomeArquivoConfig);
                Assert.Equal(ultimoEnvio, salvo.DataHoraUltimoEnvioNFSe);
                Assert.Equal(8, salvo.DiasLimpeza);
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void SalvarRascunhoAdministrativoPreservaConfiguracaoAtualDoAACBS(bool desabilitar)
        {
            using (var contexto = CriarContextoConfiguracao())
            {
                var empresa = contexto.Empresa;
                var administrativo = empresa.CapturarConfiguracaoAACBS();
                administrativo.DiasLimpeza = 8;

                var interfaceUsuario = empresa.CapturarConfiguracaoAACBS();
                interfaceUsuario.AACBSHabilitado = !desabilitar;
                interfaceUsuario.AACBSCnpjMatriz = "11222333000181";
                interfaceUsuario.AACBSClientID = "novo-id-sintetico";
                interfaceUsuario.AACBSClientSecret = "novo-segredo-sintetico";
                interfaceUsuario.AACBSAmbiente = (int)TipoAmbiente.Homologacao;
                interfaceUsuario.SalvarConfiguracao(false, false, empresa);

                administrativo.SalvarConfiguracao(false, false, empresa, preservarConfiguracaoAACBS: true);

                Assert.Same(empresa, Assert.Single(Empresas.Configuracoes));
                Assert.False(empresa.ConfiguracaoAACBSDiferente(interfaceUsuario));
                Assert.Equal(8, empresa.DiasLimpeza);
                var salva = Recarregar(empresa);
                Assert.False(salva.ConfiguracaoAACBSDiferente(interfaceUsuario));
                Assert.Equal(8, salva.DiasLimpeza);
            }
        }

        [Fact]
        public void AlteracaoAdministrativaDeEmpresaLegadaNaoRevalidaConflitoAACBSInalterado()
        {
            using (var contexto = new Contexto("configuracao.xml", "<teste/>"))
            {
                var empresaLegada = contexto.Empresa;
                empresaLegada.Nome = "EMPRESA LEGADA TESTE";
                empresaLegada.AACBSHabilitado = false;
                empresaLegada.UsaCertificado = false;
                empresaLegada.PastaXmlEnvio = Path.Combine(contexto.PastaTemporaria, "EnvioLegado");
                Directory.CreateDirectory(empresaLegada.PastaContingencia);
                var empresaAACBS = contexto.AdicionarEmpresa(TipoAplicativo.Nfse);
                empresaAACBS.PastaXmlEnvio = empresaLegada.PastaContingencia;
                var rascunho = empresaLegada.CapturarConfiguracaoAACBS();
                rascunho.DiasLimpeza = 8;

                rascunho.SalvarConfiguracao(false, true, empresaLegada, preservarConfiguracaoAACBS: true);

                Assert.Equal(8, empresaLegada.DiasLimpeza);
                var salva = (Empresa)new ObjectXMLSerializer().Load(typeof(Empresa), empresaLegada.NomeArquivoConfig);
                Assert.Equal(8, salva.DiasLimpeza);
                Assert.Equal(empresaLegada.PastaContingencia, empresaAACBS.PastaXmlEnvio);
                Assert.Empty(contexto.Chamadas);
            }
        }

        [Fact]
        public void ValidacaoRecusaEnvioAACBSSobrepostoAContingenciaDeOutraEmpresa()
        {
            using (var contexto = new Contexto("configuracao.xml", "<teste/>"))
            {
                contexto.Empresa.AACBSHabilitado = false;
                var empresa = contexto.AdicionarEmpresa(TipoAplicativo.Nfse);
                var rascunho = empresa.CapturarConfiguracaoAACBS();
                rascunho.PastaXmlEnvio = Path.Combine(contexto.Empresa.PastaContingencia, ".");

                var falha = Assert.Throws<Exception>(() => new ConfiguracaoApp().ValidarConfig(false, rascunho));

                Assert.Contains("A pasta de envio do AACBS", falha.Message);
                Assert.Contains("Contingência", falha.Message);
            }
        }

        [Fact]
        public void FalhaAoSubstituirConfiguracaoPreservaCredenciaisPublicadasEArquivoAnterior()
        {
            using (var contexto = CriarContextoConfiguracao())
            {
                var anterior = contexto.Empresa;
                anterior.SalvarConfiguracao(false, false);
                var conteudoAnterior = File.ReadAllBytes(anterior.NomeArquivoConfig);
                var rascunho = new Empresa();
                anterior.CopyObjectTo(rascunho);
                rascunho.AACBSClientID = "novo-id-sintetico";
                rascunho.AACBSClientSecret = "novo-segredo-sintetico";

                using (File.Open(anterior.NomeArquivoConfig, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    var falha = Record.Exception(() => rascunho.SalvarConfiguracao(false, false));
                    Assert.True(falha is IOException || falha is UnauthorizedAccessException);
                }

                Assert.Equal(conteudoAnterior, File.ReadAllBytes(anterior.NomeArquivoConfig));
                Assert.Same(anterior, Empresas.Configuracoes[0]);
                Assert.Equal(ClientID, anterior.AACBSClientID);
                Assert.Equal(ClientSecret, anterior.AACBSClientSecret);
                Assert.Empty(Directory.GetFiles(anterior.PastaEmpresa, "*.tmp"));
            }
        }

        [Fact]
        public void AlteracaoPorArquivoPreservaOutrosCamposPublicadosEnquantoAguardaGravacao()
        {
            using (var contexto = new Contexto("configuracao.xml", "<teste/>"))
            {
                var empresa = contexto.Empresa;
                empresa.Nome = "EMPRESA TESTE";
                empresa.UsaCertificado = false;
                empresa.CertificadoInstalado = false;
                var arquivo = Path.Combine(contexto.PastaTemporaria, "concorrencia-alt-con.txt");
                File.WriteAllText(arquivo, "DiasLimpeza|8");
                var alterar = new Thread(() => new ConfiguracaoApp().ReconfigurarUniNFe(arquivo))
                {
                    Name = "0",
                    IsBackground = true
                };

                lock (Empresa.BloqueioGravacaoConfiguracao)
                {
                    alterar.Start();
                    Assert.True(SpinWait.SpinUntil(
                        () => (alterar.ThreadState & ThreadState.WaitSleepJoin) != 0, TimeSpan.FromSeconds(5)));

                    var rascunhoDaInterface = empresa.CapturarConfiguracaoAACBS();
                    rascunhoDaInterface.TempoConsulta = 45;
                    rascunhoDaInterface.SalvarConfiguracao(false, false, empresa);
                }
                Assert.True(alterar.Join(TimeSpan.FromSeconds(10)));

                var retorno = File.ReadAllText(Path.Combine(contexto.PastaRetorno, "concorrencia-ret-alt-con.txt"));
                Assert.True(retorno.StartsWith("cStat|1", StringComparison.Ordinal), retorno);
                Assert.Equal(8, empresa.DiasLimpeza);
                Assert.Equal(45, empresa.TempoConsulta);
                var salvo = (Empresa)new ObjectXMLSerializer().Load(typeof(Empresa), empresa.NomeArquivoConfig);
                Assert.Equal(8, salvo.DiasLimpeza);
                Assert.Equal(45, salvo.TempoConsulta);
            }
        }

        [Fact]
        public void TrocaDeTipoPreservaAChaveDasTentativasLegadas()
        {
            using (var contexto = CriarContextoConfiguracao())
            {
                var anterior = contexto.Empresa;
                anterior.Servico = TipoAplicativo.Cte;
                Assert.Null(anterior.AACBSIdentidadeTentativas);
                var identidadeAnterior = anterior.CNPJ + "|" + (int)TipoAplicativo.Cte;
                Assert.Equal(identidadeAnterior, anterior.ObterIdentidadeTentativasAACBS());

                var novoTipo = anterior.CapturarConfiguracaoAACBS();
                novoTipo.Servico = TipoAplicativo.NFCom;
                novoTipo.SalvarConfiguracao(false, false, anterior);

                Assert.Same(novoTipo, Assert.Single(Empresas.Configuracoes));
                Assert.Equal(identidadeAnterior, novoTipo.ObterIdentidadeTentativasAACBS());
                var salvo = (Empresa)new ObjectXMLSerializer().Load(typeof(Empresa), novoTipo.NomeArquivoConfig);
                Assert.Equal(identidadeAnterior, salvo.ObterIdentidadeTentativasAACBS());

                var novoCadastro = Contexto.CriarEmpresa(Path.Combine(contexto.PastaTemporaria, "NovoCTe"),
                    Path.Combine(contexto.PastaTemporaria, "RetornoNovoCTe"), TipoAplicativo.Cte);
                novoCadastro.SalvarConfiguracao(false, false);
                Assert.True(Guid.TryParseExact(novoCadastro.ObterIdentidadeTentativasAACBS(), "N", out _));
                Assert.NotEqual(identidadeAnterior, novoCadastro.ObterIdentidadeTentativasAACBS());
            }
        }

        [Theory]
        [InlineData(TipoAplicativo.Nfe, TipoAplicativo.Todos)]
        [InlineData(TipoAplicativo.Todos, TipoAplicativo.Nfe)]
        public void TrocaDeTipoNaoSobrescreveOXmlDeOutroCadastro(TipoAplicativo existente, TipoAplicativo tipoDesejado)
        {
            using (var contexto = CriarContextoConfiguracao())
            {
                var donaDoArquivo = contexto.Empresa;
                donaDoArquivo.Servico = existente;
                donaDoArquivo.SalvarConfiguracao(false, false);
                var arquivoAnterior = File.ReadAllBytes(donaDoArquivo.NomeArquivoConfig);

                var outroCadastro = contexto.AdicionarEmpresa(TipoAplicativo.Cte);
                var rascunho = outroCadastro.CapturarConfiguracaoAACBS();
                rascunho.Servico = tipoDesejado;
                rascunho.AACBSClientID = "id-de-outro-cadastro";

                var erro = Assert.Throws<InvalidOperationException>(() =>
                    rascunho.SalvarConfiguracao(false, false, outroCadastro));
                Assert.Contains("mesmo arquivo de configuração", erro.Message);
                Assert.Equal(arquivoAnterior, File.ReadAllBytes(donaDoArquivo.NomeArquivoConfig));
                Assert.Same(donaDoArquivo, Empresas.Configuracoes[0]);
                Assert.Same(outroCadastro, Empresas.Configuracoes[1]);
                Assert.Equal(TipoAplicativo.Cte, outroCadastro.Servico);
            }
        }

        [Fact]
        public void CadastroAdministrativoRejeitaTipoQueCompartilhaOXmlDeOutraEmpresa()
        {
            using (var contexto = CriarContextoConfiguracao())
            {
                var empresa = contexto.Empresa;
                empresa.Servico = TipoAplicativo.Nfe;
                var arquivo = Path.Combine(contexto.PastaTemporaria, "cadastro-alt-con.xml");
                var xml = new XDocument(new XElement("altConfUniNFe",
                    new XElement("DadosEmpresa",
                        new XAttribute("CNPJ", empresa.CNPJ),
                        new XAttribute("Servico", (int)TipoAplicativo.Todos),
                        new XElement("Nome", "SEGUNDO CADASTRO TESTE"))));
                xml.Save(arquivo);

                var cadastrarEmpresa = typeof(ConfiguracaoApp).GetMethod("CadastrarEmpresa",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                var falha = Assert.Throws<TargetInvocationException>(() =>
                    cadastrarEmpresa.Invoke(new ConfiguracaoApp(), new object[] { arquivo, -1, false }));
                var causa = Assert.IsType<InvalidOperationException>(falha.InnerException);
                Assert.Contains("mesmo arquivo de configuração", causa.Message);
                Assert.Same(empresa, Assert.Single(Empresas.Configuracoes));
            }
        }

        [Fact]
        public void AdministracaoPorArquivosNaoLeNemAlteraConfiguracaoAACBS()
        {
            using (var contexto = CriarContextoConfiguracao())
            {
                var empresa = contexto.Empresa;
                var identidade = empresa.ObterIdentidadeTentativasAACBS();
                var alteracao = new XmlDocument();
                alteracao.LoadXml("<altConfUniNFe><AACBSClientSecret>segredo-injetado</AACBSClientSecret>" +
                    "<AACBSIdentidadeTentativas>identidade-injetada</AACBSIdentidadeTentativas>" +
                    "<AACBSAmbiente>2</AACBSAmbiente><AACBSHabilitado>false</AACBSHabilitado>" +
                    "<Nome>EMPRESA TESTE ATUALIZADA</Nome></altConfUniNFe>");
                using (var console = new StringWriter())
                {
                    var anterior = Console.Out;
                    try
                    {
                        Console.SetOut(console);
                        Assert.True(Functions.PopulateClasse(empresa, alteracao.DocumentElement));
                        Assert.False(Functions.PopulateClasse(empresa, new[]
                        {
                            "aacbsclientid|id-injetado", "AACBSClientSecretProtegido|cifra-injetada",
                            "AACBSIdentidadeTentativas|identidade-injetada"
                        }));
                    }
                    finally
                    {
                        Console.SetOut(anterior);
                    }
                    Assert.Equal(string.Empty, console.ToString());
                }
                Assert.Equal("EMPRESA TESTE ATUALIZADA", empresa.Nome);
                Assert.Equal(ClientID, empresa.AACBSClientID);
                Assert.Equal(ClientSecret, empresa.AACBSClientSecret);
                Assert.Null(empresa.AACBSClientSecretProtegido);
                Assert.True(empresa.AACBSHabilitado);
                Assert.Equal(1, empresa.AACBSAmbiente);
                Assert.Equal(identidade, empresa.ObterIdentidadeTentativasAACBS());

                foreach (var extensao in new[] { ".xml", ".txt" })
                {
                    var retorno = Path.Combine(contexto.PastaRetorno, "consulta-configuracao" + extensao);
                    ExecutarEmThread("0", () => new Aplicacao().GravarXMLInformacoes(retorno, false));
                    var conteudo = File.ReadAllText(retorno);
                    Assert.Contains("EMPRESA TESTE ATUALIZADA", conteudo);
                    Assert.DoesNotContain("AACBS", conteudo);
                    Assert.DoesNotContain(ClientID, conteudo);
                    Assert.DoesNotContain(ClientSecret, conteudo);
                }
            }
        }

        [Fact]
        public void AbaIsolaRascunhosEMascaraOClientSecret()
        {
            ExecutarEmSta(() =>
            {
                using (var aba = new userConfiguracao_AACBS())
                {
                    var mudancas = 0;
                    aba.changeEvent += (sender, args) => mudancas++;
                    var habilitado = (CheckBox)aba.Controls["chkHabilitado"];
                    var segredo = aba.Controls["txtClientSecret"];
                    Assert.Equal(true, segredo.GetType().GetProperty("UseSystemPasswordChar").GetValue(segredo));
                    Assert.All(aba.Controls.Cast<Control>(), controle => Assert.False(controle is Button));

                    var empresaSemCredencial = new Empresa { Servico = TipoAplicativo.Nfse };
                    aba.Populate(empresaSemCredencial);
                    Assert.False(habilitado.Checked);
                    Assert.False(segredo.Enabled);
                    Assert.Equal(-1, ((ComboBox)aba.Controls["cbAmbiente"]).SelectedIndex);
                    Assert.Equal(0, mudancas);
                    Assert.False(aba.TemAlteracoes(empresaSemCredencial));
                    aba.Validar(empresaSemCredencial);

                    habilitado.Checked = true;
                    Assert.True(aba.TemAlteracoes(empresaSemCredencial));
                    Assert.Throws<InvalidOperationException>(() => aba.Validar(empresaSemCredencial));
                    Assert.False(empresaSemCredencial.AACBSHabilitado);
                    aba.Populate(empresaSemCredencial);
                    Assert.False(aba.TemAlteracoes(empresaSemCredencial));
                    Assert.Equal(1, mudancas);

                    aba.Populate(new Empresa { AACBSHabilitado = true, AACBSClientSecret = ClientSecret });
                    Assert.Equal(ClientSecret, segredo.Text);
                    aba.Populate(empresaSemCredencial);
                    Assert.Equal(string.Empty, segredo.Text);
                    Assert.Equal(1, mudancas);
                }
            });
        }

        [Fact]
        public void AbaSelecionaOsDoisAmbientesEPreservaConfiguracaoAoDesabilitar()
        {
            using (var contexto = new Contexto("configuracao.xml", "<teste/>", TipoAplicativo.Nfe))
            {
                var empresa = contexto.Empresa;
                empresa.AmbienteCodigo = (int)TipoAmbiente.Producao;
                ExecutarEmSta(() =>
                {
                    using (var aba = new userConfiguracao_AACBS())
                    {
                        var ambientes = (ComboBox)aba.Controls["cbAmbiente"];
                        var habilitado = (CheckBox)aba.Controls["chkHabilitado"];
                        Assert.Equal(new[] { "Produção", "Produção Restrita (Piloto)" }, ambientes.Items.Cast<string>());

                        aba.Populate(empresa);
                        Assert.Equal(0, ambientes.SelectedIndex);
                        ambientes.SelectedIndex = 1;
                        aba.Validar(empresa);
                        Assert.Equal((int)TipoAmbiente.Homologacao, empresa.AACBSAmbiente);
                        Assert.Equal((int)TipoAmbiente.Producao, empresa.AmbienteCodigo);
                        Assert.Equal(TipoAmbiente.Homologacao, empresa.CriarConfiguracaoAACBS(out _).TipoAmbiente);

                        empresa.AmbienteCodigo = (int)TipoAmbiente.Homologacao;
                        aba.Populate(empresa);
                        Assert.Equal(1, ambientes.SelectedIndex);
                        ambientes.SelectedIndex = 0;
                        aba.Validar(empresa);
                        Assert.Equal((int)TipoAmbiente.Producao, empresa.AACBSAmbiente);
                        Assert.Equal((int)TipoAmbiente.Homologacao, empresa.AmbienteCodigo);
                        Assert.Equal(TipoAmbiente.Producao, empresa.CriarConfiguracaoAACBS(out _).TipoAmbiente);

                        aba.Populate(empresa);
                        ambientes.SelectedIndex = 1;
                        habilitado.Checked = false;
                        aba.Validar(empresa);
                        Assert.False(empresa.AACBSHabilitado);
                        Assert.False(ambientes.Enabled);
                        Assert.Equal((int)TipoAmbiente.Producao, empresa.AACBSAmbiente);
                        Assert.Equal(ClientSecret, empresa.AACBSClientSecret);
                    }
                });
            }
        }

        private static Contexto CriarContextoConfiguracao()
        {
            var contexto = new Contexto("configuracao.xml", "<teste/>", TipoAplicativo.Nfse);
            contexto.Empresa.Nome = "EMPRESA TESTE";
            contexto.Empresa.UsaCertificado = false;
            return contexto;
        }

        private static Empresa Recarregar(Empresa empresa)
        {
            var recarregada = new Empresa { CNPJ = empresa.CNPJ, Nome = empresa.Nome, Servico = empresa.Servico };
            var codigo = -1;
            Assert.Null(recarregada.BuscaConfiguracao(ref codigo));
            Assert.Equal(0, codigo);
            return recarregada;
        }

        private static void ExecutarEmSta(Action acao)
        {
            ExceptionDispatchInfo falha = null;
            var thread = new Thread(() =>
            {
                try
                {
                    acao();
                }
                catch (Exception ex)
                {
                    falha = ExceptionDispatchInfo.Capture(ex);
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            Assert.True(thread.Join(TimeSpan.FromSeconds(15)));
            falha?.Throw();
        }
    }
}
