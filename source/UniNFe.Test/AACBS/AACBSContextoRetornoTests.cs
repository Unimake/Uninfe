using NFe.Components;
using NFe.Service;
using NFe.Service.AACBS;
using NFe.Settings;
using System;
using System.IO;
using Xunit;

namespace UniNFe.Test.AACBS
{
    [Collection("AACBS Serial")]
    public class AACBSContextoRetornoTests : AACBSTestFixture
    {
        private const string NomeConsulta = "recuperar-ped-aacbs-consultar-situacao-solicitacao.xml";

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void DownloadMantemDestinosOriginaisQuandoCadastroMudaDuranteAChamada(bool falhaNoDownload)
        {
            const string identificador = "cadastro-alterado";
            const string dadoSensivel = "URL-SINTETICA-DE-TESTE";
            var extensao = Propriedade.Extensao(Propriedade.TipoEnvio.AACBSBaixarArquivoRetorno);
            var nome = identificador + extensao.EnvioXML;
            var pedido = File.ReadAllText(AACBSModelosTests.Caminho("debitos-0004-ped-aacbs-baixar-arquivo.xml"));
            var resposta = File.ReadAllText(AACBSModelosTests.Caminho("debitos-0004-ret-ped-aacbs-baixar-arquivo.xml", true));

            using (var contexto = new Contexto(nome, pedido))
            {
                var empresa = contexto.Empresa;
                var retornoOriginal = empresa.PastaXmlRetorno;
                var erroOriginal = empresa.PastaXmlErro;
                var pedidoEmTemp = Path.Combine(empresa.PastaXmlEnvio, "Temp", nome);
                File.Move(contexto.ArquivoEnvio, pedidoEmTemp);

                var outraEmpresa = contexto.AdicionarEmpresa(TipoAplicativo.NFCom);
                outraEmpresa.CNPJ = "00000002000180";
                var pastaEmpresaAnterior = Path.Combine(contexto.PastaTemporaria, "EmpresaExcluida");
                var empresaAnterior = Contexto.CriarEmpresa(pastaEmpresaAnterior,
                    Path.Combine(pastaEmpresaAnterior, "Retorno"), TipoAplicativo.Cte);
                Empresas.Configuracoes.Insert(0, empresaAnterior);

                var retornoNovo = Path.Combine(contexto.PastaTemporaria, "Reconfigurado", "Retorno");
                var erroNovo = Path.Combine(contexto.PastaTemporaria, "Reconfigurado", "Erro");
                Directory.CreateDirectory(retornoNovo);
                Directory.CreateDirectory(erroNovo);

                contexto.Responder = () =>
                {
                    Empresas.Configuracoes.RemoveAt(0);
                    empresa.PastaXmlRetorno = retornoNovo;
                    empresa.PastaXmlErro = erroNovo;
                    if (falhaNoDownload)
                    {
                        throw new TimeoutException(dadoSensivel);
                    }

                    return resposta;
                };

                ProcessarArquivo(pedidoEmTemp, 1);

                Assert.Equal(Servicos.AACBSBaixarArquivoRetorno, Assert.Single(contexto.Chamadas).Servico);
                Assert.Same(outraEmpresa, Empresas.Configuracoes[1]);
                Assert.False(File.Exists(pedidoEmTemp));
                Assert.Empty(Directory.GetFiles(outraEmpresa.PastaXmlRetorno));
                Assert.Empty(Directory.GetFiles(outraEmpresa.PastaXmlErro));
                Assert.Empty(Directory.GetFiles(retornoNovo));
                Assert.Empty(Directory.GetFiles(erroNovo));

                var arquivoRetorno = Assert.Single(Directory.GetFiles(retornoOriginal));
                var pedidoArquivado = Path.Combine(erroOriginal, nome);
                if (falhaNoDownload)
                {
                    Assert.Equal(identificador + extensao.RetornoERR, Path.GetFileName(arquivoRetorno));
                    var erro = File.ReadAllText(arquivoRetorno);
                    Assert.Contains("Categoria|Transporte", erro);
                    Assert.DoesNotContain(dadoSensivel, erro);
                    Assert.Equal(pedido, File.ReadAllText(pedidoArquivado));
                }
                else
                {
                    Assert.Equal(identificador + extensao.RetornoXML, Path.GetFileName(arquivoRetorno));
                    Assert.Equal(resposta, File.ReadAllText(arquivoRetorno));
                    Assert.False(File.Exists(pedidoArquivado));
                }
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ReconciliacaoEntregaResultadoPersistidoDeConsultaESoltaOTemp(bool falhaNaConsulta)
        {
            const string identificador = "consulta-interrompida";
            const Servicos servico = Servicos.AACBSConsultarSituacaoSolicitacao;
            var extensao = Propriedade.Extensao(Propriedade.TipoEnvio.AACBSConsultarSituacaoSolicitacao);
            var nome = identificador + extensao.EnvioXML;
            var pedido = PedidoSituacao();

            using (var contexto = new Contexto(nome, pedido))
            {
                var resultado = falhaNaConsulta
                    ? AACBSRetornos.FormatarErro(servico, new AACBSFalha("Transporte", "Tempo limite na comunicação com o serviço."))
                    : Situacao("PENDENTE");
                var pedidoEmTemp = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", nome);
                File.Move(contexto.ArquivoEnvio, pedidoEmTemp);
                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedidoEmTemp, ".entrega");
                using (var tentativa = AACBSTentativa.Abrir(registro, out var nova))
                {
                    Assert.True(nova);
                    var estado = falhaNaConsulta ? AACBSTentativa.Falha : AACBSTentativa.Resposta;
                    AACBSTentativa.Guardar(tentativa, estado, resultado);
                }

                Assert.Empty(Directory.GetFiles(contexto.PastaRetorno));
                Processar.ReconciliarPedidoAACBS(0, pedidoEmTemp);

                Assert.Empty(contexto.Chamadas);
                var retorno = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(identificador + (falhaNaConsulta ? extensao.RetornoERR : extensao.RetornoXML), Path.GetFileName(retorno));
                Assert.Equal(resultado, File.ReadAllText(retorno));
                Assert.False(File.Exists(pedidoEmTemp));
                Assert.False(File.Exists(registro));
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void IndisponibilidadeDeEnvioERetornoNaoApagaDesfechoAntesDaPublicacao(bool falhaNaConsulta)
        {
            using (var contexto = new Contexto(NomeConsulta, PedidoSituacao()))
            {
                var pastaTemp = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp");
                var pastaTemporariamenteIndisponivel = Path.Combine(contexto.PastaTemporaria, "TempIndisponivel");
                var pedido = Path.Combine(pastaTemp, NomeConsulta);
                File.Move(contexto.ArquivoEnvio, pedido);
                Directory.Delete(contexto.PastaRetorno);
                File.WriteAllText(contexto.PastaRetorno, "BLOQUEIO SINTÉTICO");
                var resultado = Situacao("PENDENTE");
                contexto.Responder = () =>
                {
                    Directory.Move(pastaTemp, pastaTemporariamenteIndisponivel);
                    return falhaNaConsulta ? throw new TimeoutException("FALHA SINTÉTICA") : resultado;
                };

                ProcessarArquivo(pedido);

                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedido, AACBSTentativa.ExtensaoEntrega, criarPasta: false);
                Assert.Equal(falhaNaConsulta ? AACBSTentativa.Falha : AACBSTentativa.Resposta, (int)File.ReadAllBytes(registro)[0]);
                Assert.True(File.Exists(Path.Combine(pastaTemporariamenteIndisponivel, NomeConsulta)));

                Directory.Move(pastaTemporariamenteIndisponivel, pastaTemp);
                File.Delete(contexto.PastaRetorno);
                Directory.CreateDirectory(contexto.PastaRetorno);
                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Single(contexto.Chamadas);
                var destino = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                if (falhaNaConsulta)
                {
                    Assert.Equal(".err", Path.GetExtension(destino));
                    Assert.Contains("Categoria|Transporte", File.ReadAllText(destino));
                }
                else
                {
                    Assert.Equal(resultado, File.ReadAllText(destino));
                }
                Assert.False(File.Exists(registro));
                Assert.False(File.Exists(pedido));
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ReconciliacaoRetiraCopiaAuxiliarSomenteDepoisDeEntregarXml(bool comRegistroInterrompido)
        {
            using (var contexto = new Contexto(NomeConsulta, PedidoSituacao()))
            {
                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", NomeConsulta);
                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedido, AACBSTentativa.ExtensaoEntrega);
                var copia = Path.ChangeExtension(registro, AACBSTentativa.ExtensaoCopia);
                var resultado = Situacao("PENDENTE");
                File.Move(contexto.ArquivoEnvio, pedido);
                File.WriteAllText(copia, resultado);
                if (comRegistroInterrompido)
                {
                    File.WriteAllBytes(registro, new[] { (byte)AACBSTentativa.EmCurso });
                }
                Directory.Delete(contexto.PastaRetorno);
                File.WriteAllText(contexto.PastaRetorno, "BLOQUEIO SINTÉTICO");

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.True(File.Exists(copia));
                Assert.True(File.Exists(pedido));
                Assert.Equal(AACBSTentativa.Resposta, (int)File.ReadAllBytes(registro)[0]);
                File.Delete(contexto.PastaRetorno);
                Directory.CreateDirectory(contexto.PastaRetorno);

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Empty(contexto.Chamadas);
                Assert.Equal(resultado, File.ReadAllText(Assert.Single(Directory.GetFiles(contexto.PastaRetorno))));
                Assert.False(File.Exists(pedido));
                Assert.False(File.Exists(copia));
                Assert.False(File.Exists(registro));
            }
        }

        [Fact]
        public void ErroIndisponivelNaoSubstituiEntregaExistentePorUmaRejeicao()
        {
            using (var contexto = new Contexto(NomeConsulta, PedidoSituacao()))
            {
                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", NomeConsulta);
                var erro = contexto.Empresa.PastaXmlErro;
                var erroIndisponivel = Path.Combine(contexto.PastaTemporaria, "ErroIndisponivel");
                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedido, AACBSTentativa.ExtensaoEntrega);
                var resultado = Situacao("CONCLUIDA");
                File.Move(contexto.ArquivoEnvio, pedido);
                using (var arquivo = new FileStream(registro, FileMode.CreateNew))
                {
                    AACBSTentativa.Guardar(arquivo, AACBSTentativa.Resposta, resultado);
                }
                Directory.Move(erro, erroIndisponivel);

                Processar.ReconciliarPedidoAACBS(0, pedido);
                Assert.Empty(Directory.GetFiles(contexto.PastaRetorno));
                Assert.True(File.Exists(pedido));
                Directory.Move(erroIndisponivel, erro);

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Empty(contexto.Chamadas);
                Assert.Equal(resultado, File.ReadAllText(Assert.Single(Directory.GetFiles(contexto.PastaRetorno))));
                Assert.False(File.Exists(pedido));
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void PedidoDeDownloadBloqueadoNaoSubstituiResultadoPersistidoPorErro(bool porReconciliacao)
        {
            const string nome = "debitos-0004-ped-aacbs-baixar-arquivo.xml";
            var entrada = File.ReadAllText(AACBSModelosTests.Caminho(nome));
            var resultado = File.ReadAllText(AACBSModelosTests.Caminho("debitos-0004-ret-ped-aacbs-baixar-arquivo.xml", true));
            using (var contexto = new Contexto(nome, entrada))
            {
                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", nome);
                File.Move(contexto.ArquivoEnvio, pedido);
                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedido, AACBSTentativa.ExtensaoEntrega);
                using (var arquivo = new FileStream(registro, FileMode.CreateNew))
                {
                    AACBSTentativa.Guardar(arquivo, AACBSTentativa.Resposta, resultado);
                }

                using (File.Open(pedido, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    if (porReconciliacao)
                    {
                        Processar.ReconciliarPedidoAACBS(0, pedido);
                    }
                    else
                    {
                        ProcessarArquivo(pedido);
                    }

                    Assert.Empty(Directory.GetFiles(contexto.PastaRetorno));
                    Assert.True(File.Exists(pedido));
                    Assert.Equal(AACBSTentativa.Resposta, (int)File.ReadAllBytes(registro)[0]);
                }

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Empty(contexto.Chamadas);
                Assert.Equal(resultado, File.ReadAllText(Assert.Single(Directory.GetFiles(contexto.PastaRetorno))));
                Assert.False(File.Exists(registro));
            }
        }
    }
}
