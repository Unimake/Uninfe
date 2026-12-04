using NFe.Components;
using NFe.Settings;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Xml;
using Unimake.Business.DFe.Servicos;
namespace NFe.Service.NFSe
{
    public class TaskNFSeRecepcionarLoteRps : TaskAbst
    {
        #region Objeto com os dados do XML de lote rps

        /// <summary>
        /// Esta herança que deve ser utilizada fora da classe para obter os valores das tag´s do lote rps
        /// </summary>
        private DadosEnvLoteRps oDadosEnvLoteRps;

        #endregion Objeto com os dados do XML de lote rps

        internal Func<XmlDocument, Configuracao, string> GerarNfse { get; set; } = (xml, configuracao) =>
        {
            using (var servico = new Unimake.Business.DFe.Servicos.NFSe.GerarNfse(xml, configuracao))
            {
                servico.Executar();
                return servico.RetornoWSString;
            }
        };

        public TaskNFSeRecepcionarLoteRps(string arquivo)
        {
            Servico = Servicos.NFSeRecepcionarLoteRps;

            NomeArquivoXML = arquivo;
            ConteudoXML.PreserveWhitespace = false;
            ConteudoXML.Load(arquivo);
        }
        
        public override void Execute()
        {
            var emp = Empresas.FindEmpresaByThread();

            if (Empresas.Configuracoes[emp].TempoEnvioNFSe > 0)
            {
                while (true)
                {
                    lock (Smf.RecepcionarLoteRps)
                    {
                        if (Empresas.Configuracoes[emp].DataHoraUltimoEnvioNFSe != DateTime.MinValue)
                        {
                            var diferenca = DateTime.Now - Empresas.Configuracoes[emp].DataHoraUltimoEnvioNFSe;
                            var segundosPassados = diferenca.TotalSeconds;

                            if (segundosPassados < Empresas.Configuracoes[emp].TempoEnvioNFSe)
                            {
                                Thread.Sleep((Empresas.Configuracoes[emp].TempoEnvioNFSe - Convert.ToInt32(segundosPassados)) * 1000);
                            }
                        }

                        Empresas.Configuracoes[emp].DataHoraUltimoEnvioNFSe = DateTime.Now;
                        break;
                    }
                }
            }

            //Definir o serviço que será executado para a classe
            Servico = Servicos.NFSeRecepcionarLoteRps;

            try
            {
                Functions.DeletarArquivo(Empresas.Configuracoes[emp].PastaXmlRetorno + "\\" +
                                         Functions.ExtrairNomeArq(NomeArquivoXML, Propriedade.Extensao(Propriedade.TipoEnvio.EnvLoteRps).EnvioXML) + Propriedade.ExtRetorno.RetEnvLoteRps_ERR);
                Functions.DeletarArquivo(Empresas.Configuracoes[emp].PastaXmlErro + "\\" + NomeArquivoXML);

                oDadosEnvLoteRps = new DadosEnvLoteRps(emp);

                var padraoNFSe = Functions.BuscaPadraoNFSe(oDadosEnvLoteRps.cMunicipio);

                ExecuteDLL(emp, oDadosEnvLoteRps.cMunicipio, padraoNFSe);
            }
            catch (Exception ex)
            {
                try
                {
                    //Gravar o arquivo de erro de retorno para o ERP, caso ocorra
                    TFunctions.GravarArqErroServico(NomeArquivoXML, Propriedade.Extensao(Propriedade.TipoEnvio.EnvLoteRps).EnvioXML, Propriedade.ExtRetorno.RetEnvLoteRps_ERR, ex);
                }
                catch
                {
                    //Se falhou algo na hora de gravar o retorno .ERR (de erro) para o ERP, infelizmente não posso fazer mais nada.
                    //Wandrey 31/08/2011
                }
            }
            finally
            {
                try
                {
                    Functions.DeletarArquivo(NomeArquivoXML);
                }
                catch
                {
                    //Se falhou algo na hora de deletar o XML de cancelamento de NFe, infelizmente
                    //não posso fazer mais nada, o UniNFe vai tentar mandar o arquivo novamente para o webservice, pois ainda não foi excluido.
                    //Wandrey 31/08/2011
                }
            }
        }

        /// <summary>
        /// Analisa o retorno da NFS-e Nacional e grava o XML autorizado em Enviados.
        /// </summary>
        private void AnalisarRetorno(Empresa empresa, string contexto)
        {
            var pastaEnviado = empresa.PastaXmlEnviado;
            if (string.IsNullOrWhiteSpace(pastaEnviado))
            {
                Auxiliar.WriteLogComEsperaLimitada(contexto + " Cópia do XML em Enviados ignorada porque a pasta Enviados (PastaXmlEnviado) não está configurada.");
                return;
            }

            string pathFile = null;
            try
            {
                var autorizou = false;
                var doc = new XmlDocument();
                doc.LoadXml(vStrXmlRetorno);
                var nfseNodes = doc.GetElementsByTagName("NFSe");
                if (nfseNodes.Count == 0)
                {
                    Auxiliar.WriteLogComEsperaLimitada(contexto + " Retorno sem elemento NFSe. Nenhum XML foi gravado em Enviados.");
                }

                var autorizados = new HashSet<string> { "100", "101", "102", "103", "107" };
                foreach (XmlElement nfse in nfseNodes)
                {
                    pathFile = null;
                    var infNFSe = nfse["infNFSe"] as XmlElement;
                    if (infNFSe == null)
                    {
                        Auxiliar.WriteLogComEsperaLimitada(contexto + " Elemento NFSe sem infNFSe. Nenhum XML foi gravado para esse elemento.");
                        continue;
                    }

                    var cStat = infNFSe["cStat"]?.InnerText;
                    if (!autorizados.Contains(cStat))
                    {
                        Auxiliar.WriteLogComEsperaLimitada(contexto + $" Retorno sem status de autorização. cStat={cStat ?? "(ausente)"}.");
                        continue;
                    }
                    autorizou = true;

                    var dps = infNFSe["DPS"] as XmlElement;
                    var infDPS = dps?["infDPS"] as XmlElement;
                    var dhEmiTexto = infDPS?["dhEmi"]?.InnerText;
                    if (!DateTimeOffset.TryParseExact(dhEmiTexto, "yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dhEmiOffset))
                    {
                        Auxiliar.WriteLogComEsperaLimitada(contexto + $" XML autorizado sem gravação em Enviados. cStat={cStat}, DPS/infDPS/dhEmi ausente ou inválida.");
                        continue;
                    }

                    var dhEmi = dhEmiOffset.DateTime;

                    var id = infNFSe.GetAttribute("Id");
                    if (string.IsNullOrWhiteSpace(id) || id.Length <= 3)
                    {
                        Auxiliar.WriteLogComEsperaLimitada(contexto + $" XML autorizado sem gravação em Enviados. cStat={cStat}, atributo infNFSe/@Id ausente ou inválido.");
                        continue;
                    }

                    var nameArq = id.Substring(3) + "-procnfse.xml";
                    pathFile = Path.Combine(pastaEnviado, PastaEnviados.Autorizados.ToString(), empresa.DiretorioSalvarComo.ToString(dhEmi), nameArq);
                    Directory.CreateDirectory(Path.GetDirectoryName(pathFile));

                    if (!File.Exists(pathFile))
                    {
                        File.WriteAllText(pathFile, vStrXmlRetorno);
                        Auxiliar.WriteLogComEsperaLimitada(contexto + $" XML autorizado gravado em Enviados. cStat={cStat}, ArquivoAutorizado={pathFile}.");
                    }
                    else
                    {
                        Auxiliar.WriteLogComEsperaLimitada(contexto + $" XML autorizado já existe em Enviados. cStat={cStat}, ArquivoAutorizado={pathFile}.");
                    }

                    //Disparar UniDANFE
                    try
                    {
                        UniDanfe.Executar(pathFile, dhEmi, empresa);
                    }
                    catch (Exception ex)
                    {
                        Auxiliar.WriteLogComEsperaLimitada(contexto + $" Falha na execução do UniDANFe. ArquivoAutorizado={pathFile}.\r\nExcecaoCompleta|{ex}");
                    }
                }

                if (!autorizou)
                {
                    Functions.Move(NomeArquivoXML, Path.Combine(empresa.PastaXmlErro, Path.GetFileName(NomeArquivoXML)));
                }
            }
            catch (Exception ex)
            {
                Auxiliar.WriteLogComEsperaLimitada(contexto +
                    $" Erro ao salvar o XML da NFSe autorizado. PastaEnviados={pastaEnviado}, ArquivoAutorizado={pathFile ?? "(indefinido)"}.\r\nExcecaoCompleta|{ex}");
            }
        }

        /// <summary>
        /// Executa o serviço utilizando a DLL do UniNFe.
        /// </summary>
        /// <param name="emp">Empresa que está enviando o XML</param>
        /// <param name="municipio">Código do município para onde será enviado o XML</param>
        /// <param name="padraoNFSe">Padrão do munípio para NFSe</param>
        private void ExecuteDLL(int emp, int municipio, PadraoNFSe padraoNFSe)
        {
            var conteudoXML = new XmlDocument();
            conteudoXML.Load(NomeArquivoXML);

            var finalArqEnvio = Propriedade.Extensao(Propriedade.TipoEnvio.EnvLoteRps).EnvioXML;
            var finalArqRetorno = Propriedade.Extensao(Propriedade.TipoEnvio.EnvLoteRps).RetornoXML;
            var resolucao = ResolucaoCentralizadaNFSe.Resolver(
                conteudoXML,
                padraoNFSe,
                municipio,
                (Unimake.Business.DFe.Servicos.TipoAmbiente)Empresas.Configuracoes[emp].AmbienteCodigo);
            var versaoXML = resolucao.Versao;
            var servico = resolucao.Servico;

            Functions.DeletarArquivo(Empresas.Configuracoes[emp].PastaXmlRetorno + "\\" + Functions.ExtrairNomeArq(NomeArquivoXML, finalArqEnvio) + Functions.ExtractExtension(finalArqRetorno) + ".err");

            var configuracao = new Configuracao
            {
                PrepararConexaoTLSAntesDoEnvio = Empresas.Configuracoes[emp].AtivarPreparacaoTLSAntesEnvioXML,
                TipoDFe = TipoDFe.NFSe,
                CertificadoDigital = Empresas.Configuracoes[emp].X509Certificado,
                TipoAmbiente = (TipoAmbiente)Empresas.Configuracoes[emp].AmbienteCodigo,
                CodigoMunicipio = TFunctions.DefiniMunicioPadrao(padraoNFSe, municipio),
                Servico = servico,
                SchemaVersao = versaoXML,
                MunicipioToken = Empresas.Configuracoes[emp].SenhaWS,
                TokenSoap = Empresas.Configuracoes[emp].SenhaWS,
                MunicipioSenha = Empresas.Configuracoes[emp].SenhaWS,
                MunicipioUsuario = Empresas.Configuracoes[emp].UsuarioWS
            };

            if (padraoNFSe == PadraoNFSe.WEBFISCO)
            {
                XmlElement root = conteudoXML.DocumentElement;
                XmlNode firstElement = root.FirstChild;
                XmlNode tagUsuario = conteudoXML.CreateElement("usuario");
                XmlNode tagSenha = conteudoXML.CreateElement("pass");

                tagUsuario.InnerText = configuracao.MunicipioUsuario;
                tagSenha.InnerText = configuracao.MunicipioSenha;
                root.InsertBefore(tagUsuario, firstElement);
                root.InsertBefore(tagSenha, firstElement);

                conteudoXML.AppendChild(root);
            }

            switch (servico)
            {
                case Unimake.Business.DFe.Servicos.Servico.NFSeGerarNfse:
                    vStrXmlRetorno = GerarNfse(conteudoXML, configuracao);
                    break;

                case Unimake.Business.DFe.Servicos.Servico.NFSeRecepcionarLoteRps:
                    var recepcionarLoteRps = new Unimake.Business.DFe.Servicos.NFSe.GerarNfse(conteudoXML, configuracao);
                    recepcionarLoteRps.Executar();
                    vStrXmlRetorno = recepcionarLoteRps.RetornoWSString;

                    recepcionarLoteRps.Dispose();
                    break;

                case Unimake.Business.DFe.Servicos.Servico.NFSeRecepcionarLoteRpsSincrono:
                    var recepcionarLoteRpsSincrono = new Unimake.Business.DFe.Servicos.NFSe.GerarNfse(conteudoXML, configuracao);
                    recepcionarLoteRpsSincrono.Executar();
                    vStrXmlRetorno = recepcionarLoteRpsSincrono.RetornoWSString;

                    recepcionarLoteRpsSincrono.Dispose();
                    break;

                case Unimake.Business.DFe.Servicos.Servico.NFSeEnvioLoteRps:
                    var envioLoteRps = new Unimake.Business.DFe.Servicos.NFSe.GerarNfse(conteudoXML, configuracao);
                    envioLoteRps.Executar();
                    vStrXmlRetorno = envioLoteRps.RetornoWSString;

                    envioLoteRps.Dispose();
                    break;

                case Unimake.Business.DFe.Servicos.Servico.NFSeEnvioRps:
                    var envioRps = new Unimake.Business.DFe.Servicos.NFSe.GerarNfse(conteudoXML, configuracao);
                    envioRps.Executar();
                    vStrXmlRetorno = envioRps.RetornoWSString;

                    envioRps.Dispose();
                    break;

                case Unimake.Business.DFe.Servicos.Servico.NFSeTesteEnvioLoteRps:
                    var testeEnvioLoteRps = new Unimake.Business.DFe.Servicos.NFSe.GerarNfse(conteudoXML, configuracao);
                    testeEnvioLoteRps.Executar();
                    vStrXmlRetorno = testeEnvioLoteRps.RetornoWSString;
                    break;

                case Unimake.Business.DFe.Servicos.Servico.NFSeEmissaoNota:
                    var emissaoNota = new Unimake.Business.DFe.Servicos.NFSe.GerarNfse(conteudoXML, configuracao);
                    emissaoNota.Executar();
                    vStrXmlRetorno = emissaoNota.RetornoWSString;

                    emissaoNota.Dispose();
                    break;

                case Unimake.Business.DFe.Servicos.Servico.NFSeEnviarLoteNotas:
                    var enviarLoteNotas = new Unimake.Business.DFe.Servicos.NFSe.GerarNfse(conteudoXML, configuracao);
                    enviarLoteNotas.Executar();
                    vStrXmlRetorno = enviarLoteNotas.RetornoWSString;

                    enviarLoteNotas.Dispose();
                    break;
            }
            if (padraoNFSe == PadraoNFSe.NACIONAL)
            {
                var empresa = Empresas.Configuracoes[emp];
                oGerarXML.XmlRetorno(finalArqEnvio, finalArqRetorno, vStrXmlRetorno, empresa.PastaXmlRetorno, NomeArquivoXML, arquivoRetorno =>
                {
                    var contexto = $"NFS-e Nacional. ArquivoEntrada={NomeArquivoXML}, ArquivoRetorno={arquivoRetorno}, AmbienteCodigo={empresa.AmbienteCodigo}, Municipio={municipio}.";
                    AnalisarRetorno(empresa, contexto);
                });
                return;
            }

            XmlRetorno(finalArqEnvio, finalArqRetorno);

            /// grava o arquivo no FTP
            var filenameFTP = Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno,
                Functions.ExtrairNomeArq(NomeArquivoXML, Propriedade.Extensao(Propriedade.TipoEnvio.EnvLoteRps).EnvioXML) + Propriedade.Extensao(Propriedade.TipoEnvio.EnvLoteRps).RetornoXML);

            if (File.Exists(filenameFTP))
            {
                new GerarXML(emp).XmlParaFTP(emp, filenameFTP);
            }
        }


    }
}
