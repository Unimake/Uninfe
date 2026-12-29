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
        internal Func<XmlDocument, Configuracao, string> GerarNfse { get; set; } = (xml, configuracao) =>
        {
            using (var servico = new Unimake.Business.DFe.Servicos.NFSe.GerarNfse(xml, configuracao))
            {
                servico.Executar();
                return servico.RetornoWSString;
            }
        };

        /// <summary>Aciona o UniDANFE depois da publicação de um XML autorizado.</summary>
        internal Action<string, DateTime, Empresa> ExecutarUniDanfe { get; set; }

        public TaskNFSeRecepcionarLoteRps(string arquivo)
        {
            Servico = Servicos.NFSeRecepcionarLoteRps;

            NomeArquivoXML = arquivo;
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

                ExecuteDLL(emp);
            }
            catch (Exception ex)
            {
                try
                {
                    //Gravar o arquivo de erro de retorno para o ERP, caso ocorra
                    TFunctions.GravarArqErroNFSe(NomeArquivoXML, Propriedade.Extensao(Propriedade.TipoEnvio.EnvLoteRps).EnvioXML, Propriedade.ExtRetorno.RetEnvLoteRps_ERR, ex);
                }
                catch
                {
                    //Se falhou algo na hora de gravar o retorno .ERR (de erro) para o ERP, infelizmente não posso fazer mais nada.
                    //Wandrey 31/08/2011
                }
                return;
            }

            Functions.DeletarArquivo(NomeArquivoXML);
        }

        /// <summary>
        /// Analisa o retorno da NFS-e Nacional e grava o XML autorizado em Enviados.
        /// </summary>
        private void AnalisarRetorno(Empresa empresa, string contexto)
        {
            var pastaEnviado = empresa.PastaXmlEnviado;
            string pathFile = null;
            var autorizou = false;
            try
            {
                var namespaceNFSe = ResolucaoCentralizadaNFSe.NamespaceNacional;
                var doc = new XmlDocument();
                doc.LoadXml(vStrXmlRetorno);
                var nfseNodes = doc.GetElementsByTagName("NFSe", namespaceNFSe);
                if (nfseNodes.Count == 0)
                {
                    Auxiliar.WriteLogComEsperaLimitada(contexto + " Retorno sem elemento NFSe. Nenhum XML foi gravado em Enviados.");
                }

                var autorizados = new HashSet<string> { "100", "101", "102", "103", "107" };
                foreach (XmlElement nfse in nfseNodes)
                {
                    pathFile = null;
                    var infNFSe = nfse["infNFSe", namespaceNFSe];
                    if (infNFSe == null)
                    {
                        Auxiliar.WriteLogComEsperaLimitada(contexto + " Elemento NFSe sem infNFSe. Nenhum XML foi gravado para esse elemento.");
                        continue;
                    }

                    var cStat = infNFSe["cStat", namespaceNFSe]?.InnerText;
                    if (!autorizados.Contains(cStat))
                    {
                        Auxiliar.WriteLogComEsperaLimitada(contexto + $" Retorno sem status de autorização. cStat={cStat ?? "(ausente)"}.");
                        continue;
                    }
                    autorizou = true;

                    if (string.IsNullOrWhiteSpace(pastaEnviado))
                    {
                        Auxiliar.WriteLogComEsperaLimitada(contexto + " Cópia do XML em Enviados ignorada porque a pasta Enviados (PastaXmlEnviado) não está configurada.");
                        continue;
                    }

                    var dps = infNFSe["DPS", namespaceNFSe];
                    var infDPS = dps?["infDPS", namespaceNFSe];
                    var dhEmiTexto = infDPS?["dhEmi", namespaceNFSe]?.InnerText;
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
                    if (!GravarAutorizado(pathFile, dhEmi, empresa, out var pendente, out var acionarImediatamente))
                    {
                        Auxiliar.WriteLogComEsperaLimitada(contexto + $" XML autorizado já existe em Enviados. cStat={cStat}, ArquivoAutorizado={pathFile}.");
                        continue;
                    }
                    Auxiliar.WriteLogComEsperaLimitada(contexto + $" XML autorizado gravado em Enviados. cStat={cStat}, ArquivoAutorizado={pathFile}.");

                    //Disparar UniDANFE
                    try
                    {
                        if (acionarImediatamente)
                            UniDanfeNfsePendente.Acionar(pendente, empresa, ExecutarUniDanfe);
                    }
                    catch (Exception ex)
                    {
                        Auxiliar.WriteLogComEsperaLimitada(contexto + $" Falha na execução do UniDANFe. ArquivoAutorizado={pathFile}.\r\nExcecaoCompleta|{ex}");
                    }
                }

            }
            catch (Exception ex)
            {
                Auxiliar.WriteLogComEsperaLimitada(contexto +
                    $" Erro ao salvar o XML da NFSe autorizado. PastaEnviados={pastaEnviado}, ArquivoAutorizado={pathFile ?? "(indefinido)"}.\r\nExcecaoCompleta|{ex}");
            }

            if (!autorizou)
            {
                TFunctions.ArquivarEntradaErroNFSe(NomeArquivoXML);
            }
        }

        /// <summary>Publica o XML autorizado depois de registrar a intenção de impressão para a mesma chave.</summary>
        private bool GravarAutorizado(string destino, DateTime emissao, Empresa empresa, out string pendente, out bool acionarImediatamente)
        {
            pendente = null;
            acionarImediatamente = false;
            if (File.Exists(destino))
            {
                return false;
            }

            try
            {
                using (UniDanfeNfsePendente.ReservarPublicacao(destino, empresa))
                {
                    if (File.Exists(destino))
                        return false;

                    try
                    {
                        var solicitarImpressao = ExecutarUniDanfe != null || !string.IsNullOrWhiteSpace(empresa.PastaExeUniDanfe);
                        pendente = UniDanfeNfsePendente.Preparar(destino, vStrXmlRetorno, emissao, empresa, solicitarImpressao, out acionarImediatamente);
                    }
                    catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                    {
                        Auxiliar.WriteLogComEsperaLimitada($"NFS-e Nacional. Nenhuma fila do UniDANFE aceitou a pendência para '{destino}'. {ex.Message}");
                    }
                    UniDanfeNfsePendente.PublicarXml(destino, vStrXmlRetorno);
                }
                return true;
            }
            catch (IOException) when (File.Exists(destino))
            {
                return false;
            }
        }

        /// <summary>
        /// Executa o serviço utilizando a DLL do UniNFe.
        /// </summary>
        /// <param name="emp">Empresa que está enviando o XML</param>
        private void ExecuteDLL(int emp)
        {
            var conteudoXML = new XmlDocument(); //{ PreserveWhitespace = true };
            conteudoXML.Load(NomeArquivoXML);

            var finalArqEnvio = Propriedade.Extensao(Propriedade.TipoEnvio.EnvLoteRps).EnvioXML;
            var finalArqRetorno = Propriedade.Extensao(Propriedade.TipoEnvio.EnvLoteRps).RetornoXML;
            var resolucao = ResolucaoCentralizadaNFSe.ResolverOperacao(conteudoXML, Servico, Empresas.Configuracoes[emp], NomeArquivoXML);
            var servico = resolucao.Servico;

            Functions.DeletarArquivo(Empresas.Configuracoes[emp].PastaXmlRetorno + "\\" + Functions.ExtrairNomeArq(NomeArquivoXML, finalArqEnvio) + Functions.ExtractExtension(finalArqRetorno) + ".err");

            var configuracao = resolucao.CriarConfiguracao(Empresas.Configuracoes[emp], usaTokenSoap: true);

            if (resolucao.Padrao == PadraoNFSe.WEBFISCO)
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
                case Unimake.Business.DFe.Servicos.Servico.NFSeRecepcionarLoteRps:
                case Unimake.Business.DFe.Servicos.Servico.NFSeRecepcionarLoteRpsSincrono:
                case Unimake.Business.DFe.Servicos.Servico.NFSeEnvioLoteRps:
                case Unimake.Business.DFe.Servicos.Servico.NFSeEnvioRps:
                case Unimake.Business.DFe.Servicos.Servico.NFSeTesteEnvioLoteRps:
                case Unimake.Business.DFe.Servicos.Servico.NFSeEmissaoNota:
                case Unimake.Business.DFe.Servicos.Servico.NFSeEnviarLoteNotas:
                    vStrXmlRetorno = GerarNfse(conteudoXML, configuracao);
                    break;
                default:
                    throw new InvalidOperationException($"O serviço '{servico}' não é suportado para emissão de NFS-e.");
            }
            if (resolucao.Padrao == PadraoNFSe.NACIONAL)
            {
                var empresa = Empresas.Configuracoes[emp];
                oGerarXML.XmlRetorno(finalArqEnvio, finalArqRetorno, vStrXmlRetorno, empresa.PastaXmlRetorno, NomeArquivoXML, arquivoRetorno =>
                {
                    var contexto = $"NFS-e Nacional. ArquivoEntrada={NomeArquivoXML}, ArquivoRetorno={arquivoRetorno}, AmbienteCodigo={empresa.AmbienteCodigo}, Municipio={resolucao.CodigoAutorizador}.";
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
