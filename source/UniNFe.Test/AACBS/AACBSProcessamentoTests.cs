using NFe.Components;
using NFe.Service;
using NFe.Settings;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Unimake.Business.DFe.Servicos;
using Xunit;

namespace UniNFe.Test.AACBS
{
    [Collection("AACBS Serial")]
    public class AACBSProcessamentoTests : AACBSTestFixture
    {
        public static IEnumerable<object[]> Operacoes()
        {
            yield return new object[] { "debitos-0001", "consultar-debitos", Servicos.AACBSConsultarDebitos, "erp-ped-001-env" };
            yield return new object[] { "creditos-0001", "consultar-creditos", Servicos.AACBSConsultarCreditos, "erp-" };
            yield return new object[] { "pagamentos-0001", "consultar-pagamentos", Servicos.AACBSConsultarPagamentos, "erp-pagamentos-env-ret" };
            yield return new object[] { "recolhimentos-0001", "consultar-recolhimentos", Servicos.AACBSConsultarRecolhimentos, "erp-recolhimentos-ped-env" };
            yield return new object[] { "creditos-0002", "consultar-situacao-solicitacao", Servicos.AACBSConsultarSituacaoSolicitacao, "erp-enviando" };
            yield return new object[] { "creditos-0003", "consultar-link-download", Servicos.AACBSConsultarLinkDownload, "erp-ped-sit.xml-historico" };
            yield return new object[] { "debitos-0004", "baixar-arquivo", Servicos.AACBSBaixarArquivoRetorno, "pedido-ret" };
            yield return new object[] { "creditos-0004", "baixar-arquivo", Servicos.AACBSBaixarArquivoRetorno, "erp-ret-ped-1-env" };
            yield return new object[] { "rad-0001", "gerar-darf-adquirente", Servicos.AACBSGerarDarfAdquirente, "erp-ped-rad-ret" };
            yield return new object[] { "rad-parcial-0001", "gerar-darf-adquirente", Servicos.AACBSGerarDarfAdquirente, "erp-rad-parcial-env" };
            yield return new object[] { "pcont-0001", "gerar-darf-contribuinte", Servicos.AACBSGerarDarfContribuinte, "erp-env-pcont-ret" };
            yield return new object[] { "pcont-parcial-0001", "gerar-darf-contribuinte", Servicos.AACBSGerarDarfContribuinte, "erp-pcont-parcial-ped" };
            foreach (var familia in new[] { "rad", "pcont", "pagamentos", "recolhimentos" })
            {
                yield return new object[] { familia + "-0002", "consultar-situacao-solicitacao", Servicos.AACBSConsultarSituacaoSolicitacao, "erp-" + familia + "-situacao-ret" };
                yield return new object[] { familia + "-0003", "consultar-link-download", Servicos.AACBSConsultarLinkDownload, "erp-" + familia + "-link-env" };
                yield return new object[] { familia + "-0004", "baixar-arquivo", Servicos.AACBSBaixarArquivoRetorno, "erp-" + familia + "-download-ret" };
            }
        }

        [Theory]
        [MemberData(nameof(Operacoes))]
        public void DispatcherExecutaSomenteATarefaSolicitadaEPreservaXmlENome(
            string modelo, string operacao, Servicos servico, string identificador)
        {
            var sufixo = "-ped-aacbs-" + operacao + ".xml";
            var entrada = File.ReadAllText(AACBSModelosTests.Caminho(modelo + sufixo));
            var retorno = File.ReadAllText(AACBSModelosTests.Caminho(modelo + "-ret" + sufixo, true));
            using (var contexto = new Contexto(identificador + sufixo.ToUpperInvariant(), entrada))
            {
                contexto.Responder = () => retorno;
                contexto.Empresa.GravarRetornoTXTNFe = true;
                contexto.Empresa.FTPAtivo = true;
                contexto.Empresa.XMLDanfeMonNFe = true;
                contexto.Empresa.XMLDanfeMonProcNFe = true;
                contexto.Empresa.ErrosUniNFe = true;
                contexto.Empresa.tpEmis = (int)TipoEmissao.ContingenciaOffLine;

                ProcessarArquivo(contexto.ArquivoEnvio);

                var chamada = Assert.Single(contexto.Chamadas);
                Assert.Equal(servico, chamada.Servico);
                Assert.Equal(entrada, chamada.Xml);
                Assert.Equal(TipoDFe.AACBS, chamada.Configuracao.TipoDFe);
                Assert.Equal(TipoAmbiente.Producao, chamada.Configuracao.TipoAmbiente);
                Assert.Equal(2, contexto.Empresa.AmbienteCodigo);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(identificador + "-ret" + sufixo, Path.GetFileName(arquivo));
                Assert.Equal(retorno, File.ReadAllText(arquivo));
                Assert.False(File.Exists(contexto.ArquivoEnvio));
                Assert.Empty(Directory.GetFiles(contexto.PastaTemporaria, "*.pdf", SearchOption.AllDirectories));
                Assert.Empty(Directory.GetFiles(contexto.Empresa.PastaXmlEnviado, "*", SearchOption.AllDirectories));
            }
        }

        [Theory]
        [MemberData(nameof(Operacoes))]
        public void FalhaNaFronteiraDaDllRetornaErroLocalSemDadosSensiveis(
            string modelo, string operacao, Servicos servico, string identificador)
        {
            var sufixo = "-ped-aacbs-" + operacao + ".xml";
            var entrada = File.ReadAllText(AACBSModelosTests.Caminho(modelo + sufixo));
            const string segredoFalha = "HTTPS-SINTÉTICA-SEGREDO-TÍQUETE";
            using (var contexto = new Contexto(identificador + sufixo, entrada))
            {
                contexto.Responder = () => throw new TimeoutException(segredoFalha);

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Equal(servico, Assert.Single(contexto.Chamadas).Servico);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(identificador + "-ret-ped-aacbs-" + operacao + ".err", Path.GetFileName(arquivo));
                var erro = File.ReadAllText(arquivo);
                Assert.Contains("AACBS", erro);
                Assert.Equal(servico == Servicos.AACBSConsultarDebitos || servico == Servicos.AACBSConsultarCreditos ||
                    servico == Servicos.AACBSConsultarPagamentos || servico == Servicos.AACBSConsultarRecolhimentos ||
                    servico == Servicos.AACBSGerarDarfAdquirente || servico == Servicos.AACBSGerarDarfContribuinte,
                    erro.Contains("ResultadoIndeterminado|true"));
                Assert.DoesNotContain(segredoFalha, erro);
                Assert.DoesNotContain(ClientSecret, erro);
                Assert.DoesNotContain(ClientID, erro);
                var log = File.ReadAllText(Assert.Single(Directory.GetFiles(Propriedade.PastaLog, "*.log")));
                Assert.Contains("AACBS", log);
                Assert.DoesNotContain(segredoFalha, log);
                Assert.DoesNotContain(ClientSecret, log);
                Assert.DoesNotContain(ClientID, log);
            }
        }

        [Theory]
        [InlineData("PENDENTE", "")]
        [InlineData("EM_PROCESSAMENTO", "")]
        [InlineData("CONCLUIDA", "")]
        [InlineData("ERRO", "<codigoErro>PROCESSAMENTO_SINTETICO</codigoErro><mensagemErro> Falha é sintética&#xD;&#xA;  linha dois </mensagemErro>")]
        [InlineData("EXPIRADA", "<codigoErro>EXPIRACAO_SINTETICA</codigoErro><mensagemErro>Já expirou</mensagemErro>")]
        public void SituacaoERetornoFiscalSaoEntreguesSemEncadeamento(string situacao, string complemento)
        {
            using (var contexto = new Contexto("erp-ped-aacbs-consultar-situacao-solicitacao.xml", PedidoSituacao()))
            {
                var retorno = Situacao(situacao, complemento);
                contexto.Responder = () => retorno;
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Equal(Servicos.AACBSConsultarSituacaoSolicitacao, Assert.Single(contexto.Chamadas).Servico);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(".xml", Path.GetExtension(arquivo));
                Assert.Equal(retorno, File.ReadAllText(arquivo));
                if (situacao == "ERRO")
                {
                    var texto = XDocument.Load(arquivo).Root.Element(AACBSModelosTests.Ns + "mensagemErro").Value;
                    Assert.Equal(" Falha é sintética\r\n  linha dois ", texto);
                }
            }
        }

        [Fact]
        public void UrlEMomentoDeExpiracaoSaoPreservadosComPrecisao()
        {
            var entrada = Xml("consultarLinkDownload", "<tiqueteSolicitacao>  TÍQUETE &#xD;&#xA; SINTÉTICO  </tiqueteSolicitacao>");
            var retorno = Xml("retConsultarLinkDownload",
                "<urlAssinada>https://example.com/a%2Fb?teste=a%2Bb&amp;v=2</urlAssinada>" +
                "<urlAssinadaExpiraEm>2028-02-29T23:59:59.123456799-03:00</urlAssinadaExpiraEm>");
            using (var contexto = new Contexto("id-ped-aacbs-consultar-link-download.xml", entrada))
            {
                contexto.Responder = () => retorno;
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Equal(entrada, Assert.Single(contexto.Chamadas).Xml);
                Assert.Equal(retorno, File.ReadAllText(Assert.Single(Directory.GetFiles(contexto.PastaRetorno))));
            }
        }

        [Fact]
        public void RetornoFiscalDeErroNaAberturaContinuaXmlESemReenvio()
        {
            var retorno = Xml("retConsultarDebitos",
                "<codigoErro>NAO_AUTORIZADO_SINTETICO</codigoErro><mensagemErro>Falha HTTP 401 sintética.</mensagemErro>");
            using (var contexto = new Contexto("id-ped-aacbs-consultar-debitos.xml", Abertura()))
            {
                contexto.Responder = () => retorno;
                ProcessarArquivo(contexto.ArquivoEnvio);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(".xml", Path.GetExtension(arquivo));
                Assert.Equal(retorno, File.ReadAllText(arquivo));

                File.WriteAllText(contexto.ArquivoEnvio, Abertura());
                ProcessarArquivo(contexto.ArquivoEnvio);
                Assert.Single(contexto.Chamadas);
                Assert.Equal(retorno, File.ReadAllText(arquivo));
            }
        }

        [Fact]
        public void FalhaDeAutenticacaoInternaGeraErroSanitizadoSemRepetirAbertura()
        {
            const string segredo = "CLIENT_SECRET_DE_TESTE";
            using (var contexto = new Contexto("id-ped-aacbs-consultar-debitos.xml", Abertura()))
            {
                contexto.Responder = () => throw new InvalidOperationException("AACBS Autenticar: " + segredo);
                ProcessarArquivo(contexto.ArquivoEnvio);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(".err", Path.GetExtension(arquivo));
                var erro = File.ReadAllText(arquivo);
                Assert.Contains("Categoria|Autenticação", erro);
                Assert.DoesNotContain(segredo, erro);
                Assert.DoesNotContain("access_token", erro);

                File.WriteAllText(contexto.ArquivoEnvio, Abertura());
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Single(contexto.Chamadas);
                Assert.Equal(erro, File.ReadAllText(arquivo));
            }
        }

        [Theory]
        [InlineData("")]
        [InlineData("<incompativel />")]
        [InlineData("<erroLocal><codigo>SEM_RETORNO</codigo><mensagem>CAMPO-SENSIVEL-SINTETICO</mensagem></erroLocal>")]
        public void AusenciaOuIncompatibilidadeDeRetornoGeraErr(string conteudo)
        {
            using (var contexto = new Contexto("id-ped-aacbs-consultar-debitos.xml", Abertura()))
            {
                contexto.Responder = () => string.IsNullOrEmpty(conteudo)
                    ? null : Xml("retConsultarDebitos", conteudo);
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Single(contexto.Chamadas);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal("id-ret-ped-aacbs-consultar-debitos.err", Path.GetFileName(arquivo));
                Assert.DoesNotContain("CAMPO-SENSIVEL-SINTETICO", File.ReadAllText(arquivo));
            }
        }

        public static IEnumerable<object[]> TiposAplicativo() => Enum.GetValues(typeof(TipoAplicativo)).Cast<TipoAplicativo>()
            .Where(tipo => tipo != TipoAplicativo.Nulo).Select(tipo => new object[] { tipo });

        [Theory]
        [MemberData(nameof(TiposAplicativo))]
        public void IntegracaoDisponivelParaTipoPrincipalEmHomologacao(TipoAplicativo tipo)
        {
            using (var contexto = new Contexto("erp-ped-aacbs-consultar-situacao-solicitacao.xml", PedidoSituacao(), tipo))
            {
                contexto.Responder = () => Situacao("CONCLUIDA");
                ProcessarArquivo(contexto.ArquivoEnvio);

                var configuracao = Assert.Single(contexto.Chamadas).Configuracao;
                Assert.Equal(ClientID, configuracao.ClientID);
                Assert.Equal(ClientSecret, configuracao.ClientSecret);
                Assert.Equal(TipoAmbiente.Producao, configuracao.TipoAmbiente);
                Assert.False(configuracao.HasProxy);
                Assert.Null(configuracao.CertificadoDigital);
                Assert.Equal(2, contexto.Empresa.AmbienteCodigo);
                Assert.Equal(tipo, contexto.Empresa.Servico);
            }
        }

        [Theory]
        [InlineData("creditos-0002", "consultar-situacao-solicitacao", Servicos.AACBSConsultarSituacaoSolicitacao)]
        [InlineData("pagamentos-0001", "consultar-pagamentos", Servicos.AACBSConsultarPagamentos)]
        [InlineData("recolhimentos-0001", "consultar-recolhimentos", Servicos.AACBSConsultarRecolhimentos)]
        public void MesmaIdentificacaoEmTiposDiferentesUsaCredenciaisDaPastaETempDaEmpresa(
            string modelo, string operacao, Servicos servico)
        {
            var sufixo = "-ped-aacbs-" + operacao + ".xml";
            var nome = "erp" + sufixo;
            var pedido = File.ReadAllText(AACBSModelosTests.Caminho(modelo + sufixo));
            var resposta = File.ReadAllText(AACBSModelosTests.Caminho(modelo + "-ret" + sufixo, true));
            using (var contexto = new Contexto(nome, pedido))
            {
                var outraEmpresa = contexto.AdicionarEmpresa(TipoAplicativo.Nfse);
                outraEmpresa.AACBSClientID = "id-sintetico-outra";
                outraEmpresa.AACBSClientSecret = "segredo-sintetico-outra";
                RegistrarOrigemSintetica(outraEmpresa, pedido);
                Assert.Equal(contexto.Empresa.CNPJ, outraEmpresa.CNPJ);
                contexto.Responder = () => resposta;
                var arquivo = Path.Combine(outraEmpresa.PastaXmlEnvio, "Temp", nome);
                File.WriteAllText(arquivo, pedido);

                ProcessarArquivo(contexto.ArquivoEnvio);
                ProcessarArquivo(arquivo, 1);

                Assert.Collection(contexto.Chamadas,
                    chamada =>
                    {
                        Assert.Equal(servico, chamada.Servico);
                        Assert.Equal(ClientID, chamada.Configuracao.ClientID);
                        Assert.Equal(ClientSecret, chamada.Configuracao.ClientSecret);
                    },
                    chamada =>
                    {
                        Assert.Equal(servico, chamada.Servico);
                        Assert.Equal(outraEmpresa.AACBSClientID, chamada.Configuracao.ClientID);
                        Assert.Equal(outraEmpresa.AACBSClientSecret, chamada.Configuracao.ClientSecret);
                    });
                Assert.NotSame(contexto.Chamadas[0].Configuracao, contexto.Chamadas[1].Configuracao);
                Assert.Single(Directory.GetFiles(contexto.PastaRetorno, "*.xml"));
                Assert.Single(Directory.GetFiles(outraEmpresa.PastaXmlRetorno, "*.xml"));
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void EnvioSobrepostoAContingenciaRejeitaNaEmpresaDonaDoEnvio(bool reconciliar)
        {
            const string nome = "conflito-ped-aacbs-consultar-situacao-solicitacao.xml";
            const string retorno = "conflito-ret-ped-aacbs-consultar-situacao-solicitacao.err";
            using (var contexto = new Contexto(nome, PedidoSituacao()))
            {
                var donaEnvio = contexto.AdicionarEmpresa(TipoAplicativo.Nfse);
                donaEnvio.PastaXmlEnvio = contexto.Empresa.PastaContingencia;
                var origem = reconciliar ? Path.Combine(donaEnvio.PastaXmlEnvio, "Temp") : donaEnvio.PastaXmlEnvio;
                Directory.CreateDirectory(origem);
                var arquivo = Path.Combine(origem, nome);
                File.WriteAllText(arquivo, PedidoSituacao());

                if (reconciliar)
                {
                    Processar.ReconciliarPedidoAACBS(-1, arquivo);
                }
                else
                {
                    ProcessarArquivo(arquivo);
                }

                Assert.Empty(contexto.Chamadas);
                Assert.Empty(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Empty(Directory.GetFiles(contexto.Empresa.PastaXmlErro));
                var erro = File.ReadAllText(Path.Combine(donaEnvio.PastaXmlRetorno, retorno));
                Assert.Contains("Categoria|Origem", erro);
                Assert.Contains("origens incompatíveis", erro);
                Assert.True(File.Exists(Path.Combine(donaEnvio.PastaXmlErro, nome)));
                Assert.False(File.Exists(arquivo));
            }
        }

        [Theory]
        [InlineData(true, false)]
        [InlineData(false, true)]
        [InlineData(false, false)]
        public void OrigemSemEmpresaUnicaConservaPedidoSemPublicarEmOutroCadastro(bool pastasReservadas, bool habilitado)
        {
            const string nome = "conflito-ped-aacbs-consultar-situacao-solicitacao.xml";
            using (var contexto = new Contexto(nome, PedidoSituacao()))
            {
                var outra = contexto.AdicionarEmpresa(TipoAplicativo.Nfse);
                contexto.Empresa.AACBSHabilitado = outra.AACBSHabilitado = habilitado;
                var pasta = pastasReservadas ? contexto.Empresa.PastaContingencia : contexto.Empresa.PastaXmlEnvio;
                if (pastasReservadas)
                {
                    outra.PastaValidar = pasta;
                }
                else
                {
                    outra.PastaXmlEnvio = pasta;
                }

                var temporario = Path.Combine(pasta, "Temp");
                Directory.CreateDirectory(temporario);
                var arquivo = Path.Combine(temporario, nome);
                File.WriteAllText(arquivo, PedidoSituacao());

                ProcessarArquivo(arquivo);
                Processar.ReconciliarPedidoAACBS(-1, arquivo);

                Assert.Empty(contexto.Chamadas);
                Assert.Empty(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Empty(Directory.GetFiles(outra.PastaXmlRetorno));
                Assert.Empty(Directory.GetFiles(contexto.Empresa.PastaXmlErro));
                Assert.Empty(Directory.GetFiles(outra.PastaXmlErro));
                Assert.True(File.Exists(arquivo));
            }
        }

        [Fact]
        public void MesmaEmpresaProcessaAacbsEGeracaoDeChaveEBoletoUMessenger()
        {
            const string nome = "erp-ped-aacbs-consultar-situacao-solicitacao.xml";
            using (var contexto = new Contexto(nome, PedidoSituacao()))
            {
                contexto.Responder = () => Situacao("CONCLUIDA");
                var chave = Path.Combine(contexto.Empresa.PastaXmlEnvio, "fiscal-gerar-chave.xml");
                var boleto = Path.Combine(contexto.Empresa.PastaXmlEnvio, "financeiro-BoletoRegistrar.xml");
                var mensagem = Path.Combine(contexto.Empresa.PastaXmlEnvio, "suporte-mb.xml");
                File.WriteAllText(chave, "<gerarChave><UF>41</UF><tpEmis>1</tpEmis><nNF>104</nNF>" +
                    "<cNF>12345678</cNF><serie>1</serie><AAMM>2811</AAMM><CNPJ>" + CnpjMatriz + "</CNPJ><mod>55</mod></gerarChave>");
                File.WriteAllText(boleto, "<BoletoRegistrar />");
                File.WriteAllText(mensagem, "<uMessenger />");

                ProcessarArquivo(contexto.ArquivoEnvio);
                ProcessarArquivo(chave);
                // Sem credenciais de eBank e sem elemento SendTextMessage, os dois serviços retornam
                // seus próprios erros locais antes de qualquer comunicação com seus provedores.
                ProcessarArquivo(boleto);
                ProcessarArquivo(mensagem);

                Assert.Single(contexto.Chamadas);
                var fiscal = XDocument.Load(Path.Combine(contexto.PastaRetorno, "fiscal-ret-gerar-chave.xml")).Root;
                Assert.Equal("retGerarChave", fiscal.Name.LocalName);
                Assert.Equal(44, fiscal.Element("chaveNFe").Value.Length);
                var respostaBoleto = XDocument.Load(Path.Combine(contexto.PastaRetorno, "financeiro-ret-BoletoRegistrar.xml")).Root;
                Assert.Equal("BoletoRegistrarResponse", respostaBoleto.Name.LocalName);
                Assert.Equal("999", (string)respostaBoleto.Element("Status"));
                var respostaMensagem = XDocument.Load(Path.Combine(contexto.PastaRetorno, "suporte-ret-mb.xml")).Root;
                Assert.Equal("uMessengerResponse", respostaMensagem.Name.LocalName);
                Assert.Contains(respostaMensagem.Descendants("Status"), status => status.Value == "999");
            }
        }

        [Theory]
        [InlineData("creditos-0002", "consultar-situacao-solicitacao", false, false)]
        [InlineData("creditos-0002", "consultar-situacao-solicitacao", true, false)]
        [InlineData("creditos-0002", "consultar-situacao-solicitacao", true, true)]
        [InlineData("pagamentos-0001", "consultar-pagamentos", false, false)]
        [InlineData("recolhimentos-0001", "consultar-recolhimentos", true, false)]
        [InlineData("pagamentos-0001", "consultar-pagamentos", true, true)]
        public void ProxyUsaConfiguracaoGlobalPorExecucao(string modelo, string operacao, bool proxy, bool automatico)
        {
            var sufixo = "-ped-aacbs-" + operacao + ".xml";
            var pedido = File.ReadAllText(AACBSModelosTests.Caminho(modelo + sufixo));
            var resposta = File.ReadAllText(AACBSModelosTests.Caminho(modelo + "-ret" + sufixo, true));
            using (var contexto = new Contexto("erp" + sufixo, pedido))
            {
                ConfiguracaoApp.Proxy = proxy;
                ConfiguracaoApp.DetectarConfiguracaoProxyAuto = automatico;
                ConfiguracaoApp.ProxyServidor = "proxy.example.com";
                ConfiguracaoApp.ProxyPorta = 8080;
                ConfiguracaoApp.ProxyUsuario = "proxy-sintetico";
                ConfiguracaoApp.ProxySenha = "senha-sintetica";
                contexto.Responder = () => resposta;

                ProcessarArquivo(contexto.ArquivoEnvio);

                var configuracao = Assert.Single(contexto.Chamadas).Configuracao;
                Assert.Equal(proxy, configuracao.HasProxy);
                Assert.Equal(automatico, configuracao.ProxyAutoDetect);
                Assert.Equal(proxy && !automatico ? "proxy.example.com" : null, configuracao.ProxyServer);
                Assert.Equal(proxy && !automatico ? 8080 : 0, configuracao.ProxyPort);
                Assert.Equal(proxy ? "proxy-sintetico" : null, configuracao.ProxyUser);
                Assert.Equal(proxy ? "senha-sintetica" : null, configuracao.ProxyPassword);
            }
        }
    }
}
