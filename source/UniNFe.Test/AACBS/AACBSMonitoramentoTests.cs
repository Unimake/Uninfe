using NFe.Components;
using NFe.Service;
using NFe.Service.AACBS;
using NFe.Settings;
using NFe.Threadings;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using UniNFe.Test.Abstractions;
using Xunit;
using MonitorDeArquivos = NFe.Threadings.FileSystemWatcher;

namespace UniNFe.Test.AACBS
{
    [Collection("AACBS Serial")]
    public class AACBSMonitoramentoTests : TaskTestFixtureBase
    {
        private static readonly TimeSpan TempoLimite = TimeSpan.FromSeconds(10);
        private const string SufixoSituacao = "-ped-aacbs-consultar-situacao-solicitacao.xml";
        private const string SufixoRetornoSituacao = "-ret-ped-aacbs-consultar-situacao-solicitacao.xml";
        private const string NamespaceAACBS = "http://www.unimake.com.br/dfe/aacbs";
        private const string PedidoSituacao = "<consultarSituacaoSolicitacao xmlns=\"" + NamespaceAACBS +
            "\" versao=\"1.00\"><tiqueteSolicitacao>debito-teste-0001</tiqueteSolicitacao></consultarSituacaoSolicitacao>";
        private const string RetornoSituacao = "<retConsultarSituacaoSolicitacao xmlns=\"" + NamespaceAACBS +
            "\" versao=\"1.00\"><situacao>PENDENTE</situacao></retConsultarSituacaoSolicitacao>";
        private const string SufixoDebitos = "-ped-aacbs-consultar-debitos.xml";
        private const string PedidoDebitos = "<consultarDebitos xmlns=\"" + NamespaceAACBS +
            "\" versao=\"1.00\"><cnpj>00000001</cnpj></consultarDebitos>";

        [Fact]
        public void ArquivoVazioChegaAoDispatcherSemConsultarCertificadoOuDll()
        {
            using (var contexto = new ContextoMonitor(TipoAplicativo.Nfe))
            {
                var chamadasDll = 0;
                TaskAACBS.ExecutarServico = (_, xml, configuracao) =>
                {
                    Interlocked.Increment(ref chamadasDll);
                    return RetornoSituacao;
                };
                contexto.Iniciar(ProcessarArquivo);
                var entrada = contexto.CriarArquivo("vazio-ped-aacbs-consultar-debitos.xml", string.Empty);
                var erro = Path.Combine(contexto.PastaRetorno, "vazio-ret-ped-aacbs-consultar-debitos.err");

                Assert.True(AguardarArquivo(erro, TempoLimite));
                Assert.False(File.Exists(entrada));
                Assert.Equal(0, Volatile.Read(ref chamadasDll));
                Assert.Equal(0, contexto.Provedor.Invocacoes);
            }
        }

        [Theory]
        [InlineData("debitos", Servicos.AACBSConsultarDebitos)]
        [InlineData("creditos", Servicos.AACBSConsultarCreditos)]
        [InlineData("rad", Servicos.AACBSGerarDarfAdquirente)]
        [InlineData("pcont", Servicos.AACBSGerarDarfContribuinte)]
        [InlineData("pagamentos", Servicos.AACBSConsultarPagamentos)]
        [InlineData("recolhimentos", Servicos.AACBSConsultarRecolhimentos)]
        public void InicializacaoSinalizaAberturaInterrompidaSemReenviar(string ciclo, Servicos servico)
        {
            var extensao = AACBSArquivos.Extensao(servico);
            var modelo = LerModeloAbertura(ciclo, extensao);
            using (var contexto = new ContextoMonitor(TipoAplicativo.NFCom))
            {
                var chamadasDll = 0;
                TaskAACBS.ExecutarServico = (_, xml, configuracao) =>
                {
                    Interlocked.Increment(ref chamadasDll);
                    return RetornoSituacao;
                };

                var temp = Path.Combine("Envio", "Temp");
                var interrompido = contexto.CriarArquivo("interrompido" + extensao.EnvioXML, modelo.Pedido, temp);
                var comResposta = contexto.CriarArquivo("com-resposta" + extensao.EnvioXML, modelo.Pedido, temp);
                var semRegistro = contexto.CriarArquivo("sem-registro" + extensao.EnvioXML, modelo.Pedido, temp);
                var respostaGuardada = contexto.CriarArquivo("resposta-guardada" + extensao.EnvioXML, modelo.Pedido, temp);
                var respostaEntregue = contexto.CriarArquivo("resposta-entregue" + extensao.EnvioXML, modelo.Pedido, temp);
                var falhaGuardada = contexto.CriarArquivo("falha-guardada" + extensao.EnvioXML, modelo.Pedido, temp);
                var situacaoOrfa = contexto.CriarArquivo("situacao-orfa" + SufixoSituacao, PedidoSituacao, temp);
                var resposta = modelo.Retorno;
                const string falha = "Versão UniNFe|teste\r\nErrorCode|0000000000\r\nMessage|Falha local simulada.\r\nCategoria|Arquivo";
                contexto.RegistrarTentativa(interrompido, AACBSTentativa.EmCurso);
                contexto.RegistrarTentativa(comResposta, AACBSTentativa.EmCurso, resposta);
                contexto.RegistrarTentativa(respostaGuardada, AACBSTentativa.Resposta, resposta);
                contexto.RegistrarTentativa(respostaEntregue, AACBSTentativa.RespostaEntregue, resposta);
                contexto.RegistrarTentativa(falhaGuardada, AACBSTentativa.Falha, falha);

                contexto.Iniciar(ProcessarArquivo);

                var pedidos = new[] { interrompido, comResposta, semRegistro, respostaGuardada, respostaEntregue, falhaGuardada, situacaoOrfa };
                Assert.True(SpinWait.SpinUntil(() => pedidos.All(arquivo => !File.Exists(arquivo)), TempoLimite));
                var erro = Path.Combine(contexto.PastaRetorno, "interrompido" + extensao.RetornoERR);
                Assert.True(AguardarArquivo(erro, TempoLimite));
                Assert.Contains("ResultadoIndeterminado|true", File.ReadAllText(erro));
                var retornoRecuperado = Path.Combine(contexto.PastaRetorno, "com-resposta" + extensao.RetornoXML);
                Assert.Equal(resposta, File.ReadAllText(retornoRecuperado));
                Assert.Equal(resposta, File.ReadAllText(Path.Combine(contexto.PastaRetorno, "resposta-guardada" + extensao.RetornoXML)));
                Assert.False(File.Exists(Path.Combine(contexto.PastaRetorno, "resposta-entregue" + extensao.RetornoXML)));
                Assert.Equal(falha, File.ReadAllText(Path.Combine(contexto.PastaRetorno, "falha-guardada" + extensao.RetornoERR)));
                var caminhoErroSemRegistro = Path.Combine(contexto.PastaRetorno, "sem-registro" + extensao.RetornoERR);
                var erroSemRegistro = File.ReadAllText(caminhoErroSemRegistro);
                Assert.Contains("Categoria|Tentativa", erroSemRegistro);
                Assert.Contains("ResultadoIndeterminado|true", erroSemRegistro);
                Assert.DoesNotContain("outro identificador", erroSemRegistro);
                Assert.DoesNotContain("outro identificador", File.ReadAllText(erro));
                var arquivado = Path.Combine(contexto.PastaTemporaria, "Erro", AACBSRetornos.PastaRegistros,
                    Path.GetFileName(semRegistro));
                Assert.Equal(modelo.Pedido, File.ReadAllText(arquivado));
                if (servico == Servicos.AACBSConsultarDebitos || servico == Servicos.AACBSConsultarCreditos)
                {
                    Assert.Contains("retome pelo mesmo tíquete", erroSemRegistro);
                }

                File.Delete(caminhoErroSemRegistro);
                var reapresentado = contexto.CriarArquivo("sem-registro" + extensao.EnvioXML, modelo.Pedido);
                Assert.True(AguardarArquivo(caminhoErroSemRegistro, TempoLimite));
                Assert.Equal(erroSemRegistro, File.ReadAllText(caminhoErroSemRegistro));
                Assert.True(SpinWait.SpinUntil(() => !File.Exists(reapresentado), TempoLimite));
                Assert.True(File.Exists(Path.Combine(contexto.PastaRetorno, "situacao-orfa-ret-ped-aacbs-consultar-situacao-solicitacao.err")));
                Assert.Equal(0, Volatile.Read(ref chamadasDll));
                Assert.Equal(0, contexto.Provedor.Invocacoes);
            }
        }

        [Fact]
        public void MonitorRedescobrePedidoOrfaoAoRestaurarEnvioSemReiniciar()
        {
            using (var contexto = new ContextoMonitor(TipoAplicativo.NFCom))
            {
                var chamadasDll = 0;
                TaskAACBS.ExecutarServico = (_, xml, configuracao) =>
                {
                    Interlocked.Increment(ref chamadasDll);
                    return RetornoSituacao;
                };
                var envio = Path.Combine(contexto.PastaTemporaria, "Envio");
                var envioIndisponivel = Path.Combine(contexto.PastaTemporaria, "EnvioIndisponivel");
                var temporario = contexto.CriarArquivo("orfa-de-envio" + SufixoSituacao, PedidoSituacao, Path.Combine("Envio", "Temp"));
                contexto.RegistrarTentativa(temporario, AACBSTentativa.Resposta, RetornoSituacao, ".entrega");
                var retorno = Path.Combine(contexto.PastaRetorno, "orfa-de-envio" + SufixoRetornoSituacao);
                var erro = Path.ChangeExtension(retorno, ".err");

                Directory.Move(envio, envioIndisponivel);
                contexto.Iniciar(ProcessarArquivo);
                contexto.CriarArquivo("marcador" + SufixoSituacao, PedidoSituacao, "Validar");
                var marcador = Path.Combine(contexto.PastaRetorno, "marcador-ret-ped-aacbs-consultar-situacao-solicitacao.err");
                Assert.True(AguardarArquivo(marcador, TempoLimite));
                Assert.False(File.Exists(retorno));
                Assert.False(AACBSArquivos.AusenciaConfirmada(temporario));

                Directory.Move(envioIndisponivel, envio);

                Assert.True(AguardarArquivo(retorno, TempoLimite));
                Assert.Equal(RetornoSituacao, File.ReadAllText(retorno));
                Assert.True(SpinWait.SpinUntil(() => AACBSArquivos.AusenciaConfirmada(temporario), TempoLimite));
                Assert.False(File.Exists(erro));
                Assert.Equal(0, Volatile.Read(ref chamadasDll));
                Assert.Equal(0, contexto.Provedor.Invocacoes);
            }
        }

        [Fact]
        public void TempIndisponivelMantemPedidoPendenteSemEmitirErroDefinitivo()
        {
            using (var contexto = new ContextoMonitor(TipoAplicativo.NFCom))
            {
                var chamadasDll = 0;
                var resposta = AACBSTestFixture.Xml("retConsultarDebitos",
                    "<tiqueteSolicitacao>debito-teste-0001</tiqueteSolicitacao><tEASegundos>50</tEASegundos>");
                TaskAACBS.ExecutarServico = (_, xml, configuracao) =>
                {
                    Interlocked.Increment(ref chamadasDll);
                    return resposta;
                };

                var pastaTemp = Path.Combine(contexto.PastaTemporaria, "Envio", "Temp");
                Directory.Delete(pastaTemp);
                File.WriteAllText(pastaTemp, "Arquivo que impede a criação do diretório Temp.");
                var entrada = contexto.CriarArquivo("pendente" + SufixoDebitos, PedidoDebitos);
                var erro = Path.Combine(contexto.PastaRetorno, "pendente-ret-ped-aacbs-consultar-debitos.err");
                var retorno = Path.Combine(contexto.PastaRetorno, "pendente-ret-ped-aacbs-consultar-debitos.xml");
                contexto.CriarArquivo("marcador" + SufixoSituacao, PedidoSituacao, "Validar");
                var erroMarcador = Path.Combine(contexto.PastaRetorno, "marcador-ret-ped-aacbs-consultar-situacao-solicitacao.err");

                contexto.Iniciar(ProcessarArquivo);
                Assert.True(AguardarArquivo(erroMarcador, TempoLimite));
                Assert.Equal(0, Volatile.Read(ref chamadasDll));
                Assert.True(File.Exists(entrada));
                Assert.False(File.Exists(erro));

                File.Delete(pastaTemp);
                Directory.CreateDirectory(pastaTemp);

                Assert.True(AguardarArquivo(retorno, TempoLimite));
                Assert.Equal(resposta, File.ReadAllText(retorno));
                Assert.Equal(1, Volatile.Read(ref chamadasDll));
                Assert.False(File.Exists(entrada));
                Assert.False(File.Exists(erro));
            }
        }

        [Fact]
        public void DescobertaEmPastaRetornoPreservaXmlPublicadoERecuperaPedidoComIdentificadorTerminadoEmRet()
        {
            using (var contexto = new ContextoMonitor(TipoAplicativo.NFCom))
            {
                var chamadasDll = 0;
                TaskAACBS.ExecutarServico = (_, xml, configuracao) =>
                {
                    Interlocked.Increment(ref chamadasDll);
                    return RetornoSituacao;
                };

                var temp = Path.Combine("Envio", "Temp");
                var pastaRetorno = contexto.UsarTempComoPastaRetorno();
                var retornoAnterior = contexto.CriarArquivo("publicado" + SufixoRetornoSituacao, RetornoSituacao, temp);
                var pedido = contexto.CriarArquivo("interrompido-ret" + SufixoSituacao, PedidoSituacao, temp);
                contexto.RegistrarTentativa(pedido, AACBSTentativa.Resposta, RetornoSituacao, ".entrega");

                contexto.Iniciar(ProcessarArquivo);

                var retornoRecuperado = Path.Combine(pastaRetorno, "interrompido-ret" + SufixoRetornoSituacao);
                Assert.True(AguardarArquivo(retornoRecuperado, TempoLimite));
                Assert.True(SpinWait.SpinUntil(() => AACBSArquivos.AusenciaConfirmada(pedido), TempoLimite));
                // Acompanha outra varredura para garantir que o resultado recuperado também permaneça disponível.
                Assert.False(SpinWait.SpinUntil(() => !File.Exists(retornoAnterior) || !File.Exists(retornoRecuperado),
                    TimeSpan.FromSeconds(6)));
                Assert.Equal(RetornoSituacao, File.ReadAllText(retornoAnterior));
                Assert.Equal(RetornoSituacao, File.ReadAllText(retornoRecuperado));
                Assert.Empty(Directory.GetFiles(pastaRetorno, "*.err"));
                Assert.Equal(0, Volatile.Read(ref chamadasDll));
            }
        }

        [Theory]
        [InlineData(null, Servicos.AACBSConsultarSituacaoSolicitacao, false, false)]
        [InlineData(null, Servicos.AACBSConsultarSituacaoSolicitacao, true, false)]
        [InlineData(null, Servicos.AACBSConsultarSituacaoSolicitacao, false, true)]
        [InlineData("rad", Servicos.AACBSGerarDarfAdquirente, false, false)]
        [InlineData("pcont", Servicos.AACBSGerarDarfContribuinte, true, false)]
        [InlineData("pagamentos", Servicos.AACBSConsultarPagamentos, false, false)]
        [InlineData("recolhimentos", Servicos.AACBSConsultarRecolhimentos, true, false)]
        public void MonitorRecuperaEntregaQuandoPastaRetornoVolta(string cicloAbertura, Servicos servico, bool devolverErro, bool compartilhada)
        {
            var extensao = AACBSArquivos.Extensao(servico);
            var modelo = cicloAbertura == null ? (Pedido: PedidoSituacao, Retorno: RetornoSituacao) : LerModeloAbertura(cicloAbertura, extensao);
            using (var concluiuPedido = new ManualResetEventSlim())
            using (var contexto = new ContextoMonitor(TipoAplicativo.NFCom))
            using (var eventos = new ThreadControlEvents())
            {
                var chamadasDll = 0;
                TaskAACBS.ExecutarServico = (_, xml, configuracao) =>
                {
                    Interlocked.Increment(ref chamadasDll);
                    if (devolverErro)
                    {
                        throw new TimeoutException("Falha local simulada.");
                    }
                    return modelo.Retorno;
                };

                var nome = "entrega-pendente" + extensao.EnvioXML;
                var temporario = Path.Combine(contexto.PastaTemporaria, "Envio", "Temp", nome);
                var retorno = Path.Combine(contexto.PastaRetorno, "entrega-pendente" + extensao.RetornoXML);
                var esperado = devolverErro ? Path.ChangeExtension(retorno, ".err") : retorno;
                var retornoOutraEmpresa = compartilhada ? contexto.CompartilharPastaEnvio() : null;
                ThreadItem.ThreadReleasedHandler aoLiberar = item =>
                {
                    if (item.FileInfo.Name == nome)
                    {
                        concluiuPedido.Set();
                    }
                };
                ThreadItem.OnReleased += aoLiberar;
                try
                {
                    Directory.Delete(contexto.PastaRetorno);
                    File.WriteAllText(contexto.PastaRetorno, "Bloqueio temporário da pasta Retorno.");
                    contexto.Iniciar(null);
                    var entrada = contexto.CriarArquivo(nome, modelo.Pedido, registrarContexto: cicloAbertura == null);

                    Assert.True(concluiuPedido.Wait(TempoLimite));
                    Assert.True(File.Exists(temporario));
                    Assert.False(File.Exists(entrada));
                    Assert.False(File.Exists(esperado));
                    Assert.Equal(1, Volatile.Read(ref chamadasDll));

                    if (compartilhada)
                    {
                        // A outra empresa continua vigiando a origem do pedido.
                        MonitoraPasta.fsw[0].StopWatch = true;
                    }
                    File.Delete(contexto.PastaRetorno);
                    Directory.CreateDirectory(contexto.PastaRetorno);

                    Assert.True(AguardarArquivo(esperado, TempoLimite));
                    if (devolverErro)
                    {
                        var erro = File.ReadAllText(esperado);
                        Assert.Contains("Categoria|Transporte", erro);
                        if (cicloAbertura != null)
                        {
                            Assert.Contains("ResultadoIndeterminado|true", erro);
                        }
                    }
                    else
                    {
                        Assert.Equal(modelo.Retorno, File.ReadAllText(esperado));
                    }
                    Assert.True(SpinWait.SpinUntil(() => !File.Exists(temporario), TempoLimite));
                    if (compartilhada)
                    {
                        Assert.Empty(Directory.GetFiles(retornoOutraEmpresa));
                    }
                    Assert.Equal(1, Volatile.Read(ref chamadasDll));
                    Assert.Equal(0, contexto.Provedor.Invocacoes);
                }
                finally
                {
                    ThreadItem.OnReleased -= aoLiberar;
                }
            }
        }

        [Theory]
        [InlineData(null, Servicos.AACBSConsultarSituacaoSolicitacao)]
        [InlineData("rad", Servicos.AACBSGerarDarfAdquirente)]
        [InlineData("pcont", Servicos.AACBSGerarDarfContribuinte)]
        [InlineData("pagamentos", Servicos.AACBSConsultarPagamentos)]
        [InlineData("recolhimentos", Servicos.AACBSConsultarRecolhimentos)]
        public void ReiniciarMonitorPreservaSemaforoEPedidoAACBSAtivo(string cicloAbertura, Servicos servico)
        {
            var extensao = AACBSArquivos.Extensao(servico);
            var modelo = cicloAbertura == null ? (Pedido: PedidoSituacao, Retorno: RetornoSituacao) : LerModeloAbertura(cicloAbertura, extensao);
            using (var iniciou = new ManualResetEventSlim())
            using (var liberar = new ManualResetEventSlim())
            using (var contexto = new ContextoMonitor(TipoAplicativo.NFCom))
            using (var eventos = new ThreadControlEvents())
            {
                var chamadasDll = 0;
                TaskAACBS.ExecutarServico = (_, xml, configuracao) =>
                {
                    Interlocked.Increment(ref chamadasDll);
                    iniciou.Set();
                    liberar.Wait();
                    return modelo.Retorno;
                };

                var pool = MonitorDeArquivos._pool;
                var nome = "ativo" + extensao.EnvioXML;
                var arquivoTemp = Path.Combine(contexto.PastaTemporaria, "Envio", "Temp", nome);
                var erro = Path.Combine(contexto.PastaRetorno, "ativo" + extensao.RetornoERR);
                var retorno = Path.Combine(contexto.PastaRetorno, "ativo" + extensao.RetornoXML);
                contexto.Iniciar(null);

                try
                {
                    contexto.CriarArquivo(nome, modelo.Pedido, registrarContexto: cicloAbertura == null);
                    Assert.True(iniciou.Wait(TempoLimite));
                    ThreadService.Stop();
                    new MonitoraPasta();
                    contexto.CriarArquivo("apos-reinicio" + SufixoSituacao, PedidoSituacao, "Contingencia");
                    Assert.True(AguardarArquivo(Path.Combine(contexto.PastaRetorno,
                        "apos-reinicio-ret-ped-aacbs-consultar-situacao-solicitacao.err"), TempoLimite));
                    Assert.Same(pool, MonitorDeArquivos._pool);
                    Assert.True(File.Exists(arquivoTemp));
                    Assert.False(File.Exists(erro));

                    var duplicado = cicloAbertura == null ? null : contexto.CriarArquivo(nome, modelo.Pedido);
                    liberar.Set();
                    Assert.True(AguardarArquivo(retorno, TempoLimite));
                    if (duplicado != null)
                    {
                        Assert.True(SpinWait.SpinUntil(() => !File.Exists(duplicado) && !File.Exists(arquivoTemp), TempoLimite));
                    }
                    Assert.Equal(modelo.Retorno, File.ReadAllText(retorno));
                    Assert.Equal(1, Volatile.Read(ref chamadasDll));
                    Assert.False(File.Exists(erro));
                }
                finally
                {
                    liberar.Set();
                }
            }
        }

        [Fact]
        public void PedidoAssumidoSemDespachanteRecebeErroLocal()
        {
            using (var contexto = new ContextoMonitor(TipoAplicativo.NFCom))
            {
                var chamadasDll = 0;
                TaskAACBS.ExecutarServico = (_, xml, configuracao) =>
                {
                    Interlocked.Increment(ref chamadasDll);
                    return RetornoSituacao;
                };

                contexto.Iniciar(null);
                var nome = "sem-despachante" + SufixoSituacao;
                var entrada = contexto.CriarArquivo(nome, PedidoSituacao);
                var erro = Path.Combine(contexto.PastaRetorno, "sem-despachante-ret-ped-aacbs-consultar-situacao-solicitacao.err");
                var temporario = Path.Combine(contexto.PastaTemporaria, "Envio", "Temp", nome);

                Assert.True(AguardarArquivo(erro, TempoLimite));
                Assert.True(SpinWait.SpinUntil(() => !File.Exists(temporario), TempoLimite));
                Assert.False(File.Exists(entrada));
                Assert.Equal(0, Volatile.Read(ref chamadasDll));
            }
        }

        [Fact]
        public void ReclassificaXmlAlteradoEnquantoFiscalA3EstaOcupado()
        {
            using (var iniciouFiscal = new ManualResetEventSlim())
            using (var liberarFiscal = new ManualResetEventSlim())
            using (var contexto = new ContextoMonitor(TipoAplicativo.NFCom))
            {
                var sufixoFiscal = Propriedade.Extensao(Propriedade.TipoEnvio.PedSta).EnvioXML;
                var nomePrimeiroFiscal = "fiscal" + sufixoFiscal;
                var nomeAlterado = "alterado" + sufixoFiscal;
                var erroAlterado = Path.Combine(contexto.PastaRetorno, Path.ChangeExtension(nomeAlterado, ".err"));
                var retornoMarcador = Path.Combine(contexto.PastaRetorno, "marcador" + SufixoRetornoSituacao);
                var chamadasDll = 0;
                TaskAACBS.ExecutarServico = (_, xml, configuracao) =>
                {
                    Interlocked.Increment(ref chamadasDll);
                    return RetornoSituacao;
                };
                contexto.Iniciar(item =>
                {
                    if (item.FileInfo.Name == nomePrimeiroFiscal)
                    {
                        iniciouFiscal.Set();
                        liberarFiscal.Wait();
                        item.FileInfo.Delete();
                        return;
                    }
                    ProcessarArquivo(item);
                });

                try
                {
                    contexto.CriarArquivo(nomePrimeiroFiscal, "<pedidoFiscal />");
                    Assert.True(iniciouFiscal.Wait(TempoLimite));
                    var invocacoesA3 = contexto.Provedor.Invocacoes;

                    var alterado = contexto.CriarArquivo(nomeAlterado, "<pedidoFiscal />");
                    File.SetCreationTimeUtc(alterado, DateTime.UtcNow.AddSeconds(-15));
                    contexto.CriarArquivo("marcador" + SufixoSituacao, PedidoSituacao, registrarContexto: true);
                    Assert.True(AguardarArquivo(retornoMarcador, TempoLimite));
                    Assert.True(File.Exists(alterado));

                    File.WriteAllText(alterado, PedidoSituacao);
                    Assert.True(AguardarArquivo(erroAlterado, TempoLimite));
                    Assert.Contains("Categoria|Arquivo", File.ReadAllText(erroAlterado));
                    Assert.Equal(1, Volatile.Read(ref chamadasDll));
                    Assert.Equal(invocacoesA3, contexto.Provedor.Invocacoes);
                }
                finally
                {
                    liberarFiscal.Set();
                }
            }
        }

        [Theory]
        [InlineData(TipoAplicativo.Nfe, null, Servicos.AACBSConsultarSituacaoSolicitacao)]
        [InlineData(TipoAplicativo.NFCom, null, Servicos.AACBSConsultarSituacaoSolicitacao)]
        [InlineData(TipoAplicativo.Nfe, "rad", Servicos.AACBSGerarDarfAdquirente)]
        [InlineData(TipoAplicativo.NFCom, "pcont", Servicos.AACBSGerarDarfContribuinte)]
        [InlineData(TipoAplicativo.NFCom, "pagamentos", Servicos.AACBSConsultarPagamentos)]
        [InlineData(TipoAplicativo.Nfe, "recolhimentos", Servicos.AACBSConsultarRecolhimentos)]
        public void AACBSAndaEnquantoFiscalA3AguardaESemAlterarOrdemFiscal(TipoAplicativo tipo, string cicloAbertura, Servicos servico)
        {
            var extensao = AACBSArquivos.Extensao(servico);
            var modelo = cicloAbertura == null ? (Pedido: PedidoSituacao, Retorno: RetornoSituacao) : LerModeloAbertura(cicloAbertura, extensao);
            using (var primeiroFiscalIniciado = new ManualResetEventSlim())
            using (var liberarFiscal = new ManualResetEventSlim())
            using (var contexto = new ContextoMonitor(tipo))
            {
                var comandoFiscal = Propriedade.Extensao(Propriedade.TipoEnvio.PedSta).EnvioXML;
                var primeiro = "fiscal-1" + comandoFiscal;
                var segundo = "fiscal-2" + comandoFiscal;
                var terceiro = "fiscal-3" + comandoFiscal;
                var despachados = new ConcurrentQueue<string>();
                var chamadasDll = 0;

                TaskAACBS.ExecutarServico = (_, xml, configuracao) =>
                {
                    Interlocked.Increment(ref chamadasDll);
                    return modelo.Retorno;
                };

                contexto.Iniciar(item =>
                {
                    if (item.FileInfo.Name.EndsWith(comandoFiscal, StringComparison.OrdinalIgnoreCase))
                    {
                        despachados.Enqueue(item.FileInfo.Name);
                        if (item.FileInfo.Name == primeiro)
                        {
                            primeiroFiscalIniciado.Set();
                            liberarFiscal.Wait();
                        }
                        item.FileInfo.Delete();
                        return;
                    }

                    ProcessarArquivo(item);
                });

                try
                {
                    contexto.CriarArquivo(primeiro, "<pedidoFiscal />");
                    Assert.True(primeiroFiscalIniciado.Wait(TempoLimite));
                    var chamadasA3 = contexto.Provedor.Invocacoes;
                    Assert.True(chamadasA3 > 0);

                    var arquivoSegundo = contexto.CriarArquivo(segundo, "<pedidoFiscal />");
                    var arquivoTerceiro = contexto.CriarArquivo(terceiro, "<pedidoFiscal />");
                    File.SetCreationTimeUtc(arquivoSegundo, DateTime.UtcNow.AddSeconds(-15));
                    File.SetCreationTimeUtc(arquivoTerceiro, DateTime.UtcNow.AddSeconds(-10));
                    contexto.CriarArquivo("consulta-aacbs" + extensao.EnvioXML, modelo.Pedido, registrarContexto: cicloAbertura == null);

                    var retorno = Path.Combine(contexto.PastaRetorno, "consulta-aacbs" + extensao.RetornoXML);
                    Assert.True(AguardarArquivo(retorno, TempoLimite));
                    Assert.Equal(modelo.Retorno, File.ReadAllText(retorno));
                    Assert.Equal(new[] { primeiro }, despachados.ToArray());
                    Assert.True(File.Exists(arquivoSegundo));
                    Assert.True(File.Exists(arquivoTerceiro));
                    Assert.Equal(1, Volatile.Read(ref chamadasDll));
                    Assert.Equal(chamadasA3, contexto.Provedor.Invocacoes);

                    liberarFiscal.Set();
                    Assert.True(SpinWait.SpinUntil(() => despachados.Count == 3, TempoLimite));
                    Assert.Equal(new[] { primeiro, segundo, terceiro }, despachados.ToArray());
                }
                finally
                {
                    liberarFiscal.Set();
                }
            }
        }

        [Theory]
        [InlineData("Geral", null, Servicos.AACBSConsultarSituacaoSolicitacao)]
        [InlineData("Lote", null, Servicos.AACBSConsultarSituacaoSolicitacao)]
        [InlineData("Contingencia", null, Servicos.AACBSConsultarSituacaoSolicitacao)]
        [InlineData("Validar", null, Servicos.AACBSConsultarSituacaoSolicitacao)]
        [InlineData("Geral", "rad", Servicos.AACBSGerarDarfAdquirente)]
        [InlineData("Lote", "pcont", Servicos.AACBSGerarDarfContribuinte)]
        [InlineData("Contingencia", "pcont", Servicos.AACBSGerarDarfContribuinte)]
        [InlineData("Validar", "rad", Servicos.AACBSGerarDarfAdquirente)]
        [InlineData("Geral", "pagamentos", Servicos.AACBSConsultarPagamentos)]
        [InlineData("Validar", "recolhimentos", Servicos.AACBSConsultarRecolhimentos)]
        public void WatcherRejeitaPedidoForaDoEnvioDaEmpresa(string pasta, string cicloAbertura, Servicos servico)
        {
            var extensao = AACBSArquivos.Extensao(servico);
            var pedido = cicloAbertura == null ? PedidoSituacao : LerModeloAbertura(cicloAbertura, extensao).Pedido;
            using (var contexto = new ContextoMonitor(TipoAplicativo.Nfe))
            {
                var chamadasDll = 0;
                TaskAACBS.ExecutarServico = (_, xml, configuracao) =>
                {
                    Interlocked.Increment(ref chamadasDll);
                    return RetornoSituacao;
                };

                contexto.Iniciar(ProcessarArquivo);
                var entrada = contexto.CriarArquivo("fora-do-envio" + extensao.EnvioXML, pedido, pasta);
                var pastaRetorno = pasta == "Geral" ? Propriedade.PastaGeralRetorno : contexto.PastaRetorno;
                var erro = Path.Combine(pastaRetorno, "fora-do-envio" + extensao.RetornoERR);

                Assert.True(AguardarArquivo(erro, TempoLimite));
                Assert.Contains("Categoria|Origem", File.ReadAllText(erro));
                Assert.False(File.Exists(entrada));
                Assert.Equal(0, Volatile.Read(ref chamadasDll));
                Assert.Equal(0, contexto.Provedor.Invocacoes);
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void WatcherLiberaPedidoComMesmoNomeNaPastaGeral(bool existeArquivoNoErro)
        {
            using (var contexto = new ContextoMonitor(TipoAplicativo.Nfe))
            {
                const string sufixo = "-alt-con.xml";
                const string xmlAnterior = "<altConfUniNFe><!-- anterior --></altConfUniNFe>";
                const string xmlNovo = "<altConfUniNFe />";
                const string xmlArquivado = "<altConfUniNFe><!-- arquivado --></altConfUniNFe>";
                var pastaErro = Path.Combine(Propriedade.PastaGeral, "Erro", "Duplicados");
                // O caminho original cabe no limite tradicional do Windows, mas acrescentar o GUID ao nome o excederia.
                var nome = (existeArquivoNoErro ? new string('a', 250 - pastaErro.Length - 1 - sufixo.Length) : "pedido") + sufixo;
                var temporario = contexto.CriarArquivo(nome, xmlAnterior, Path.Combine("Geral", "Temp"));
                var entrada = contexto.CriarArquivo(nome, xmlNovo, "Geral");
                var despachado = Path.Combine(contexto.PastaTemporaria, "despachado.xml");
                var erro = Path.Combine(pastaErro, nome);
                if (existeArquivoNoErro)
                {
                    Directory.CreateDirectory(pastaErro);
                    File.WriteAllText(erro, xmlArquivado);
                }

                File.SetCreationTimeUtc(entrada, DateTime.UtcNow.AddMinutes(-2));
                contexto.Iniciar(item => File.Move(item.FileInfo.FullName, despachado));

                Assert.True(AguardarArquivo(despachado, TempoLimite));
                Assert.Equal(xmlNovo, File.ReadAllText(despachado));
                Assert.False(File.Exists(entrada));
                Assert.False(File.Exists(temporario));
                var arquivos = Directory.GetFiles(pastaErro);
                var arquivado = Assert.Single(arquivos, arquivo => arquivo != erro);
                Assert.Equal(".xml", Path.GetExtension(arquivado));
                Assert.True(Propriedade.EhArquivoDuplicadoGeral(Path.GetFileName(arquivado)));
                Assert.Equal(xmlAnterior, File.ReadAllText(arquivado));
                if (existeArquivoNoErro)
                {
                    Assert.Equal(xmlArquivado, File.ReadAllText(erro));
                }
                else
                {
                    Assert.False(File.Exists(erro));
                }
            }
        }

        [Fact]
        public void LimpezaGeralRemoveApenasDuplicadosComDezDias()
        {
            using (var contexto = new ContextoMonitor(TipoAplicativo.Nfe))
            {
                const string pastaArquivamento = @"Geral\Erro\Duplicados";
                var subpasta = Path.Combine(pastaArquivamento, "ERP");
                Directory.CreateDirectory(Path.Combine(contexto.PastaTemporaria, subpasta));
                var empresa = Assert.Single(Empresas.Configuracoes);
                empresa.PastaXmlRetorno = Propriedade.PastaGeralDuplicados;
                empresa.DiasLimpeza = 0;

                var nomeAntigo = Propriedade.NomeArquivoDuplicadoGeral(".xml");
                var antigo = contexto.CriarArquivo(nomeAntigo, "<altConfUniNFe />", pastaArquivamento);
                var recente = contexto.CriarArquivo(Propriedade.NomeArquivoDuplicadoGeral(".xml"), "<altConfUniNFe />", pastaArquivamento);
                var nomeRetorno = Path.GetFileNameWithoutExtension(nomeAntigo) + "-ret-alt-con.xml";
                var retorno = contexto.CriarArquivo(nomeRetorno, "<retAltConfUniNFe />", pastaArquivamento);
                var arquivoNaSubpasta = contexto.CriarArquivo(nomeAntigo, "<altConfUniNFe />", subpasta);
                File.SetLastWriteTime(antigo, DateTime.Today.AddDays(-10));
                File.SetLastWriteTime(recente, DateTime.Today.AddDays(-9));
                File.SetLastWriteTime(retorno, DateTime.Today.AddDays(-11));
                File.SetLastWriteTime(arquivoNaSubpasta, DateTime.Today.AddDays(-11));

                typeof(Processar).GetMethod("ExecutaLimpeza", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(new Processar(), null);

                Assert.False(File.Exists(antigo));
                Assert.True(File.Exists(recente));
                Assert.True(File.Exists(retorno));
                Assert.True(File.Exists(arquivoNaSubpasta));
            }
        }

        private static (string Pedido, string Retorno) LerModeloAbertura(string ciclo, Propriedade.ExtensaoClass extensao) =>
            (File.ReadAllText(AACBSModelosTests.Caminho(ciclo + "-0001" + extensao.EnvioXML)),
             File.ReadAllText(AACBSModelosTests.Caminho(ciclo + "-0001" + extensao.RetornoXML, true)));

        private static void ProcessarArquivo(ThreadItem item) =>
            new Processar().ProcessaArquivo(item.Empresa, item.FileInfo.FullName);

        private sealed class ProvedorA3 : IProvedorCertificadoA3
        {
            private int invocacoes;

            internal int Invocacoes => Volatile.Read(ref invocacoes);

            public bool HasCachedPrivateKeyContext(X509Certificate2 certificado)
            {
                Interlocked.Increment(ref invocacoes);
                return false;
            }

            public bool IsA3(X509Certificate2 certificado)
            {
                Interlocked.Increment(ref invocacoes);
                return true;
            }

            public void SetPinPrivateKey(X509Certificate2 certificado, string pin) =>
                Interlocked.Increment(ref invocacoes);
        }

        private sealed class ContextoMonitor : TaskTestContextBase, IDisposable
        {
            private static readonly FieldInfo PreparandoAtualizacao = typeof(ThreadService)
                .GetField("preparandoAtualizacao", BindingFlags.NonPublic | BindingFlags.Static);
            private static readonly PropertyInfo PastaGeral = typeof(Propriedade)
                .GetProperty("_pastaGeral", BindingFlags.NonPublic | BindingFlags.Static);

            private readonly bool preparandoAnterior = (bool)PreparandoAtualizacao.GetValue(null);
            private readonly string geralAnterior = (string)PastaGeral.GetValue(null);
            private readonly bool encerramentoAnterior = ControleEncerramento.Solicitado;
            private readonly List<MonitorDeArquivos> monitoresAnteriores = MonitoraPasta.fsw;
            private readonly List<Thread> threadsAnteriores = ThreadService.Threads;
            private readonly Semaphore poolAnterior = MonitorDeArquivos._pool;
            private readonly IProvedorCertificadoA3 provedorAnterior = GerenciadorPinCertificadoA3.Provedor;
            private readonly Func<Servicos, string, Unimake.Business.DFe.Servicos.Configuracao, string> executarAnterior = TaskAACBS.ExecutarServico;
            private readonly X509Certificate2 certificado = new X509Certificate2();
            private readonly Empresa empresa;
            private ThreadItem.ThreadStartHandler iniciarArquivo;

            internal ContextoMonitor(TipoAplicativo tipo) : base("controle-fixacao.tmp", string.Empty)
            {
                Propriedade.PastaExecutavel = PastaTemporaria;
                Directory.CreateDirectory(Propriedade.PastaLog);
                PastaGeral.SetValue(null, Path.Combine(PastaTemporaria, "Geral"));
                Directory.CreateDirectory(Propriedade.PastaGeralTemporaria);
                Directory.CreateDirectory(Propriedade.PastaGeralRetorno);
                MonitoraPasta.fsw = new List<MonitorDeArquivos>();
                ThreadService.Threads = new List<Thread>();
                PreparandoAtualizacao.SetValue(null, false);
                ControleEncerramento.Reiniciar();

                empresa = new Empresa
                {
                    CNPJ = "00000001000136",
                    Servico = tipo,
                    AmbienteCodigo = 2,
                    PastaXmlEnvio = Path.Combine(PastaTemporaria, "Envio"),
                    PastaXmlRetorno = PastaRetorno,
                    PastaXmlErro = Path.Combine(PastaTemporaria, "Erro"),
                    PastaXmlEmLote = Path.Combine(PastaTemporaria, "Lote"),
                    PastaValidar = Path.Combine(PastaTemporaria, "Validar"),
                    UsaCertificado = true,
                    CertificadoPIN = "1234",
                    CertificadoDigitalThumbPrint = "AA11",
                    X509Certificado = certificado,
                    AACBSHabilitado = true,
                    AACBSAmbiente = 1,
                    AACBSCnpjMatriz = "00000001000136",
                    AACBSClientID = "cliente-sintetico",
                    AACBSClientSecret = "segredo-sintetico"
                };
                foreach (var pasta in new[] { empresa.PastaXmlEnvio, empresa.PastaXmlEmLote, empresa.PastaValidar, empresa.PastaContingencia })
                {
                    Directory.CreateDirectory(Path.Combine(pasta, "Temp"));
                }
                Directory.CreateDirectory(empresa.PastaXmlErro);
                DefinirConfiguracoesEmpresas(new List<Empresa> { empresa });

                GerenciadorPinCertificadoA3.ReiniciarParaTestes();
                GerenciadorPinCertificadoA3.Provedor = Provedor;
            }

            internal ProvedorA3 Provedor { get; } = new ProvedorA3();

            internal string UsarTempComoPastaRetorno()
            {
                empresa.PastaXmlRetorno = Path.Combine(empresa.PastaXmlEnvio, "Temp");
                return empresa.PastaXmlRetorno;
            }

            internal string CompartilharPastaEnvio()
            {
                var outra = new Empresa
                {
                    CNPJ = "00000002000117",
                    Servico = TipoAplicativo.NFCom,
                    PastaXmlEnvio = empresa.PastaXmlEnvio,
                    PastaXmlRetorno = Path.Combine(PastaTemporaria, "OutroRetorno"),
                    PastaXmlErro = Path.Combine(PastaTemporaria, "OutroErro"),
                    PastaXmlEmLote = Path.Combine(PastaTemporaria, "OutroLote"),
                    PastaValidar = Path.Combine(PastaTemporaria, "OutraValidacao")
                };
                Directory.CreateDirectory(outra.PastaXmlRetorno);
                Directory.CreateDirectory(outra.PastaXmlErro);
                DefinirConfiguracoesEmpresas(new List<Empresa> { empresa, outra });
                return outra.PastaXmlRetorno;
            }

            internal void Iniciar(ThreadItem.ThreadStartHandler processar)
            {
                iniciarArquivo = processar;
                ThreadItem.OnStarted += iniciarArquivo;
                new MonitoraPasta();
            }

            internal string CriarArquivo(string nome, string conteudo, string pasta = "Envio", bool registrarContexto = false)
            {
                var diretorio = pasta == "Contingencia" ? empresa.PastaContingencia : Path.Combine(PastaTemporaria, pasta);
                var arquivo = Path.Combine(diretorio, nome);
                if (registrarContexto)
                {
                    AACBSTestFixture.RegistrarOrigemSintetica(empresa, conteudo);
                }
                File.WriteAllText(arquivo, conteudo);
                return arquivo;
            }

            internal void RegistrarTentativa(string arquivo, int estado, string resposta = null, string extensao = ".tentativa")
            {
                var caminho = AACBSTentativa.Caminho(empresa, arquivo, extensao);
                using (var gravacao = File.Create(caminho))
                {
                    gravacao.WriteByte((byte)estado);
                    if (resposta != null)
                    {
                        var dados = AACBSRetornos.Utf8.GetBytes(resposta);
                        gravacao.Write(dados, 0, dados.Length);
                    }
                }
            }

            public new void Dispose()
            {
                ThreadService.PararParaAtualizacao();
                ThreadItem.OnStarted -= iniciarArquivo;
                MonitoraPasta.fsw = monitoresAnteriores;
                ThreadService.Threads = threadsAnteriores;
                var poolTeste = MonitorDeArquivos._pool;
                MonitorDeArquivos._pool = poolAnterior;
                if (poolTeste != poolAnterior)
                {
                    poolTeste?.Dispose();
                }
                PreparandoAtualizacao.SetValue(null, preparandoAnterior);
                PastaGeral.SetValue(null, geralAnterior);
                if (encerramentoAnterior)
                {
                    ControleEncerramento.Sinalizar();
                }
                else
                {
                    ControleEncerramento.Reiniciar();
                }
                TaskAACBS.ExecutarServico = executarAnterior;
                GerenciadorPinCertificadoA3.ReiniciarParaTestes();
                GerenciadorPinCertificadoA3.Provedor = provedorAnterior;
                certificado.Dispose();
                base.Dispose();
            }
        }
    }
}
