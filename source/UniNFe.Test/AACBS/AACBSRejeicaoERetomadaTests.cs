using NFe.Components;
using NFe.Service;
using NFe.Service.AACBS;
using NFe.Settings;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using Xunit;

namespace UniNFe.Test.AACBS
{
    [Collection("AACBS Serial")]
    public class AACBSRejeicaoERetomadaTests : AACBSTestFixture
    {
        private const string PedidoDebitos = "erp-ped-aacbs-consultar-debitos.xml";
        private const string RetornoDebitos = "erp-ret-ped-aacbs-consultar-debitos.xml";
        private const string ErroDebitos = "erp-ret-ped-aacbs-consultar-debitos.err";
        private const string PedidoBaixar = "pedido-ret-ped-aacbs-baixar-arquivo.xml";
        private const string ErroBaixar = "pedido-ret-ret-ped-aacbs-baixar-arquivo.err";
        private const string SegredoExcecao = "DADO-SENSÍVEL-DE-TESTE";

        public static IEnumerable<object[]> IntegridadeDasAberturas()
        {
            foreach (var servico in new[] { Servicos.AACBSConsultarDebitos, Servicos.AACBSConsultarPagamentos,
                Servicos.AACBSConsultarRecolhimentos, Servicos.AACBSGerarDarfAdquirente, Servicos.AACBSGerarDarfContribuinte })
            {
                foreach (var estado in new[] { "integro", "truncado", "alterado", "confirmado-alterado", "confirmado-cabecalho-truncado" })
                {
                    yield return new object[] { servico, estado };
                }
            }
        }

        private static (string NomePedido, string Pedido, string NomeRetorno, string Retorno, string NomeErro) ModeloAbertura(Servicos servico)
        {
            var extensao = AACBSArquivos.Extensao(servico);
            string exemplo;
            switch (servico)
            {
                case Servicos.AACBSConsultarDebitos: exemplo = "debitos-0001"; break;
                case Servicos.AACBSConsultarPagamentos: exemplo = "pagamentos-0001"; break;
                case Servicos.AACBSConsultarRecolhimentos: exemplo = "recolhimentos-0001"; break;
                case Servicos.AACBSGerarDarfAdquirente: exemplo = "rad-0001"; break;
                case Servicos.AACBSGerarDarfContribuinte: exemplo = "pcont-0001"; break;
                default: throw new ArgumentOutOfRangeException(nameof(servico));
            }
            return ("erp" + extensao.EnvioXML, File.ReadAllText(AACBSModelosTests.Caminho(exemplo + extensao.EnvioXML)),
                "erp" + extensao.RetornoXML, File.ReadAllText(AACBSModelosTests.Caminho(exemplo + extensao.RetornoXML, true)),
                "erp" + extensao.RetornoERR);
        }

        [Theory]
        [InlineData("<")]
        [InlineData("<retBaixarArquivoRetorno xmlns=\"http://www.unimake.com.br/dfe/aacbs\" versao=\"1.00\" />")]
        [InlineData("<baixarArquivoRetorno xmlns=\"urn:teste\" versao=\"1.00\" />")]
        [InlineData("<baixarArquivoRetorno xmlns=\"http://www.unimake.com.br/dfe/aacbs\" versao=\"2.00\" />")]
        [InlineData("<consultarDebitos xmlns=\"http://www.unimake.com.br/dfe/aacbs\" versao=\"1.00\"><cnpj>00000001</cnpj></consultarDebitos>")]
        [InlineData("<!DOCTYPE baixarArquivoRetorno [<!ENTITY sintese 'LOCAL'>]><baixarArquivoRetorno>&sintese;</baixarArquivoRetorno>")]
        public void XmlMalformadoOuComContratoDivergenteFalhaAntesDoTransporte(string conteudo)
        {
            using (var contexto = new Contexto(PedidoBaixar, conteudo))
            {
                contexto.Empresa.AmbienteCodigo = 1;
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(ErroBaixar, Path.GetFileName(arquivo));
            }
        }

        [Theory]
        [InlineData("debitos")]
        [InlineData("DARF_DESCONHECIDO")]
        public void DownloadRejeitaFamiliasForaDoContrato(string familia)
        {
            var conteudo = Xml("baixarArquivoRetorno", "<tipoConsulta>" + familia + "</tipoConsulta>" +
                "<cnpj>00000001</cnpj><tiqueteSolicitacao>TÍQUETE SINTÉTICO</tiqueteSolicitacao>" +
                "<urlAssinada>https://example.com/resultado?teste=sim</urlAssinada>");
            using (var contexto = new Contexto(PedidoBaixar, conteudo))
            {
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                Assert.True(File.Exists(Path.Combine(contexto.PastaRetorno, ErroBaixar)));
            }
        }

        [Theory]
        [InlineData("debitos", "creditos")]
        [InlineData("rad", "pcont")]
        [InlineData("pcont", "rad")]
        [InlineData("rad", "debitos")]
        [InlineData("pcont", "creditos")]
        [InlineData("debitos", "rad")]
        [InlineData("creditos", "pcont")]
        [InlineData("pagamentos", "recolhimentos")]
        [InlineData("recolhimentos", "pagamentos")]
        public void DownloadRejeitaEnvelopeDeFamiliaDiferenteDaSolicitada(string pedidoFamilia, string retornoFamilia)
        {
            var pedido = File.ReadAllText(AACBSModelosTests.Caminho(pedidoFamilia + "-0004-ped-aacbs-baixar-arquivo.xml"));
            var retorno = File.ReadAllText(AACBSModelosTests.Caminho(retornoFamilia + "-0004-ret-ped-aacbs-baixar-arquivo.xml", true));
            using (var contexto = new Contexto(PedidoBaixar, pedido))
            {
                contexto.Responder = () => retorno;
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Single(contexto.Chamadas);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(ErroBaixar, Path.GetFileName(arquivo));
                Assert.Contains("Categoria|Retorno", File.ReadAllText(arquivo));
            }
        }

        [Theory]
        [InlineData(Servicos.AACBSConsultarDebitos, "00000001000136")]
        [InlineData(Servicos.AACBSConsultarDebitos, "00000002")]
        [InlineData(Servicos.AACBSConsultarPagamentos, "00000001000136")]
        [InlineData(Servicos.AACBSConsultarPagamentos, "00000002")]
        [InlineData(Servicos.AACBSConsultarRecolhimentos, "０００００００１")]
        [InlineData(Servicos.AACBSConsultarRecolhimentos, "00000002")]
        public void AberturaExigeBaseOitoConfiguradaParaEmpresaDonaDaPasta(Servicos servico, string baseCnpj)
        {
            var modelo = ModeloAbertura(servico);
            var pedido = modelo.Pedido.Replace("<cnpj>00000001</cnpj>", "<cnpj>" + baseCnpj + "</cnpj>");
            Assert.NotEqual(modelo.Pedido, pedido);
            using (var contexto = new Contexto(modelo.NomePedido, pedido))
            {
                contexto.AdicionarEmpresa(TipoAplicativo.Nfse).AACBSCnpjMatriz = "00000002000180";
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                Assert.Contains("Categoria|Arquivo", File.ReadAllText(Path.Combine(contexto.PastaRetorno, modelo.NomeErro)));
            }
        }

        [Theory]
        [InlineData(Servicos.AACBSConsultarPagamentos, "consultarRecolhimentos", AACBSArquivos.NamespaceXml, "1.00")]
        [InlineData(Servicos.AACBSConsultarPagamentos, "consultarPagamentos", "urn:teste", "1.00")]
        [InlineData(Servicos.AACBSConsultarPagamentos, "consultarPagamentos", AACBSArquivos.NamespaceXml, "2.00")]
        [InlineData(Servicos.AACBSConsultarRecolhimentos, "consultarPagamentos", AACBSArquivos.NamespaceXml, "1.00")]
        [InlineData(Servicos.AACBSConsultarRecolhimentos, "consultarRecolhimentos", "urn:teste", "1.00")]
        [InlineData(Servicos.AACBSConsultarRecolhimentos, "consultarRecolhimentos", AACBSArquivos.NamespaceXml, "2.00")]
        public void AberturaRecusaRaizNamespaceOuVersaoIncorretos(Servicos servico, string raiz, string ns, string versao)
        {
            var extensao = AACBSArquivos.Extensao(servico);
            var pedido = "<" + raiz + " xmlns=\"" + ns + "\" versao=\"" + versao +
                "\"><cnpj>00000001</cnpj></" + raiz + ">";
            using (var contexto = new Contexto("id" + extensao.EnvioXML, pedido))
            {
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                var retorno = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal("id" + extensao.RetornoERR, Path.GetFileName(retorno));
                Assert.Contains("Categoria|Arquivo", File.ReadAllText(retorno));
            }
        }

        [Theory]
        [InlineData("autenticar", "autenticar")]
        [InlineData("nova-consulta", "novaConsulta")]
        public void OperacoesIndisponiveisSaoRejeitadasLocalmente(string sufixo, string raiz)
        {
            using (var contexto = new Contexto("erp-ped-aacbs-" + sufixo + ".xml", Xml(raiz, "")))
            {
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(".err", Path.GetExtension(arquivo));
                Assert.DoesNotContain("access_token", File.ReadAllText(arquivo));
                Assert.DoesNotContain("ret-ped-aacbs", Path.GetFileName(arquivo));
            }
        }

        [Theory]
        [InlineData("consultar-debitos")]
        [InlineData("consultar-pagamentos")]
        [InlineData("consultar-recolhimentos")]
        [InlineData("gerar-darf-adquirente")]
        [InlineData("gerar-darf-contribuinte")]
        public void MesmoComOpcoesGenericasTxtNaoPassaAoConversor(string operacao)
        {
            using (var contexto = new Contexto("erp-ped-aacbs-" + operacao + ".txt", "A|4.00"))
            {
                contexto.Empresa.GravarRetornoTXTNFe = true;
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal("erp-ret-ped-aacbs-" + operacao + ".err", Path.GetFileName(arquivo));
                Assert.Contains("AACBS", File.ReadAllText(arquivo));
            }
        }

        [Theory]
        [InlineData("")]
        [InlineData("<!DOCTYPE consultarDebitos [<!ENTITY sintetico 'TESTE'>]>")]
        public void NamespaceAACBSUsandoSufixoNFeNaoPassaParaOutroDFe(string dtd)
        {
            using (var contexto = new Contexto("erp-ped-sta.xml", dtd + Abertura()))
            {
                Assert.True(AACBSArquivos.IdentificarXml(contexto.ArquivoEnvio));
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(".err", Path.GetExtension(arquivo));
                Assert.Contains("AACBS", File.ReadAllText(arquivo));
            }
        }

        [Theory]
        [InlineData("envio")]
        [InlineData("temp")]
        public void PrefixosXmlEDocumentosCodificadosSaoAceitosEmProducao(string origem)
        {
            var xml = "<?xml version=\"1.0\" encoding=\"utf-16\"?>\r\n" +
                "<aacbs:consultarSituacaoSolicitacao xmlns:aacbs=\"" + AACBSModelosTests.NamespaceAACBS + "\" versao=\"1.00\">\r\n" +
                "  <aacbs:tiqueteSolicitacao>TÍQUETE SINTÉTICO</aacbs:tiqueteSolicitacao>\r\n</aacbs:consultarSituacaoSolicitacao>";
            const string nome = "erp-ped-aacbs-consultar-situacao-solicitacao.xml";
            using (var contexto = new Contexto(nome, ""))
            {
                contexto.Empresa.AmbienteCodigo = 1;
                RegistrarOrigemSintetica(contexto.Empresa, xml);
                contexto.Responder = () => Situacao("PENDENTE");
                File.Delete(contexto.ArquivoEnvio);
                var arquivo = origem == "temp"
                    ? Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", nome)
                    : contexto.ArquivoEnvio;
                File.WriteAllText(arquivo, xml, Encoding.Unicode);

                ProcessarArquivo(arquivo);

                Assert.Equal(xml, Assert.Single(contexto.Chamadas).Xml);
                Assert.Single(Directory.GetFiles(contexto.PastaRetorno, "*.xml"));
            }
        }

        [Theory]
        [InlineData("geral", "debitos", "consultar-debitos")]
        [InlineData("geral-temp", "debitos", "consultar-debitos")]
        [InlineData("lote", "debitos", "consultar-debitos")]
        [InlineData("contingencia", "debitos", "consultar-debitos")]
        [InlineData("validar", "debitos", "consultar-debitos")]
        [InlineData("simulada", "debitos", "consultar-debitos")]
        [InlineData("geral", "rad", "gerar-darf-adquirente")]
        [InlineData("lote", "rad", "gerar-darf-adquirente")]
        [InlineData("geral-temp", "pcont", "gerar-darf-contribuinte")]
        [InlineData("validar", "pcont", "gerar-darf-contribuinte")]
        [InlineData("contingencia", "pcont", "gerar-darf-contribuinte")]
        [InlineData("geral-temp", "pagamentos", "consultar-pagamentos")]
        [InlineData("lote", "pagamentos", "consultar-pagamentos")]
        [InlineData("validar", "recolhimentos", "consultar-recolhimentos")]
        [InlineData("contingencia", "recolhimentos", "consultar-recolhimentos")]
        public void SomenteEnvioETempDaPropriaEmpresaPodemSubmeterAACBS(string origem, string familia, string operacao)
        {
            var sufixo = "-ped-aacbs-" + operacao;
            var nome = "erp" + sufixo + ".xml";
            var pedido = File.ReadAllText(AACBSModelosTests.Caminho(familia + "-0001" + sufixo + ".xml"));
            using (var contexto = new Contexto(nome, pedido))
            {
                var pasta = contexto.PastaTemporaria;
                var retorno = contexto.PastaRetorno;
                switch (origem)
                {
                    case "geral":
                    case "geral-temp":
                        pasta = origem == "geral" ? Propriedade.PastaGeral : Propriedade.PastaGeralTemporaria;
                        retorno = Propriedade.PastaGeralRetorno;
                        break;
                    case "lote": pasta = contexto.Empresa.PastaXmlEmLote; break;
                    case "contingencia": pasta = contexto.Empresa.PastaContingencia; break;
                    case "validar": pasta = contexto.Empresa.PastaValidar; break;
                    default: pasta = Path.Combine(contexto.PastaTemporaria, "TempFalso"); break;
                }

                File.Delete(contexto.ArquivoEnvio);
                Directory.CreateDirectory(pasta);
                Directory.CreateDirectory(retorno);
                var arquivo = Path.Combine(pasta, nome);
                File.WriteAllText(arquivo, pedido);

                ProcessarArquivo(arquivo);

                Assert.Empty(contexto.Chamadas);
                Assert.True(File.Exists(Path.Combine(retorno, "erp-ret" + sufixo + ".err")));
            }
        }

        [Theory]
        [InlineData(Servicos.AACBSConsultarDebitos, false, 1)]
        [InlineData(Servicos.AACBSConsultarDebitos, true, 0)]
        [InlineData(Servicos.AACBSConsultarPagamentos, false, 1)]
        [InlineData(Servicos.AACBSConsultarRecolhimentos, false, 1)]
        public void IntegracaoInativaOuAmbienteSemRotaFalhamLocalmente(Servicos servico, bool habilitado, int ambiente)
        {
            var modelo = ModeloAbertura(servico);
            using (var contexto = new Contexto(modelo.NomePedido, modelo.Pedido))
            {
                contexto.Empresa.AACBSHabilitado = habilitado;
                contexto.Empresa.AACBSAmbiente = ambiente;
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                Assert.Equal(2, contexto.Empresa.AmbienteCodigo);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(modelo.NomeErro, Path.GetFileName(arquivo));
                Assert.Contains("AACBS", File.ReadAllText(arquivo));
            }
        }

        [Fact]
        public void ArquivoDeConfiguracaoCompartilhadoBloqueiaUsoDaCredencialAACBS()
        {
            using (var contexto = new Contexto(PedidoDebitos, Abertura()))
            {
                var outro = contexto.AdicionarEmpresa(TipoAplicativo.Todos);
                Assert.Equal(contexto.Empresa.NomeArquivoConfig, outro.NomeArquivoConfig);

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                Assert.Empty(Directory.GetFiles(outro.PastaXmlRetorno));
                var erro = File.ReadAllText(Path.Combine(contexto.PastaRetorno, ErroDebitos));
                Assert.Contains("O arquivo de configuração é compartilhado", erro);
                Assert.DoesNotContain(outro.AACBSClientSecret, erro);
            }
        }

        [Theory]
        [InlineData(Servicos.AACBSConsultarDebitos)]
        [InlineData(Servicos.AACBSConsultarPagamentos)]
        [InlineData(Servicos.AACBSConsultarRecolhimentos)]
        public void TentativaInterrompidaAntesDaConfirmacaoNaoReenviaEIdentificaIndeterminacao(Servicos servico)
        {
            var modelo = ModeloAbertura(servico);
            using (var contexto = new Contexto(modelo.NomePedido, modelo.Pedido))
            {
                var caminho = AACBSTentativa.Caminho(contexto.Empresa, contexto.ArquivoEnvio, ".tentativa");
                using (var registro = new FileStream(caminho, FileMode.CreateNew))
                {
                    AACBSTentativa.RegistrarInicio(registro);
                }

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(modelo.NomeErro, Path.GetFileName(arquivo));
                Assert.Contains("ResultadoIndeterminado|true", File.ReadAllText(arquivo));
                Assert.False(File.Exists(contexto.ArquivoEnvio));
            }
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void TentativaInterrompidaAntesDeConfirmarARespostaRecuperaApenasXmlCompleto(bool completo)
        {
            var retorno = Xml("retConsultarDebitos",
                "<tiqueteSolicitacao>TÍQUETE SINTÉTICO</tiqueteSolicitacao><tEASegundos>50</tEASegundos>");
            using (var contexto = new Contexto(PedidoDebitos, Abertura()))
            {
                var caminho = AACBSTentativa.Caminho(contexto.Empresa, contexto.ArquivoEnvio, ".tentativa");
                using (var registro = new FileStream(caminho, FileMode.CreateNew))
                {
                    AACBSTentativa.RegistrarInicio(registro);
                    var dados = Encoding.UTF8.GetBytes(completo ? retorno : retorno.Substring(0, retorno.Length - 5));
                    registro.Write(dados, 0, dados.Length);
                    registro.Flush(true);
                }

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                var arquivo = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                if (completo)
                {
                    Assert.Equal(RetornoDebitos, Path.GetFileName(arquivo));
                    Assert.Equal(retorno, File.ReadAllText(arquivo));
                }
                else
                {
                    Assert.Equal(ErroDebitos, Path.GetFileName(arquivo));
                    Assert.Contains("ResultadoIndeterminado|true", File.ReadAllText(arquivo));
                }
            }
        }

        [Theory]
        [MemberData(nameof(IntegridadeDasAberturas))]
        public void TentativaInterrompidaRecuperaErroOriginalSomenteComRegistroIntegro(Servicos servico, string estadoDoRegistro)
        {
            var modelo = ModeloAbertura(servico);
            var erro = AACBSRetornos.FormatarErro(servico,
                new AACBSFalha("Autenticação", "Falha de autenticação sintética."));
            using (var contexto = new Contexto(modelo.NomePedido, modelo.Pedido))
            {
                var caminho = AACBSTentativa.Caminho(contexto.Empresa, contexto.ArquivoEnvio, ".tentativa");
                using (var registro = new FileStream(caminho, FileMode.CreateNew))
                {
                    AACBSTentativa.RegistrarInicio(registro);
                    AACBSTentativa.Guardar(registro, AACBSTentativa.Falha, erro);
                    if (!estadoDoRegistro.StartsWith("confirmado-", StringComparison.Ordinal))
                    {
                        AACBSTentativa.MarcarEstado(registro, AACBSTentativa.EmCurso);
                    }
                    if (estadoDoRegistro == "truncado")
                    {
                        registro.SetLength(registro.Length - 1);
                    }
                    else if (estadoDoRegistro == "confirmado-cabecalho-truncado")
                    {
                        registro.SetLength(4);
                    }
                    else if (estadoDoRegistro == "alterado" || estadoDoRegistro == "confirmado-alterado")
                    {
                        registro.Position = registro.Length - 1;
                        registro.WriteByte((byte)'!');
                    }
                }

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                var publicado = File.ReadAllText(Path.Combine(contexto.PastaRetorno, modelo.NomeErro));
                if (estadoDoRegistro == "integro")
                {
                    Assert.Equal(erro, publicado);
                }
                else
                {
                    Assert.Contains("ResultadoIndeterminado|true", publicado);
                    Assert.DoesNotContain("Falha de autenticação sintética.", publicado);
                }
            }
        }

        [Fact]
        public void ErroConfirmadoNoFormatoLegadoContinuaDisponivelParaReapresentacao()
        {
            var erro = AACBSRetornos.FormatarErro(Servicos.AACBSConsultarDebitos,
                new AACBSFalha("Autenticação", "Falha de autenticação sintética no formato anterior."));
            using (var contexto = new Contexto(PedidoDebitos, Abertura()))
            {
                var caminho = AACBSTentativa.Caminho(contexto.Empresa, contexto.ArquivoEnvio, ".tentativa");
                using (var registro = new FileStream(caminho, FileMode.CreateNew))
                {
                    registro.WriteByte(AACBSTentativa.FalhaEntregue);
                    var dados = Encoding.UTF8.GetBytes(erro);
                    registro.Write(dados, 0, dados.Length);
                }

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                Assert.Equal(erro, File.ReadAllText(Path.Combine(contexto.PastaRetorno, ErroDebitos)));
            }
        }

        [Theory]
        [InlineData("desabilitada")]
        [InlineData("sem-credenciais")]
        [InlineData("outra-matriz")]
        public void ReapresentarAberturaRecuperaResultadoMesmoAposAlterarConfiguracao(string alteracao)
        {
            var retorno = Xml("retConsultarDebitos",
                "<tiqueteSolicitacao>TÍQUETE SINTÉTICO</tiqueteSolicitacao><tEASegundos>50</tEASegundos>");
            using (var contexto = new Contexto(PedidoDebitos, Abertura()))
            {
                contexto.Responder = () => retorno;
                ProcessarArquivo(contexto.ArquivoEnvio);
                var destino = Path.Combine(contexto.PastaRetorno, RetornoDebitos);
                File.Delete(destino);

                switch (alteracao)
                {
                    case "desabilitada": contexto.Empresa.AACBSHabilitado = false; break;
                    case "sem-credenciais": contexto.Empresa.AACBSClientSecret = null; break;
                    case "outra-matriz": contexto.Empresa.AACBSCnpjMatriz = "00000000000191"; break;
                }
                File.WriteAllText(contexto.ArquivoEnvio, Abertura());
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Single(contexto.Chamadas);
                Assert.Equal(destino, Assert.Single(Directory.GetFiles(contexto.PastaRetorno)));
                Assert.Equal(retorno, File.ReadAllText(destino));
            }
        }

        [Fact]
        public void LimpezaRemoveApenasEntregasAntigasConfirmadasSemPedidoEmEnvioOuTemp()
        {
            const string sufixo = "-ped-aacbs-consultar-situacao-solicitacao.xml";
            using (var contexto = new Contexto(PedidoDebitos, Abertura()))
            {
                var empresa = contexto.Empresa;
                var outra = contexto.AdicionarEmpresa(TipoAplicativo.Nfse);
                outra.PastaXmlErro = empresa.PastaXmlErro;
                var dataAntiga = DateTime.UtcNow.AddDays(-11);
                var concluida = GravarRegistro(empresa, "concluida" + sufixo, ".entrega", AACBSTentativa.RespostaEntregue, dataAntiga);
                var falhaConcluida = GravarRegistro(empresa, "falha" + sufixo, ".entrega", AACBSTentativa.FalhaEntregue, dataAntiga);
                var pendente = GravarRegistro(empresa, "pendente" + sufixo, ".entrega", AACBSTentativa.Resposta, dataAntiga);
                var recente = GravarRegistro(empresa, "recente" + sufixo, ".entrega", AACBSTentativa.RespostaEntregue, DateTime.UtcNow);
                var tentativa = GravarRegistro(empresa, PedidoDebitos, ".tentativa", AACBSTentativa.RespostaEntregue, dataAntiga);
                var emEnvio = GravarRegistro(empresa, "envio" + sufixo, ".entrega", AACBSTentativa.RespostaEntregue, dataAntiga);
                var emTemp = GravarRegistro(outra, "temp" + sufixo, ".entrega", AACBSTentativa.FalhaEntregue, dataAntiga);
                var arquivoAlheio = Path.Combine(Path.GetDirectoryName(concluida), "outro-sistema.entrega");
                File.WriteAllBytes(arquivoAlheio, new byte[] { AACBSTentativa.RespostaEntregue });
                File.SetLastWriteTimeUtc(arquivoAlheio, dataAntiga);
                File.WriteAllText(Path.Combine(empresa.PastaXmlEnvio, "envio" + sufixo), PedidoSituacao());
                File.WriteAllText(Path.Combine(outra.PastaXmlEnvio, "Temp", "temp" + sufixo), PedidoSituacao());

                AACBSTentativa.LimparEntregasConcluidas(new[] { empresa, outra }, DateTime.UtcNow.AddDays(-10));

                Assert.False(File.Exists(concluida));
                Assert.False(File.Exists(falhaConcluida));
                Assert.All(new[] { pendente, recente, tentativa, emEnvio, emTemp, arquivoAlheio },
                    caminho => Assert.True(File.Exists(caminho), caminho));
            }
        }

        [Fact]
        public void RaizDeEnvioIndisponivelImpedeLimpezaDeEntregaDaEmpresa()
        {
            const string nome = "erp-ped-aacbs-consultar-situacao-solicitacao.xml";
            using (var contexto = new Contexto(PedidoDebitos, Abertura()))
            {
                var empresa = contexto.Empresa;
                var entrega = GravarRegistro(empresa, nome, ".entrega", AACBSTentativa.RespostaEntregue, DateTime.UtcNow.AddDays(-11));
                empresa.PastaXmlEnvio = Path.Combine(contexto.PastaTemporaria, "EnvioIndisponivel");

                AACBSTentativa.LimparEntregasConcluidas(new[] { empresa }, DateTime.UtcNow.AddDays(-10));

                Assert.True(File.Exists(entrega));
            }
        }

        [Theory]
        [InlineData(".entrega", true)]
        [InlineData(".tentativa", true)]
        [InlineData(".entrega", false)]
        public void LimpezaSoRemoveCopiaAuxiliarQuandoEntregaFoiConfirmada(string extensao, bool entregue)
        {
            const string nomeArquivado = "antigo-ped-aacbs-consultar-debitos.xml";
            using (var contexto = new Contexto(PedidoDebitos, Abertura()))
            {
                var empresa = contexto.Empresa;
                var dataAntiga = DateTime.UtcNow.AddDays(-11);
                var registro = GravarRegistro(empresa, nomeArquivado, extensao,
                    entregue ? AACBSTentativa.RespostaEntregue : AACBSTentativa.Resposta, dataAntiga);
                var copia = Path.ChangeExtension(registro, AACBSTentativa.ExtensaoCopia);
                File.WriteAllText(copia, Situacao("CONCLUIDA"));

                AACBSTentativa.LimparEntregasConcluidas(new[] { empresa }, DateTime.UtcNow.AddDays(-10));

                Assert.Equal(!entregue, File.Exists(copia));
                Assert.Equal(!entregue || extensao == AACBSTentativa.ExtensaoAbertura, File.Exists(registro));
            }
        }

        [Fact]
        public void LimpezaComumPreservaTentativaAACBSDeEmpresaComPastaAninhada()
        {
            using (var contexto = new Contexto(PedidoDebitos, Abertura()))
            {
                var empresa = contexto.AdicionarEmpresa(TipoAplicativo.Nfse);
                empresa.PastaXmlErro = Path.Combine(contexto.PastaRetorno, "ErroOutraEmpresa");
                var tentativa = GravarRegistro(empresa, PedidoDebitos, ".tentativa", AACBSTentativa.RespostaEntregue,
                    DateTime.UtcNow.AddDays(-15));
                var comum = Path.Combine(contexto.PastaRetorno, "retorno-antigo.xml");
                File.WriteAllText(comum, "<teste />");
                File.SetLastWriteTimeUtc(comum, DateTime.UtcNow.AddDays(-15));

                var limpar = typeof(Processar).GetMethod("Limpar", BindingFlags.NonPublic | BindingFlags.Instance);
                limpar.Invoke(new Processar(), new object[] { 0, contexto.PastaRetorno, "", 10 });

                Assert.True(File.Exists(tentativa));
                Assert.False(File.Exists(comum));
            }
        }

        [Theory]
        [InlineData(0, true)]
        [InlineData(30, true)]
        [InlineData(3, false)]
        public void LimpezaTempRespeitaPrazoDoRetornoAACBSEPreservaPedidoPendente(int dias, bool preservarRetorno)
        {
            using (var contexto = new Contexto(PedidoDebitos, Abertura()))
            {
                var empresa = contexto.Empresa;
                empresa.AmbienteCodigo = 1;
                empresa.DiasLimpeza = dias;
                empresa.PastaXmlRetorno = Path.Combine(empresa.PastaXmlEnvio, "Temp");
                var retorno = Path.Combine(empresa.PastaXmlRetorno, RetornoDebitos);
                var pedido = Path.Combine(empresa.PastaXmlRetorno, "pendente-ret-ped-aacbs-consultar-debitos.xml");
                var legado = Path.Combine(empresa.PastaXmlRetorno, "id-ped-aacbs-legado_sintetico.xml");
                File.WriteAllText(retorno, Xml("retConsultarDebitos",
                    "<tiqueteSolicitacao>debito-teste-0001</tiqueteSolicitacao><tEASegundos>50</tEASegundos>"));
                File.WriteAllText(pedido, Abertura());
                File.WriteAllText(legado, "<consStatServ versao=\"4.00\" xmlns=\"http://www.portalfiscal.inf.br/nfe\">" +
                    "<tpAmb>1</tpAmb><cUF>41</cUF><xServ>STATUS</xServ></consStatServ>");
                var dataAntiga = DateTime.UtcNow.AddDays(-15);
                foreach (var arquivo in new[] { retorno, pedido, legado })
                {
                    File.SetLastWriteTimeUtc(arquivo, dataAntiga);
                }
                var limpar = typeof(Processar).GetMethod("Limpar", BindingFlags.NonPublic | BindingFlags.Instance);
                var processar = new Processar();

                limpar.Invoke(processar, new object[] { 0, empresa.PastaXmlEnvio, "temp", 10 });
                Assert.True(File.Exists(retorno));
                Assert.True(File.Exists(pedido));
                Assert.False(File.Exists(legado));

                limpar.Invoke(processar, new object[] { 0, empresa.PastaXmlRetorno, "", empresa.DiasLimpeza });
                Assert.Equal(preservarRetorno, File.Exists(retorno));
                Assert.True(File.Exists(pedido));
                Assert.Empty(contexto.Chamadas);
            }
        }

        private static string GravarRegistro(Empresa empresa, string arquivo, string extensao, int estado, DateTime dataUtc)
        {
            var caminho = AACBSTentativa.Caminho(empresa, arquivo, extensao);
            using (var registro = new FileStream(caminho, FileMode.CreateNew))
            {
                var desfecho = estado == AACBSTentativa.FalhaEntregue ? AACBSTentativa.Falha : AACBSTentativa.Resposta;
                AACBSTentativa.Guardar(registro, desfecho, "DESFECHO SINTÉTICO");
                AACBSTentativa.MarcarEstado(registro, estado);
            }
            File.SetLastWriteTimeUtc(caminho, dataUtc);
            return caminho;
        }

        [Theory]
        [InlineData(Servicos.AACBSConsultarDebitos)]
        [InlineData(Servicos.AACBSConsultarPagamentos)]
        [InlineData(Servicos.AACBSConsultarRecolhimentos)]
        [InlineData(Servicos.AACBSGerarDarfAdquirente)]
        [InlineData(Servicos.AACBSGerarDarfContribuinte)]
        public void FalhaDeMoverPedidoComTimeoutNaoRepetiraOPostAoLiberarArquivo(Servicos servico)
        {
            var modelo = ModeloAbertura(servico);
            using (var contexto = new Contexto(modelo.NomePedido, modelo.Pedido))
            {
                contexto.Responder = () => throw new TimeoutException(SegredoExcecao);
                using (var bloqueio = File.Open(contexto.ArquivoEnvio, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    ProcessarArquivo(contexto.ArquivoEnvio);

                    Assert.True(File.Exists(contexto.ArquivoEnvio));
                    Assert.True(File.Exists(Path.Combine(contexto.PastaRetorno, modelo.NomeErro)));
                }

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Single(contexto.Chamadas);
                var texto = File.ReadAllText(Path.Combine(contexto.PastaRetorno, modelo.NomeErro));
                Assert.Contains("ResultadoIndeterminado|true", texto);
                Assert.DoesNotContain(SegredoExcecao, texto);
                Assert.False(File.Exists(contexto.ArquivoEnvio));
            }
        }

        [Theory]
        [InlineData(Servicos.AACBSConsultarDebitos)]
        [InlineData(Servicos.AACBSConsultarPagamentos)]
        [InlineData(Servicos.AACBSConsultarRecolhimentos)]
        [InlineData(Servicos.AACBSGerarDarfAdquirente)]
        [InlineData(Servicos.AACBSGerarDarfContribuinte)]
        public void FalhaDePublicacaoPreservaXmlPublicadoNaRetomadaSemNovoPost(Servicos servico)
        {
            var modelo = ModeloAbertura(servico);
            using (var contexto = new Contexto(modelo.NomePedido, modelo.Pedido))
            {
                contexto.Responder = () => modelo.Retorno;
                Directory.Delete(contexto.PastaRetorno);
                File.WriteAllText(contexto.PastaRetorno, "ARQUIVO BLOQUEANDO A PASTA");

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Single(contexto.Chamadas);
                Assert.True(File.Exists(contexto.PastaRetorno));
                File.Delete(contexto.PastaRetorno);
                Directory.CreateDirectory(contexto.PastaRetorno);
                File.WriteAllText(contexto.ArquivoEnvio, modelo.Pedido);

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Single(contexto.Chamadas);
                Assert.Equal(modelo.Retorno, File.ReadAllText(Path.Combine(contexto.PastaRetorno, modelo.NomeRetorno)));
            }
        }

        [Theory]
        [InlineData(Servicos.AACBSConsultarDebitos, false)]
        [InlineData(Servicos.AACBSConsultarDebitos, true)]
        [InlineData(Servicos.AACBSConsultarPagamentos, false)]
        [InlineData(Servicos.AACBSConsultarPagamentos, true)]
        [InlineData(Servicos.AACBSConsultarRecolhimentos, false)]
        [InlineData(Servicos.AACBSConsultarRecolhimentos, true)]
        [InlineData(Servicos.AACBSGerarDarfAdquirente, false)]
        [InlineData(Servicos.AACBSGerarDarfAdquirente, true)]
        [InlineData(Servicos.AACBSGerarDarfContribuinte, false)]
        [InlineData(Servicos.AACBSGerarDarfContribuinte, true)]
        public void RetornoIndisponivelMantemDesfechoPendenteAteConciliarSemNovoPost(Servicos servico, bool falhaNoServico)
        {
            var modelo = ModeloAbertura(servico);
            using (var contexto = new Contexto(modelo.NomePedido, modelo.Pedido))
            {
                contexto.Responder = () => falhaNoServico ? throw new TimeoutException(SegredoExcecao) : modelo.Retorno;
                var arquivo = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", modelo.NomePedido);
                File.Move(contexto.ArquivoEnvio, arquivo);
                Directory.Delete(contexto.PastaRetorno);
                File.WriteAllText(contexto.PastaRetorno, "BLOQUEIO SINTÉTICO");

                ProcessarArquivo(arquivo);
                Processar.ReconciliarPedidoAACBS(0, arquivo);

                var registro = AACBSTentativa.Caminho(contexto.Empresa, arquivo, AACBSTentativa.ExtensaoAbertura);
                int LerEstadoDaTentativa()
                {
                    using (var tentativa = File.OpenRead(registro))
                    {
                        var estadoPersistido = AACBSTentativa.LerEstado(tentativa, out var exigeOrigem);
                        Assert.True(exigeOrigem);
                        return estadoPersistido;
                    }
                }
                Assert.Equal(falhaNoServico ? AACBSTentativa.Falha : AACBSTentativa.Resposta, LerEstadoDaTentativa());
                Assert.Single(contexto.Chamadas);
                Assert.True(File.Exists(arquivo));

                File.SetLastWriteTime(arquivo, DateTime.Today.AddDays(-15));
                var limpar = typeof(Processar).GetMethod("Limpar", BindingFlags.NonPublic | BindingFlags.Instance);
                limpar.Invoke(new Processar(), new object[] { 0, contexto.Empresa.PastaXmlEnvio, "temp", 10 });
                Assert.True(File.Exists(arquivo));

                File.Delete(contexto.PastaRetorno);
                Directory.CreateDirectory(contexto.PastaRetorno);
                var destino = Path.Combine(contexto.PastaRetorno, falhaNoServico ? modelo.NomeErro : modelo.NomeRetorno);
                File.WriteAllBytes(destino, new byte[] { 0xff });
                using (File.Open(destino, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    Processar.ReconciliarPedidoAACBS(0, arquivo);

                    Assert.True(File.Exists(arquivo));
                    Assert.Equal(falhaNoServico ? AACBSTentativa.Falha : AACBSTentativa.Resposta, LerEstadoDaTentativa());
                }

                var conciliado = SpinWait.SpinUntil(() =>
                {
                    Processar.ReconciliarPedidoAACBS(0, arquivo);
                    return !File.Exists(arquivo);
                }, TimeSpan.FromSeconds(3));

                Assert.Single(contexto.Chamadas);
                var estado = LerEstadoDaTentativa();
                if (!conciliado)
                {
                    var logs = Array.ConvertAll(Directory.GetFiles(Propriedade.PastaLog, "*.log"), File.ReadAllText);
                    Assert.Fail("O pedido permaneceu em Temp no estado " + estado + ". " + string.Join(Environment.NewLine, logs));
                }
                Assert.Equal(falhaNoServico ? AACBSTentativa.FalhaEntregue : AACBSTentativa.RespostaEntregue, estado);
                var conteudo = File.ReadAllText(destino);
                if (falhaNoServico)
                {
                    Assert.Contains("ResultadoIndeterminado|true", conteudo);
                    Assert.DoesNotContain(SegredoExcecao, conteudo);
                }
                else
                {
                    Assert.Equal(modelo.Retorno, conteudo);
                }
            }
        }

        [Theory]
        [InlineData(Servicos.AACBSConsultarPagamentos)]
        [InlineData(Servicos.AACBSConsultarRecolhimentos)]
        public void ErroAnteriorAoPostNaoDefineDesfechoDeAberturaInterrompida(Servicos servico)
        {
            var modelo = ModeloAbertura(servico);
            using (var contexto = new Contexto(modelo.NomePedido, "<"))
            {
                ProcessarArquivo(contexto.ArquivoEnvio);

                var caminhoErro = Path.Combine(contexto.PastaRetorno, modelo.NomeErro);
                var erroAnterior = File.ReadAllText(caminhoErro);
                Assert.Contains("Categoria|Arquivo", erroAnterior);
                Assert.DoesNotContain("ResultadoIndeterminado|", erroAnterior);

                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", modelo.NomePedido);
                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedido, AACBSTentativa.ExtensaoAbertura);
                Assert.False(File.Exists(registro));
                File.WriteAllText(pedido, modelo.Pedido);
                using (var tentativa = new FileStream(registro, FileMode.CreateNew))
                {
                    AACBSTentativa.RegistrarInicio(tentativa);
                }

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Empty(contexto.Chamadas);
                Assert.False(File.Exists(pedido));
                var erro = File.ReadAllText(caminhoErro);
                Assert.Contains("Categoria|Tentativa", erro);
                Assert.Contains("ResultadoIndeterminado|true", erro);
                Assert.Equal(AACBSTentativa.FalhaEntregue, (int)File.ReadAllBytes(registro)[0]);

                File.Delete(caminhoErro);
                File.WriteAllText(contexto.ArquivoEnvio, modelo.Pedido);
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                Assert.Equal(erro, File.ReadAllText(caminhoErro));
            }
        }

        [Theory]
        [InlineData(Servicos.AACBSGerarDarfAdquirente, false)]
        [InlineData(Servicos.AACBSGerarDarfContribuinte, false)]
        [InlineData(Servicos.AACBSGerarDarfAdquirente, true)]
        [InlineData(Servicos.AACBSGerarDarfContribuinte, true)]
        public void ConciliacaoDarfSemDesfechoPreservaPedidoEBloqueiaReenvio(Servicos servico, bool pedidoCorrompido)
        {
            var modelo = ModeloAbertura(servico);
            var conteudo = pedidoCorrompido ? "<" : modelo.Pedido;
            using (var contexto = new Contexto(modelo.NomePedido, conteudo))
            {
                var arquivo = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", modelo.NomePedido);
                File.Move(contexto.ArquivoEnvio, arquivo);

                Processar.ReconciliarPedidoAACBS(0, arquivo);

                Assert.Empty(contexto.Chamadas);
                var caminhoErro = Path.Combine(contexto.PastaRetorno, modelo.NomeErro);
                var erro = File.ReadAllText(caminhoErro);
                Assert.Contains("ResultadoIndeterminado|true", erro);
                Assert.DoesNotContain("Envie um novo pedido com outro identificador", erro);
                Assert.Equal(conteudo, File.ReadAllText(Path.Combine(contexto.Empresa.PastaXmlErro, "AACBS", modelo.NomePedido)));
                var registro = AACBSTentativa.Caminho(contexto.Empresa, arquivo, AACBSTentativa.ExtensaoAbertura);
                Assert.Equal(AACBSTentativa.FalhaEntregue, (int)File.ReadAllBytes(registro)[0]);

                File.Delete(caminhoErro);
                File.WriteAllText(contexto.ArquivoEnvio, modelo.Pedido);
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                Assert.Equal(erro, File.ReadAllText(caminhoErro));
            }
        }

        [Fact]
        public void TrocaTipoFiscalMantemVinculoComTentativaLegada()
        {
            var retorno = Xml("retConsultarDebitos",
                "<tiqueteSolicitacao>TÍQUETE SINTÉTICO</tiqueteSolicitacao><tEASegundos>50</tEASegundos>");
            using (var contexto = new Contexto(PedidoDebitos, Abertura(), TipoAplicativo.Cte))
            {
                contexto.Responder = () => retorno;
                ProcessarArquivo(contexto.ArquivoEnvio);
                File.Delete(Path.Combine(contexto.PastaRetorno, RetornoDebitos));

                contexto.Empresa.AACBSIdentidadeTentativas = contexto.Empresa.ObterIdentidadeTentativasAACBS();
                contexto.Empresa.Servico = TipoAplicativo.NFCom;
                File.WriteAllText(contexto.ArquivoEnvio, Abertura());
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Single(contexto.Chamadas);
                Assert.Equal(retorno, File.ReadAllText(Path.Combine(contexto.PastaRetorno, RetornoDebitos)));
            }
        }

        [Theory]
        [InlineData("erp-ped-aacbs-autenticar-ped-sta.xml", "<consStatServ xmlns=\"http://www.portalfiscal.inf.br/nfe\" versao=\"4.00\" />", Servicos.NFeConsultaStatusServico)]
        [InlineData("erp-ped-aacbs-autenticar-BoletoRegistrar.xml", "<BoletoRegistrar />", Servicos.BoletoRegistrar)]
        [InlineData("erp-ped-aacbs-autenticar-mb.xml", "<uMessenger />", Servicos.UMessenger)]
        public void IdentificadorDoErpComMarcadorAacbsPreservaDeteccaoDeOutrosServicos(string nome, string xml, Servicos esperado)
        {
            using (var contexto = new Contexto(nome, xml))
            {
                var detectar = typeof(Processar).GetMethod("DefinirTipoServico", BindingFlags.NonPublic | BindingFlags.Instance);
                Assert.False(AACBSArquivos.IdentificarNome(contexto.ArquivoEnvio));
                Assert.Equal(esperado, detectar.Invoke(new Processar(), new object[] { 0, contexto.ArquivoEnvio }));
            }
        }
    }
}
