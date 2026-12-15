using NFe.Components;
using NFe.Service;
using NFe.Service.AACBS;
using NFe.Settings;
using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Xunit;

namespace UniNFe.Test.AACBS
{
    [Collection("AACBS Serial")]
    public sealed class AACBSPilotoTests : AACBSTestFixture
    {
        private static readonly XNamespace Ns = AACBSModelosTests.Ns;
        private const string IdAbertura = "erp-piloto-abertura";
        private const string IdentidadeEmpresa = "cadastro-sintetico-piloto";
        private const Servicos ConsultarSituacao = Servicos.AACBSConsultarSituacaoSolicitacao;
        private const Servicos Link = Servicos.AACBSConsultarLinkDownload;
        private const Servicos Download = Servicos.AACBSBaixarArquivoRetorno;

        [Theory]
        [InlineData(1, "debitos", Servicos.AACBSConsultarDebitos)]
        [InlineData(2, "debitos", Servicos.AACBSConsultarDebitos)]
        [InlineData(1, "creditos", Servicos.AACBSConsultarCreditos)]
        [InlineData(2, "creditos", Servicos.AACBSConsultarCreditos)]
        [InlineData(1, "pagamentos", Servicos.AACBSConsultarPagamentos)]
        [InlineData(2, "pagamentos", Servicos.AACBSConsultarPagamentos)]
        [InlineData(1, "recolhimentos", Servicos.AACBSConsultarRecolhimentos)]
        [InlineData(2, "recolhimentos", Servicos.AACBSConsultarRecolhimentos)]
        [InlineData(1, "rad", Servicos.AACBSGerarDarfAdquirente)]
        [InlineData(2, "rad", Servicos.AACBSGerarDarfAdquirente)]
        [InlineData(1, "pcont", Servicos.AACBSGerarDarfContribuinte)]
        [InlineData(2, "pcont", Servicos.AACBSGerarDarfContribuinte)]
        public void CicloCompletoAposRecarregarEmpresaUsaSomenteAmbienteAACBS(
            int ambiente, string familia, Servicos abertura)
        {
            using (var contexto = CriarContexto(ambiente, familia, abertura))
            {
                Abrir(contexto, familia, abertura);
                Assert.Equal(abertura, Assert.Single(contexto.Chamadas).Servico);
                var empresa = RecarregarEmpresa(contexto);
                Assert.NotSame(contexto.Empresa, empresa);
                Assert.Equal(3 - ambiente, empresa.AmbienteCodigo);

                ExecutarComSucesso(contexto, familia, ConsultarSituacao, "situacao", LerPedido(familia, 2, ConsultarSituacao));
                Assert.Equal(2, contexto.Chamadas.Count);
                var link = RetornoLink(familia);
                ExecutarComSucesso(contexto, familia, Link, "link", LerPedido(familia, 3, Link), link);
                Assert.Equal(3, contexto.Chamadas.Count);
                ConferirComprovantesSemSegredos(empresa);
                var pedidoDownload = PedidoComUrlDoLink(familia, link);
                ExecutarComSucesso(contexto, familia, Download, "download", pedidoDownload);

                Assert.Equal(new[] { abertura, ConsultarSituacao, Link, Download }, contexto.Chamadas.Select(c => c.Servico).ToArray());
                Assert.All(contexto.Chamadas, chamada => Assert.Equal(ambiente, (int)chamada.Configuracao.TipoAmbiente));
                var chamadaDownload = contexto.Chamadas.Last();
                Assert.Null(chamadaDownload.Configuracao.AACBSToken);
                Assert.Equal(pedidoDownload, chamadaDownload.Xml);
                Assert.Empty(Directory.GetFiles(contexto.PastaRetorno, "*.err"));

                // O ERP pode reapresentar a abertura sem disparar outro POST, inclusive após a recarga.
                Abrir(contexto, familia, abertura);
                Assert.Equal(4, contexto.Chamadas.Count);
            }
        }

        [Theory]
        [InlineData("debitos", Servicos.AACBSConsultarDebitos)]
        [InlineData("creditos", Servicos.AACBSConsultarCreditos)]
        public void ReinicioRecuperaSituacaoConcluidaEArquivoPeloMesmoTiquete(string familia, Servicos abertura)
        {
            using (var contexto = CriarContexto(2, familia, abertura))
            {
                Abrir(contexto, familia, abertura);
                var tiquete = XElement.Parse(LerRetorno(familia, 1, abertura)).Element(Ns + "tiqueteSolicitacao").Value;
                var retornoSituacao = LerRetorno(familia, 2, ConsultarSituacao);
                var situacao = RecuperarAposReinicio(contexto, ConsultarSituacao, "situacao-interrompida",
                    LerPedido(familia, 2, ConsultarSituacao), retornoSituacao);
                Assert.Equal("CONCLUIDA", XElement.Parse(situacao).Element(Ns + "situacao").Value);

                var link = RetornoLink(familia);
                ExecutarComSucesso(contexto, familia, Link, "link-do-tiquete", LerPedido(familia, 3, Link), link);
                var arquivo = RecuperarAposReinicio(contexto, Download, "arquivo-interrompido",
                    PedidoComUrlDoLink(familia, link), LerRetorno(familia, 4, Download));
                var ramo = Assert.Single(XElement.Parse(arquivo).Elements());
                Assert.Equal(tiquete, ramo.Element(Ns + "tiqueteSolicitacao").Value);
                if (familia == "debitos")
                {
                    Assert.Empty(ramo.Element(Ns + "apuracao").Elements());
                }
                Assert.Equal(new[] { abertura, ConsultarSituacao, Link, Download },
                    contexto.Chamadas.Select(chamada => chamada.Servico).ToArray());
            }
        }

        private string RecuperarAposReinicio(Contexto contexto, Servicos servico, string id, string xml, string resposta)
        {
            var empresa = Empresas.Configuracoes[0];
            var envio = GravarPedido(empresa, id, servico, xml);
            var pendente = Path.Combine(empresa.PastaXmlEnvio, "Temp", Path.GetFileName(envio));
            var destino = CaminhoRetorno(empresa, id, servico);
            File.Move(envio, pendente);
            var pastaIndisponivel = contexto.PastaRetorno + ".indisponivel";
            Directory.Move(contexto.PastaRetorno, pastaIndisponivel);
            File.WriteAllText(contexto.PastaRetorno, "Bloqueio sintético do retorno.");
            try
            {
                contexto.Responder = () => resposta;
                ProcessarArquivo(pendente);
                Assert.True(File.Exists(pendente));
            }
            finally
            {
                File.Delete(contexto.PastaRetorno);
                Directory.Move(pastaIndisponivel, contexto.PastaRetorno);
            }

            RecarregarEmpresa(contexto);
            Processar.ReconciliarPedidoAACBS(0, pendente);
            Assert.False(File.Exists(pendente));
            Assert.False(File.Exists(Path.ChangeExtension(destino, ".err")));
            var retorno = File.ReadAllText(destino);
            Assert.Equal(resposta, retorno);
            return retorno;
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(3)]
        public void AmbienteInvalidoBloqueiaAberturaSemEscolherOutro(int ambiente)
        {
            const Servicos abertura = Servicos.AACBSConsultarDebitos;
            using (var contexto = CriarContexto(ambiente, "debitos", abertura))
            {
                contexto.Responder = () => LerRetorno("debitos", 1, abertura);

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                ConferirErro(contexto.Empresa, IdAbertura, abertura, "Configuração");
            }
        }

        [Theory]
        [InlineData(1, "ambiente")]
        [InlineData(2, "ambiente")]
        [InlineData(2, "identidade")]
        [InlineData(2, "contribuinte")]
        [InlineData(2, "id-credencial")]
        [InlineData(2, "segredo")]
        public void ContinuacaoRecusaConfiguracaoQueDivergeDaAbertura(
            int ambienteOriginal, string divergencia)
        {
            const string familia = "debitos";
            const Servicos abertura = Servicos.AACBSConsultarDebitos;
            using (var contexto = CriarContexto(ambienteOriginal, familia, abertura))
            {
                Abrir(contexto, familia, abertura);
                var link = RetornoLink(familia);
                ExecutarComSucesso(contexto, familia, Link, "link-original", LerPedido(familia, 3, Link), link);

                var empresa = RecarregarEmpresa(contexto);
                AlterarContexto(empresa, divergencia);
                RecusarContinuacoes(contexto, empresa, familia, link);

                Assert.Equal(new[] { abertura, Link }, contexto.Chamadas.Select(c => c.Servico).ToArray());
                Assert.All(contexto.Chamadas, chamada => Assert.Equal(ambienteOriginal, (int)chamada.Configuracao.TipoAmbiente));

                RecarregarEmpresa(contexto);
                ExecutarComSucesso(contexto, familia, Download, "download-original", PedidoComUrlDoLink(familia, link));
                Assert.Equal(3, contexto.Chamadas.Count);
                Assert.Equal(ambienteOriginal, (int)contexto.Chamadas.Last().Configuracao.TipoAmbiente);
            }
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public void RetomadaUsaContextoCapturadoAntesDaMudancaDuranteAbertura(int ambiente)
        {
            const string familia = "creditos";
            const Servicos abertura = Servicos.AACBSConsultarCreditos;
            using (var contexto = CriarContexto(ambiente, familia, abertura))
            {
                var recibo = LerRetorno(familia, 1, abertura);
                contexto.Responder = () =>
                {
                    contexto.Empresa.AACBSAmbiente = 3 - ambiente;
                    return recibo;
                };
                ProcessarArquivo(contexto.ArquivoEnvio);
                Assert.Equal(recibo, File.ReadAllText(CaminhoRetorno(contexto.Empresa, IdAbertura, abertura)));

                ExecutarComErro(contexto.Empresa, ConsultarSituacao, "situacao-alterada", LerPedido(familia, 2, ConsultarSituacao));
                Assert.Equal(ambiente, (int)Assert.Single(contexto.Chamadas).Configuracao.TipoAmbiente);

                contexto.Empresa.AACBSAmbiente = ambiente;
                ExecutarComSucesso(contexto, familia, ConsultarSituacao, "situacao-original", LerPedido(familia, 2, ConsultarSituacao));
                Assert.Equal(2, contexto.Chamadas.Count);
                Assert.Equal(ambiente, (int)contexto.Chamadas.Last().Configuracao.TipoAmbiente);
            }
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public void ReciboPendenteEmTempRetomaDaTentativaSemNovoPostNemTrocaDeAmbiente(int ambiente)
        {
            const string familia = "pagamentos";
            const Servicos abertura = Servicos.AACBSConsultarPagamentos;
            using (var contexto = CriarContexto(ambiente, familia, abertura))
            {
                var recibo = LerRetorno(familia, 1, abertura);
                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", Path.GetFileName(contexto.ArquivoEnvio));
                File.Move(contexto.ArquivoEnvio, pedido);
                Directory.Delete(contexto.PastaRetorno);
                File.WriteAllText(contexto.PastaRetorno, "BLOQUEIO SINTÉTICO");
                contexto.Responder = () => recibo;

                ProcessarArquivo(pedido);

                Assert.True(File.Exists(pedido));
                Assert.Single(contexto.Chamadas);
                File.Delete(contexto.PastaRetorno);
                var empresa = RecarregarEmpresa(contexto);
                empresa.AACBSAmbiente = 3 - ambiente;
                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.False(File.Exists(pedido));
                Assert.Equal(recibo, File.ReadAllText(CaminhoRetorno(empresa, IdAbertura, abertura)));
                ExecutarComErro(empresa, ConsultarSituacao, "situacao-ambiente-alterado", LerPedido(familia, 2, ConsultarSituacao));
                Assert.Single(contexto.Chamadas);

                empresa.AACBSAmbiente = ambiente;
                ExecutarComSucesso(contexto, familia, ConsultarSituacao, "situacao-ambiente-original", LerPedido(familia, 2, ConsultarSituacao));
                Assert.Equal(new[] { abertura, ConsultarSituacao }, contexto.Chamadas.Select(c => c.Servico).ToArray());
                Assert.All(contexto.Chamadas, chamada => Assert.Equal(ambiente, (int)chamada.Configuracao.TipoAmbiente));
            }
        }

        [Theory]
        [InlineData("ausente")]
        [InlineData("truncada")]
        [InlineData("invalida")]
        [InlineData("alterada")]
        public void ReciboDeAberturaComOrigemDanificadaFicaDisponivelParaConciliacaoSemNovoPost(string estadoOrigem)
        {
            const string familia = "pagamentos";
            const Servicos abertura = Servicos.AACBSConsultarPagamentos;
            using (var contexto = CriarContexto(2, familia, abertura))
            {
                var empresa = contexto.Empresa;
                var recibo = LerRetorno(familia, 1, abertura);
                var registro = AACBSTentativa.Caminho(empresa, contexto.ArquivoEnvio, AACBSTentativa.ExtensaoAbertura);
                var origem = Path.ChangeExtension(registro, AACBSContextoSolicitacao.ExtensaoOrigem);
                contexto.Responder = () =>
                {
                    DanificarOrigem(origem, estadoOrigem);
                    return recibo;
                };

                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.False(File.Exists(contexto.ArquivoEnvio));
                ConferirErro(empresa, IdAbertura, abertura, "Contexto");
                ConferirReciboParaConciliacao(empresa, IdAbertura, abertura, recibo);

                // Simula o ERP consumindo o .err e reapresentando o mesmo pedido depois de reabrir o UniNFe.
                File.Delete(Path.ChangeExtension(CaminhoRetorno(empresa, IdAbertura, abertura), ".err"));
                empresa = RecarregarEmpresa(contexto);
                empresa.AACBSAmbiente = 1;
                ExecutarComErro(empresa, abertura, IdAbertura, LerPedido(familia, 1, abertura));
                ConferirReciboParaConciliacao(empresa, IdAbertura, abertura, recibo);
                Assert.Equal(2, (int)Assert.Single(contexto.Chamadas).Configuracao.TipoAmbiente);
            }
        }

        [Theory]
        [InlineData("ausente", false)]
        [InlineData("truncada", false)]
        [InlineData("ausente", true)]
        public void ReconciliacaoPreservaReciboPendenteQuandoOrigemDesapareceOuCorrompe(string estadoOrigem,
            bool perderMarcacaoDoEstado)
        {
            const string familia = "pagamentos";
            const Servicos abertura = Servicos.AACBSConsultarPagamentos;
            using (var contexto = CriarContexto(2, familia, abertura))
            {
                var empresa = contexto.Empresa;
                var recibo = LerRetorno(familia, 1, abertura);
                var pedido = Path.Combine(empresa.PastaXmlEnvio, "Temp", Path.GetFileName(contexto.ArquivoEnvio));
                File.Move(contexto.ArquivoEnvio, pedido);
                var registro = AACBSTentativa.Caminho(empresa, pedido, AACBSTentativa.ExtensaoAbertura);
                var origem = Path.ChangeExtension(registro, AACBSContextoSolicitacao.ExtensaoOrigem);
                FileStream bloqueioOrigem = null;
                contexto.Responder = () =>
                {
                    bloqueioOrigem = new FileStream(origem, FileMode.Open, FileAccess.Read, FileShare.None);
                    return recibo;
                };
                try
                {
                    ProcessarArquivo(pedido);
                    // O recibo já voltou, mas o bloqueio transitório impediu a publicação.
                    Assert.True(File.Exists(pedido));
                    Assert.False(File.Exists(CaminhoRetorno(empresa, IdAbertura, abertura)));
                }
                finally
                {
                    bloqueioOrigem?.Dispose();
                }

                DanificarOrigem(origem, estadoOrigem);
                if (perderMarcacaoDoEstado)
                {
                    using (var diario = new FileStream(registro, FileMode.Open, FileAccess.Write, FileShare.None))
                    {
                        diario.WriteByte(AACBSTentativa.Resposta);
                        diario.Flush(true);
                    }
                }
                empresa = RecarregarEmpresa(contexto);
                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.False(File.Exists(pedido));
                ConferirErro(empresa, IdAbertura, abertura, "Contexto");
                ConferirReciboParaConciliacao(empresa, IdAbertura, abertura, recibo);
                Assert.Single(contexto.Chamadas);
            }
        }

        [Fact]
        public void LinkSemOrigemFicaEmConciliacaoENaoAutorizaDownload()
        {
            const string familia = "debitos";
            const Servicos abertura = Servicos.AACBSConsultarDebitos;
            using (var contexto = CriarContexto(2, familia, abertura))
            {
                Abrir(contexto, familia, abertura);
                var empresa = contexto.Empresa;
                var retorno = RetornoLink(familia);
                var pedido = GravarPedido(empresa, "link-sem-origem", Link, LerPedido(familia, 3, Link));
                var registro = AACBSTentativa.Caminho(empresa, pedido, AACBSTentativa.ExtensaoEntrega);
                contexto.Responder = () =>
                {
                    DanificarOrigem(Path.ChangeExtension(registro, AACBSContextoSolicitacao.ExtensaoOrigem), "ausente");
                    return retorno;
                };

                ProcessarArquivo(pedido);
                ConferirErro(empresa, "link-sem-origem", Link, "Contexto");
                var pasta = Path.Combine(empresa.PastaXmlErro, AACBSRetornos.PastaRegistros);
                var arquivo = Assert.Single(Directory.GetFiles(pasta, "*" + AACBSTentativa.ExtensaoConciliacao));
                Assert.Equal(retorno, File.ReadAllText(arquivo));
                Assert.Empty(Directory.GetFiles(pasta, "*.link.xml"));
                ExecutarComErro(empresa, Download, "download-sem-link-comprovado", PedidoComUrlDoLink(familia, retorno));
                Assert.Equal(new[] { abertura, Link }, contexto.Chamadas.Select(chamada => chamada.Servico).ToArray());
            }
        }

        [Fact]
        public void CopiaDeAberturaNovaSemDiarioNemOrigemVaiParaConciliacaoSemReenvio()
        {
            const string familia = "pagamentos";
            const Servicos abertura = Servicos.AACBSConsultarPagamentos;
            using (var contexto = CriarContexto(2, familia, abertura))
            {
                var empresa = contexto.Empresa;
                var recibo = LerRetorno(familia, 1, abertura);
                var pedido = Path.Combine(empresa.PastaXmlEnvio, "Temp", Path.GetFileName(contexto.ArquivoEnvio));
                File.Move(contexto.ArquivoEnvio, pedido);
                var registro = AACBSTentativa.Caminho(empresa, pedido, AACBSTentativa.ExtensaoAbertura);
                File.WriteAllText(Path.ChangeExtension(registro, AACBSTentativa.ExtensaoCopiaComOrigem), recibo);
                Assert.False(File.Exists(registro));
                Assert.False(File.Exists(Path.ChangeExtension(registro, AACBSContextoSolicitacao.ExtensaoOrigem)));

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.False(File.Exists(pedido));
                ConferirErro(empresa, IdAbertura, abertura, "Contexto");
                ConferirReciboParaConciliacao(empresa, IdAbertura, abertura, recibo);

                File.Delete(Path.ChangeExtension(CaminhoRetorno(empresa, IdAbertura, abertura), ".err"));
                empresa = RecarregarEmpresa(contexto);
                ExecutarComErro(empresa, abertura, IdAbertura, LerPedido(familia, 1, abertura));
                ConferirReciboParaConciliacao(empresa, IdAbertura, abertura, recibo);
                Assert.Empty(contexto.Chamadas);
            }
        }

        [Fact]
        public void ReciboJaConfirmadoPodeSerRepublicadoDepoisDaLimpezaDaOrigem()
        {
            const string familia = "pagamentos";
            const Servicos abertura = Servicos.AACBSConsultarPagamentos;
            using (var contexto = CriarContexto(2, familia, abertura))
            {
                Abrir(contexto, familia, abertura);
                var registro = AACBSTentativa.Caminho(contexto.Empresa, contexto.ArquivoEnvio,
                    AACBSTentativa.ExtensaoAbertura, criarPasta: false);
                Assert.False(File.Exists(Path.ChangeExtension(registro, AACBSContextoSolicitacao.ExtensaoOrigem)));
                File.Delete(CaminhoRetorno(contexto.Empresa, IdAbertura, abertura));

                var empresa = RecarregarEmpresa(contexto);
                empresa.AACBSAmbiente = 1;
                Abrir(contexto, familia, abertura);

                Assert.Equal(2, (int)Assert.Single(contexto.Chamadas).Configuracao.TipoAmbiente);
            }
        }

        [Theory]
        [InlineData(1, false)]
        [InlineData(1, true)]
        [InlineData(2, false)]
        [InlineData(2, true)]
        public void TiqueteAvulsoOuComReciboLegadoSemContextoNaoAdmiteContinuacao(int ambiente, bool possuiReciboLegado)
        {
            const string familia = "debitos";
            const Servicos abertura = Servicos.AACBSConsultarDebitos;
            using (var contexto = CriarContexto(ambiente, familia, abertura))
            {
                if (possuiReciboLegado)
                {
                    var registro = AACBSTentativa.Caminho(contexto.Empresa, contexto.ArquivoEnvio, AACBSTentativa.ExtensaoAbertura);
                    using (var tentativa = new FileStream(registro, FileMode.CreateNew))
                    {
                        AACBSTentativa.Guardar(tentativa, AACBSTentativa.Resposta, LerRetorno(familia, 1, abertura));
                        AACBSTentativa.MarcarEstado(tentativa, AACBSTentativa.RespostaEntregue);
                    }
                }
                File.Delete(contexto.ArquivoEnvio);

                RecusarContinuacoes(contexto, contexto.Empresa, familia, RetornoLink(familia));

                Assert.Empty(contexto.Chamadas);
            }
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public void OutraEmpresaNaoUsaTiqueteNemLinkAindaQueAmbienteECredencialCoincidam(int ambiente)
        {
            const string familia = "debitos";
            const Servicos abertura = Servicos.AACBSConsultarDebitos;
            using (var contexto = CriarContexto(ambiente, familia, abertura))
            {
                Abrir(contexto, familia, abertura);
                var link = RetornoLink(familia);
                ExecutarComSucesso(contexto, familia, Link, "link-original", LerPedido(familia, 3, Link), link);
                var outra = contexto.AdicionarEmpresa(TipoAplicativo.NFCom);
                outra.AACBSAmbiente = ambiente;
                outra.AACBSIdentidadeTentativas = "outro-cadastro-sintetico";
                // Compartilhar Erro não torna legítimo o ticket da primeira empresa.
                outra.PastaXmlErro = contexto.Empresa.PastaXmlErro;

                RecusarContinuacoes(contexto, outra, familia, link, indice: 1);

                Assert.Equal(new[] { abertura, Link }, contexto.Chamadas.Select(c => c.Servico).ToArray());
            }
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public void DownloadExigeLinkDoMesmoTiqueteFamiliaEContribuinte(int ambiente)
        {
            const string familia = "debitos";
            const Servicos abertura = Servicos.AACBSConsultarDebitos;
            using (var contexto = CriarContexto(ambiente, familia, abertura))
            {
                Abrir(contexto, familia, abertura);
                var link = RetornoLink(familia);
                var pedido = PedidoComUrlDoLink(familia, link);
                ExecutarComErro(contexto.Empresa, Download, "sem-link", pedido);
                Assert.Single(contexto.Chamadas);

                ExecutarComSucesso(contexto, familia, Link, "link-original", LerPedido(familia, 3, Link), link);
                var url = XElement.Parse(pedido).Element(Ns + "urlAssinada").Value;
                ExecutarComErro(contexto.Empresa, Download, "url-diferente", AlterarCampo(pedido, "urlAssinada", url + "&outro=1"));
                ExecutarComErro(contexto.Empresa, Download, "tiquete-diferente", AlterarCampo(pedido, "tiqueteSolicitacao", "TIQUETE-SINTETICO-OUTRO"));
                ExecutarComErro(contexto.Empresa, Download, "familia-diferente", AlterarCampo(pedido, "tipoConsulta", "CREDITOS"));
                ExecutarComErro(contexto.Empresa, Download, "cnpj-diferente", AlterarCampo(pedido, "cnpj", "00000002"), categoria: "Arquivo");
                Assert.Equal(new[] { abertura, Link }, contexto.Chamadas.Select(c => c.Servico).ToArray());

                ExecutarComSucesso(contexto, familia, Download, "download-original", pedido);
                Assert.Equal(new[] { abertura, Link, Download }, contexto.Chamadas.Select(c => c.Servico).ToArray());
                Assert.All(contexto.Chamadas, chamada => Assert.Equal(ambiente, (int)chamada.Configuracao.TipoAmbiente));
                var logs = string.Concat(Directory.GetFiles(Propriedade.PastaLog, "*.log").Select(File.ReadAllText));
                Assert.DoesNotContain(url, logs);
                Assert.DoesNotContain("example.com", logs);
                Assert.DoesNotContain(ClientSecret, logs);
            }
        }

        [Theory]
        [InlineData("truncada")]
        [InlineData("alterada")]
        public void ComprovanteDanificadoBloqueiaAEtapaSemComunicarComADll(string dano)
        {
            const string familia = "debitos";
            const Servicos abertura = Servicos.AACBSConsultarDebitos;
            using (var contexto = CriarContexto(2, familia, abertura))
            {
                Abrir(contexto, familia, abertura);
                var retornoLink = RetornoLink(familia);
                ExecutarComSucesso(contexto, familia, Link, "link-correto", LerPedido(familia, 3, Link), retornoLink);
                var pasta = Path.Combine(contexto.Empresa.PastaXmlErro, AACBSRetornos.PastaRegistros);

                DanificarOrigem(Assert.Single(Directory.GetFiles(pasta, "*.link.xml")), dano);
                ExecutarComErro(contexto.Empresa, Download, "link-corrompido", PedidoComUrlDoLink(familia, retornoLink));

                DanificarOrigem(Assert.Single(Directory.GetFiles(pasta, "*.contexto.xml")), dano);
                contexto.Empresa.AACBSAmbiente = 1;
                ExecutarComErro(contexto.Empresa, ConsultarSituacao, "origem-corrompida", LerPedido(familia, 2, ConsultarSituacao));
                Assert.Equal(new[] { abertura, Link }, contexto.Chamadas.Select(chamada => chamada.Servico).ToArray());
            }
        }

        [Fact]
        public void MantemLinksDoMesmoTiqueteSemAceitarUrlDeOutroTiqueteConhecido()
        {
            using (var contexto = CriarContexto(2, "debitos", Servicos.AACBSConsultarDebitos))
            {
                Abrir(contexto, "debitos", Servicos.AACBSConsultarDebitos);
                Abrir(contexto, "creditos", Servicos.AACBSConsultarCreditos);
                var pedidoLinkDebitos = LerPedido("debitos", 3, Link);
                var linkDebitos = RetornoLink("debitos");
                var urlInicial = XElement.Parse(linkDebitos).Element(Ns + "urlAssinada").Value;
                var linkRenovado = AlterarCampo(linkDebitos, "urlAssinada", urlInicial + "&revisao=2");
                var linkCreditos = RetornoLink("creditos");
                ExecutarComSucesso(contexto, "debitos", Link, "link-debitos", pedidoLinkDebitos, linkDebitos);
                ExecutarComSucesso(contexto, "debitos", Link, "link-renovado", pedidoLinkDebitos, linkRenovado);
                ExecutarComSucesso(contexto, "creditos", Link, "link-creditos", LerPedido("creditos", 3, Link), linkCreditos);
                var empresa = RecarregarEmpresa(contexto);

                ExecutarComErro(empresa, Download, "link-de-outro-tiquete", PedidoComUrlDoLink("debitos", linkCreditos));
                Assert.Equal(5, contexto.Chamadas.Count);
                ExecutarComSucesso(contexto, "debitos", Download, "download-link-inicial", PedidoComUrlDoLink("debitos", linkDebitos));
                ExecutarComSucesso(contexto, "debitos", Download, "download-link-renovado", PedidoComUrlDoLink("debitos", linkRenovado));

                Assert.Equal(new[] { Servicos.AACBSConsultarDebitos, Servicos.AACBSConsultarCreditos, Link, Link, Link,
                    Download, Download }, contexto.Chamadas.Select(c => c.Servico).ToArray());
                Assert.All(contexto.Chamadas, chamada => Assert.Equal(2, (int)chamada.Configuracao.TipoAmbiente));
            }
        }

        [Fact]
        public void ReciboComTiqueteJaVinculadoNaoTransfereSolicitacaoParaOutraFamilia()
        {
            const Servicos debitos = Servicos.AACBSConsultarDebitos;
            const Servicos creditos = Servicos.AACBSConsultarCreditos;
            using (var contexto = CriarContexto(2, "debitos", debitos))
            {
                Abrir(contexto, "debitos", debitos);
                var tiquete = XElement.Parse(LerRetorno("debitos", 1, debitos)).Element(Ns + "tiqueteSolicitacao").Value;
                contexto.Responder = () => AlterarCampo(LerRetorno("creditos", 1, creditos), "tiqueteSolicitacao", tiquete);
                var aberturaCreditos = LerPedido("creditos", 1, creditos);

                ExecutarComErro(contexto.Empresa, creditos, "credito-tiquete-repetido", aberturaCreditos);
                ExecutarComErro(contexto.Empresa, creditos, "credito-tiquete-repetido", aberturaCreditos);
                Assert.Equal(new[] { debitos, creditos }, contexto.Chamadas.Select(c => c.Servico).ToArray());

                var linkDebitos = RetornoLink("debitos");
                var pedidoLink = LerPedido("debitos", 3, Link);
                ExecutarComSucesso(contexto, "debitos", Link, "link-debitos", pedidoLink, linkDebitos);
                ExecutarComErro(contexto.Empresa, Download, "familia-recusada", AlterarCampo(
                    PedidoComUrlDoLink("debitos", linkDebitos), "tipoConsulta", "CREDITOS"));
                Assert.Equal(new[] { debitos, creditos, Link }, contexto.Chamadas.Select(c => c.Servico).ToArray());
            }
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public void ColisaoDeTiqueteEntreAmbientesPreservaOsRecibosSemNovoPost(int primeiroAmbiente)
        {
            const string familia = "debitos";
            const string idSegundaAbertura = "erp-tiquete-repetido-outro-ambiente";
            const Servicos abertura = Servicos.AACBSConsultarDebitos;
            using (var contexto = CriarContexto(primeiroAmbiente, familia, abertura))
            {
                Abrir(contexto, familia, abertura);
                var reciboOriginal = LerRetorno(familia, 1, abertura);
                var reciboEmConflito = AlterarCampo(reciboOriginal, "tEASegundos", "314");
                var empresa = RecarregarEmpresa(contexto);
                empresa.AACBSAmbiente = 3 - primeiroAmbiente;
                contexto.Responder = () => reciboEmConflito;

                ExecutarComErro(empresa, abertura, idSegundaAbertura, LerPedido(familia, 1, abertura));
                Assert.Equal(reciboOriginal, File.ReadAllText(CaminhoRetorno(empresa, IdAbertura, abertura)));
                ConferirReciboParaConciliacao(empresa, idSegundaAbertura, abertura, reciboEmConflito);
                ExecutarComErro(empresa, ConsultarSituacao, "situacao-tiquete-colidido", LerPedido(familia, 2, ConsultarSituacao));

                File.Delete(Path.ChangeExtension(CaminhoRetorno(empresa, idSegundaAbertura, abertura), ".err"));
                empresa = RecarregarEmpresa(contexto);
                ExecutarComErro(empresa, abertura, idSegundaAbertura, LerPedido(familia, 1, abertura));
                ConferirReciboParaConciliacao(empresa, idSegundaAbertura, abertura, reciboEmConflito);
                Assert.Equal(new[] { abertura, abertura }, contexto.Chamadas.Select(chamada => chamada.Servico).ToArray());
                Assert.Equal(new[] { primeiroAmbiente, 3 - primeiroAmbiente },
                    contexto.Chamadas.Select(chamada => (int)chamada.Configuracao.TipoAmbiente).ToArray());
            }
        }

        [Theory]
        [InlineData("desfecho intacto")]
        [InlineData("desfecho truncado")]
        [InlineData("diário ausente")]
        public void ReconciliacaoRecuperaErroDeContextoAposInterrupcaoDaGravacao(string interrupcao)
        {
            const string familia = "debitos";
            const Servicos abertura = Servicos.AACBSConsultarDebitos;
            using (var contexto = CriarContexto(2, familia, abertura))
            {
                var empresa = contexto.Empresa;
                var registro = AACBSTentativa.Caminho(empresa, contexto.ArquivoEnvio, AACBSTentativa.ExtensaoAbertura);
                var recibo = LerRetorno(familia, 1, abertura);
                contexto.Responder = () =>
                {
                    DanificarOrigem(Path.ChangeExtension(registro, AACBSContextoSolicitacao.ExtensaoOrigem), "ausente");
                    return recibo;
                };

                ProcessarArquivo(contexto.ArquivoEnvio);
                var caminhoErro = Path.ChangeExtension(CaminhoRetorno(empresa, IdAbertura, abertura), ".err");
                var erroOriginal = File.ReadAllText(caminhoErro);
                ConferirReciboParaConciliacao(empresa, IdAbertura, abertura, recibo);

                if (interrupcao == "diário ausente")
                {
                    File.Delete(registro);
                }
                else
                {
                    using (var diario = new FileStream(registro, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                    {
                        AACBSTentativa.MarcarEstado(diario, AACBSTentativa.Resposta);
                        if (interrupcao == "desfecho truncado")
                        {
                            diario.SetLength(diario.Length - 1);
                            diario.Flush(true);
                        }
                    }
                }
                File.Delete(caminhoErro);
                var pendente = Path.Combine(empresa.PastaXmlEnvio, "Temp", Path.GetFileName(contexto.ArquivoEnvio));
                File.WriteAllText(pendente, LerPedido(familia, 1, abertura));

                empresa = RecarregarEmpresa(contexto);
                Processar.ReconciliarPedidoAACBS(0, pendente);

                Assert.False(File.Exists(pendente));
                ConferirErro(empresa, IdAbertura, abertura, "Contexto");
                if (interrupcao == "desfecho intacto")
                {
                    Assert.Equal(erroOriginal, File.ReadAllText(caminhoErro));
                }
                ConferirReciboParaConciliacao(empresa, IdAbertura, abertura, recibo);
                Assert.Single(contexto.Chamadas);
                using (var diario = File.OpenRead(registro))
                {
                    Assert.Equal(AACBSTentativa.FalhaEntregue, AACBSTentativa.LerEstado(diario, out var exigeOrigem));
                    Assert.True(exigeOrigem);
                }
            }
        }

        [Theory]
        [InlineData(1, false)]
        [InlineData(1, true)]
        [InlineData(2, false)]
        [InlineData(2, true)]
        public void FalhaDoAutorizadorNaoAlternaAmbienteNemRepeteAbertura(int ambiente, bool falhaOAuth)
        {
            const Servicos abertura = Servicos.AACBSConsultarDebitos;
            const string mensagemOAuth = "SEGREDO-SINTETICO-NA-EXCECAO";
            const string familia = "debitos";
            var recusaFiscal = Xml("retConsultarDebitos",
                "<codigoErro>NAO_AUTORIZADO_SINTETICO</codigoErro><mensagemErro>Solicitação recusada.</mensagemErro>");
            using (var contexto = CriarContexto(ambiente, familia, abertura))
            {
                contexto.Responder = () => falhaOAuth
                    ? throw new InvalidOperationException("AACBS Autenticar: " + mensagemOAuth)
                    : recusaFiscal;

                ProcessarArquivo(contexto.ArquivoEnvio);

                var caminhoXml = CaminhoRetorno(contexto.Empresa, IdAbertura, abertura);
                if (falhaOAuth)
                {
                    ConferirErro(contexto.Empresa, IdAbertura, abertura, "Autenticação");
                    var erro = File.ReadAllText(Path.ChangeExtension(caminhoXml, ".err"));
                    Assert.DoesNotContain(mensagemOAuth, erro);
                    Assert.DoesNotContain("access_token", erro);
                }
                else
                {
                    Assert.Equal(recusaFiscal, File.ReadAllText(caminhoXml));
                    Assert.False(File.Exists(Path.ChangeExtension(caminhoXml, ".err")));
                }

                File.WriteAllText(contexto.ArquivoEnvio, LerPedido(familia, 1, abertura));
                ProcessarArquivo(contexto.ArquivoEnvio);

                var chamada = Assert.Single(contexto.Chamadas);
                Assert.Equal(abertura, chamada.Servico);
                Assert.Equal(ambiente, (int)chamada.Configuracao.TipoAmbiente);
            }
        }

        [Theory]
        [InlineData(1, "rad", Servicos.AACBSGerarDarfAdquirente)]
        [InlineData(2, "pcont", Servicos.AACBSGerarDarfContribuinte)]
        public void AberturaDarfIndeterminadaContinuaReservadaDepoisDeTrocarAmbiente(
            int ambiente, string familia, Servicos abertura)
        {
            using (var contexto = CriarContexto(ambiente, familia, abertura))
            {
                contexto.Responder = () => throw new TimeoutException("Falha sintética após solicitar abertura.");
                ProcessarArquivo(contexto.ArquivoEnvio);

                ConferirErro(contexto.Empresa, IdAbertura, abertura, "Transporte");
                var caminhoErro = Path.ChangeExtension(CaminhoRetorno(contexto.Empresa, IdAbertura, abertura), ".err");
                Assert.Contains("ResultadoIndeterminado|true", File.ReadAllText(caminhoErro));

                var empresa = RecarregarEmpresa(contexto);
                empresa.AACBSAmbiente = 3 - ambiente;
                var duplicado = GravarPedido(empresa, IdAbertura, abertura, LerPedido(familia, 1, abertura));
                ProcessarArquivo(duplicado);

                Assert.Equal(ambiente, (int)Assert.Single(contexto.Chamadas).Configuracao.TipoAmbiente);
                Assert.True(File.Exists(caminhoErro));
            }
        }

        private static Contexto CriarContexto(int ambiente, string familia, Servicos abertura)
        {
            var contexto = new Contexto(IdAbertura + AACBSArquivos.Extensao(abertura).EnvioXML,
                LerPedido(familia, 1, abertura), registrarContexto: false);
            contexto.Empresa.AmbienteCodigo = ambiente == 2 ? 1 : 2;
            contexto.Empresa.AACBSAmbiente = ambiente;
            contexto.Empresa.AACBSIdentidadeTentativas = IdentidadeEmpresa;
            return contexto;
        }

        private static Empresa RecarregarEmpresa(Contexto contexto)
        {
            // Substitui o cadastro em memória e conserva somente os registros do fluxo no disco.
            var anterior = contexto.Empresa;
            var recarregada = Contexto.CriarEmpresa(anterior.PastaXmlEnvio, anterior.PastaXmlRetorno, anterior.Servico);
            recarregada.AmbienteCodigo = anterior.AmbienteCodigo;
            recarregada.AACBSAmbiente = anterior.AACBSAmbiente;
            recarregada.AACBSIdentidadeTentativas = anterior.AACBSIdentidadeTentativas;
            Empresas.Configuracoes[0] = recarregada;
            return recarregada;
        }

        private static void AlterarContexto(Empresa empresa, string divergencia)
        {
            switch (divergencia)
            {
                case "ambiente": empresa.AACBSAmbiente = 3 - empresa.AACBSAmbiente; break;
                case "identidade": empresa.AACBSIdentidadeTentativas = "identidade-reconfigurada-sintetica"; break;
                case "contribuinte": empresa.AACBSCnpjMatriz = "00000002000180"; break;
                case "id-credencial": empresa.AACBSClientID = "client-id-reconfigurado-sintetico"; break;
                case "segredo": empresa.AACBSClientSecret = "client-secret-reconfigurado-sintetico"; break;
                default: throw new ArgumentOutOfRangeException(nameof(divergencia));
            }
        }

        private void Abrir(Contexto contexto, string familia, Servicos abertura) =>
            ExecutarComSucesso(contexto, familia, abertura, IdAbertura, LerPedido(familia, 1, abertura),
                LerRetorno(familia, 1, abertura));

        private void ExecutarComSucesso(Contexto contexto, string familia, Servicos servico, string id,
            string xml, string retorno = null)
        {
            var empresa = Empresas.Configuracoes[0];
            var caminhoRetorno = CaminhoRetorno(empresa, id, servico);
            var etapa = servico == ConsultarSituacao ? 2 : servico == Link ? 3 : 4;
            var esperado = retorno ?? LerRetorno(familia, etapa, servico);
            contexto.Responder = () => esperado;
            var caminho = GravarPedido(empresa, id, servico, xml);
            ProcessarArquivo(caminho);
            Assert.Equal(esperado, File.ReadAllText(caminhoRetorno));
            Assert.False(File.Exists(Path.ChangeExtension(caminhoRetorno, ".err")));
            Assert.False(File.Exists(caminho));
        }

        private void RecusarContinuacoes(Contexto contexto, Empresa empresa, string familia, string link, int indice = 0)
        {
            contexto.Responder = () => throw new InvalidOperationException("A recusa local não deve executar a DLL.");
            ExecutarComErro(empresa, ConsultarSituacao, "situacao-bloqueada", LerPedido(familia, 2, ConsultarSituacao), indice);
            ExecutarComErro(empresa, Link, "link-bloqueado", LerPedido(familia, 3, Link), indice);
            var pedido = AlterarCampo(PedidoComUrlDoLink(familia, link), "cnpj", empresa.AACBSCnpjMatriz.Substring(0, 8));
            ExecutarComErro(empresa, Download, "download-bloqueado", pedido, indice);
        }

        private void ExecutarComErro(Empresa empresa, Servicos servico, string id, string xml, int indice = 0,
            string categoria = "Contexto")
        {
            var caminho = GravarPedido(empresa, id, servico, xml);
            ProcessarArquivo(caminho, indice);
            ConferirErro(empresa, id, servico, categoria);
            Assert.False(File.Exists(caminho));
        }

        private static void ConferirErro(Empresa empresa, string id, Servicos servico, string categoria)
        {
            var caminho = CaminhoRetorno(empresa, id, servico);
            Assert.False(File.Exists(caminho));
            var erro = File.ReadAllText(Path.ChangeExtension(caminho, ".err"));
            Assert.Contains("Categoria|" + categoria, erro);
            Assert.DoesNotContain("example.com", erro);
            Assert.DoesNotContain(ClientSecret, erro);
        }

        private static void ConferirComprovantesSemSegredos(Empresa empresa)
        {
            var pasta = Path.Combine(empresa.PastaXmlErro, AACBSRetornos.PastaRegistros);
            var abertura = Assert.Single(Directory.GetFiles(pasta, "*.contexto.xml"));
            var link = Assert.Single(Directory.GetFiles(pasta, "*.link.xml"));
            foreach (var comprovante in new[] { abertura, link })
            {
                var xml = File.ReadAllText(comprovante);
                Assert.DoesNotContain(ClientID, xml);
                Assert.DoesNotContain(ClientSecret, xml);
                Assert.DoesNotContain("example.com", xml);
            }
        }

        private static void ConferirReciboParaConciliacao(Empresa empresa, string id, Servicos abertura, string recibo)
        {
            var pasta = Path.Combine(empresa.PastaXmlErro, AACBSRetornos.PastaRegistros);
            var arquivo = Assert.Single(Directory.GetFiles(pasta, "*" + AACBSTentativa.ExtensaoConciliacao));
            var erro = File.ReadAllText(Path.ChangeExtension(CaminhoRetorno(empresa, id, abertura), ".err"));
            var tiquete = XElement.Parse(recibo).Element(Ns + "tiqueteSolicitacao").Value;
            Assert.Equal(recibo, File.ReadAllText(arquivo));
            Assert.Contains(Path.GetFileName(arquivo), erro);
            Assert.Contains("ResultadoIndeterminado|true", erro);
            Assert.DoesNotContain(tiquete, erro);
            Assert.DoesNotContain(ClientID, erro);
        }

        private static void DanificarOrigem(string origem, string estado)
        {
            Assert.True(File.Exists(origem));
            if (estado == "ausente")
            {
                File.Delete(origem);
            }
            else if (estado == "alterada")
            {
                var comprovante = XElement.Load(origem, LoadOptions.PreserveWhitespace);
                comprovante.SetElementValue("ambiente", (string)comprovante.Element("ambiente") == "2" ? "1" : "2");
                comprovante.Save(origem, SaveOptions.DisableFormatting);
            }
            else
            {
                File.WriteAllText(origem, estado == "truncada" ? "<contextoAACBS" : "<contextoAACBS versao=\"1\" />");
            }
        }

        private static string GravarPedido(Empresa empresa, string id, Servicos servico, string xml)
        {
            var caminho = Path.Combine(empresa.PastaXmlEnvio, id + AACBSArquivos.Extensao(servico).EnvioXML);
            File.WriteAllText(caminho, xml);
            return caminho;
        }

        private static string CaminhoRetorno(Empresa empresa, string id, Servicos servico) =>
            Path.Combine(empresa.PastaXmlRetorno, id + AACBSArquivos.Extensao(servico).RetornoXML);

        private static string LerPedido(string familia, int etapa, Servicos servico) =>
            File.ReadAllText(AACBSModelosTests.Caminho(familia + "-000" + etapa + AACBSArquivos.Extensao(servico).EnvioXML));

        private static string LerRetorno(string familia, int etapa, Servicos servico) =>
            File.ReadAllText(AACBSModelosTests.Caminho(familia + "-000" + etapa + AACBSArquivos.Extensao(servico).RetornoXML, true));

        private static string RetornoLink(string familia)
        {
            var retorno = XElement.Parse(LerRetorno(familia, 3, Link));
            // A expiração é opcional. Exercite a correlação do link independentemente do relógio.
            retorno.Element(Ns + "urlAssinadaExpiraEm")?.Remove();
            return retorno.ToString();
        }

        private static string PedidoComUrlDoLink(string familia, string link)
        {
            var pedido = XElement.Parse(LerPedido(familia, 4, Download));
            pedido.Element(Ns + "urlAssinada").Value = XElement.Parse(link).Element(Ns + "urlAssinada").Value;
            pedido.Element(Ns + "urlAssinadaExpiraEm")?.Remove();
            return pedido.ToString();
        }

        private static string AlterarCampo(string xml, string campo, string valor)
        {
            var pedido = XElement.Parse(xml);
            pedido.Element(Ns + campo).Value = valor;
            return pedido.ToString();
        }
    }
}
