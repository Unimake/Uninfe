using NFe.Components;
using NFe.Service;
using NFe.Service.AACBS;
using NFe.Settings;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Xunit;

namespace UniNFe.Test.AACBS
{
    [Collection("AACBS Serial")]
    public class AACBSContextoRetornoTests : AACBSTestFixture
    {
        private const string NomeConsulta = "recuperar-ped-aacbs-consultar-situacao-solicitacao.xml";

        [Theory]
        [InlineData("debitos", false)]
        [InlineData("debitos", true)]
        [InlineData("rad", false)]
        [InlineData("rad", true)]
        [InlineData("pcont", false)]
        [InlineData("pcont", true)]
        [InlineData("pagamentos", false)]
        [InlineData("recolhimentos", true)]
        public void DownloadMantemDestinosOriginaisQuandoCadastroMudaDuranteAChamada(string ciclo, bool falhaNoDownload)
        {
            const string identificador = "cadastro-alterado";
            const string dadoSensivel = "URL-SINTETICA-DE-TESTE";
            var extensao = Propriedade.Extensao(Propriedade.TipoEnvio.AACBSBaixarArquivoRetorno);
            var nome = identificador + extensao.EnvioXML;
            var pedido = File.ReadAllText(AACBSModelosTests.Caminho(ciclo + "-0004" + extensao.EnvioXML));
            var resposta = File.ReadAllText(AACBSModelosTests.Caminho(ciclo + "-0004" + extensao.RetornoXML, true));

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
        [InlineData("rad", Servicos.AACBSGerarDarfAdquirente)]
        [InlineData("pcont", Servicos.AACBSGerarDarfContribuinte)]
        [InlineData("pagamentos", Servicos.AACBSConsultarPagamentos)]
        [InlineData("recolhimentos", Servicos.AACBSConsultarRecolhimentos)]
        public void AberturaMantemEmpresaEDestinosOriginaisQuandoCadastroMuda(string ciclo, Servicos servico)
        {
            var extensao = AACBSArquivos.Extensao(servico);
            var nome = ciclo + "-0001" + extensao.EnvioXML;
            var entrada = File.ReadAllText(AACBSModelosTests.Caminho(nome));
            var retorno = File.ReadAllText(AACBSModelosTests.Caminho(ciclo + "-0001" + extensao.RetornoXML, true));

            using (var contexto = new Contexto(nome, entrada))
            {
                var empresa = contexto.Empresa;
                var retornoOriginal = Path.Combine(empresa.PastaXmlRetorno, ciclo + "-0001" + extensao.RetornoXML);
                var registroOriginal = AACBSTentativa.Caminho(empresa, contexto.ArquivoEnvio, AACBSTentativa.ExtensaoAbertura);
                var outraEmpresa = contexto.AdicionarEmpresa(TipoAplicativo.NFCom);
                var reservaExistiaNaChamada = false;

                contexto.Responder = () =>
                {
                    reservaExistiaNaChamada = File.Exists(registroOriginal);
                    empresa.AACBSClientID = "outro-cliente-sintetico";
                    empresa.PastaXmlRetorno = outraEmpresa.PastaXmlRetorno;
                    empresa.PastaXmlErro = outraEmpresa.PastaXmlErro;
                    return retorno;
                };

                ProcessarArquivo(contexto.ArquivoEnvio);

                var chamada = Assert.Single(contexto.Chamadas);
                Assert.Equal(servico, chamada.Servico);
                Assert.Equal(ClientID, chamada.Configuracao.ClientID);
                Assert.True(reservaExistiaNaChamada);
                Assert.Equal(retorno, File.ReadAllText(retornoOriginal));
                using (var tentativa = File.OpenRead(registroOriginal))
                {
                    Assert.Equal(AACBSTentativa.RespostaEntregue, AACBSTentativa.LerEstado(tentativa, out var exigeOrigem));
                    Assert.True(exigeOrigem);
                }
                Assert.Empty(Directory.GetFiles(outraEmpresa.PastaXmlRetorno));
                Assert.Empty(Directory.GetDirectories(outraEmpresa.PastaXmlErro));
                Assert.False(File.Exists(contexto.ArquivoEnvio));
            }
        }

        [Theory]
        [InlineData("pagamentos", Servicos.AACBSConsultarPagamentos, false)]
        [InlineData("recolhimentos", Servicos.AACBSConsultarRecolhimentos, true)]
        public void AberturaOrfaRecuperaReciboPublicadoVinculadoATentativa(string ciclo, Servicos servico, bool usarCopia)
        {
            var extensao = AACBSArquivos.Extensao(servico);
            var identificador = ciclo + "-0001";
            var nome = identificador + extensao.EnvioXML;
            var entrada = File.ReadAllText(AACBSModelosTests.Caminho(nome));
            var nomeRetorno = identificador + extensao.RetornoXML;
            var recibo = File.ReadAllText(AACBSModelosTests.Caminho(nomeRetorno, true));
            using (var contexto = new Contexto(nome, entrada))
            {
                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", nome);
                var publicado = Path.Combine(contexto.PastaRetorno, nomeRetorno);
                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedido, AACBSTentativa.ExtensaoAbertura);
                File.Move(contexto.ArquivoEnvio, pedido);
                File.WriteAllText(publicado, recibo);
                if (usarCopia)
                {
                    File.WriteAllText(Path.ChangeExtension(registro, AACBSTentativa.ExtensaoCopia), recibo);
                }
                else
                {
                    using (var tentativa = new FileStream(registro, FileMode.CreateNew))
                    {
                        AACBSTentativa.Guardar(tentativa, AACBSTentativa.Resposta, recibo);
                        AACBSTentativa.MarcarEstado(tentativa, AACBSTentativa.RespostaEntregue);
                    }
                }

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.False(File.Exists(pedido));
                Assert.Equal(AACBSTentativa.RespostaEntregue, (int)File.ReadAllBytes(registro)[0]);
                Assert.Equal(recibo, File.ReadAllText(publicado));

                File.Delete(publicado);
                File.WriteAllText(contexto.ArquivoEnvio, entrada);
                ProcessarArquivo(contexto.ArquivoEnvio);

                Assert.Empty(contexto.Chamadas);
                Assert.False(File.Exists(contexto.ArquivoEnvio));
                Assert.Equal(publicado, Assert.Single(Directory.GetFiles(contexto.PastaRetorno)));
                Assert.Equal(recibo, File.ReadAllText(publicado));
            }
        }

        [Theory]
        [InlineData("pagamentos", Servicos.AACBSConsultarPagamentos)]
        [InlineData("recolhimentos", Servicos.AACBSConsultarRecolhimentos)]
        public void AberturaOrfaNaoVinculaReciboDeOutraEmpresaNaPastaReaproveitada(string ciclo, Servicos servico)
        {
            var extensao = AACBSArquivos.Extensao(servico);
            var id = ciclo + "-0001";
            var nome = id + extensao.EnvioXML;
            var entrada = File.ReadAllText(AACBSModelosTests.Caminho(nome));
            var recibo = File.ReadAllText(AACBSModelosTests.Caminho(id + extensao.RetornoXML, true));
            using (var contexto = new Contexto(nome, entrada))
            {
                contexto.Responder = () => recibo;
                ProcessarArquivo(contexto.ArquivoEnvio);
                var publicado = Path.Combine(contexto.PastaRetorno, id + extensao.RetornoXML);
                Assert.Equal(recibo, File.ReadAllText(publicado));

                contexto.Empresa.PastaXmlRetorno = Directory.CreateDirectory(
                    Path.Combine(contexto.PastaTemporaria, "RetornoNovo")).FullName;
                var outra = contexto.AdicionarEmpresa(TipoAplicativo.NFCom);
                outra.CNPJ = "00000002000180";
                outra.AACBSCnpjMatriz = outra.CNPJ;
                outra.PastaXmlRetorno = contexto.PastaRetorno;
                var entradaOutra = entrada.Replace("<cnpj>00000001</cnpj>", "<cnpj>00000002</cnpj>");
                var pedidoOutra = Path.Combine(outra.PastaXmlEnvio, "Temp", nome);
                File.WriteAllText(pedidoOutra, entradaOutra);

                Processar.ReconciliarPedidoAACBS(1, pedidoOutra);

                var erroOutra = Path.Combine(outra.PastaXmlRetorno, id + extensao.RetornoERR);
                Assert.Contains("ResultadoIndeterminado|true", File.ReadAllText(erroOutra));
                Assert.Equal(recibo, File.ReadAllText(publicado));
                Assert.False(File.Exists(pedidoOutra));

                File.Delete(publicado);
                File.Delete(erroOutra);
                var reapresentado = Path.Combine(outra.PastaXmlEnvio, nome);
                File.WriteAllText(reapresentado, entradaOutra);
                ProcessarArquivo(reapresentado, 1);

                Assert.Single(contexto.Chamadas);
                Assert.False(File.Exists(publicado));
                Assert.Contains("ResultadoIndeterminado|true", File.ReadAllText(erroOutra));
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
        [InlineData(null, false)]
        [InlineData(null, true)]
        [InlineData("rad", false)]
        [InlineData("pcont", true)]
        [InlineData("pagamentos", false)]
        [InlineData("recolhimentos", true)]
        public void ReconciliacaoRetiraCopiaAuxiliarSomenteDepoisDeEntregarXml(string ciclo, bool comRegistroInterrompido)
        {
            var nome = ciclo == null ? NomeConsulta : ciclo + "-0004-ped-aacbs-baixar-arquivo.xml";
            var entrada = ciclo == null ? PedidoSituacao() : File.ReadAllText(AACBSModelosTests.Caminho(nome));
            var resultado = ciclo == null ? Situacao("PENDENTE") : File.ReadAllText(
                AACBSModelosTests.Caminho(ciclo + "-0004-ret-ped-aacbs-baixar-arquivo.xml", true));

            using (var contexto = new Contexto(nome, entrada))
            {
                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", nome);
                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedido, AACBSTentativa.ExtensaoEntrega);
                var copia = Path.ChangeExtension(registro, AACBSTentativa.ExtensaoCopia);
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
        [InlineData("debitos", false)]
        [InlineData("debitos", true)]
        [InlineData("rad", false)]
        [InlineData("pcont", true)]
        [InlineData("pagamentos", false)]
        [InlineData("recolhimentos", true)]
        public void PedidoDeDownloadBloqueadoNaoSubstituiResultadoPersistidoPorErro(string ciclo, bool porReconciliacao)
        {
            var nome = ciclo + "-0004-ped-aacbs-baixar-arquivo.xml";
            var entrada = File.ReadAllText(AACBSModelosTests.Caminho(nome));
            var resultado = File.ReadAllText(AACBSModelosTests.Caminho(ciclo + "-0004-ret-ped-aacbs-baixar-arquivo.xml", true));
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

        [Theory]
        [InlineData("pagamentos", false)]
        [InlineData("pagamentos", true)]
        [InlineData("recolhimentos", false)]
        [InlineData("recolhimentos", true)]
        public void DownloadComPedidoForaDoContratoNaoRecuperaRespostaPersistida(string ciclo, bool reconciliar)
        {
            const string sufixoPedido = "-ped-aacbs-baixar-arquivo.xml";
            const string sufixoRetorno = "-ret-ped-aacbs-baixar-arquivo.xml";
            var identificador = ciclo + "-0004";
            var nome = identificador + sufixoPedido;
            var entrada = XElement.Load(AACBSModelosTests.Caminho(nome));
            var resultado = File.ReadAllText(AACBSModelosTests.Caminho(identificador + sufixoRetorno, true));
            entrada.SetElementValue(XName.Get("cnpj", AACBSArquivos.NamespaceXml), CnpjMatriz);
            using (var contexto = new Contexto(nome, entrada.ToString()))
            {
                // Sem o delegate, valida o caminho de produção. A empresa sintética está desabilitada
                // para garantir que uma regressão não alcance o transporte.
                TaskAACBS.ExecutarServico = null;
                contexto.Empresa.AACBSHabilitado = false;
                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", nome);
                File.Move(contexto.ArquivoEnvio, pedido);
                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedido, AACBSTentativa.ExtensaoEntrega);
                using (var arquivo = new FileStream(registro, FileMode.CreateNew))
                {
                    AACBSTentativa.Guardar(arquivo, AACBSTentativa.Resposta, resultado);
                }

                if (reconciliar)
                {
                    Processar.ReconciliarPedidoAACBS(0, pedido);
                }
                else
                {
                    ProcessarArquivo(pedido);
                }

                var retorno = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(identificador + Path.ChangeExtension(sufixoRetorno, ".err"), Path.GetFileName(retorno));
                Assert.Contains("Categoria|Arquivo", File.ReadAllText(retorno));
                Assert.False(File.Exists(pedido));
            }
        }

        [Theory]
        [InlineData("rad", "pcont", false, false)]
        [InlineData("pcont", "debitos", true, false)]
        [InlineData("rad", "creditos", true, false)]
        [InlineData("pcont", "rad", false, true)]
        [InlineData("rad", "rad", true, false)]
        [InlineData("pcont", "pcont", false, false)]
        [InlineData("pcont", "pcont", false, true)]
        [InlineData("pagamentos", "recolhimentos", false, false)]
        [InlineData("recolhimentos", "pagamentos", true, false)]
        [InlineData("pagamentos", "pagamentos", true, false)]
        [InlineData("recolhimentos", "recolhimentos", false, false)]
        [InlineData("pagamentos", "pagamentos", false, true)]
        public void ReconciliacaoDeDownloadRejeitaRamoOuTiqueteDiferenteNoRegistroOuCopia(string ciclo, string cicloIncorreto,
            bool copiaLocal, bool registradoComoEntregue)
        {
            var nome = ciclo + "-0004-ped-aacbs-baixar-arquivo.xml";
            var entrada = File.ReadAllText(AACBSModelosTests.Caminho(nome));
            var resultadoIncorreto = File.ReadAllText(AACBSModelosTests.Caminho(cicloIncorreto + "-0004-ret-ped-aacbs-baixar-arquivo.xml", true));
            if (ciclo == cicloIncorreto)
            {
                resultadoIncorreto = SubstituirTiqueteDoDownload(resultadoIncorreto);
            }
            using (var contexto = new Contexto(nome, entrada))
            {
                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", nome);
                File.Move(contexto.ArquivoEnvio, pedido);
                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedido, AACBSTentativa.ExtensaoEntrega);
                if (copiaLocal)
                {
                    File.WriteAllText(Path.ChangeExtension(registro, AACBSTentativa.ExtensaoCopia), resultadoIncorreto);
                }
                else
                {
                    using (var arquivo = new FileStream(registro, FileMode.CreateNew))
                    {
                        AACBSTentativa.Guardar(arquivo, AACBSTentativa.Resposta, resultadoIncorreto);
                        if (registradoComoEntregue)
                        {
                            AACBSTentativa.MarcarEstado(arquivo, AACBSTentativa.RespostaEntregue);
                        }
                    }
                }

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Empty(contexto.Chamadas);
                var retorno = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(ciclo + "-0004-ret-ped-aacbs-baixar-arquivo.err", Path.GetFileName(retorno));
                var erro = File.ReadAllText(retorno);
                Assert.DoesNotContain(resultadoIncorreto, erro);
                if (copiaLocal)
                {
                    Assert.Contains("Categoria|Retorno", erro);
                }
            }
        }

        [Theory]
        [InlineData("debitos", "0001", "consultar-debitos", true)]
        [InlineData("creditos", "0001", "consultar-creditos", true)]
        [InlineData("debitos", "0002", "consultar-situacao-solicitacao", false)]
        [InlineData("creditos", "0004", "baixar-arquivo", false)]
        public void CopiaIncompativelMantemCategoriaRetornoNosServicosExistentes(string ciclo, string etapa,
            string operacao, bool abertura)
        {
            var id = ciclo + "-" + etapa;
            var nome = id + "-ped-aacbs-" + operacao + ".xml";
            var entrada = File.ReadAllText(AACBSModelosTests.Caminho(nome));
            using (var contexto = new Contexto(nome, entrada))
            {
                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", nome);
                File.Move(contexto.ArquivoEnvio, pedido);
                var extensao = abertura ? AACBSTentativa.ExtensaoAbertura : AACBSTentativa.ExtensaoEntrega;
                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedido, extensao);
                File.WriteAllText(Path.ChangeExtension(registro, AACBSTentativa.ExtensaoCopia), "<retornoIncompativel />");

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Empty(contexto.Chamadas);
                var retorno = Assert.Single(Directory.GetFiles(contexto.PastaRetorno));
                Assert.Equal(id + "-ret-ped-aacbs-" + operacao + ".err", Path.GetFileName(retorno));
                var erro = File.ReadAllText(retorno);
                Assert.Contains("Categoria|Retorno", erro);
                if (abertura)
                {
                    Assert.Contains("ResultadoIndeterminado|true", erro);
                    Assert.Contains("retome pelo mesmo tíquete", erro);
                }
            }
        }

        [Theory]
        [InlineData("pagamentos", false)]
        [InlineData("pagamentos", true)]
        [InlineData("recolhimentos", false)]
        [InlineData("recolhimentos", true)]
        public void DownloadJaEntregueRestauraXmlIncompativelSemRepublicarSeFoiConsumido(string ciclo, bool comXmlPublicado)
        {
            var nome = ciclo + "-0004-ped-aacbs-baixar-arquivo.xml";
            var nomeRetorno = ciclo + "-0004-ret-ped-aacbs-baixar-arquivo.xml";
            var entrada = File.ReadAllText(AACBSModelosTests.Caminho(nome));
            var resultado = File.ReadAllText(AACBSModelosTests.Caminho(nomeRetorno, true));
            using (var contexto = new Contexto(nome, entrada))
            {
                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", nome);
                var publicado = Path.Combine(contexto.PastaRetorno, nomeRetorno);
                File.Move(contexto.ArquivoEnvio, pedido);
                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedido, AACBSTentativa.ExtensaoEntrega);
                using (var tentativa = new FileStream(registro, FileMode.CreateNew))
                {
                    AACBSTentativa.Guardar(tentativa, AACBSTentativa.Resposta, resultado);
                    AACBSTentativa.MarcarEstado(tentativa, AACBSTentativa.RespostaEntregue);
                }
                if (comXmlPublicado)
                {
                    File.WriteAllText(publicado, SubstituirTiqueteDoDownload(resultado));
                }

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Empty(contexto.Chamadas);
                Assert.False(File.Exists(pedido));
                Assert.False(File.Exists(registro));
                if (comXmlPublicado)
                {
                    Assert.Equal(publicado, Assert.Single(Directory.GetFiles(contexto.PastaRetorno)));
                    Assert.Equal(resultado, File.ReadAllText(publicado));
                }
                else
                {
                    Assert.Empty(Directory.GetFiles(contexto.PastaRetorno));
                }
            }
        }

        [Theory]
        [InlineData("pagamentos")]
        [InlineData("recolhimentos")]
        public void DownloadJaEntreguePreservaPedidoQueOcupaMesmoNomeNoTempDeOutraEmpresa(string ciclo)
        {
            var nome = ciclo + "-0004-ped-aacbs-baixar-arquivo.xml";
            var nomeRetorno = ciclo + "-0004-ret-ped-aacbs-baixar-arquivo.xml";
            var entrada = File.ReadAllText(AACBSModelosTests.Caminho(nome));
            var resultado = File.ReadAllText(AACBSModelosTests.Caminho(nomeRetorno, true));
            using (var contexto = new Contexto(nome, entrada))
            {
                var outra = contexto.AdicionarEmpresa(TipoAplicativo.NFCom);
                contexto.Empresa.PastaXmlRetorno = Path.Combine(outra.PastaXmlEnvio, "Temp");
                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", nome);
                var pedidoOutra = Path.Combine(outra.PastaXmlEnvio, "Temp", nomeRetorno);
                File.Move(contexto.ArquivoEnvio, pedido);
                File.WriteAllText(pedidoOutra, entrada);
                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedido, AACBSTentativa.ExtensaoEntrega);
                using (var tentativa = new FileStream(registro, FileMode.CreateNew))
                {
                    AACBSTentativa.Guardar(tentativa, AACBSTentativa.Resposta, resultado);
                    AACBSTentativa.MarcarEstado(tentativa, AACBSTentativa.RespostaEntregue);
                }

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Equal(entrada, File.ReadAllText(pedidoOutra));
                Assert.True(File.Exists(pedido));
                Assert.True(File.Exists(registro));

                File.Delete(pedidoOutra);
                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Empty(contexto.Chamadas);
                Assert.False(File.Exists(pedido));
                Assert.False(File.Exists(registro));
                Assert.False(File.Exists(pedidoOutra));
            }
        }

        [Theory]
        [InlineData("debitos")]
        [InlineData("creditos")]
        public void DownloadLegadoJaEntregueComPedidoDanificadoConcluiLimpezaSemNovoRetorno(string ciclo)
        {
            var nome = ciclo + "-0004-ped-aacbs-baixar-arquivo.xml";
            var nomeRetorno = ciclo + "-0004-ret-ped-aacbs-baixar-arquivo.xml";
            var resultado = File.ReadAllText(AACBSModelosTests.Caminho(nomeRetorno, true));
            using (var contexto = new Contexto(nome, "<"))
            {
                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", nome);
                File.Move(contexto.ArquivoEnvio, pedido);
                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedido, AACBSTentativa.ExtensaoEntrega);
                using (var arquivo = new FileStream(registro, FileMode.CreateNew))
                {
                    AACBSTentativa.Guardar(arquivo, AACBSTentativa.Resposta, resultado);
                    AACBSTentativa.MarcarEstado(arquivo, AACBSTentativa.RespostaEntregue);
                }

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Empty(contexto.Chamadas);
                Assert.Empty(Directory.GetFiles(contexto.PastaRetorno));
                Assert.False(File.Exists(pedido));
                Assert.False(File.Exists(registro));
            }
        }

        [Theory]
        [InlineData("rad")]
        [InlineData("pcont")]
        public void DownloadDarfPreservaTiqueteOpacoPermitidoPelaDll(string ciclo)
        {
            const string tiquete = " ";
            XNamespace ns = AACBSArquivos.NamespaceXml;
            var nome = ciclo + "-0004-ped-aacbs-baixar-arquivo.xml";
            var nomeRetorno = ciclo + "-0004-ret-ped-aacbs-baixar-arquivo.xml";
            var entrada = XElement.Load(AACBSModelosTests.Caminho(nome));
            entrada.Element(ns + "tiqueteSolicitacao").Value = tiquete;
            var resultado = SubstituirTiqueteDoDownload(File.ReadAllText(AACBSModelosTests.Caminho(nomeRetorno, true)), tiquete);
            using (var contexto = new Contexto(nome, entrada.ToString(SaveOptions.DisableFormatting)))
            {
                contexto.Responder = () => resultado;
                ProcessarArquivo(contexto.ArquivoEnvio);

                var chamada = Assert.Single(contexto.Chamadas);
                var xmlEnviado = XElement.Parse(chamada.Xml, LoadOptions.PreserveWhitespace);
                Assert.Equal(tiquete, xmlEnviado.Element(ns + "tiqueteSolicitacao").Value);
                var caminhoPublicado = Path.Combine(contexto.PastaRetorno, nomeRetorno);
                Assert.Equal(resultado, File.ReadAllText(caminhoPublicado));

                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", nome);
                File.WriteAllText(pedido, entrada.ToString(SaveOptions.DisableFormatting));
                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Single(contexto.Chamadas);
                Assert.False(File.Exists(pedido));
                Assert.Equal(caminhoPublicado, Assert.Single(Directory.GetFiles(contexto.PastaRetorno)));
                Assert.Equal(resultado, File.ReadAllText(caminhoPublicado));
            }
        }

        [Theory]
        [InlineData("rad", false)]
        [InlineData("pcont", true)]
        [InlineData("pagamentos", false)]
        [InlineData("recolhimentos", true)]
        public void ReconciliacaoRecuperaDownloadAposTrocaDoRetornoDuranteExecucao(string ciclo, bool usarCopia)
        {
            var nome = ciclo + "-0004-ped-aacbs-baixar-arquivo.xml";
            var nomeRetorno = ciclo + "-0004-ret-ped-aacbs-baixar-arquivo.xml";
            var entrada = File.ReadAllText(AACBSModelosTests.Caminho(nome));
            var resultado = File.ReadAllText(AACBSModelosTests.Caminho(nomeRetorno, true));
            using (var contexto = new Contexto(nome, entrada))
            {
                var empresa = contexto.Empresa;
                var destinoNovo = Directory.CreateDirectory(Path.Combine(contexto.PastaTemporaria, "RetornoNovo")).FullName;
                var pedido = Path.Combine(empresa.PastaXmlEnvio, "Temp", nome);
                var registro = AACBSTentativa.Caminho(empresa, pedido, AACBSTentativa.ExtensaoEntrega);
                var copia = Path.ChangeExtension(registro, AACBSTentativa.ExtensaoCopia);
                File.Move(contexto.ArquivoEnvio, pedido);
                Directory.Delete(contexto.PastaRetorno);
                File.WriteAllText(contexto.PastaRetorno, "BLOQUEIO SINTÉTICO");
                contexto.Responder = () =>
                {
                    empresa.PastaXmlRetorno = destinoNovo;
                    if (usarCopia)
                    {
                        Directory.CreateDirectory(registro);
                    }
                    return resultado;
                };

                ProcessarArquivo(pedido);

                Assert.Single(contexto.Chamadas);
                Assert.True(File.Exists(pedido));
                Assert.Empty(Directory.GetFiles(destinoNovo));
                Assert.True(File.Exists(usarCopia ? copia : registro));
                if (usarCopia)
                {
                    Directory.Delete(registro);
                }

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Single(contexto.Chamadas);
                Assert.Equal(resultado, File.ReadAllText(Path.Combine(destinoNovo, nomeRetorno)));
                Assert.False(File.Exists(pedido));
                Assert.False(File.Exists(registro));
                Assert.False(File.Exists(copia));
            }
        }

        [Theory]
        [InlineData("rad", "valido")]
        [InlineData("pcont", "valido-com-bom")]
        [InlineData("pcont", "ramo")]
        [InlineData("pcont", "ramo-pastas-compartilhadas")]
        [InlineData("rad", "tiquete")]
        [InlineData("pcont", "codificacao")]
        [InlineData("pagamentos", "valido")]
        [InlineData("pagamentos", "tiquete")]
        [InlineData("recolhimentos", "valido")]
        [InlineData("recolhimentos", "tiquete")]
        public void ReconciliacaoSemRegistroValidaXmlJaPublicado(string ciclo, string condicao)
        {
            var nome = ciclo + "-0004-ped-aacbs-baixar-arquivo.xml";
            var nomeRetorno = ciclo + "-0004-ret-ped-aacbs-baixar-arquivo.xml";
            var entrada = File.ReadAllText(AACBSModelosTests.Caminho(nome));
            var cicloPublicado = condicao.StartsWith("ramo", StringComparison.Ordinal) ? "rad" : ciclo;
            var publicado = File.ReadAllText(AACBSModelosTests.Caminho(cicloPublicado + "-0004-ret-ped-aacbs-baixar-arquivo.xml", true));
            using (var contexto = new Contexto(nome, entrada))
            {
                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", nome);
                var caminhoPublicado = Path.Combine(contexto.PastaRetorno, nomeRetorno);
                if (condicao == "ramo-pastas-compartilhadas")
                {
                    contexto.Empresa.PastaXmlErro = contexto.PastaRetorno;
                }
                File.Move(contexto.ArquivoEnvio, pedido);
                if (condicao == "codificacao")
                {
                    File.WriteAllBytes(caminhoPublicado, new byte[] { 0xff });
                }
                else if (condicao == "valido-com-bom")
                {
                    File.WriteAllText(caminhoPublicado, publicado, new UTF8Encoding(true));
                }
                else
                {
                    File.WriteAllText(caminhoPublicado, condicao == "tiquete" ? SubstituirTiqueteDoDownload(publicado) : publicado);
                }
                var bytesPublicados = File.ReadAllBytes(caminhoPublicado);

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Empty(contexto.Chamadas);
                Assert.False(File.Exists(pedido));
                var retorno = Assert.Single(Directory.GetFiles(contexto.PastaRetorno, "*-ret-ped-aacbs-*"));
                if (condicao.StartsWith("valido", StringComparison.Ordinal))
                {
                    Assert.Equal(caminhoPublicado, retorno);
                    Assert.Equal(publicado, File.ReadAllText(retorno));
                }
                else
                {
                    Assert.Equal(Path.ChangeExtension(caminhoPublicado, ".err"), retorno);
                    Assert.Contains("Categoria|Retorno", File.ReadAllText(retorno));
                    var rejeitado = Assert.Single(Directory.GetFiles(contexto.Empresa.PastaXmlErro, "*" + nomeRetorno, SearchOption.AllDirectories));
                    Assert.Equal(bytesPublicados, File.ReadAllBytes(rejeitado));
                }
            }
        }

        [Fact]
        public void XmlPublicadoEmUsoMantemPedidoPendenteAteQuePossaSerVerificado()
        {
            const string nome = "pcont-0004-ped-aacbs-baixar-arquivo.xml";
            const string nomeRetorno = "pcont-0004-ret-ped-aacbs-baixar-arquivo.xml";
            var entrada = File.ReadAllText(AACBSModelosTests.Caminho(nome));
            var resultado = File.ReadAllText(AACBSModelosTests.Caminho(nomeRetorno, true));
            using (var contexto = new Contexto(nome, entrada))
            {
                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", nome);
                var caminhoPublicado = Path.Combine(contexto.PastaRetorno, nomeRetorno);
                File.Move(contexto.ArquivoEnvio, pedido);
                File.WriteAllText(caminhoPublicado, resultado);
                using (File.Open(caminhoPublicado, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    Processar.ReconciliarPedidoAACBS(0, pedido);

                    Assert.True(File.Exists(pedido));
                    Assert.Equal(caminhoPublicado, Assert.Single(Directory.GetFiles(contexto.PastaRetorno)));
                }

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Empty(contexto.Chamadas);
                Assert.False(File.Exists(pedido));
                Assert.Equal(caminhoPublicado, Assert.Single(Directory.GetFiles(contexto.PastaRetorno)));
                Assert.Equal(resultado, File.ReadAllText(caminhoPublicado));
            }
        }

        [Theory]
        [InlineData("rad-0001", "-ped-aacbs-gerar-darf-adquirente", true)]
        [InlineData("pcont-0004", "-ped-aacbs-baixar-arquivo", false)]
        [InlineData("pagamentos-0004", "-ped-aacbs-baixar-arquivo", false)]
        [InlineData("recolhimentos-0004", "-ped-aacbs-baixar-arquivo", false)]
        public void CopiaLocalInvalidaNaoImpedeRecuperacaoDeXmlValidoJaPublicado(string id, string sufixo, bool abertura)
        {
            var nome = id + sufixo + ".xml";
            var nomeRetorno = id + "-ret" + sufixo + ".xml";
            var entrada = File.ReadAllText(AACBSModelosTests.Caminho(nome));
            var resultado = File.ReadAllText(AACBSModelosTests.Caminho(nomeRetorno, true));
            using (var contexto = new Contexto(nome, entrada))
            {
                var pedido = Path.Combine(contexto.Empresa.PastaXmlEnvio, "Temp", nome);
                var caminhoPublicado = Path.Combine(contexto.PastaRetorno, nomeRetorno);
                File.Move(contexto.ArquivoEnvio, pedido);
                File.WriteAllText(caminhoPublicado, resultado);
                File.WriteAllText(Path.ChangeExtension(caminhoPublicado, ".err"), "ERRO SINTÉTICO DA PUBLICAÇÃO ANTERIOR");
                var extensaoRegistro = abertura ? AACBSTentativa.ExtensaoAbertura : AACBSTentativa.ExtensaoEntrega;
                var registro = AACBSTentativa.Caminho(contexto.Empresa, pedido, extensaoRegistro);
                var copia = Path.ChangeExtension(registro, AACBSTentativa.ExtensaoCopia);
                File.WriteAllBytes(copia, new byte[] { 0xff });

                Processar.ReconciliarPedidoAACBS(0, pedido);

                Assert.Empty(contexto.Chamadas);
                Assert.False(File.Exists(pedido));
                Assert.False(File.Exists(copia));
                Assert.Equal(caminhoPublicado, Assert.Single(Directory.GetFiles(contexto.PastaRetorno)));
                Assert.Equal(resultado, File.ReadAllText(caminhoPublicado));

                if (abertura)
                {
                    Assert.Equal(AACBSTentativa.RespostaEntregue, (int)File.ReadAllBytes(registro)[0]);
                    File.Delete(caminhoPublicado);
                    File.WriteAllText(contexto.ArquivoEnvio, entrada);

                    ProcessarArquivo(contexto.ArquivoEnvio);

                    Assert.Empty(contexto.Chamadas);
                    Assert.Equal(resultado, File.ReadAllText(caminhoPublicado));
                }
            }
        }

        private static string SubstituirTiqueteDoDownload(string retorno, string tiquete = "OUTRO-TIQUETE-SINTETICO")
        {
            XNamespace ns = AACBSArquivos.NamespaceXml;
            var xml = XElement.Parse(retorno);
            xml.Elements().Single().Element(ns + "tiqueteSolicitacao").Value = tiquete;
            return xml.ToString(SaveOptions.DisableFormatting);
        }
    }
}
