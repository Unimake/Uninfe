using NFe.Components;
using NFe.Settings;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Xml;

namespace NFe.Service
{
    public class NFeEmProcessamento
    {
        private readonly Dictionary<int, Dictionary<string, XMLSemRaiz.Arquivo>> observacoes =
            new Dictionary<int, Dictionary<string, XMLSemRaiz.Arquivo>>();
        private const int _Minutos = 3;  //3 minutos para atender o consumo indevido da SEFAZ

        public void Analisar(int emp)
        {
            var oAux = new Auxiliar();
            LerXML oLerXml = null;
            GerarXML oGerarXml = null;
            FluxoNfe fluxo = null;

            try
            {
                var empresa = Empresas.Configuracoes[emp];
                observacoes.TryGetValue(emp, out var observacaoAnterior);
                var observacaoAtual = new Dictionary<string, XMLSemRaiz.Arquivo>(StringComparer.OrdinalIgnoreCase);
                observacoes[emp] = observacaoAtual;

                if (string.IsNullOrEmpty(empresa.PastaXmlEnviado) || !Directory.Exists(empresa.PastaXmlEnviado)) return;

                // le todos os arquivos que estão na pasta em processamento
                string[] files = Directory.GetFiles(empresa.PastaXmlEnviado + "\\" +
                    PastaEnviados.EmProcessamento.ToString()).Where(w => w.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.NFe).EnvioXML, StringComparison.InvariantCultureIgnoreCase) ||
                    w.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.CTe).EnvioXML, StringComparison.InvariantCultureIgnoreCase) ||
                    w.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.MDFe).EnvioXML, StringComparison.InvariantCultureIgnoreCase)).ToArray<string>();

                // considera os arquivos em que a data do ultimo acesso é superior a 5 minutos
                DateTime UltimaData = DateTime.Now.AddMinutes(-_Minutos);

                foreach (string file in files)
                {
                    if (!Functions.FileInUse(file))
                    {
                        FileInfo fi = new FileInfo(file);

                        //usar a última data de acesso, e não a data de criação
                        if (fi.LastWriteTime <= UltimaData)
                        {
                            if (oLerXml == null)
                            {
                                oLerXml = new LerXML();
                                oGerarXml = new GerarXML(emp);
                                fluxo = new FluxoNfe(emp);
                            }

                            var doc = new XmlDocument();
                            var xmlCarregado = false;
                            try
                            {
                                doc.Load(file);
                                xmlCarregado = true;

                                TipoAplicativo tipoArquivo = TipoAplicativo.Nfe;
                                string extNFe = Propriedade.Extensao(Propriedade.TipoEnvio.NFe).EnvioXML;
                                string extProcNFe = Propriedade.ExtRetorno.ProcNFe;
                                string arquivoSit = string.Empty;
                                string chNFe = string.Empty;

                                switch (doc.DocumentElement.Name)
                                {
                                    case "MDFe":
                                        tipoArquivo = TipoAplicativo.MDFe;
                                        extNFe = Propriedade.Extensao(Propriedade.TipoEnvio.MDFe).EnvioXML;
                                        extProcNFe = Propriedade.ExtRetorno.ProcMDFe;

                                        oLerXml.Mdfe(doc);
                                        arquivoSit = oLerXml.oDadosNfe.chavenfe.Substring(4);
                                        chNFe = oLerXml.oDadosNfe.chavenfe.Substring(4);
                                        break;

                                    case "NFe":
                                        tipoArquivo = TipoAplicativo.Nfe;
                                        extNFe = Propriedade.Extensao(Propriedade.TipoEnvio.NFe).EnvioXML;
                                        extProcNFe = Propriedade.ExtRetorno.ProcNFe;

                                        oLerXml.Nfe(doc);
                                        arquivoSit = oLerXml.oDadosNfe.chavenfe.Substring(3);
                                        chNFe = oLerXml.oDadosNfe.chavenfe.Substring(3);
                                        break;

                                    case "CTe":
                                    case "CTeOS":
                                        tipoArquivo = TipoAplicativo.Cte;
                                        extNFe = Propriedade.Extensao(Propriedade.TipoEnvio.CTe).EnvioXML;
                                        extProcNFe = Propriedade.ExtRetorno.ProcCTe;

                                        oLerXml.Cte(doc);
                                        arquivoSit = oLerXml.oDadosNfe.chavenfe.Substring(3);
                                        chNFe = oLerXml.oDadosNfe.chavenfe.Substring(3);
                                        break;
                                }

                                //Ler a NFe

                                //Verificar se o -nfe.xml existe na pasta de autorizados
                                bool NFeJaNaAutorizada = oAux.EstaAutorizada(file, oLerXml.oDadosNfe.dEmi, extNFe, extNFe);

                                //Verificar se o -procNfe.xml existe na past de autorizados
                                bool procNFeJaNaAutorizada = oAux.EstaAutorizada(file, oLerXml.oDadosNfe.dEmi, extNFe, extProcNFe);

                                //Se um dos XML´s não estiver na pasta de autorizadas ele força finalizar o processo da NFe.
                                if (!NFeJaNaAutorizada || !procNFeJaNaAutorizada)
                                {
                                    //Verificar se a NFe está no fluxo, se não estiver vamos incluir ela para que funcione
                                    //a rotina de gerar o -procNFe.xml corretamente. Wandrey 21/10/2009
                                    if (!fluxo.NfeExiste(oLerXml.oDadosNfe.chavenfe))
                                    {
                                        fluxo.InserirNfeFluxo(oLerXml.oDadosNfe.chavenfe, oLerXml.oDadosNfe.mod, file);
                                    }

                                    //gera um -ped-sit.xml mesmo sendo autorizada ou denegada, pois assim sendo, o ERP precisaria dele
                                    oGerarXml.Consulta(tipoArquivo, arquivoSit + Propriedade.Extensao(Propriedade.TipoEnvio.PedSit).EnvioXML,
                                        Convert.ToInt32(oLerXml.oDadosNfe.tpAmb),
                                        Convert.ToInt32(oLerXml.oDadosNfe.tpEmis),
                                        chNFe,
                                        oLerXml.oDadosNfe.versao);
                                }
                                else
                                {
                                    //Move o XML da pasta em processamento para a pasta de XML´s com erro (-nfe.xml)
                                    oAux.MoveArqErro(file);

                                    //Move o XML da pasta em processamento para a pasta de XML´s com erro (-procNFe.xml)
                                    oAux.MoveArqErro(Empresas.Configuracoes[emp].PastaXmlEnviado + "\\" + PastaEnviados.EmProcessamento.ToString() + "\\" + Functions.ExtrairNomeArq(file, extNFe) + extProcNFe);

                                    //Tirar a nota fiscal do fluxo
                                    fluxo.ExcluirNfeFluxo(oLerXml.oDadosNfe.chavenfe);
                                }
                            }
                            catch (Exception ex)
                            {
                                var nomeRetorno = Path.GetFileNameWithoutExtension(file) + ".err";
                                string recuperacao;
                                var publicarRetorno = true;
                                if (xmlCarregado)
                                {
                                    recuperacao = "Recuperação automática não aplicada. A falha ocorreu após o carregamento do XML.";
                                }
                                else if (!(ex is XmlException))
                                {
                                    recuperacao = "Recuperação automática não aplicada. A leitura falhou com uma exceção diferente de XmlException.";
                                }
                                else
                                {
                                    publicarRetorno = !TratarArquivoSemRaiz(empresa, fluxo, fi, observacaoAnterior, observacaoAtual, out recuperacao);
                                }
                                try
                                {
                                    // grava o arquivo com extensao .ERR
                                    if (publicarRetorno)
                                    {
                                        oAux.GravarArqErroERP(nomeRetorno, ex.Message);
                                    }
                                }
                                catch
                                {
                                    //Se deu erro na hora de gravar o erro para o ERP, infelizmente não posso fazer mais nada. Wandrey 28/04/2011
                                }

                                RegistrarFalhaArquivo(emp, fi, nomeRetorno, ex, recuperacao);
                            }
                        }
                    }

                    Thread.Sleep(1000); // Aguarda 1 segundo para não sobrecarregar o sistema
                }
            }
            catch (Exception ex)
            {
                try
                {
                    // grava o arquivo generico
                    oAux.GravarArqErroERP(string.Format(Propriedade.NomeArqERRUniNFe, DateTime.Now.ToString("yyyyMMddTHHmmss")), ex.Message);
                }
                catch
                {
                    //Se deu erro na hora de gravar o erro para o ERP, infelizmente não posso fazer mais nada. Wandrey 28/04/2011
                }
            }
        }

        private static bool TratarArquivoSemRaiz(Empresa empresa, FluxoNfe fluxo, FileInfo arquivo,
            Dictionary<string, XMLSemRaiz.Arquivo> observacaoAnterior, Dictionary<string, XMLSemRaiz.Arquivo> observacaoAtual,
            out string recuperacao)
        {
            recuperacao = null;
            var etapa = "abertura exclusiva do XML de entrada";
            try
            {
                using (var entrada = XMLSemRaiz.AbrirParaConferencia(arquivo.FullName))
                {
                    etapa = "identificação do arquivo de entrada";
                    var estado = XMLSemRaiz.Identificar(entrada);
                    var impedimento = estado.ObterImpedimentoDeMovimentacao();
                    if (impedimento != null)
                    {
                        recuperacao = "Arquivo não movido. " + impedimento;
                        return false;
                    }

                    etapa = "confirmação do XML sem elemento raiz";
                    if (!XMLSemRaiz.Confirmar(entrada, out impedimento))
                    {
                        recuperacao = "Arquivo não movido. " + impedimento;
                        return false;
                    }

                    etapa = "identificação da origem e das pastas monitoradas";
                    using (var diretorioOrigem = XMLSemRaiz.AbrirDiretorio(XMLSemRaiz.DiretorioDoArquivo(entrada)))
                    {
                        var origem = XMLSemRaiz.IdentificarDiretorio(diretorioOrigem);
                        var cadastros = Empresas.Configuracoes.ToArray();
                        var pastasMonitoradas = new List<KeyValuePair<string, XMLSemRaiz.Arquivo>>();
                        foreach (var pasta in ObterPastasMonitoradas(cadastros))
                        {
                            using (var diretorio = XMLSemRaiz.AbrirDiretorio(pasta, aceitarAusente: true))
                            {
                                if (diretorio == null)
                                {
                                    continue;
                                }

                                var monitorada = XMLSemRaiz.IdentificarDiretorio(diretorio);
                                if (origem.MesmaIdentidade(monitorada))
                                {
                                    recuperacao = "Arquivo mantido na pasta monitorada. O retorno cabe ao monitor.\r\nPastaMonitorada|" + pasta;
                                    return true;
                                }

                                pastasMonitoradas.Add(new KeyValuePair<string, XMLSemRaiz.Arquivo>(pasta, monitorada));
                            }
                        }

                        var pastaErro = empresa.PastaXmlErro;
                        if (string.IsNullOrWhiteSpace(pastaErro))
                        {
                            recuperacao = "Pasta de XMLs com erro indisponível para movimentação segura.";
                            return false;
                        }

                        etapa = "identificação da pasta de XMLs com erro";
                        using (var diretorioDestino = XMLSemRaiz.AbrirDiretorio(pastaErro))
                        {
                            var destino = XMLSemRaiz.IdentificarDiretorio(diretorioDestino);
                            if (origem.MesmaIdentidade(destino))
                            {
                                recuperacao = "A pasta de XMLs com erro e EmProcessamento apontam para o mesmo diretório físico.";
                                return false;
                            }

                            foreach (var monitorada in pastasMonitoradas)
                            {
                                if (destino.MesmaIdentidade(monitorada.Value))
                                {
                                    recuperacao = "A pasta de XMLs com erro aponta para um diretório monitorado pelo UniNFe.\r\nPastaMonitorada|" + monitorada.Key;
                                    return false;
                                }
                            }

                            etapa = "verificação das pastas EmProcessamento das empresas";
                            recuperacao = ObterConflitoEmProcessamento(cadastros, empresa, origem, destino);
                            if (recuperacao != null)
                            {
                                return false;
                            }

                            etapa = "verificação das regras de limpeza do destino";
                            var pastaConfirmada = XMLSemRaiz.ObterCaminhoFinal(diretorioDestino);
                            var limpeza = ObterRegraDeLimpezaQueAbrangeDestino(cadastros, empresa, destino, pastaErro, pastaConfirmada, arquivo.Name);
                            if (limpeza != null)
                            {
                                recuperacao = limpeza.Temporaria
                                    ? "A pasta de XMLs com erro está em uma árvore Temp sujeita à limpeza.\r\nPastaTemporaria|" + limpeza.Caminho
                                    : "A pasta de XMLs com erro está em uma árvore sujeita a outra regra de limpeza.\r\nPastaEmLimpeza|" + limpeza.Caminho;
                                return false;
                            }

                            var confirmado = observacaoAnterior != null && observacaoAnterior.TryGetValue(arquivo.FullName, out var anterior) &&
                                estado.MesmoArquivo(anterior);
                            string arquivoMovido;
                            etapa = "verificação do controle de fluxo fiscal";
                            lock (Smf.Fluxo)
                            using (var controle = fluxo.AbrirControleParaRecuperacao())
                            {
                                if (FluxoNfe.ReferenciaArquivoPendente(controle, arquivo.Name))
                                {
                                    recuperacao = "Arquivo vinculado ao fluxo fiscal ou controle de fluxo inconclusivo.";
                                    return false;
                                }

                                etapa = "movimentação para a pasta de XMLs com erro";
                                arquivoMovido = confirmado ? XMLSemRaiz.MoverParaErro(entrada, pastaConfirmada, pastaErro, arquivo.Name) : null;
                            }

                            if (confirmado)
                            {
                                recuperacao = "XML sem raiz movido para a pasta de erros. Retorno ao ERP suprimido.\r\nArquivoMovidoPara|" + arquivoMovido;
                            }
                            else
                            {
                                observacaoAtual[arquivo.FullName] = estado;
                                recuperacao = "XML sem raiz. Retorno adiado até a próxima varredura para confirmar que o arquivo permanece inválido.";
                            }

                            return true;
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is XmlException ||
                ex is System.ComponentModel.Win32Exception || ex is ArgumentException || ex is NotSupportedException)
            {
                recuperacao = "Movimentação segura não confirmada.\r\nEtapaRecuperacao|" + etapa + "\r\nExcecaoRecuperacao|" + ex;
                return false;
            }
        }

        private static IEnumerable<string> ObterPastasMonitoradas(Empresa[] cadastros)
        {
            return new[] { Propriedade.PastaGeral }
                .Concat(cadastros.SelectMany(configurada => configurada.ObterPastasMonitoradas(incluirContingenciaAusente: true)))
                .Where(pasta => !string.IsNullOrWhiteSpace(pasta));
        }

        private static string ObterConflitoEmProcessamento(Empresa[] cadastros, Empresa empresa, XMLSemRaiz.Arquivo origem, XMLSemRaiz.Arquivo destino)
        {
            foreach (var configurada in cadastros)
            {
                if (ReferenceEquals(empresa, configurada) || string.IsNullOrWhiteSpace(configurada.PastaXmlEnviado))
                {
                    continue;
                }

                var pasta = Path.Combine(configurada.PastaXmlEnviado, PastaEnviados.EmProcessamento.ToString());
                using (var diretorio = XMLSemRaiz.AbrirDiretorio(pasta, aceitarAusente: true))
                {
                    if (diretorio == null)
                    {
                        continue;
                    }

                    var emProcessamento = XMLSemRaiz.IdentificarDiretorio(diretorio);
                    if (origem.MesmaIdentidade(emProcessamento))
                    {
                        return "O diretório físico de EmProcessamento também é utilizado por outra empresa.";
                    }

                    if (destino.MesmaIdentidade(emProcessamento))
                    {
                        return "A pasta de XMLs com erro aponta para o diretório físico de EmProcessamento de outra empresa.";
                    }
                }
            }

            return null;
        }

        private static Processar.RegraLimpeza ObterRegraDeLimpezaQueAbrangeDestino(Empresa[] cadastros, Empresa empresa,
            XMLSemRaiz.Arquivo destino, string pastaConfigurada, string pastaConfirmada, string nomeArquivo)
        {
            var regras = Processar.ObterRegrasLimpezaGerais().Concat(cadastros.SelectMany(configurada =>
                Processar.ObterRegrasLimpezaEmpresa(configurada)
                    .Where(regra => !ReferenceEquals(empresa, configurada) || !regra.PastaDeErros)));
            List<XMLSemRaiz.Arquivo> ancestrais = null;
            foreach (var regra in regras)
            {
                if (regra.IncluirNomeNaRaiz != null && !regra.IncluirNomeNaRaiz(nomeArquivo))
                {
                    continue;
                }

                using (var diretorio = XMLSemRaiz.AbrirDiretorio(regra.Caminho, aceitarAusente: true))
                {
                    if (diretorio == null)
                    {
                        continue;
                    }

                    var raiz = XMLSemRaiz.IdentificarDiretorio(diretorio);
                    if (destino.MesmaIdentidade(raiz))
                    {
                        return regra;
                    }
                    if (regra.IncluirNomeNaRaiz != null)
                    {
                        continue;
                    }

                    // O caminho configurado também pode passar por um alias dentro da árvore da limpeza.
                    if (ancestrais == null)
                    {
                        ancestrais = IdentificarAncestrais(Path.GetFullPath(pastaConfigurada))
                            .Concat(IdentificarAncestrais(pastaConfirmada)).ToList();
                    }

                    if (ancestrais.Any(raiz.MesmaIdentidade))
                    {
                        return regra;
                    }
                }
            }

            return null;
        }

        private static IEnumerable<XMLSemRaiz.Arquivo> IdentificarAncestrais(string pasta)
        {
            for (var anterior = Path.GetDirectoryName(pasta); !string.IsNullOrEmpty(anterior); anterior = Path.GetDirectoryName(anterior))
            {
                using (var diretorio = XMLSemRaiz.AbrirDiretorio(anterior))
                {
                    yield return XMLSemRaiz.IdentificarDiretorio(diretorio);
                }
            }
        }

        private static void RegistrarFalhaArquivo(int emp, FileInfo arquivo, string nomeRetorno, Exception excecao, string recuperacao)
        {
            try
            {
                string metadados;
                try
                {
                    metadados = "TamanhoBytes|" + arquivo.Length +
                        "\r\nUltimaModificacaoUTC|" + arquivo.LastWriteTimeUtc.ToString("O");
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    metadados = "MetadadosArquivo|Indisponíveis: " + ex.Message;
                }

                var empresa = Empresas.Configuracoes[emp];
                Functions.WriteLog("Falha na recuperação de documento em EmProcessamento.\r\nArquivoEntrada|" + arquivo.FullName +
                    "\r\nNomeRetornoPrevisto|" + nomeRetorno +
                    "\r\n" + metadados +
                    "\r\nExcecaoCompleta|" + excecao +
                    "\r\nRecuperacao|" + recuperacao,
                    false, true, empresa.CNPJ + "_" + empresa.Servico, limiteGravacaoMs: 250);
            }
            catch
            {
                // Uma falha ao gravar o diagnóstico não deve interromper a análise dos próximos arquivos.
            }
        }
    }
}
