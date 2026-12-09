using NFe.Components;
using NFe.Service.NFSe;
using NFe.Settings;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Unimake.Business.DFe.Servicos;
using Xunit;

namespace UniNFe.Test.NFSe
{
    [Collection("NFSe Nacional Serial")]
    public class NFSeRoteamentoTests
    {
        private const string Ns = "http://www.sped.fazenda.gov.br/nfse";
        private const string Paulistana = "<PedidoEnvioLoteRPS xmlns=\"http://www.prefeitura.sp.gov.br/nfe\">" +
            "<Cabecalho Versao=\"1\"/><RPS><CodigoServico>99</CodigoServico><Discriminacao>DPS</Discriminacao></RPS></PedidoEnvioLoteRPS>";
        private const string RetornoMunicipal = "<RetornoEnvioLoteRPS><Cabecalho><Sucesso>true</Sucesso></Cabecalho></RetornoEnvioLoteRPS>";
        private readonly NFSeNacionalTestFixture fixture;

        public NFSeRoteamentoTests(NFSeNacionalTestFixture fixture) => this.fixture = fixture;

        [Theory]
        [InlineData("", false, false)]
        [InlineData("DADOS", false, false)]
        [InlineData("dados", true, false)]
        [InlineData("dados", false, true)]
        public void DeveValidarPastaDeConfiguracaoDoUniDanfe(string subpasta, bool criarConfiguracao, bool usarRaiz)
        {
            using (var contexto = new NFSeNacionalTestContext())
            {
                var empresa = contexto.Empresa;
                empresa.PastaXmlEnvio = Path.Combine(contexto.PastaTemporaria, "envio");
                Directory.CreateDirectory(empresa.PastaXmlEnvio);
                Directory.CreateDirectory(empresa.PastaValidar);
                Directory.CreateDirectory(empresa.PastaXmlEnviado);
                var raiz = Path.GetPathRoot(contexto.PastaTemporaria);
                var pastaBase = usarRaiz ? raiz : Path.Combine(criarConfiguracao ? contexto.PastaTemporaria : raiz, "UD");
                var pastaDados = Path.Combine(pastaBase, "dados");
                var arquivoConfig = Path.Combine(pastaDados, "ConfigUD.tps");
                if (criarConfiguracao)
                {
                    Directory.CreateDirectory(pastaDados);
                    File.WriteAllText(arquivoConfig, string.Empty);
                }
                empresa.PastaConfigUniDanfe = Path.Combine(pastaBase, subpasta);

                var erro = Record.Exception(() => new ConfiguracaoApp().ValidarConfig(false, empresa));

                Assert.Equal(pastaBase, empresa.PastaConfigUniDanfe);
                if (File.Exists(arquivoConfig))
                {
                    Assert.Null(erro);
                }
                else
                {
                    Assert.Contains("O arquivo de configuração do UniDANFe não foi localizado", Assert.IsType<Exception>(erro).Message);
                }

                var recarregada = new Empresa { Servico = TipoAplicativo.Nfse, PastaConfigUniDanfe = empresa.PastaConfigUniDanfe };
                recarregada.RemoveEndSlash();
                Assert.Equal(pastaBase, recarregada.PastaConfigUniDanfe);
                recarregada.FixAbsolutePath();
                Assert.Equal(pastaBase, recarregada.PastaConfigUniDanfe);
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void EmpresaPaulistanaAlternaDestinosEArquivaUmaVez(bool comPrefixo)
        {
            using (var contexto = new NFSeNacionalTestContext(3550308))
            using (var rsa = RSA.Create(2048))
            using (var certificado = new CertificateRequest("CN=NFSe TESTE OFFLINE", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)
                .CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1)))
            {
                contexto.Empresa.X509Certificado = certificado;
                contexto.Empresa.UsuarioWS = "USUARIO-TESTE";
                contexto.Empresa.SenhaWS = "SENHA-TESTE";
                var dps = comPrefixo ? Prefixar(NFSeNacionalTestContext.Dps) : NFSeNacionalTestContext.Dps;
                File.WriteAllText(contexto.ArquivoEnvio, dps);
                var exibicoes = 0;

                string EnviarNacional(XmlDocument xml, Configuracao configuracao)
                {
                    Assert.Equal(PadraoNFSe.NACIONAL, configuracao.PadraoNFSe);
                    Assert.Equal(1001058, configuracao.CodigoMunicipio);
                    Assert.Equal("1.01", configuracao.SchemaVersao);
                    Assert.Equal(Servico.NFSeGerarNfse, configuracao.Servico);
                    Assert.Equal(TipoAmbiente.Homologacao, configuracao.TipoAmbiente);
                    Assert.Same(certificado, configuracao.CertificadoDigital);
                    Assert.True(string.IsNullOrEmpty(configuracao.MunicipioUsuario));
                    Assert.True(string.IsNullOrEmpty(configuracao.MunicipioSenha));
                    Assert.True(string.IsNullOrEmpty(configuracao.MunicipioToken));
                    Assert.True(string.IsNullOrEmpty(configuracao.TokenSoap));
                    Assert.Equal("3550308", xml.DocumentElement["infDPS", Ns]["cLocEmi", Ns].InnerText);
                    using (var servicoDll = new Unimake.Business.DFe.Servicos.NFSe.GerarNfse(xml, configuracao))
                    {
                        Assert.Equal(configuracao.RequestURIHomologacao, configuracao.RequestURI);
                        Assert.Single(servicoDll.ConteudoXMLAssinado.GetElementsByTagName("Signature", "http://www.w3.org/2000/09/xmldsig#"));
                    }
                    return comPrefixo ? Prefixar(NFSeNacionalTestContext.XmlAutorizado) : NFSeNacionalTestContext.XmlAutorizado;
                }

                void ExibirDanfe(string arquivo, DateTime emissao, Empresa empresa)
                {
                    Assert.Equal(contexto.ArquivoAutorizado, arquivo);
                    Assert.True(File.Exists(arquivo));
                    Assert.Equal(new DateTime(2026, 11, 19), emissao.Date);
                    Assert.Same(contexto.Empresa, empresa);
                    exibicoes++;
                }

                fixture.Executar(contexto.ArquivoEnvio, EnviarNacional, ExibirDanfe);
                Assert.True(File.Exists(contexto.ArquivoRetorno));
                Assert.False(File.Exists(contexto.ArquivoRetornoErro));
                Assert.False(File.Exists(contexto.ArquivoEnvio));

                var municipal = contexto.CriarPedido("municipal", Propriedade.ExtEnvio.EnvLoteRps, Paulistana);
                fixture.Executar(municipal, (xml, configuracao) =>
                {
                    Assert.Equal(PadraoNFSe.PAULISTANA, configuracao.PadraoNFSe);
                    Assert.Equal(3550308, configuracao.CodigoMunicipio);
                    Assert.Equal(Servico.NFSeTesteEnvioLoteRps, configuracao.Servico);
                    Assert.Equal("USUARIO-TESTE", configuracao.MunicipioUsuario);
                    Assert.Equal("SENHA-TESTE", configuracao.TokenSoap);
                    Assert.Same(certificado, configuracao.CertificadoDigital);
                    return RetornoMunicipal;
                });
                Assert.Equal(RetornoMunicipal, File.ReadAllText(Path.Combine(contexto.PastaRetorno, "municipal" + Propriedade.ExtRetorno.RetEnvLoteRps)));

                var repetido = contexto.CriarPedido("repetido", Propriedade.ExtEnvio.EnvLoteRps, dps);
                fixture.Executar(repetido, EnviarNacional, ExibirDanfe);
                Assert.Equal(1, exibicoes);
                Assert.Single(Directory.GetFiles(contexto.Empresa.PastaXmlEnviado, "*-procnfse.xml", SearchOption.AllDirectories));
                Assert.Equal(3550308, contexto.Empresa.UnidadeFederativaCodigo);
                Assert.DoesNotContain("SENHA-TESTE", contexto.LerLogs());
            }
        }

        [Theory]
        [InlineData("1.01")]
        [InlineData("1.02")]
        public void DpsSemLocalDeEmissaoGeraErroAntesDoEnvio(string versao)
        {
            using (var contexto = new NFSeNacionalTestContext(3550308))
            {
                var xml = NFSeNacionalTestContext.Dps.Replace("versao=\"1.01\"", $"versao=\"{versao}\"")
                    .Replace("<cLocEmi>3550308</cLocEmi>", "");
                File.WriteAllText(contexto.ArquivoEnvio, xml);
                var envios = 0;
                fixture.Executar(contexto.ArquivoEnvio, (documento, configuracao) =>
                {
                    envios++;
                    return RetornoMunicipal;
                });
                Assert.Equal(0, envios);
                Assert.Contains("cLocEmi", File.ReadAllText(contexto.ArquivoRetornoErro));
                Assert.Equal(xml, File.ReadAllText(Path.Combine(contexto.Empresa.PastaXmlErro, Path.GetFileName(contexto.ArquivoEnvio))));
                Assert.False(File.Exists(contexto.ArquivoEnvio));
                Assert.False(File.Exists(contexto.ArquivoRetorno));
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void PreservaEntradaRejeitadaOuComFalhaDeComunicacao(bool falhaComunicacao)
        {
            using (var contexto = new NFSeNacionalTestContext(3550308))
            {
                var chamadas = 0;
                const string rejeicao = "<retorno><erro>Rejeição simulada</erro></retorno>";
                fixture.Executar(contexto.ArquivoEnvio, (xml, configuracao) =>
                {
                    chamadas++;
                    if (falhaComunicacao)
                        throw new TimeoutException("Timeout simulado");
                    return rejeicao;
                });
                Assert.Equal(1, chamadas);
                Assert.False(File.Exists(contexto.ArquivoEnvio));
                Assert.Equal(NFSeNacionalTestContext.Dps, File.ReadAllText(Path.Combine(contexto.Empresa.PastaXmlErro, Path.GetFileName(contexto.ArquivoEnvio))));
                Assert.False(File.Exists(contexto.ArquivoAutorizado));
                if (falhaComunicacao)
                    Assert.Contains("Timeout simulado", File.ReadAllText(contexto.ArquivoRetornoErro));
                else
                    Assert.Equal(rejeicao, File.ReadAllText(contexto.ArquivoRetorno));
            }
        }

        [Fact]
        public void EntradaMalformadaGeraErroDaEmissaoMesmoSemPastaErro()
        {
            using (var contexto = new NFSeNacionalTestContext(3550308))
            {
                const string xml = "<n:DPS xmlns:n=\"" + Ns + "\"><n:infDPS>";
                File.WriteAllText(contexto.ArquivoEnvio, xml);
                contexto.Empresa.PastaXmlErro = Path.Combine(contexto.PastaTemporaria, "configurada-mas-indisponivel");

                fixture.ExecutarPelaEntradaDeArquivos(contexto.ArquivoEnvio);

                Assert.True(File.Exists(contexto.ArquivoRetornoErro));
                Assert.False(File.Exists(contexto.ArquivoRetorno));
                Assert.False(File.Exists(contexto.ArquivoEnvio));
                var arquivado = Assert.Single(Directory.GetFiles(Path.Combine(contexto.PastaTemporaria, "Erro NFSe")));
                Assert.Equal(xml, File.ReadAllText(arquivado));
            }
        }

        [Theory]
        [InlineData(235, 30)]
        [InlineData(259, 8)]
        public void FalhaDeComunicacaoArquivaEntradaLongaQuandoPastaErroEstaIndisponivel(int comprimentoEntrada, int comprimentoIdentificador)
        {
            using (var contexto = new NFSeNacionalTestContext(3550308))
            {
                var identificador = new string('a', comprimentoIdentificador);
                var nome = identificador + Propriedade.ExtEnvio.EnvLoteRps;
                var relativo = Path.Combine("Temp", nome);
                var preenchimento = comprimentoEntrada - contexto.PastaTemporaria.Length - relativo.Length - 2;
                var arquivo = Path.Combine(contexto.PastaTemporaria, new string('p', preenchimento), relativo);
                var pastaTemp = Path.GetDirectoryName(arquivo);
                Directory.CreateDirectory(pastaTemp);
                File.WriteAllText(arquivo, NFSeNacionalTestContext.Dps);
                contexto.Empresa.PastaXmlErro = Path.Combine(contexto.PastaTemporaria, "erro-indisponivel");
                Assert.Equal(comprimentoEntrada, arquivo.Length);

                var transmissoes = 0;
                fixture.Executar(arquivo, (xml, configuracao) =>
                {
                    transmissoes++;
                    throw new TimeoutException("Timeout simulado no teste de caminho longo.");
                });

                var retorno = Path.Combine(contexto.PastaRetorno, identificador + Propriedade.ExtRetorno.RetEnvLoteRps_ERR);
                Assert.Contains("Timeout simulado no teste de caminho longo", File.ReadAllText(retorno));
                Assert.Equal(1, transmissoes);
                Assert.False(File.Exists(arquivo));
                var locais = new[] { Path.Combine(pastaTemp, "Erro NFSe"), Path.Combine(contexto.PastaRetorno, "Erro NFSe") };
                var arquivado = Assert.Single(locais.Where(Directory.Exists).SelectMany(local => Directory.GetFiles(local)));
                Assert.Equal(NFSeNacionalTestContext.Dps, File.ReadAllText(arquivado));
                Assert.Contains($"Entrada '{nome}' preservada", contexto.LerLogs());
            }
        }

        [Fact]
        public void EntradaMalformadaGeraErroDaEmissaoPeloSufixoFinal()
        {
            VerificarErroDeEntradaMalformada("cliente-ped-loterps.xml-ENV-LOTERPS.XML", "cliente-ped-loterps.xml-ret-loterps.err");
        }

        [Fact]
        public void ConsultaCadastralMalformadaGeraErroDaOperacao()
        {
            VerificarErroDeEntradaMalformada("cliente-ped-consdadoscad.xml", "cliente-consdadoscad.err");
        }

        /// <summary>Verifica a publicação do erro e a preservação do XML na entrada de arquivos do UniNFe.</summary>
        private void VerificarErroDeEntradaMalformada(string nomeEntrada, string nomeErro)
        {
            using (var contexto = new NFSeNacionalTestContext(3550308))
            {
                const string xml = "<pedido";
                var entrada = Path.Combine(contexto.PastaTemporaria, nomeEntrada);
                File.WriteAllText(entrada, xml);

                fixture.ExecutarPelaEntradaDeArquivos(entrada);

                var retorno = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(nomeErro, Path.GetFileName(retorno));
                Assert.False(File.Exists(entrada));
                Assert.Equal(xml, File.ReadAllText(Path.Combine(contexto.Empresa.PastaXmlErro, nomeEntrada)));
            }
        }

        [Theory]
        [InlineData(TipoAmbiente.Producao, "https://sefin.nfse.gov.br/v2/nfse")]
        [InlineData(TipoAmbiente.Homologacao, "https://sefin.producaorestrita.nfse.gov.br/SefinNacional/nfse")]
        public void Dps102SelecionaEndpointEPublicaRetorno(TipoAmbiente ambiente, string endpoint)
        {
            using (var contexto = new NFSeNacionalTestContext(3550308))
            using (var rsa = RSA.Create(2048))
            using (var certificado = new CertificateRequest("CN=NFSe TESTE OFFLINE", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)
                .CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1)))
            {
                contexto.Empresa.AmbienteCodigo = (int)ambiente;
                contexto.Empresa.X509Certificado = certificado;
                var xml = NFSeNacionalTestContext.Dps.Replace("versao=\"1.01\"", "versao=\"1.02\"")
                    .Replace("<tpAmb>2</tpAmb>", $"<tpAmb>{(int)ambiente}</tpAmb>")
                    .Replace("<cLocEmi>", "<finNFSe>0</finNFSe><cLocEmi>")
                    .Replace("<serv>", "<indDest>0</indDest><serv>");
                File.WriteAllText(contexto.ArquivoEnvio, xml);
                var enviosSimulados = 0;
                Configuracao configuracaoDoEnvio = null;
                XmlDocument dpsAssinada = null;

                fixture.Executar(contexto.ArquivoEnvio, (documento, configuracao) =>
                {
                    enviosSimulados++;
                    // O construtor configura, assina e valida a DPS. O retorno é simulado pelo teste.
                    using (var servico = new Unimake.Business.DFe.Servicos.NFSe.GerarNfse(documento, configuracao))
                    {
                        configuracaoDoEnvio = configuracao;
                        dpsAssinada = servico.ConteudoXMLAssinado;
                    }

                    return NFSeNacionalTestContext.XmlAutorizado;
                });

                Assert.Equal(1, enviosSimulados);
                var erro = File.Exists(contexto.ArquivoRetornoErro) ? File.ReadAllText(contexto.ArquivoRetornoErro) : null;
                Assert.True(erro == null, erro);
                Assert.Equal(Servico.NFSeGerarNfse, configuracaoDoEnvio.Servico);
                Assert.Equal(ambiente, configuracaoDoEnvio.TipoAmbiente);
                Assert.Equal("1.02", configuracaoDoEnvio.SchemaVersao);
                Assert.Equal(endpoint, configuracaoDoEnvio.RequestURI);
                Assert.Equal("1.02", dpsAssinada.DocumentElement.GetAttribute("versao"));
                Assert.Single(dpsAssinada.GetElementsByTagName("Signature", "http://www.w3.org/2000/09/xmldsig#"));
                Assert.False(File.Exists(contexto.ArquivoEnvio));
                Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoRetorno));
            }
        }

        [Fact]
        public void DpsAssinadaIndentadaPreservaAValidadeDaAssinatura()
        {
            using (var contexto = new NFSeNacionalTestContext(3550308))
            using (var rsa = RSA.Create(2048))
            using (var certificado = new CertificateRequest("CN=NFSe TESTE OFFLINE", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)
                .CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1)))
            {
                contexto.Empresa.X509Certificado = certificado;
                var dps = new XmlDocument { PreserveWhitespace = true };
                dps.LoadXml(XDocument.Parse(NFSeNacionalTestContext.Dps).ToString());
                var assinatura = new SignedXml(dps) { SigningKey = rsa, KeyInfo = new KeyInfo() };
                assinatura.KeyInfo.AddClause(new KeyInfoX509Data(certificado));
                var referencia = new Reference("#" + dps.DocumentElement["infDPS", Ns].GetAttribute("Id"));
                referencia.AddTransform(new XmlDsigEnvelopedSignatureTransform());
                referencia.AddTransform(new XmlDsigC14NTransform());
                assinatura.AddReference(referencia);
                assinatura.ComputeSignature();
                dps.DocumentElement.AppendChild(dps.ImportNode(assinatura.GetXml(), true));
                var xmlOriginal = dps.OuterXml;
                Assert.Contains("\n  <infDPS", xmlOriginal);
                Assert.True(assinatura.CheckSignature(rsa));
                File.WriteAllText(contexto.ArquivoEnvio, xmlOriginal);

                XmlDocument dpsRecebida = null;
                fixture.Executar(contexto.ArquivoEnvio, (documento, configuracao) =>
                {
                    dpsRecebida = documento;
                    using (var servico = new Unimake.Business.DFe.Servicos.NFSe.GerarNfse(documento, configuracao))
                    {
                        dpsRecebida = servico.ConteudoXMLAssinado;
                    }

                    return NFSeNacionalTestContext.XmlAutorizado;
                });

                Assert.NotNull(dpsRecebida);
                Assert.Equal(string.Empty, dpsRecebida.DocumentElement.Prefix);
                Assert.Equal(Ns, dpsRecebida.DocumentElement.NamespaceURI);
                var assinaturas = dpsRecebida.GetElementsByTagName("Signature", SignedXml.XmlDsigNamespaceUrl);
                var verificador = new SignedXml(dpsRecebida);
                verificador.LoadXml(Assert.IsType<XmlElement>(Assert.Single(assinaturas)));
                Assert.True(verificador.CheckSignature(rsa), "A assinatura deve continuar válida após a leitura da DPS.");
                Assert.Equal(xmlOriginal, dpsRecebida.OuterXml);
                Assert.False(File.Exists(contexto.ArquivoRetornoErro));
                Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoRetorno));
            }
        }

        [Fact]
        public void ConsultaCancelamentoEEventoInvalidosPublicamErrosIndividuais()
        {
            using (var contexto = new NFSeNacionalTestContext(3550308))
            {
                var pedidos = new[]
                {
                    (Tarefa: (NFe.Service.TaskAbst)new TaskNFSeConsultar(), Tipo: Propriedade.TipoEnvio.PedSitNFSe, Raiz: "NFSe", Erro: "Id"),
                    (Tarefa: (NFe.Service.TaskAbst)new TaskNFSeCancelar(), Tipo: Propriedade.TipoEnvio.PedCanNFSe, Raiz: "pedRegEvento", Erro: "Id"),
                    (Tarefa: (NFe.Service.TaskAbst)new TaskRecepcionarEventos(), Tipo: Propriedade.TipoEnvio.PedRegEvento, Raiz: "pedRegEvento", Erro: "Id"),
                    (Tarefa: (NFe.Service.TaskAbst)new TaskConsultarEventosDiversosNfse(), Tipo: Propriedade.TipoEnvio.PedConsEventosNfse, Raiz: "consPedRegEvento", Erro: "chNFSe")
                };

                foreach (var pedido in pedidos)
                {
                    var extensao = Propriedade.Extensao(pedido.Tipo);
                    var xml = $"<{pedido.Raiz} xmlns=\"{Ns}\" versao=\"1.01\" />";
                    var arquivo = contexto.CriarPedido("invalido", extensao.EnvioXML, xml);
                    pedido.Tarefa.NomeArquivoXML = arquivo;

                    fixture.Executar(pedido.Tarefa);

                    Assert.Contains(pedido.Erro, File.ReadAllText(Path.Combine(contexto.PastaRetorno, "invalido" + extensao.RetornoERR)));
                    Assert.False(File.Exists(arquivo));
                    Assert.Equal(xml, File.ReadAllText(Path.Combine(contexto.Empresa.PastaXmlErro, Path.GetFileName(arquivo))));
                }
            }
        }

        [Fact]
        public async Task IsolaSolicitacoesSimultaneasDaMesmaEmpresa()
        {
            using (var contexto = new NFSeNacionalTestContext(3550308))
            using (var barreira = new Barrier(2))
            {
                contexto.Empresa.SenhaWS = "SENHA-TESTE";
                var municipal = contexto.CriarPedido("paralelo", Propriedade.ExtEnvio.EnvLoteRps, Paulistana);
                Configuracao nacional = null;
                Configuracao local = null;

                await Task.WhenAll(
                    Task.Run(() => fixture.Executar(contexto.ArquivoEnvio, (xml, configuracao) =>
                    {
                        nacional = configuracao;
                        if (!barreira.SignalAndWait(TimeSpan.FromSeconds(10)))
                            throw new TimeoutException();
                        return NFSeNacionalTestContext.XmlAutorizado;
                    })),
                    Task.Run(() => fixture.Executar(municipal, (xml, configuracao) =>
                    {
                        local = configuracao;
                        if (!barreira.SignalAndWait(TimeSpan.FromSeconds(10)))
                            throw new TimeoutException();
                        return RetornoMunicipal;
                    })));

                Assert.True(File.Exists(contexto.ArquivoAutorizado));
                Assert.Equal(1001058, nacional.CodigoMunicipio);
                Assert.Equal(3550308, local.CodigoMunicipio);
                Assert.True(string.IsNullOrEmpty(nacional.MunicipioSenha));
                Assert.Equal("SENHA-TESTE", local.MunicipioSenha);
                Assert.Equal(3550308, contexto.Empresa.UnidadeFederativaCodigo);
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void DeveAcionarUniDanfeParaRetornoAutorizadoPrefixadoSemModificarXml(bool usarRaiz)
        {
            using (var contexto = new NFSeNacionalTestContext(3550308))
            {
                contexto.Empresa.PastaExeUniDanfe = contexto.PastaTemporaria + Path.DirectorySeparatorChar;
                var pastaConfig = usarRaiz ? Path.GetPathRoot(contexto.PastaTemporaria) : contexto.PastaTemporaria;
                contexto.Empresa.PastaConfigUniDanfe = usarRaiz ? pastaConfig : pastaConfig + Path.DirectorySeparatorChar;
                contexto.Empresa.RemoveEndSlash();
                contexto.Empresa.FixAbsolutePath();
                Assert.Equal(contexto.PastaTemporaria, contexto.Empresa.PastaExeUniDanfe);
                Assert.Equal(pastaConfig, contexto.Empresa.PastaConfigUniDanfe);
                var executavel = Path.Combine(contexto.Empresa.PastaExeUniDanfe, "unidanfe.exe");
                File.WriteAllBytes(executavel, new byte[0]);
                var xmlAutorizado = Prefixar(NFSeNacionalTestContext.XmlAutorizado);
                var transmissoes = 0;
                var acionamentos = 0;

                void Acionar(string arquivo, DateTime emissao, Empresa empresa)
                {
                    NFe.Service.UniDanfe.ExecutarComLancador(arquivo, emissao, empresa, null, (programa, argumentos) =>
                    {
                        Assert.Equal(executavel, programa);
                        Assert.Contains("T=nfse", argumentos);
                        var pastaNoArgumento = usarRaiz ? Path.Combine(pastaConfig, ".") : pastaConfig;
                        Assert.Contains("PC=\"" + pastaNoArgumento + "\"", argumentos);
                        Assert.Equal(pastaConfig, Path.GetFullPath(pastaNoArgumento));
                        Assert.Contains("A=\"" + contexto.ArquivoAutorizado + "\"", argumentos);
                        Assert.Equal(xmlAutorizado, File.ReadAllText(arquivo));
                        acionamentos++;
                    });
                }

                fixture.Executar(contexto.ArquivoEnvio, (xml, configuracao) =>
                {
                    transmissoes++;
                    return xmlAutorizado;
                }, Acionar);
                UniDanfeNfsePendente.Reprocessar(contexto.Empresa, Acionar);

                Assert.Equal(1, transmissoes);
                Assert.Equal(1, acionamentos);
                Assert.False(File.Exists(contexto.ArquivoEnvio));
                Assert.Equal(xmlAutorizado, File.ReadAllText(contexto.ArquivoRetorno));
                Assert.Equal(xmlAutorizado, File.ReadAllText(contexto.ArquivoAutorizado));
            }
        }

        [Theory]
        [InlineData(3550308)]
        [InlineData(1001058)]
        public void DeveRecusarDecisaoJudicialNoFluxoDeDpsComum(int municipio)
        {
            using (var contexto = new NFSeNacionalTestContext(municipio))
            {
                var xml = NFSeNacionalTestContext.XmlAutorizado.Replace("<cStat>100</cStat>", "<nNFSe>1</nNFSe>");
                File.WriteAllText(contexto.ArquivoEnvio, xml);
                var transmissoes = 0;
                fixture.Executar(contexto.ArquivoEnvio, (documento, configuracao) =>
                {
                    transmissoes++;
                    return NFSeNacionalTestContext.XmlAutorizado;
                });

                Assert.Equal(0, transmissoes);
                Assert.Contains("decisão judicial", File.ReadAllText(contexto.ArquivoRetornoErro));
                Assert.False(File.Exists(contexto.ArquivoRetorno));
                Assert.Equal(xml, File.ReadAllText(Path.Combine(contexto.Empresa.PastaXmlErro, Path.GetFileName(contexto.ArquivoEnvio))));
            }
        }

        private static string Prefixar(string conteudo)
        {
            var xml = new XmlDocument();
            xml.LoadXml(conteudo);
            foreach (XmlElement elemento in xml.GetElementsByTagName("*", Ns))
            {
                elemento.Prefix = "n";
            }
            xml.DocumentElement.RemoveAttribute("xmlns");
            return xml.OuterXml;
        }
    }
}
