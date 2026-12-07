using NFe.Components;
using NFe.Components.Exceptions;
using NFe.Components.Info;
using NFe.ConvertTxt;
using NFe.Exceptions;
using NFe.Service.AACBS;
using NFe.Service.CCG;
using NFe.Service.CIOT;
using NFe.Service.DARE;
using NFe.Service.DCe;
using NFe.Service.EFDReinf;
using NFe.Service.GNRE;
using NFe.Service.NF3e;
using NFe.Service.NFCom;
using NFe.Service.NFGas;
using NFe.Service.NFeABI;
using NFe.Service.BPe;
using NFe.Settings;
using NFe.Validate;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using Unimake.Business.DFe.Servicos;

namespace NFe.Service
{
    public class Processar
    {
        #region ProcessaArquivo()

        public void ProcessaArquivo(int emp, string arquivo) =>
            ProcessaArquivoClassificado(emp, arquivo, null);

        public void ProcessaArquivo(int emp, string arquivo, bool ehAACBS) =>
            ProcessaArquivoClassificado(emp, arquivo, ehAACBS);

        private void ProcessaArquivoClassificado(int emp, string arquivo, bool? ehAACBS)
        {
            try
            {
                if (!ehAACBS.HasValue)
                {
                    if (!TentarClassificarAACBS(emp, arquivo, out var classificado))
                    {
                        return;
                    }
                    ehAACBS = classificado;
                }

                if (ehAACBS.Value)
                {
                    ProcessarAACBS(emp, arquivo);
                    return;
                }

                var servico = Servicos.Nulo;
                try
                {
                    if (emp == -1)
                    {
                        ValidarExtensao(arquivo);
                    }

                    // Só vou validar a extensão em homologação, pois depois que o desenvolvedor fez toda a integração, acredito que ele não vá mais gerar extensões erradas, com isso evito ficar validando todas as vezes arquivos corretos. Wandrey 17/09/2016
                    else if (Empresas.Configuracoes[emp].AmbienteCodigo == (int)TipoAmbiente.Homologacao)
                    {
                        ValidarExtensao(arquivo);
                    }

                    try
                    {
                        servico = DefinirTipoServico(emp, arquivo);

                        if (servico == Servicos.Nulo)
                        {
                            throw new Exception("Não pode identificar o tipo de serviço baseado no arquivo " + arquivo);
                        }

                        var deveCarregarPin = DeveCarregarPin(emp, arquivo, servico);

                        if (deveCarregarPin)
                        {
                            var resultadoPin = PreparadorCertificadoA3.Preparar(
                                Empresas.Configuracoes[emp],
                                Environment.UserInteractive);
                            if (!resultadoPin.Sucesso)
                            {
                                Auxiliar.WriteLog("Falha ao preparar certificado da empresa " +
                                    Empresas.Configuracoes[emp].CNPJ + ", certificado " +
                                    ThumbprintSeguro(Empresas.Configuracoes[emp]) + ", operação " + servico + ". " +
                                    resultadoPin.Mensagem +
                                    (resultadoPin.PodeContinuarSemAutomacao ? " O processamento continuará com a autenticação normal do middleware." : string.Empty), true);

                                if (DeveInterromperProcessamentoPorFalhaPin(resultadoPin))
                                {
                                    var erroPin = new Exception(resultadoPin.Mensagem, resultadoPin.Excecao);
                                    GravaErroERP(arquivo, servico, erroPin, ErroPadrao.ErroNaoDetectado);
                                    return;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Não pode identificar o tipo de serviço baseado no arquivo " + arquivo + " - Motivo: " + ex.GetAllMessages());
                    }

                    switch (servico)
                    {
                        #region NFS-e

                        case Servicos.NFSeCancelar:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskNFSeCancelar());
                            break;

                        case Servicos.NFSeConsultar:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskNFSeConsultar());
                            break;

                        case Servicos.NFSeConsultarLoteRps:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskNFSeConsultarLoteRps());
                            break;

                        case Servicos.NFSeConsultarPorRps:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskNFSeConsultarPorRps());
                            break;

                        case Servicos.NFSeConsultarSituacaoLoteRps:
                        case Servicos.NFSeConsultarSituacaoCancelamento:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskNFSeConsultaSituacaoLoteRps());
                            break;

                        case Servicos.NFSeConsultarURL:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskNFSeConsultarURL());
                            break;

                        case Servicos.NFSeRecepcionarLoteRps:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskNFSeRecepcionarLoteRps(arquivo));
                            break;

                        case Servicos.NFSeInutilizarNFSe:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskInutilizarNfse());
                            break;

                        case Servicos.NFSeConsultarNFSePDF:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskConsultarNfsePDF());
                            break;

                        case Servicos.NFSeObterNotaFiscal:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskObterNotaFiscal());
                            break;

                        case Servicos.NFSeConsultaSequenciaLoteNotaRPS:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskConsultaSequenciaLoteNotaRPS(arquivo));
                            break;

                        case Servicos.NFSeConsultarRpsDisponivel:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskConsultarRpsDisponivel(arquivo));
                            break;

                        case Servicos.NFSeSubstituirNfse:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskSubstituirNfse(arquivo));
                            break;

                        case Servicos.NFSeConsultarNFSeRecebidas:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskConsultarNfseRecebidas(arquivo));
                            break;

                        case Servicos.NFSeConsultarNFSeEmitidas:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskConsultarNfseEmitidas(arquivo));
                            break;

                        case Servicos.NFSeConsultarNFSeTomados:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskConsultarNfseTomados(arquivo));
                            break;

                        case Servicos.NFSeConsultarConvenioMunicipal:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskNFSeConsultarConvenioMunicipal());
                            break;

                        case Servicos.NFSeConsultarAliquotasMunicipais:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskNFSeConsultarAliquotaMunicipal());
                            break;

                        case Servicos.NFSeConsultarHistoricoAliquotasMunicipais:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskNFSeConsultarHistoricoAliquotaMunicipal());
                            break;

                        case Servicos.NFSeConsultarRegimesEspeciaisMunicipais:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskConsultarRegimesEspeciais());
                            break;

                        case Servicos.NFSeConsultarRetencoesMunicipais:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskConsultarRetencoesMunicipais());
                            break;

                        case Servicos.NFSeConsultarBeneficioMunicipal:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskNFSeConsultarBeneficiosMunicipais());
                            break;

                        case Servicos.NFSeRecepcionarEventosDiversos:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskRecepcionarEventos());
                            break;

                        case Servicos.NFSeConsultarEventosDiversos:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskConsultarEventosDiversosNfse());
                            break;

                        case Servicos.NFSeConsultarDistribuicaoNFSeNSU:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskConsultarDistribuicaoNSUNFSe());
                            break;

                        case Servicos.NFSeConsultarEventosNFSeChaveAcesso:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskConsultaEventosNFSeChaveAcesso());
                            break;
                        case Servicos.NFSeConsultarDadosCadastraisNFSe:
                            DirecionarArquivo(emp, true, true, arquivo, new NFSe.TaskConsultarDadosCadastrais());
                            break;

                        #endregion NFS-e

                        #region NFe

                        case Servicos.NFeAssinarValidarEnvioEmLote:
                            CertVencido(emp);
                            AssinarValidarNFe(arquivo);
                            break;

                        case Servicos.ConsultaCadastroContribuinte:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskCadastroContribuinte(arquivo));
                            break;

                        case Servicos.EventoRecepcao:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskNFeEventos(arquivo));
                            break;

                        case Servicos.NFeConsultaStatusServico:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskNFeConsultaStatus(arquivo));
                            break;

                        case Servicos.NFeConverterTXTparaXML:
                            ConverterTXTparaXML(arquivo);
                            break;

                        case Servicos.NFeEnviarLote:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskNFeRecepcao(arquivo));
                            break;

                        case Servicos.NFeGerarChave:
                            GerarChaveNFe(arquivo);
                            break;

                        case Servicos.NFeInutilizarNumeros:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskNFeInutilizacao(arquivo));
                            break;

                        case Servicos.NFePedidoSituacaoLote:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskNFeRetRecepcao(arquivo));
                            break;

                        case Servicos.NFeMontarLoteUma:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskNFeMontarLoteUmaNFe(arquivo));
                            break;

                        case Servicos.NFeMontarLoteVarias:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskNFeMontarLoteVarias());
                            break;

                        case Servicos.NFePedidoConsultaSituacao:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskNFeConsultaSituacao(arquivo));
                            break;

                        case Servicos.NFCeDownloadXML:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskDownloadNFCe(arquivo));
                            break;

                        case Servicos.NFCeConsultaChaves:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskConsultaChavesNFCe(arquivo));
                            break;

                        #endregion NFe

                        #region MDFe

                        case Servicos.MDFeConsultaNaoEncerrado:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskMDFeConsNaoEncerrado(arquivo));
                            break;

                        case Servicos.MDFeConsultaStatusServico:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskMDFeConsultaStatus(arquivo));
                            break;

                        case Servicos.MDFeEnviarSinc:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskMDFeRecepcaoSinc(arquivo));
                            break;

                        case Servicos.MDFePedidoConsultaSituacao:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskMDFeConsultaSituacao(arquivo));
                            break;

                        case Servicos.MDFeRecepcaoEvento:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskMDFeEventos(arquivo));
                            break;

                        #endregion MDFe

                        #region CTe

                        case Servicos.CTeConsultaStatusServico:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskCTeConsultaStatus(arquivo));
                            break;

                        case Servicos.CTeEnviarSinc:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskCTeRecepcaoSinc(arquivo));
                            break;

                        case Servicos.CTeEnviarSimp:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskCTeRecepcaoSimp(arquivo));
                            break;

                        case Servicos.CTePedidoConsultaSituacao:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskCTeConsultaSituacao(arquivo));
                            break;

                        case Servicos.CTeRecepcaoEvento:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskCTeEventos(arquivo));
                            break;

                        case Servicos.CteRecepcaoOS:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskCTeRecepcaoOS(arquivo));
                            break;

                        #endregion CTe

                        #region DFe

                        case Servicos.DFeEnviar:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskDFeRecepcao(arquivo));
                            break;

                        case Servicos.CTeDistribuicaoDFe:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskDFeRecepcaoCTe(arquivo));
                            break;

                        #endregion DFe

                        #region EFDReinf

                        case Servicos.RecepcaoLoteReinf:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskRecepcaoLoteReinf(arquivo));
                            break;

                        case Servicos.ConsultasReinf:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskConsultasReinf(arquivo));
                            break;

                        case Servicos.ConsultaLoteAssincReinf:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskConsultaLoteAssincronoReinf(arquivo));
                            break;

                        #endregion EFDReinf

                        #region eSocial

                        case Servicos.RecepcaoLoteeSocial:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskRecepcaoLoteeSocial(arquivo));
                            break;

                        case Servicos.ConsultarLoteeSocial:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskConsultarLoteeSocial(arquivo));
                            break;

                        case Servicos.ConsultarIdentificadoresEventoseSocial:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskConsultarIdentificadoresEventoseSocial(arquivo));
                            break;

                        case Servicos.DownloadEventoseSocial:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskDownloadEventoseSocial(arquivo));
                            break;

                        #endregion eSocial

                        #region GNRE
                        case Servicos.ConsultaResultadoLoteGNRE:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskConsultaResultadoLoteGNRE(arquivo));
                            break;

                        case Servicos.LoteRecepcaoGNRE:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskLoteRecepcaoGNRE(arquivo));
                            break;

                        case Servicos.ConsultaConfigUfGNRE:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskConsultaConfigUfGNRE(arquivo));
                            break;
                        #endregion

                        #region CCG
                        case Servicos.CCGConsGTIN:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskCcgConsGTIN(arquivo));
                            break;

                        #endregion

                        #region PIX

                        case Servicos.PIXCobrancaCreateRequest:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskPIXCobrancaCreateRequest(arquivo));
                            break;

                        case Servicos.PIXGetRequest:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskPIXGetRequest(arquivo));
                            break;

                        case Servicos.PIXConsultaRequest:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskPIXConsultaRequest(arquivo));
                            break;

                        #endregion

                        #region eBoleto

                        case Servicos.BoletoRegistrar:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskBoletoRegistrar(arquivo));
                            break;

                        case Servicos.BoletoCancelar:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskBoletoCancelar(arquivo));
                            break;

                        case Servicos.BoletoConsultar:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskBoletoConsultar(arquivo));
                            break;

                        case Servicos.BoletoAlterarVencto:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskBoletoAlterarVencto(arquivo));
                            break;

                        case Servicos.BoletoEnviarInstrucao:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskBoletoEnviarInstrucao(arquivo));
                            break;

                        case Servicos.BoletoInformarPagto:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskBoletoInformarPagto(arquivo));
                            break;

                        #endregion 

                        #region uMessenger

                        case Servicos.UMessenger:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskUMessenger(arquivo));
                            break;

                        #endregion uMessenger

                        #region DARE

                        case Servicos.RecepcaoDARE:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskRecepcaoDARE(arquivo));
                            break;

                        case Servicos.ConsultaReceitasDARE:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskConsultasReceitasDARE(arquivo));
                            break;

                        #endregion DARE

                        #region NF3e

                        case Servicos.NF3eStatusServico:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskConsultaStatusNF3e(arquivo));
                            break;

                        case Servicos.NF3eAutorizacaoSinc:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskNF3eRecepcaoSinc(arquivo));
                            break;

                        case Servicos.NF3eConsultaProtocolo:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskConsultaSituacaoNF3e(arquivo));
                            break;

                        case Servicos.NF3eRecepcaoEvento:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskNF3eEventos(arquivo));
                            break;

                        #endregion NF3e

                        #region NFCom

                        case Servicos.NFComStatusServico:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskConsultaStatusNFCom(arquivo));
                            break;

                        case Servicos.NFComConsultaProtocolo:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskConsultaSituacaoNFCom(arquivo));
                            break;

                        case Servicos.NFComAutorizacaoSinc:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskNFComRecepcaoSinc(arquivo));
                            break;

                        case Servicos.NFComRecepcaoEvento:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskNFComEventos(arquivo));
                            break;

                        #endregion NFCom

                        #region NFGas

                        case Servicos.NFGasStatusServico:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskConsultaStatusNFGas(arquivo));
                            break;

                        case Servicos.NFGasConsultaProtocolo:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskConsultaSituacaoNFGas(arquivo));
                            break;

                        case Servicos.NFGasAutorizacaoSinc:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskNFGasRecepcaoSinc(arquivo));
                            break;

                        case Servicos.NFGasRecepcaoEvento:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskNFGasEventos(arquivo));
                            break;

                        #endregion NFGas

                        #region NFeABI

                        case Servicos.NFeABIStatusServico:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskConsultaStatusNFeABI(arquivo));
                            break;

                        case Servicos.NFeABIConsultaProtocolo:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskConsultaSituacaoNFeABI(arquivo));
                            break;

                        case Servicos.NFeABIAutorizacaoSinc:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskNFeABIRecepcaoSinc(arquivo));
                            break;

                        case Servicos.NFeABIRecepcaoEvento:
                            DirecionarArquivo(emp, true, true, arquivo, new TaskNFeABIEventos(arquivo));
                            break;

                        #endregion NFeABI

                        #region BPe

                        case Servicos.BPeStatusServico:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskConsultaStatusBPe(arquivo));
                            break;

                        case Servicos.BPeConsultaProtocolo:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskConsultaSituacaoBPe(arquivo));
                            break;

                        case Servicos.BPeAutorizacao:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskBPeRecepcao(arquivo));
                            break;

                        case Servicos.BPeTAAutorizacao:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskBPeTARecepcao(arquivo));
                            break;

                        case Servicos.BPeTMAutorizacao:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskBPeTMRecepcao(arquivo));
                            break;

                        case Servicos.BPeRecepcaoEvento:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskBPeEventos(arquivo));
                            break;

                        #endregion BPe
                        #region CIOT

                        case Servicos.CIOTCancelamentoOperacaoTransporte:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskCIOTCancelamentoOperacaoTransporte(arquivo));
                            break;

                        case Servicos.CIOTConsultarCIOTGerado:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskCIOTConsultarCIOTGerado(arquivo));
                            break;

                        case Servicos.CIOTConsultarExcecao:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskCIOTConsultarExcecao(arquivo));
                            break;

                        case Servicos.CIOTConsultarFrotaTransportador:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskCIOTConsultarFrotaTransportador(arquivo));
                            break;

                        case Servicos.CIOTConsultarSituacaoTransportador:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskCIOTConsultarSituacaoTransportador(arquivo));
                            break;

                        case Servicos.CIOTDeclaracaoOperacaoTransporte:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskCIOTDeclaracaoOperacaoTransporte(arquivo));
                            break;

                        case Servicos.CIOTEncerramentoOperacaoTransporte:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskCIOTEncerramentoOperacaoTransporte(arquivo));
                            break;

                        case Servicos.CIOTGerarIdOperacaoTransporte:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskCIOTGerarIdOperacaoTransporte(arquivo));
                            break;

                        case Servicos.CIOTRetificacaoOperacaoTransporte:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskCIOTRetificacaoOperacaoTransporte(arquivo));
                            break;

                        case Servicos.CIOTGravarMotorista:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskCIOTGravarMotorista(arquivo));
                            break;

                        case Servicos.CIOTGravarProprietario:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskCIOTGravarProprietario(arquivo));
                            break;

                        case Servicos.CIOTGravarVeiculo:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskCIOTGravarVeiculo(arquivo));
                            break;

                        case Servicos.CIOTObterOperacaoTransportePdf:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskCIOTObterOperacaoTransportePdf(arquivo));
                            break;

                        #endregion CIOT

                        #region DCe

                        case Servicos.DCeAutorizacaoSinc:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskDCeRecepcaoSinc(arquivo));
                            break;

                        case Servicos.DCeConsultaProtocolo:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskConsultaSituacaoDCe(arquivo));
                            break;

                        case Servicos.DCeStatusServico:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskConsultaStatusDCe(arquivo));
                            break;

                        case Servicos.DCeRecepcaoEvento:
                            DirecionarArquivo(emp, false, true, arquivo, new TaskDCeEventos(arquivo));
                            break;
                        #endregion DCe
                    }

                    #region Serviços em comum

                    switch (servico)
                    {
                        case Servicos.EnviarFTP:
                            EnviarFTP(arquivo, emp);
                            break;

                        case Servicos.AssinarValidar:
                            if (Empresas.Configuracoes[emp].AmbienteCodigo != 2)
                            {
                                CertVencido(emp);
                            }
                            AssinarValidar(arquivo);
                            break;

                        case Servicos.UniNFeAlterarConfiguracoes:
                            ReconfigurarUniNFe(arquivo);
                            break;

                        case Servicos.UniNFeConsultaGeral:
                            ConsultarGeral(arquivo);
                            break;

                        case Servicos.UniNFeUpdate:
                            new UniNFeUpdate(DefinirProxy()).Instalar();
                            break;

                        case Servicos.UniNFeConsultaInformacoes:
                            ConsultaInformacoesUniNFe(arquivo);
                            break;

                        case Servicos.DANFEImpressao:
                            DirecionarArquivo(emp, false, false, arquivo, new TaskDanfe());
                            break;

                        case Servicos.DANFEImpressao_Contingencia:
                            DirecionarArquivo(emp, false, false, arquivo, new TaskDanfeContingencia());
                            break;

                        case Servicos.DANFERelatorio:
                            DirecionarArquivo(emp, false, false, arquivo, new TaskDanfeReport());
                            break;
                    }

                    #endregion Serviços em comum
                }
                catch (ExceptionSemInternet ex)
                {
                    GravaErroERP(arquivo, servico, ex, ex.ErrorCode);
                }
                catch (CertificadoDigitalException ex)
                {
                    GravaErroERP(arquivo, servico, ex, ex.ErrorCode);
                }
                catch (Exception ex)
                {
                    switch (servico)
                    {
                        case Servicos.NFeConsultaStatusServico:
                        case Servicos.NFeABIStatusServico:
                        case Servicos.NFeABIConsultaProtocolo:
                        case Servicos.NFeABIRecepcaoEvento:
                        case Servicos.UniNFeUpdate:
                        case Servicos.Nulo:

                            /// 7/2012 <<< danasa
                            ///o erp nao precisa esperar pelo tempo excedido, então retornamos um arquivo .err
                            ///
                            GravaErroERP(arquivo, servico, ex, ErroPadrao.ErroNaoDetectado);
                            break;

                        default:
                            break;
                    }
                }
            }
            catch { }
        }

        /// <summary>Classifica o arquivo antes dos fluxos AACBS e fiscal. Retorna falso se a leitura puder ser retomada.</summary>
        public static bool TentarClassificarAACBS(int emp, string arquivo, out bool ehAACBS)
        {
            if (AACBSArquivos.IdentificarSufixoExplicito(arquivo))
            {
                ehAACBS = true;
                return true;
            }

            if (!AACBSArquivos.TentarIdentificarXml(arquivo, out ehAACBS))
            {
                // As entradas diretas preservam o tratamento legado da ausência confirmada.
                return AACBSArquivos.AusenciaConfirmada(arquivo);
            }
            if (ehAACBS || !AACBSArquivos.IdentificarNome(arquivo))
            {
                return true;
            }

            ehAACBS = true;
            if (!string.Equals(Path.GetExtension(arquivo), ".xml", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            var cadastros = Empresas.Configuracoes;
            var empresa = emp >= 0 && emp < cadastros.Count
                ? cadastros[emp]
                : AACBSRetornos.CapturarEmpresa(emp, arquivo);
            if (empresa == null || empresa.AmbienteCodigo == (int)TipoAmbiente.Homologacao)
            {
                return true;
            }

            // Em produção o fluxo legado também aceita operações identificadas pelo XML,
            // inclusive quando o identificador contém o marcador AACBS sem um sufixo explícito.
            var documento = new XmlDocument { XmlResolver = null };
            try
            {
                using (var leitor = XmlReader.Create(arquivo, new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null
                }))
                {
                    documento.Load(leitor);
                }
            }
            catch (XmlException) { return true; }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }

            if (documento.DocumentElement?.NamespaceURI != AACBSArquivos.NamespaceXml)
            {
                ehAACBS = DefinirTipoServicoLegado(-1, arquivo, documento, empresa) == Servicos.Nulo;
            }
            return true;
        }

        private static void ProcessarAACBS(int emp, string arquivo)
        {
            var servico = AACBSArquivos.IdentificarServico(arquivo);
            Empresa empresa = null;
            try
            {
                if (!AACBSRetornos.TentarCapturarEmpresa(emp, arquivo, servico, out empresa))
                {
                    return;
                }
                // Operação transversal. Dispensa as sondas, o certificado e as regras de
                // emissão do documento principal, inclusive quando ele está em contingência.
                var tarefa = CriarTarefaAACBS(arquivo, servico);
                if (tarefa != null)
                {
                    tarefa.Executar(empresa);
                }
                else
                {
                    AACBSRetornos.Rejeitar(empresa, arquivo, servico,
                        new AACBSFalha("Arquivo", "Pedido AACBS não suportado. Use um dos cinco contratos XML de envio."));
                }
            }
            catch (Exception)
            {
                AACBSRetornos.Rejeitar(empresa, arquivo, servico,
                    new AACBSFalha("Arquivo", "Não foi possível encaminhar o pedido AACBS para processamento."));
            }
        }

        private static TaskAACBS CriarTarefaAACBS(string arquivo, Servicos servico)
        {
            switch (servico)
            {
                case Servicos.AACBSConsultarDebitos: return new TaskAACBSConsultarDebitos(arquivo);
                case Servicos.AACBSConsultarCreditos: return new TaskAACBSConsultarCreditos(arquivo);
                case Servicos.AACBSConsultarSituacaoSolicitacao: return new TaskAACBSConsultarSituacaoSolicitacao(arquivo);
                case Servicos.AACBSConsultarLinkDownload: return new TaskAACBSConsultarLinkDownload(arquivo);
                case Servicos.AACBSBaixarArquivoRetorno: return new TaskAACBSBaixarArquivoRetorno(arquivo);
                default: return null;
            }
        }

        /// <summary>Concilia localmente um pedido AACBS já movido para Temp.</summary>
        public static void ReconciliarPedidoAACBS(int emp, string arquivo)
        {
            if (!string.Equals(Path.GetFileName(Path.GetDirectoryName(arquivo)), "Temp", StringComparison.OrdinalIgnoreCase) ||
                !TentarClassificarAACBS(emp, arquivo, out var ehAACBS) || !ehAACBS)
            {
                return;
            }

            var servico = AACBSArquivos.IdentificarServico(arquivo);
            if (!AACBSRetornos.TentarCapturarEmpresa(emp, arquivo, servico, out var empresa))
            {
                return;
            }
            var tarefa = CriarTarefaAACBS(arquivo, servico);
            var extensao = AACBSArquivos.Extensao(servico);
            if (tarefa != null && Path.GetFileName(arquivo).EndsWith(extensao.EnvioXML, StringComparison.OrdinalIgnoreCase))
            {
                tarefa.Reconciliar(empresa);
            }
            else
            {
                AACBSRetornos.Rejeitar(empresa, arquivo, servico,
                    new AACBSFalha("Arquivo", "Pedido AACBS não suportado. Use um dos cinco contratos XML de envio."));
            }
        }

        private void EnviarFTP(string arquivo, int emp)
        {
            var doc = new XmlDocument();
            doc.Load(arquivo);

            if (doc.GetElementsByTagName("PastaDestino").Count > 0)
            {
                var pastaDestino = doc.GetElementsByTagName("PastaDestino")[0].InnerText;

                var listEnviarFTP = doc.GetElementsByTagName("EnviarFTP");
                foreach (var nodeItem in listEnviarFTP)
                {
                    var elementItem = (XmlElement)nodeItem;

                    var listArquivo = elementItem.GetElementsByTagName("NomeArquivo");
                    foreach (var nodeArquivo in listArquivo)
                    {
                        var elementArquivo = (XmlElement)nodeArquivo;
                        Empresas.Configuracoes[emp].SendToFTP(elementArquivo.InnerText, pastaDestino);
                    }
                }
            }
            else
            {
                throw new Exception("Não foi possível localizar a tag <PastaDestino>, por favor, informe esta pasta no XML dos arquivos a serem enviados pelo FTP.");
            }
        }


        private static bool DeveCarregarPin(int emp, string arquivo, Servicos servico)
        {
            if (AACBSArquivos.Extensao(servico) != null || emp < 0 || emp >= Empresas.Configuracoes.Count)
            {
                return false;
            }

            var empresa = Empresas.Configuracoes[emp];
            if (!empresa.UsaCertificado || string.IsNullOrWhiteSpace(empresa.CertificadoPIN) ||
                CaminhosIguais(Path.GetDirectoryName(arquivo), Propriedade.PastaGeralTemporaria))
            {
                return false;
            }

            switch (servico)
            {
                case Servicos.UniNFeAlterarConfiguracoes:
                case Servicos.UniNFeConsultaGeral:
                case Servicos.UniNFeUpdate:
                case Servicos.UniNFeConsultaInformacoes:
                case Servicos.NFeConverterTXTparaXML:
                case Servicos.NFeGerarChave:
                case Servicos.EnviarFTP:
                case Servicos.DANFEImpressao:
                case Servicos.DANFEImpressao_Contingencia:
                case Servicos.DANFERelatorio:
                    return false;
                default:
                    return empresa.DeveSerializarOperacaoA3();
            }
        }

        private static bool DeveInterromperProcessamentoPorFalhaPin(ResultadoCarregamentoPinA3 resultado)
        {
            return resultado != null && !resultado.Sucesso && !resultado.PodeContinuarSemAutomacao;
        }

        internal static bool CaminhosIguais(string primeiro, string segundo) =>
            ConfiguracaoApp.CaminhosIguais(primeiro, segundo);

        private static string ThumbprintSeguro(Empresa empresa)
        {
            var thumbprint = empresa.CertificadoDigitalThumbPrint;
            if (string.IsNullOrWhiteSpace(thumbprint))
            {
                return "não informado";
            }

            thumbprint = thumbprint.Replace(" ", string.Empty);
            return thumbprint.Length <= 8 ? thumbprint : thumbprint.Substring(0, 8);
        }

        #endregion ProcessaArquivo()

        #region ValidarExtensao

        private void ValidarExtensao(string arquivo)
        {
            var extOk = false;
            var extensoes = "";
            foreach (Propriedade.TipoEnvio item in Enum.GetValues(typeof(Propriedade.TipoEnvio)))
            {
                var EXT = Propriedade.Extensao(item);

                if (extensoes != "")
                {
                    extensoes += ", ";
                }

                extensoes += EXT.EnvioXML;

                if (arquivo.EndsWith(EXT.EnvioXML, StringComparison.InvariantCultureIgnoreCase))
                {
                    extOk = true;
                    break;
                }
                if (!string.IsNullOrEmpty(EXT.EnvioTXT))
                {
                    extensoes += (EXT.descricao != "" ? " ou " : ", ") + EXT.EnvioTXT;
                    if (arquivo.EndsWith(EXT.EnvioTXT, StringComparison.InvariantCultureIgnoreCase))
                    {
                        extOk = true;
                        break;
                    }
                }
                if (EXT.descricao != "")
                {
                    extensoes += ": \"" + EXT.descricao + "\"\r\n";
                }
            }
            if (!extOk)
            {
                throw new Exception("Não pode identificar o tipo de arquivo baseado no arquivo '" + arquivo + "'\r\nExtensões permitidas: " + extensoes);
            }
        }

        #endregion ValidarExtensao

        #region DefinirTipoServico()

        private Servicos DefinirTipoServico(int empresa, string fullPath)
            => DefinirTipoServicoLegado(empresa, fullPath, null, null);

        private static Servicos DefinirTipoServicoLegado(int empresa, string fullPath,
            XmlDocument documentoLido, Empresa empresaDaOrigem)
        {
            var tipoServico = Servicos.Nulo;

            var arq = fullPath.ToLower().Trim();
            var somentePeloXml = documentoLido != null;

            #region Serviços que funcionam tanto na pasta Geral como na pasta da Empresa

            if (!somentePeloXml && arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.ConsCertificado).EnvioXML) >= 0)
            {
                tipoServico = Servicos.UniNFeConsultaGeral;
            }
            else if (!somentePeloXml && (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.AltCon).EnvioXML) >= 0 ||
                     arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.AltCon).EnvioTXT) >= 0))
            {
                tipoServico = Servicos.UniNFeAlterarConfiguracoes;
            }
            else if (!somentePeloXml && (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.EnvImpressaoDanfe).EnvioXML) >= 0 ||
                     arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.EnvImpressaoDanfe).EnvioTXT) >= 0))
            {
                tipoServico = Servicos.DANFEImpressao;
            }
            else if (!somentePeloXml && (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.EnvDanfeReport).EnvioXML) >= 0 ||
                     arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.EnvDanfeReport).EnvioTXT) >= 0))
            {
                tipoServico = Servicos.DANFERelatorio;
            }
            else if (!somentePeloXml && (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.Update).EnvioXML) >= 0 ||
                     arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.Update).EnvioTXT) >= 0))
            {
                tipoServico = Servicos.UniNFeUpdate;
            }
            else if (!somentePeloXml && (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.ConsInf).EnvioXML) >= 0 ||
                     arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.ConsInf).EnvioTXT) >= 0))
            {
                tipoServico = Servicos.UniNFeConsultaInformacoes;
            }

            #endregion Serviços que funcionam tanto na pasta Geral como na pasta da Empresa

            else
            {
                var cadastro = empresaDaOrigem ?? Empresas.Configuracoes[empresa];
                if (!somentePeloXml && arq.IndexOf(cadastro.PastaContingencia.ToLower()) >= 0)
                {
                    tipoServico = Servicos.DANFEImpressao_Contingencia;
                }
                else if (!somentePeloXml && arq.IndexOf(cadastro.PastaValidar.ToLower()) >= 0)
                {
                    tipoServico = Servicos.AssinarValidar;
                }
                else
                {
                    var infArq = new FileInfo(arq);
                    var pastaArq = ConfiguracaoApp.RemoveEndSlash(infArq.DirectoryName).ToLower().Trim();
                    var pastaLote = ConfiguracaoApp.RemoveEndSlash(cadastro.PastaXmlEmLote).ToLower().Trim();
                    var pastaEnvio = ConfiguracaoApp.RemoveEndSlash(cadastro.PastaXmlEnvio).ToLower().Trim();
                    if (pastaArq.EndsWith("\\temp"))
                    {
                        pastaArq = Path.GetDirectoryName(pastaArq);
                    }

                    #region Arquivos com extensão txt (Somente NFe tem TXT)

                    if (fullPath.ToLower().EndsWith(".txt"))
                    {
                        if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedSit).EnvioTXT) >= 0)
                        {
                            tipoServico = Servicos.NFePedidoConsultaSituacao;
                        }
                        else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedSta).EnvioTXT) >= 0)
                        {
                            tipoServico = Servicos.NFeConsultaStatusServico;
                        }
                        else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.ConsCad).EnvioTXT) >= 0)
                        {
                            tipoServico = Servicos.ConsultaCadastroContribuinte;
                        }
                        else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedInu).EnvioTXT) >= 0)
                        {
                            tipoServico = Servicos.NFeInutilizarNumeros;
                        }
                        else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.NFe).EnvioTXT) >= 0)
                        {
                            tipoServico = Servicos.NFeConverterTXTparaXML;
                        }
                        else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.GerarChaveNFe).EnvioTXT) >= 0)
                        {
                            tipoServico = Servicos.NFeGerarChave;
                        }
                        else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.ConsInf).EnvioTXT) >= 0)
                        {
                            tipoServico = Servicos.UniNFeConsultaInformacoes;
                        }
                        else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.EnvCCe).EnvioTXT) >= 0 ||
                                arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedEve).EnvioTXT) >= 0 ||
                                arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.EnvCancelamento).EnvioTXT) >= 0 ||
                                arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.EnvManifestacao).EnvioTXT) >= 0)
                        {
                            tipoServico = Servicos.EventoRecepcao;
                        }
                        else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.EnvDFe).EnvioTXT) >= 0)
                        {
                            tipoServico = Servicos.DFeEnviar;
                        }
                        else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.EnvDFeCTe).EnvioTXT) >= 0)
                        {
                            tipoServico = Servicos.CTeDistribuicaoDFe;
                        }
                        else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.MontarLote).EnvioTXT) >= 0)
                        {
                            if (arq.IndexOf(Empresas.Configuracoes[empresa].PastaXmlEmLote.ToLower().Trim()) >= 0)
                            {
                                tipoServico = Servicos.NFeMontarLoteVarias;
                            }
                        }
                        else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.CCG_consgtin).EnvioTXT) >= 0)
                        {
                            tipoServico = Servicos.CCGConsGTIN;
                        }

                    }

                    #endregion Arquivos com extensão txt (Somente NFe tem TXT)

                    else

                    #region Arquivos com extensão XML

                    {
                        var nameTag = "";
                        var lastChildName = "";
                        var namespaceRaiz = "";
                        try
                        {
                            var doc = documentoLido;
                            if (doc == null)
                            {
                                doc = new XmlDocument();
                                doc.Load(fullPath);
                            }

                            namespaceRaiz = doc.DocumentElement.NamespaceURI;
                            nameTag = namespaceRaiz == NFeStrConstants.NAME_SPACE_NFEABI && doc.DocumentElement.LocalName == "evento"
                                ? doc.DocumentElement.LocalName : doc.DocumentElement.Name;
                            lastChildName = doc.DocumentElement.LastChild?.Name;
                        }
                        catch
                        {
                            throw;
                        }


                        switch (nameTag)
                        {
                            #region DFe

                            case "distDFeInt":
                                tipoServico = Servicos.DFeEnviar;

                                if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.EnvDFeCTe).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.CTeDistribuicaoDFe;
                                }
                                break;

                            #endregion DFe

                            #region MDFe

                            case "consMDFeNaoEnc":
                                tipoServico = Servicos.MDFeConsultaNaoEncerrado;
                                break;

                            case "consStatServMDFe":
                                tipoServico = Servicos.MDFeConsultaStatusServico;
                                break;

                            case "MDFe":
                                tipoServico = Servicos.MDFeEnviarSinc;
                                break;

                            case "consSitMDFe":
                                tipoServico = Servicos.MDFePedidoConsultaSituacao;
                                break;

                            case "eventoMDFe":
                                tipoServico = Servicos.MDFeRecepcaoEvento;
                                break;

                            #endregion MDFe

                            #region CTe

                            case "consStatServCte":
                            case "consStatServCTe":
                                tipoServico = Servicos.CTeConsultaStatusServico;
                                break;

                            case "CTe":
                                tipoServico = Servicos.CTeEnviarSinc;
                                break;

                            case "CTeSimp":
                                tipoServico = Servicos.CTeEnviarSimp;
                                break;

                            case "consSitCTe":
                                tipoServico = Servicos.CTePedidoConsultaSituacao;
                                break;

                            case "eventoCTe":
                                tipoServico = Servicos.CTeRecepcaoEvento;
                                break;

                            case "CTeOS":
                                tipoServico = Servicos.CteRecepcaoOS;
                                break;

                            #endregion CTe

                            #region NFe

                            case "consStatServ":
                                tipoServico = Servicos.NFeConsultaStatusServico;
                                break;

                            case "NFe":
                                if (pastaArq == pastaLote)
                                {
                                    tipoServico = Servicos.NFeAssinarValidarEnvioEmLote;
                                }
                                else if (pastaArq == pastaEnvio)
                                {
                                    tipoServico = Servicos.NFeMontarLoteUma;
                                }

                                break;

                            case "enviNFe":
                                tipoServico = Servicos.NFeEnviarLote;
                                break;

                            case "consReciNFe":
                                tipoServico = Servicos.NFePedidoSituacaoLote;
                                break;

                            case "consSitNFe":
                                tipoServico = Servicos.NFePedidoConsultaSituacao;
                                break;

                            case "inutNFe":
                                tipoServico = Servicos.NFeInutilizarNumeros;
                                break;

                            case "envEvento":
                                tipoServico = Servicos.EventoRecepcao;
                                break;

                            case "ConsCad":
                                tipoServico = Servicos.ConsultaCadastroContribuinte;
                                break;

                            case "MontarLoteNFe":
                                if (arq.IndexOf(cadastro.PastaXmlEmLote.ToLower().Trim()) >= 0)
                                {
                                    tipoServico = Servicos.NFeMontarLoteVarias;
                                }
                                break;

                            case "gerarChave":
                                tipoServico = Servicos.NFeGerarChave;
                                break;

                            #endregion NFe

                            #region EFDReinf

                            case "Reinf":
                                switch (lastChildName)
                                {
                                    case "ConsultaInformacoesConsolidadas":
                                    case "ConsultaReciboEvento":
                                        tipoServico = Servicos.ConsultasReinf;
                                        break;

                                    case "ConsultaResultadoFechamento2099":
                                        tipoServico = Servicos.ConsultaFechamento2099Reinf;
                                        break;

                                    case "loteEventos":
                                    case "envioLoteEventos":
                                        tipoServico = Servicos.RecepcaoLoteReinf;
                                        break;

                                    case "ConsultaLoteAssincrono":
                                        tipoServico = Servicos.ConsultaLoteAssincReinf;
                                        break;

                                    default:
                                        if (somentePeloXml)
                                        {
                                            break;
                                        }
                                        throw new Exception("Para envio dos eventos do EFDReinf gere o arquivo de lote, o que tem o prefixo final igual a -reinf-loteevt.xml\r\n" +
                                            "Para envio da consulta do lote de eventos, gere o arquivo com o prefixo final igual a -reinf-consloteevt.xml\r\n\r\n" +
                                            "Os modelos de arquivos do EFDReinf estão disponíveis no link www.unimake.com.br/uninfe/modelosxml/efdreinf");
                                }
                                break;

                            #endregion EFDReinf

                            #region eSocial

                            case "eSocial":
                                switch (lastChildName)
                                {
                                    case "consultaLoteEventos":
                                        tipoServico = Servicos.ConsultarLoteeSocial;
                                        break;

                                    case "envioLoteEventos":
                                        tipoServico = Servicos.RecepcaoLoteeSocial;
                                        break;

                                    case "consultaIdentificadoresEvts":
                                        tipoServico = Servicos.ConsultarIdentificadoresEventoseSocial;
                                        break;

                                    case "download":
                                        tipoServico = Servicos.DownloadEventoseSocial;
                                        break;

                                    default:
                                        if (somentePeloXml)
                                        {
                                            break;
                                        }
                                        throw new Exception("Para envio dos eventos do eSocial gere o arquivo de lote, o que contém como prefixo final do nome do arquivo igual -esocial-loteevt.xml e como tags inicias as seguintes:\r\n\r\n" +
                                            "<eSocial xmlns=\"http://www.esocial.gov.br/schema/lote/eventos/envio/v1_1_1\">\r\n" +
                                            "<envioLoteEventos grupo=\"1\">\r\n\r\n" +
                                            "Para envio da consulta do lote de eventos, gere o arquivo com o prefixo final igual a -esocial-consloteevt.xml\r\n\r\n" +
                                            "Os modelos de arquivos do eSocial estão disponíveis no link https://www.unimake.com.br/uninfe/modelos.php?p=esocial");
                                }
                                break;

                            #endregion eSocial

                            #region GNRE

                            case "TConsLote_GNRE":
                                tipoServico = Servicos.ConsultaResultadoLoteGNRE;
                                break;

                            case "TLote_GNRE":
                                tipoServico = Servicos.LoteRecepcaoGNRE;
                                break;

                            case "TConsultaConfigUf":
                                tipoServico = Servicos.ConsultaConfigUfGNRE;
                                break;

                            #endregion

                            #region CCG

                            case "consGTIN":
                                tipoServico = Servicos.CCGConsGTIN;
                                break;

                            #endregion

                            #region PIX

                            case "PIXCobrancaCreateRequest":
                                tipoServico = Servicos.PIXCobrancaCreateRequest;
                                break;

                            case "PIXGetRequest":
                                tipoServico = Servicos.PIXGetRequest;
                                break;

                            case "PIXConsultaRequest":
                                tipoServico = Servicos.PIXConsultaRequest;
                                break;

                            #endregion

                            #region eBoleto

                            case "BoletoRegistrar":
                                tipoServico = Servicos.BoletoRegistrar;
                                break;

                            case "BoletoCancelar":
                                tipoServico = Servicos.BoletoCancelar;
                                break;

                            case "BoletoConsultar":
                                tipoServico = Servicos.BoletoConsultar;
                                break;

                            case "BoletoAlterarVencto":
                                tipoServico = Servicos.BoletoAlterarVencto;
                                break;

                            case "BoletoEnviarInstrucao":
                                tipoServico = Servicos.BoletoEnviarInstrucao;
                                break;

                            case "BoletoInformarPagto":
                                tipoServico = Servicos.BoletoInformarPagto;
                                break;

                            #endregion

                            #region uMessenger

                            case "uMessenger":
                                tipoServico = Servicos.UMessenger;
                                break;

                            #endregion

                            #region DARE

                            case "Receitas":
                                tipoServico = Servicos.ConsultaReceitasDARE;
                                break;

                            case "Dare":
                            case "DareLote":
                                tipoServico = Servicos.RecepcaoDARE;
                                break;

                            #endregion DARE

                            #region NF3e

                            case "consStatServNF3e":
                                tipoServico = Servicos.NF3eStatusServico;
                                break;

                            case "consSitNF3e":
                                tipoServico = Servicos.NF3eConsultaProtocolo;
                                break;

                            case "NF3e":
                                tipoServico = Servicos.NF3eAutorizacaoSinc;
                                break;

                            case "eventoNF3e":
                                tipoServico = Servicos.NF3eRecepcaoEvento;
                                break;

                            #endregion NF3e

                            #region NFCom

                            case "consStatServNFCom":
                                tipoServico = Servicos.NFComStatusServico;
                                break;

                            case "consSitNFCom":
                                tipoServico = Servicos.NFComConsultaProtocolo;
                                break;

                            case "NFCom":
                                tipoServico = Servicos.NFComAutorizacaoSinc;
                                break;

                            case "eventoNFCom":
                                tipoServico = Servicos.NFComRecepcaoEvento;
                                break;

                            #endregion NFCom

                            #region NFGas

                            case "consStatServNFGas":
                                tipoServico = Servicos.NFGasStatusServico;
                                break;

                            case "consSitNFGas":
                                tipoServico = Servicos.NFGasConsultaProtocolo;
                                break;

                            case "NFGas":
                                tipoServico = Servicos.NFGasAutorizacaoSinc;
                                break;

                            case "eventoNFGas":
                                tipoServico = Servicos.NFGasRecepcaoEvento;
                                break;

                            #endregion NFGas

                            #region NFeABI

                            case "consStatServNFeABI":
                                if (arq.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.PedSta).EnvioXML))
                                {
                                    tipoServico = Servicos.NFeABIStatusServico;
                                }
                                break;

                            case "consSitNFeABI":
                                if (arq.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.PedSit).EnvioXML))
                                {
                                    tipoServico = Servicos.NFeABIConsultaProtocolo;
                                }
                                break;

                            case "NFeABI":
                                if (arq.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.NFeABI).EnvioXML))
                                {
                                    tipoServico = Servicos.NFeABIAutorizacaoSinc;
                                }
                                break;

                            case "evento" when namespaceRaiz == NFeStrConstants.NAME_SPACE_NFEABI:
                                if (arq.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.PedEve).EnvioXML))
                                {
                                    tipoServico = Servicos.NFeABIRecepcaoEvento;
                                }
                                break;

                            #endregion NFeABI

                            #region BPe

                            case "consStatServBPe":
                                tipoServico = Servicos.BPeStatusServico;
                                break;

                            case "consSitBPe":
                                tipoServico = Servicos.BPeConsultaProtocolo;
                                break;

                            case "BPe":
                                tipoServico = Servicos.BPeAutorizacao;
                                break;

                            case "BPeTA":
                                tipoServico = Servicos.BPeTAAutorizacao;
                                break;

                            case "BPeTM":
                                tipoServico = Servicos.BPeTMAutorizacao;
                                break;

                            case "eventoBPe":
                                tipoServico = Servicos.BPeRecepcaoEvento;
                                break;

                            #endregion BPe
                            #region CIOT

                            case "ConsultarSituacaoTransportador":
                                tipoServico = Servicos.CIOTConsultarSituacaoTransportador;
                                break;

                            case "ConsultarFrotaTransportador":
                                tipoServico = Servicos.CIOTConsultarFrotaTransportador;
                                break;

                            case "DeclaracaoOperacaoTransporte":
                                tipoServico = Servicos.CIOTDeclaracaoOperacaoTransporte;
                                break;

                            case "CancelamentoOperacaoTransporte":
                                tipoServico = Servicos.CIOTCancelamentoOperacaoTransporte;
                                break;

                            case "RetificacaoOperacaoTransporte":
                                tipoServico = Servicos.CIOTRetificacaoOperacaoTransporte;
                                break;

                            case "EncerramentoOperacaoTransporte":
                                tipoServico = Servicos.CIOTEncerramentoOperacaoTransporte;
                                break;

                            case "GerarIdOperacaoTransporte":
                                tipoServico = Servicos.CIOTGerarIdOperacaoTransporte;
                                break;

                            case "ConsultarExcecao":
                                tipoServico = Servicos.CIOTConsultarExcecao;
                                break;

                            case "ConsultarCIOTGerado":
                                tipoServico = Servicos.CIOTConsultarCIOTGerado;
                                break;

                            case "GravarMotorista":
                                tipoServico = Servicos.CIOTGravarMotorista;
                                break;

                            case "GravarProprietario":
                                tipoServico = Servicos.CIOTGravarProprietario;
                                break;

                            case "GravarVeiculo":
                                tipoServico = Servicos.CIOTGravarVeiculo;
                                break;

                            case "ObterOperacaoTransportePdf":
                                tipoServico = Servicos.CIOTObterOperacaoTransportePdf;
                                break;

                            #endregion CIOT

                            #region DCe

                            case "consStatServDCe":
                                tipoServico = Servicos.DCeStatusServico;
                                break;

                            case "consSitDCe":
                                tipoServico = Servicos.DCeConsultaProtocolo;
                                break;

                            case "DCe":
                                tipoServico = Servicos.DCeAutorizacaoSinc;
                                break;

                            case "eventoDCe":
                                tipoServico = Servicos.DCeRecepcaoEvento;
                                break;

                            #endregion DCe

                            #region Geral

                            case "ConsInf":
                                tipoServico = Servicos.UniNFeConsultaInformacoes;
                                break;

                            case "EnviarFTP":
                                tipoServico = Servicos.EnviarFTP;
                                break;

                            case "nfceDownloadXML":
                                tipoServico = Servicos.NFCeDownloadXML;
                                break;

                            case "nfceListagemChaves":
                                tipoServico = Servicos.NFCeConsultaChaves;
                                break;

                            #endregion Geral

                            default:
                                if (somentePeloXml)
                                {
                                    break;
                                }

                                #region NFS-e

                                if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedLoteRps).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarLoteRps;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedCanNFSe).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeCancelar;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedSitLoteRps).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarSituacaoLoteRps;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.EnvLoteRps).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeRecepcionarLoteRps;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedSitNFSe).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultar;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedSitNFSeRps).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarPorRps;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedURLNFSe).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarURL;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedURLNFSeSerie).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarURLSerie;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedNFSePNG).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarNFSePNG;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedInuNFSe).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeInutilizarNFSe;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedNFSePDF).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarNFSePDF;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedNFSeXML).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeObterNotaFiscal;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedSeqLoteNotaRPS).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultaSequenciaLoteNotaRPS;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedConsRpsDisp).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarRpsDisponivel;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedSubstNfse).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeSubstituirNfse;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedSitNFSeRec).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarNFSeRecebidas;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedNFSeEmit).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarNFSeEmitidas;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedSitNFSeTom).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarNFSeTomados;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedStaNFse).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarStatusNota;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedSitCanNFSe).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarSituacaoCancelamento;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedConvenio).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarConvenioMunicipal;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedAliquotas).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarAliquotasMunicipais;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedHistorico).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarHistoricoAliquotasMunicipais;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedRegimes).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarRegimesEspeciaisMunicipais;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedRetencoes).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarRetencoesMunicipais;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedBeneficio).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarBeneficioMunicipal;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedRegEvento).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeRecepcionarEventosDiversos;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedConsEventosNfse).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarEventosDiversos;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedConsNsuNfse).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarDistribuicaoNFSeNSU;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedConsEventosNFSeChaveAcesso).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarEventosNFSeChaveAcesso;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedConsDadosCadastraisNFSe).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.NFSeConsultarDadosCadastraisNFSe;
                                }

                                #endregion NFS-e

                                #region CFS-e

                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.EnvLoteCFSe).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.RecepcionarLoteCfse;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedCanCFSe).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.CancelarCfse;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedLoteCFSe).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.ConsultarLoteCfse;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedSitCFSe).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.ConsultarCfse;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.EnvConfigTermCFSe).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.ConfigurarTerminalCfse;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.EnvInfManutCFSe).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.EnviarInformeManutencaoCfse;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.EnvInfSemMovCFSe).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.InformeTrasmissaoSemMovimentoCfse;
                                }
                                else if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.ConsDadosCadCFSe).EnvioXML) >= 0)
                                {
                                    tipoServico = Servicos.ConsultarDadosCadastroCfse;
                                }

                                #endregion CFS-e

                                break;
                        }
                    }

                    #endregion Arquivos com extensão XML
                }
            }

            return tipoServico;
        }

        #endregion DefinirTipoServico()

        #region AssinarValidarNFe()

        /// <summary>
        /// Assinar e Validar todos os arquivos XML de notas fiscais encontrados na pasta informada por parâmetro
        /// </summary>
        /// <param name="arquivo">Arquivo a ser validado e assinado</param>
        protected void AssinarValidarNFe(string arquivo)
        {
            var nfe = new TaskNFeAssinarValidar
            {
                NomeArquivoXML = arquivo
            };
            nfe.AssinarValidarXMLNFe();
        }

        #endregion AssinarValidarNFe()

        #region AssinarValidar()

        /// <summary>
        /// Executa as tarefas pertinentes ao processo de somente assinar e validar os arquivos
        /// </summary>
        /// <param name="arquivo">Arquivo a ser assinado e validado</param>
        protected void AssinarValidar(string arquivo)
        {
            var emp = Empresas.FindEmpresaByThread();

            try
            {
                if (!arquivo.EndsWith(".txt", StringComparison.InvariantCultureIgnoreCase))
                {
                    var xmlDoc = new XmlDocument();
                    xmlDoc.Load(arquivo);
                    ValidarXMLSchema.Validar(xmlDoc, emp, true, arquivo);
                    return;
                }
                else
                {
                    Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaValidado, Path.GetFileName(Path.ChangeExtension(arquivo, ".xml"))));
                    Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaXmlErro, Path.GetFileName(Path.ChangeExtension(arquivo, ".xml"))));
                    Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaXmlErro, Path.GetFileName(arquivo)));

                    if (arquivo.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.EnvDFe).EnvioTXT, StringComparison.InvariantCultureIgnoreCase))
                    {
                        #region DFe

                        var temp = Functions.ExtrairNomeArq(arquivo, Propriedade.Extensao(Propriedade.TipoEnvio.EnvDFe).EnvioTXT);
                        Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno, temp + Propriedade.ExtRetorno.retEnvDFe_ERR));
                        Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno, temp + Propriedade.Extensao(Propriedade.TipoEnvio.EnvDFe).EnvioXML));
                        DirecionarArquivo(emp, false, false, arquivo, new TaskDFeRecepcao(arquivo));

                        #endregion DFe
                    }

                    if (arquivo.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.EnvDFeCTe).EnvioTXT, StringComparison.InvariantCultureIgnoreCase))
                    {
                        #region DFe

                        var temp = Functions.ExtrairNomeArq(arquivo, Propriedade.Extensao(Propriedade.TipoEnvio.EnvDFeCTe).EnvioTXT);
                        Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno, temp + Propriedade.ExtRetorno.retEnvDFeCTe_ERR));
                        Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno, temp + Propriedade.Extensao(Propriedade.TipoEnvio.EnvDFeCTe).EnvioXML));
                        DirecionarArquivo(emp, false, false, arquivo, new TaskDFeRecepcaoCTe(arquivo));

                        #endregion DFe
                    }

                    if (arquivo.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.ConsCad).EnvioTXT, StringComparison.InvariantCultureIgnoreCase))
                    {
                        #region Consulta ao cadastro de contribuinte

                        Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno, Functions.ExtrairNomeArq(arquivo, Propriedade.Extensao(Propriedade.TipoEnvio.ConsCad).EnvioTXT) + Propriedade.ExtRetorno.ConsCad_ERR));
                        Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno, Functions.ExtrairNomeArq(arquivo, Propriedade.Extensao(Propriedade.TipoEnvio.ConsCad).EnvioTXT) + Propriedade.Extensao(Propriedade.TipoEnvio.ConsCad).RetornoXML));
                        DirecionarArquivo(emp, false, false, arquivo, new TaskCadastroContribuinte(arquivo));

                        #endregion Consulta ao cadastro de contribuinte
                    }

                    if (arquivo.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.NFe).EnvioTXT, StringComparison.InvariantCultureIgnoreCase))
                    {
                        new ConverterTXT(arquivo);
                    }

                    if (arquivo.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.EnvCCe).EnvioTXT, StringComparison.InvariantCultureIgnoreCase) ||
                        arquivo.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.EnvCancelamento).EnvioTXT, StringComparison.InvariantCultureIgnoreCase) ||
                        arquivo.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.EnvManifestacao).EnvioTXT, StringComparison.InvariantCultureIgnoreCase) ||
                        arquivo.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.PedEve).EnvioTXT, StringComparison.InvariantCultureIgnoreCase))
                    {
                        #region Eventos

                        if (arquivo.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.EnvCCe).EnvioTXT, StringComparison.InvariantCultureIgnoreCase))
                        {
                            Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno, Functions.ExtrairNomeArq(arquivo, Propriedade.Extensao(Propriedade.TipoEnvio.EnvCCe).EnvioTXT) + Propriedade.ExtRetorno.retEnvCCe_ERR));
                        }

                        if (arquivo.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.EnvCancelamento).EnvioTXT, StringComparison.InvariantCultureIgnoreCase))
                        {
                            Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno, Functions.ExtrairNomeArq(arquivo, Propriedade.Extensao(Propriedade.TipoEnvio.EnvCancelamento).EnvioTXT) + Propriedade.ExtRetorno.retCancelamento_ERR));
                        }

                        if (arquivo.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.EnvManifestacao).EnvioTXT, StringComparison.InvariantCultureIgnoreCase))
                        {
                            Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno, Functions.ExtrairNomeArq(arquivo, Propriedade.Extensao(Propriedade.TipoEnvio.EnvManifestacao).EnvioTXT) + Propriedade.ExtRetorno.retManifestacao_ERR));
                        }

                        if (arquivo.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.PedEve).EnvioTXT, StringComparison.InvariantCultureIgnoreCase))
                        {
                            Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno, Functions.ExtrairNomeArq(arquivo, Propriedade.Extensao(Propriedade.TipoEnvio.PedEve).EnvioTXT) + Propriedade.ExtRetorno.Eve_ERR));
                        }

                        DirecionarArquivo(emp, false, false, arquivo, new TaskNFeEventos(arquivo));

                        #endregion Eventos
                    }

                    if (arquivo.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.PedInu).EnvioTXT, StringComparison.InvariantCultureIgnoreCase))
                    {
                        #region Inutilizacao

                        Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno, Functions.ExtrairNomeArq(arquivo, Propriedade.Extensao(Propriedade.TipoEnvio.PedInu).EnvioTXT) + Propriedade.ExtRetorno.Inu_ERR));
                        Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno, Functions.ExtrairNomeArq(arquivo, Propriedade.Extensao(Propriedade.TipoEnvio.PedInu).EnvioTXT) + Propriedade.Extensao(Propriedade.TipoEnvio.PedInu).RetornoXML));
                        DirecionarArquivo(emp, false, false, arquivo, new TaskNFeInutilizacao(arquivo));

                        #endregion Inutilizacao
                    }

                    if (arquivo.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.PedSta).EnvioTXT, StringComparison.InvariantCultureIgnoreCase))
                    {
                        Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno, Functions.ExtrairNomeArq(arquivo, Propriedade.Extensao(Propriedade.TipoEnvio.PedSta).EnvioTXT) + Propriedade.ExtRetorno.Sta_ERR));
                        DirecionarArquivo(emp, false, false, arquivo, new TaskNFeConsultaStatus(arquivo));
                    }

                    if (arquivo.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.PedSit).EnvioTXT) >= 0)
                    {
                        Functions.DeletarArquivo(Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno, Functions.ExtrairNomeArq(arquivo, Propriedade.Extensao(Propriedade.TipoEnvio.PedSit).EnvioTXT) + Propriedade.ExtRetorno.Sit_ERR));
                        DirecionarArquivo(emp, false, false, arquivo, new TaskNFeConsultaSituacao(arquivo));
                    }
                }
            }
            catch (Exception ex)
            {
                ValidarXMLSchema.GravarXMLRetornoValidacao(
                    arquivo,
                    new Unimake.Business.DFe.ValidarEstruturaXML.ResultadoValidacao
                    {
                        Descricao = "",
                        MensagemRetorno = "Ocorreu um erro ao assinar o XML: " + ex.GetAllMessages(),
                        StatusValidacao = "3",
                        Validado = false
                    }, emp, false);
            }
        }

        #endregion AssinarValidar()

        #region ConsultaInformacoesUniNFe()

        /// <summary>
        /// Executa as tarefas pertinentes a consulta das informações do UniNFe
        /// </summary>
        /// <param name="arquivo">Arquivo a ser tratado/param>
        protected void ConsultaInformacoesUniNFe(string arquivo)
        {
            try
            {
                GravarXMLDadosCertificado(arquivo);
            }
            catch
            {
            }
        }

        #endregion ConsultaInformacoesUniNFe()

        #region ConverterTXTparaXML()

        /// <summary>
        /// Executa as tarefas pertinentes da conversão de NF-e em TXT para XML
        /// </summary>
        /// <param name="arquivo">Nome do arquivo a ser convertido</param>
        protected void ConverterTXTparaXML(string arquivo)
        {
            try
            {
                new ConverterTXT(arquivo);
            }
            catch
            {
            }
        }

        #endregion ConverterTXTparaXML()

        #region LimpezaTemporario()

        /// <summary>
        /// Executar as tarefas pertinentes a limpeza de arquivos temporários
        /// </summary>
        public void LimpezaTemporario()
        {
            if (ControleEncerramento.Aguardar(600000)) return; // 10 minutos para executar a primeira vez

            while (!ControleEncerramento.Solicitado)
            {
                ExecutaLimpeza();

                if (ControleEncerramento.Aguardar((int)TimeSpan.FromDays(1).TotalMilliseconds)) return;
            }
        }

        #endregion LimpezaTemporario()

        #region EmProcessamento()

        /// <summary>
        /// Executar as tarefas pertinentes a analise das notas em processamento a mais de 3 minutos
        /// </summary>
        public void EmProcessamento()
        {
            var hasAll = false;
            var nfe = new NFeEmProcessamento();

            while (!ControleEncerramento.Solicitado)
            {
                for (var i = 0; i < Empresas.Configuracoes.Count; i++)
                {
                    if (Empresas.Configuracoes[i].Servico == TipoAplicativo.Nfse ||
                        Empresas.Configuracoes[i].Servico == TipoAplicativo.eSocial ||
                        Empresas.Configuracoes[i].Servico == TipoAplicativo.EFDReinf ||
                        Empresas.Configuracoes[i].Servico == TipoAplicativo.EFDReinfeSocial ||
                        Empresas.Configuracoes[i].Servico == TipoAplicativo.GNREeDARE)
                    {
                        continue;
                    }

                    nfe.Analisar(i);

                    hasAll = true;
                }
                if (hasAll)
                {
                    if (ControleEncerramento.Aguardar(60000)) return; //Dorme por 1 minuto
                }
                else
                {
                    break;
                }
            }
        }

        #endregion EmProcessamento()

        #region GerarChaveNFe()

        /// <summary>
        /// Executa tarefas pertinentes a geração da Chave da NFe solicitado pelo ERP
        /// </summary>
        /// <param name="arquivo">Arquivo a ser tratado</param>
        protected void GerarChaveNFe(string arquivo)
        {
            var fi = new FileInfo(arquivo);

            // processa arquivos XML
            if (fi.Extension.ToLower() == ".xml")
            {
                new NFeW().GerarChaveNFe(arquivo, true);
            }

            // processa arquivos TXT
            else
            {
                new NFeW().GerarChaveNFe(arquivo, false);
            }
        }

        #endregion GerarChaveNFe()

        #region GerarXMLPedRec()

        /// <summary>
        /// Executa as tarefas pertinentes a geração dos pedidos de consulta situação de lote da NFe
        /// </summary>
        /// <param name="nfe">Objeto da classe servico NFe</param>
        public void GerarXMLPedRec(object nfe)
        {
            var oNFe = (TaskNFeGerarXMLPedRec)nfe;

            while (!ControleEncerramento.Solicitado)
            {
                for (var i = 0; i < Empresas.Configuracoes.Count; i++)
                {
                    var empresa = Empresas.Configuracoes[i];

                    if (!string.IsNullOrEmpty(empresa.PastaEmpresa) && empresa.Servico != TipoAplicativo.Nfse)
                    {
                        GerarXMLPedRec(i, oNFe);
                    }
                }

                if (ControleEncerramento.Aguardar(2000)) return;
            }
        }

        #endregion GerarXMLPedRec()

        #region DirecionarArquivo()

        /// <summary>
        /// Direcionar o arquivo
        /// </summary>
        /// <param name="arquivos">Arquivo</param>
        /// <param name="metodo">Método a ser executado do serviço da NFe</param>
        /// <param name="nfe">Objeto do serviço da NFe a ser executado</param>
        /// <remarks>
        /// Autor: Wandrey Mundin Ferreira
        /// Data: 18/04/2011
        /// </remarks>
        private void DirecionarArquivo(int emp, bool veCertificado, bool veConexao, string arquivo, object taskClass)
        {
            try
            {
                if (veCertificado)
                {
                    CertVencido(emp);
                }

                if (veConexao)
                {
                    IsConnectedToInternet();
                }

                //Processa ou envia o XML
                EnviarArquivo(emp, arquivo, taskClass, "Execute");
            }
            catch (CertificadoDigitalException ex)
            {
                throw ex;
            }
            catch (ExceptionSemInternet ex)
            {
                throw ex;
            }
            catch
            {
                //Não pode ser tratado nenhum erro aqui, visto que já estão sendo tratados e devidamente retornados
                //para o ERP no ponto da execução dos serviços. Foi muito bem testado e analisado. Wandrey 09/03/2010
            }
        }

        private void DirecionarArquivo(string arquivo)
        {
            //Processa ou envia o XML
            var valclass = new TaskValidar();

            //Definir o tipo do serviço
            var tipoServico = valclass.GetType();

            //Definir o arquivo XML para a classe UniNfeClass
            tipoServico.InvokeMember("NomeArquivoXML", BindingFlags.SetProperty, null, valclass, new object[] { arquivo });
            tipoServico.InvokeMember("Execute", BindingFlags.InvokeMethod, null, valclass, null);
        }

        #endregion DirecionarArquivo()

        #region EnviarArquivo()

        /// <summary>
        /// Analisa o tipo do XML que está na pasta de envio e executa a operação necessária. Exemplo: Envia ao SEFAZ, reconfigura o UniNFE, etc...
        /// </summary>
        /// <param name="cArquivo">Nome do arquivo XML a ser enviado ou analisado</param>
        /// <param name="oNfe">Objeto da classe UniNfeClass a ser utilizado nas operações</param>
        private void EnviarArquivo(int emp, string arquivo, object nfe, string metodo)
        {
            //Definir o tipo do serviço
            var tipoServico = nfe.GetType();

            //Definir o arquivo XML para a classe UniNfeClass
            tipoServico.InvokeMember("NomeArquivoXML", BindingFlags.SetProperty, null, nfe, new object[] { arquivo });

            var doExecute = arquivo.IndexOf(Empresas.Configuracoes[emp].PastaValidar, StringComparison.InvariantCultureIgnoreCase) >= 0;
            if (!doExecute)
            {
                if (Empresas.Configuracoes[emp].tpEmis != (int)TipoEmissao.ContingenciaFSIA &&
                    Empresas.Configuracoes[emp].tpEmis != (int)TipoEmissao.ContingenciaFSDA &&
                    Empresas.Configuracoes[emp].tpEmis != (int)TipoEmissao.ContingenciaOffLine &&
                    Empresas.Configuracoes[emp].tpEmis != (int)TipoEmissao.ContingenciaEPEC) //Confingência em formulário de segurança e EPEC não envia na hora, tem que aguardar voltar para normal.
                {
                    doExecute = true;
                }
                else
                {
                    if (nfe is TaskDFeRecepcao ||
                        nfe is TaskNFeRetRecepcao ||
                        nfe is TaskNFeConsultaStatus ||
                        nfe is TaskNFeConsultaSituacao ||
                        nfe is TaskDanfeContingencia ||
                        nfe is TaskDanfe ||
                        nfe is TaskCadastroContribuinte ||
                        nfe is TaskCTeConsultaStatus ||
                        nfe is TaskCTeConsultaSituacao ||
                        nfe is TaskCTeRecepcaoOS ||
                        nfe is TaskMDFeConsultaStatus ||
                        nfe is TaskMDFeConsultaSituacao ||
                        nfe is TaskMDFeConsNaoEncerrado ||
                        (nfe is TaskNFeEventos && Empresas.Configuracoes[emp].tpEmis == (int)TipoEmissao.ContingenciaEPEC) ||
                        (nfe is TaskCTeEventos && Empresas.Configuracoes[emp].tpEmis == (int)TipoEmissao.ContingenciaEPEC) ||
                        nfe is TaskRecepcaoLoteReinf ||
                        nfe is TaskRecepcaoLoteeSocial ||
                        nfe is TaskConsultarLoteeSocial ||
                        nfe is TaskConsultarIdentificadoresEventoseSocial ||
                        nfe is TaskDownloadEventoseSocial ||
                        nfe is TaskConsultaResultadoLoteGNRE ||
                        nfe is TaskLoteRecepcaoGNRE ||
                        nfe is TaskPIXConsultaRequest ||
                        nfe is TaskPIXCobrancaCreateRequest ||
                        nfe is TaskPIXGetRequest)
                    {
                        doExecute = true;
                    }
                }
            }
            if (doExecute)
            {
                tipoServico.InvokeMember(metodo, BindingFlags.InvokeMethod, null, nfe, null);
            }
        }

        #endregion EnviarArquivo()

        #region GravarXMLDadosCertificado()

        /// <summary>
        /// Gravar o XML de retorno com as informações do UniNFe para o aplicativo de ERP
        /// </summary>
        /// <param name="oNfe">Objeto da classe UniNfeClass para conseguir pegar algumas informações para gravar o XML</param>
        /// <by>Wandrey Mundin Ferreira</by>
        /// <date>29/01/2009</date>
        private void GravarXMLDadosCertificado(string ArquivoXml)
        {
            var emp = Empresas.FindEmpresaByThread();
            var oAux = new Auxiliar();
            var somenteConfigGeral = false;

            string sArqRetorno;
            if (Path.GetDirectoryName(ArquivoXml).ToLower() == Components.Propriedade.PastaGeralTemporaria.ToLower())
            {
                somenteConfigGeral = true;
                if (Path.GetExtension(ArquivoXml).ToLower() == ".txt")
                {
                    sArqRetorno = Propriedade.PastaGeralRetorno + "\\" +
                                  Functions.ExtrairNomeArq(ArquivoXml, Propriedade.Extensao(Propriedade.TipoEnvio.ConsInf).EnvioTXT) +
                                  Propriedade.Extensao(Propriedade.TipoEnvio.ConsInf).RetornoTXT;
                }
                else
                {
                    sArqRetorno = Propriedade.PastaGeralRetorno + "\\" +
                                  Functions.ExtrairNomeArq(ArquivoXml, Propriedade.Extensao(Propriedade.TipoEnvio.ConsInf).EnvioXML) +
                                  Propriedade.Extensao(Propriedade.TipoEnvio.ConsInf).RetornoXML;
                }
            }
            else
            {
                if (Path.GetExtension(ArquivoXml).ToLower() == ".txt")
                {
                    sArqRetorno = Empresas.Configuracoes[emp].PastaXmlRetorno + "\\" +
                                  Functions.ExtrairNomeArq(ArquivoXml, Propriedade.Extensao(Propriedade.TipoEnvio.ConsInf).EnvioTXT) +
                                  Propriedade.Extensao(Propriedade.TipoEnvio.ConsInf).RetornoTXT;
                }
                else
                {
                    sArqRetorno = Empresas.Configuracoes[emp].PastaXmlRetorno + "\\" +
                                  Functions.ExtrairNomeArq(ArquivoXml, Propriedade.Extensao(Propriedade.TipoEnvio.ConsInf).EnvioXML) +
                                  Propriedade.Extensao(Propriedade.TipoEnvio.ConsInf).RetornoXML;
                }
            }

            try
            {
                var app = new Aplicacao();

                //Deletar o arquivo de solicitação do serviço
                var oArquivo = new FileInfo(ArquivoXml);
                oArquivo.Delete();

                oArquivo = new FileInfo(sArqRetorno);
                if (oArquivo.Exists)
                {
                    oArquivo.Delete();
                }

                app.GravarXMLInformacoes(sArqRetorno, somenteConfigGeral);
            }
            catch (Exception ex)
            {
                try
                {
                    oAux.GravarArqErroERP(Path.GetFileNameWithoutExtension(sArqRetorno) + ".err", ex.Message);
                }
                catch
                {
                    //Se também falhou gravar o arquivo de retorno para o ERP, infelizmente não posso fazer mais nada. Deve estar com algum problema na rede, HD, permissão de acesso as pastas, etc... Wandrey 09/03/2010
                }
            }
        }

        #endregion GravarXMLDadosCertificado()

        #region ReconfigurarUniNFe()

        /// <summary>
        /// Reconfigura o UniNFe, gravando as novas informações na tela de configuração
        /// </summary>
        /// <param name="cArquivo">Nome do arquivo XML contendo as novas configurações</param>
        protected void ReconfigurarUniNFe(string cArquivo)
        {
            var reconfigurou = false;
            try
            {
                if (!Propriedade.ProcessoReconfigurarUniNFeEmAndamento)
                {
                    reconfigurou = true;
                    Propriedade.ProcessoReconfigurarUniNFeEmAndamento = true;

                    var oConfig = new ConfiguracaoApp();
                    oConfig.ReconfigurarUniNFe(cArquivo);
                }
            }
            catch
            {
            }
            finally
            {
                if (reconfigurou)
                {
                    Propriedade.ProcessoReconfigurarUniNFeEmAndamento = false;
                    Functions.DeletarArquivo(cArquivo);
                }
            }
        }

        #endregion ReconfigurarUniNFe()

        #region GerarXMLPedRec()

        /// <summary>
        /// Gera o XML de consulta do recibo do lote de notas enviadas
        /// </summary>
        /// <param name="empresa">Index da empresa que é para gerar os pedidos de consulta do recibo do lote da nfe</param>
        /// <param name="nfe">Objeto da classe ServicoNfe</param>
        /// <by>Wandrey Mundin Ferreira</by>
        private void GerarXMLPedRec(int empresa, TaskNFeGerarXMLPedRec nfe)
        {
            var fluxoNfe = new FluxoNfe(empresa);

            try
            {
                //Criar a lista dos recibos a serem consultados no SEFAZ
                var recibos = fluxoNfe.CriarListaRec();

                for (var i = 0; i < recibos.Count; i++)
                {
                    var reciboCons = recibos[i];
                    var tempoConsulta = reciboCons.tMed;

                    if (tempoConsulta > 30)
                    {
                        tempoConsulta = 30; //Tempo previsto no manual da SEFAZ, isso foi feito pq o ambiente SVAN está retornando na consulta recibo, tempo superior a 160, mas não está com problema, é erro no calculo deste tempo. Wandrey
                    }

                    if (tempoConsulta < Empresas.Configuracoes[empresa].TempoConsulta)
                    {
                        tempoConsulta = Empresas.Configuracoes[empresa].TempoConsulta;
                    }

                    if (tempoConsulta < 3)
                    {
                        tempoConsulta = 3;
                    }

                    if (DateTime.Now.Subtract(reciboCons.dPedRec).Seconds >= tempoConsulta)
                    {
                        //Atualizar a tag da data e hora da ultima consulta do recibo aumentando 180 segundos (3 minutos) para evitar consumo indevido
                        fluxoNfe.AtualizarDPedRec(reciboCons.nRec, DateTime.Now.AddSeconds(180));
                        nfe.XmlPedRec(empresa, reciboCons.nRec, reciboCons.versao, reciboCons.mod);
                    }
                }
            }
            catch
            {

            }
        }

        #endregion GerarXMLPedRec()

        #region Executa Limpeza

        /// <summary>
        /// executa a limpeza das pastas temp e retorno
        /// </summary>
        /// <by>http://desenvolvedores.net/marcelo</by>
        private void ExecutaLimpeza()
        {
            lock (this)
            {
                var regraLog = ObterRegraLimpezaLog();
                Limpar(-1, regraLog.Diretorio, regraLog.Subpasta, regraLog.Dias);
                AACBSTentativa.LimparEntregasConcluidas(Empresas.Configuracoes.ToArray(), DateTime.UtcNow.AddDays(-10));

                for (var i = 0; i < Empresas.Configuracoes.Count; i++)
                {
                    var empresa = Empresas.Configuracoes[i];
                    TFunctions.LimparTemporariosXmlRetorno(empresa.PastaXmlRetorno, DateTime.UtcNow.AddDays(-1));
                    foreach (var regra in ObterRegrasLimpezaEmpresa(empresa))
                    {
                        Limpar(i, regra.Diretorio, regra.Subpasta, regra.Dias);
                    }
                }
            }
        }

        internal static RegraLimpeza ObterRegraLimpezaLog() => new RegraLimpeza(Propriedade.PastaLog, string.Empty, 60);

        internal static IEnumerable<RegraLimpeza> ObterRegrasLimpezaEmpresa(Empresa empresa)
        {
            foreach (var pasta in new[] { empresa.PastaXmlEnvio, empresa.PastaValidar, empresa.PastaXmlEmLote })
            {
                if (!string.IsNullOrEmpty(pasta))
                {
                    yield return new RegraLimpeza(pasta, "temp", 10);
                }
            }

            var dias = empresa.DiasLimpeza;
            if (dias == 0)
            {
                yield break;
            }

            if (!string.IsNullOrEmpty(empresa.PastaXmlErro))
            {
                yield return new RegraLimpeza(empresa.PastaXmlErro, string.Empty, dias, pastaDeErros: true);
            }

            if (!string.IsNullOrEmpty(empresa.PastaXmlRetorno))
            {
                yield return new RegraLimpeza(empresa.PastaXmlRetorno, string.Empty, dias);
            }
        }

        internal sealed class RegraLimpeza
        {
            internal string Diretorio { get; }
            internal string Subpasta { get; }
            internal int Dias { get; }
            internal bool PastaDeErros { get; }
            internal bool Temporaria => !string.IsNullOrEmpty(Subpasta);
            internal string Caminho => Temporaria ? Path.Combine(Diretorio, Subpasta) : Diretorio;

            internal RegraLimpeza(string diretorio, string subpasta, int dias, bool pastaDeErros = false)
            {
                Diretorio = diretorio;
                Subpasta = subpasta;
                Dias = dias;
                PastaDeErros = pastaDeErros;
            }
        }

        internal static List<string> EnumerarArquivosParaLimpeza(string raiz, Func<string, FileAttributes> lerAtributos)
        {
            var arquivos = new List<string>();
            var pendentes = new Stack<string>();
            pendentes.Push(raiz);
            while (pendentes.Count > 0)
            {
                var pasta = pendentes.Pop();
                try
                {
                    // A regra autoriza a raiz configurada. Uma junção descoberta abaixo dela pode levar a outra árvore.
                    if (pasta != raiz && (lerAtributos(pasta) & FileAttributes.ReparsePoint) != 0)
                    {
                        continue;
                    }

                    var arquivosDaPasta = Directory.GetFiles(pasta, "*.*", SearchOption.TopDirectoryOnly);
                    var subpastas = Directory.GetDirectories(pasta, "*", SearchOption.TopDirectoryOnly);
                    arquivos.AddRange(arquivosDaPasta);
                    foreach (var subpasta in subpastas)
                    {
                        pendentes.Push(subpasta);
                    }
                }
                catch (Exception ex) when (pasta != raiz && (ex is FileNotFoundException || ex is DirectoryNotFoundException))
                {
                    // A subpasta desapareceu depois de ser descoberta. As outras ainda podem ser percorridas.
                }
            }

            return arquivos;
        }

        private void Limpar(int empresa, string diretorio, string subdir, int diasLimpeza)
        {
            // danasa 27-2-2011
            if (diasLimpeza == 0 || string.IsNullOrEmpty(diretorio))
            {
                return;
            }

            if (!Directory.Exists(diretorio))
            {
                return;   //danasa 12/8/2011
            }

            if (!string.IsNullOrEmpty(subdir))
            {
                diretorio += "\\" + subdir;
            }

            if (!Directory.Exists(diretorio))
            {
                return;   //danasa 12/8/2011
            }

            try
            {
                var files = EnumerarArquivosParaLimpeza(diretorio, File.GetAttributes);
                var UltimaData = DateTime.Today.AddDays(-diasLimpeza);
                var cadastros = Empresas.Configuracoes.ToArray();

                foreach (var file in files)
                {
                    var fi = new FileInfo(file);
                    //usar a última data de acesso, e não a data de criação
                    if (fi.LastWriteTime <= UltimaData)
                    {
                        var pasta = fi.Directory;
                        if (string.Equals(pasta.Name, AACBSRetornos.PastaRegistros, StringComparison.OrdinalIgnoreCase) &&
                            cadastros.Any(cadastro => CaminhosIguais(pasta.Parent?.FullName, cadastro.PastaXmlErro)))
                        {
                            // A limpeza comum pode alcançar os registros de outra empresa por pastas aninhadas.
                            continue;
                        }

                        var emPastaTemporaria = string.Equals(subdir, "temp", StringComparison.OrdinalIgnoreCase) ||
                            (string.Equals(pasta.Name, "Temp", StringComparison.OrdinalIgnoreCase) &&
                             (CaminhosIguais(pasta.FullName, Propriedade.PastaGeralTemporaria) ||
                              cadastros.Any(cadastro => AACBSRetornos.NaPastaOuTemp(fi.FullName, cadastro.PastaXmlEnvio) ||
                                  AACBSRetornos.NaPastaOuTemp(fi.FullName, cadastro.PastaValidar) ||
                                  AACBSRetornos.NaPastaOuTemp(fi.FullName, cadastro.PastaXmlEmLote) ||
                                  AACBSRetornos.NaPastaOuTemp(fi.FullName, cadastro.PastaContingencia))));
                        if (emPastaTemporaria && PreservarArquivoAACBSTemporario(fi, cadastros,
                            string.IsNullOrEmpty(subdir) ? diretorio : null))
                        {
                            // A conciliação local ainda precisa do nome e da origem do pedido.
                            continue;
                        }

                        try
                        {
                            fi.Delete();
                        }
                        catch
                        {
                            //td bem... nao deu para excluir. fica pra próxima
                        }
                    }
                    Application.DoEvents();
                }
            }
            catch (Exception ex)
            {
                if (empresa >= 0 && Empresas.Configuracoes.Count > 0)
                {
                    Functions.WriteLog(Empresas.Configuracoes[empresa].Nome + "\r\n" + ex.Message, false, true, Empresas.Configuracoes[empresa].CNPJ);
                }
                else
                {
                    Functions.WriteLog("Geral:\r\n" + ex.Message, false, true, "");
                }
            }
        }

        private static bool PreservarArquivoAACBSTemporario(FileInfo arquivo, Empresa[] cadastros, string pastaEmLimpeza)
        {
            var diretorio = arquivo.DirectoryName;
            if (cadastros.Any(cadastro => CaminhosIguais(diretorio, cadastro?.PastaXmlRetorno)))
            {
                if (!AACBSArquivos.TentarIdentificarRetornoXml(arquivo.FullName, out var ehRetorno))
                {
                    return true;
                }

                if (ehRetorno)
                {
                    // A limpeza de Temp delega a expiração do XML publicado à própria pasta Retorno.
                    return !CaminhosIguais(diretorio, pastaEmLimpeza);
                }
            }

            var empresa = Array.FindIndex(cadastros, cadastro => AACBSRetornos.NaPastaOuTemp(arquivo.FullName, cadastro?.PastaXmlEnvio));
            return !TentarClassificarAACBS(empresa, arquivo.FullName, out var ehAACBS) || ehAACBS;
        }

        #endregion Executa Limpeza

        #region CertVencido

        /// <summary>
        /// Verificar se o certificado digital está vencido
        /// </summary>
        /// <param name="emp">Empresa que é para ser verificado o certificado digital</param>
        /// <remarks>
        /// Retorna uma exceção CertificadoDigitalException caso o certificado esteja vencido
        /// </remarks>
        protected void CertVencido(int emp)
        {
            if (Empresas.Configuracoes[emp].UsaCertificado)
            {
                if (new Unimake.Business.Security.CertificadoDigital().Vencido(Empresas.Configuracoes[emp].X509Certificado))
                {
                    throw new CertificadoDigitalException(ErroPadrao.CertificadoVencido, "(" + Empresas.Configuracoes[emp].X509Certificado.NotBefore.ToString() + " a " + Empresas.Configuracoes[emp].X509Certificado.NotAfter.ToString() + ")");
                }
            }
        }

        #endregion CertVencido

        #region IsConnectedToInternet()

        /// <summary>
        /// Verifica se a conexão com a internet está OK
        /// </summary>
        /// <remarks>
        /// Retorna uma exceção ExceptionSemInternet caso a internet não esteja OK
        /// </remarks>
        protected void IsConnectedToInternet()
        {
            //Verificar antes se tem conexão com a internet, se não tiver já gera uma exceção no padrão já esperado pelo ERP
            if (ConfiguracaoApp.ChecarConexaoInternet)
            {
                //            if(!Functions.IsConnectedToInternet())
                if (!Functions.HasInternetConnection(ConfiguracaoApp.Proxy, ConfiguracaoApp.ProxyServidor, ConfiguracaoApp.ProxyUsuario, ConfiguracaoApp.ProxySenha, ConfiguracaoApp.ProxyPorta, ConfiguracaoApp.DetectarConfiguracaoProxyAuto))
                {
                    throw new ExceptionSemInternet(ErroPadrao.FalhaInternet);
                }
            }
        }

        #endregion IsConnectedToInternet()

        #region GravaErroERP()

        private static bool TryGetExtensoesErroNFeABI(Servicos servico, out string extRet, out string extRetERR)
        {
            switch (servico)
            {
                case Servicos.NFeABIStatusServico:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedSta).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Sta_ERR;
                    return true;

                case Servicos.NFeABIConsultaProtocolo:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedSit).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Sit_ERR;
                    return true;

                case Servicos.NFeABIRecepcaoEvento:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedEve).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Eve_ERR;
                    return true;

                case Servicos.NFeABIAutorizacaoSinc:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.NFeABI).EnvioXML;
                    extRetERR = Propriedade.Extensao(Propriedade.TipoEnvio.NFeABI).RetornoERR;
                    return true;

                default:
                    extRet = string.Empty;
                    extRetERR = string.Empty;
                    return false;
            }
        }

        /// <summary>
        /// Gravar o erro ocorrido para o ERP
        /// </summary>
        /// <param name="arquivo">Nome do arquivo que seria processado</param>
        /// <param name="extRet">Extensão do arquivo de erro a ser gravado</param>
        /// <param name="servico">Serviço que está sendo executado</param>
        /// <param name="ex">Exception gerada</param>
        protected void GravaErroERP(string arquivo, Servicos servico, Exception ex, ErroPadrao erroPadrao)
        {
            var extRetERR = string.Empty;
            var extRet = string.Empty;

            if (!TryGetExtensoesErroNFeABI(servico, out extRet, out extRetERR))
            {
                switch (servico)
                {
                #region NFe / CTe / MDFe

                case Servicos.NFeInutilizarNumeros:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedInu).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Inu_ERR;
                    break;

                case Servicos.CTePedidoConsultaSituacao:
                case Servicos.NFePedidoConsultaSituacao:
                case Servicos.MDFePedidoConsultaSituacao:
                case Servicos.BPeConsultaProtocolo:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedSit).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Sit_ERR;
                    break;

                case Servicos.CTeConsultaStatusServico:
                case Servicos.NFeConsultaStatusServico:
                case Servicos.MDFeConsultaStatusServico:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedSta).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Sta_ERR;
                    break;

                case Servicos.NFePedidoSituacaoLote:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedRec).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.ProRec_ERR;
                    break;

                case Servicos.BPeStatusServico:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedSta).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Sta_ERR;
                    break;

                case Servicos.ConsultaCadastroContribuinte:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.ConsCad).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.ConsCad_ERR;
                    break;

                case Servicos.CTeEnviarSimp:
                case Servicos.CTeEnviarSinc:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.CTe).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Cte_ERR;
                    break;

                case Servicos.NFeMontarLoteUma:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.NFe).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Nfe_ERR;
                    break;

                case Servicos.MDFeEnviarSinc:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.MDFe).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.MDFe_ERR;
                    break;

                case Servicos.DCeAutorizacaoSinc:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.DCe).EnvioXML;
                    extRetERR = Propriedade.Extensao(Propriedade.TipoEnvio.DCe).RetornoERR;
                    break;

                case Servicos.NFGasAutorizacaoSinc:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.NFGas).EnvioXML;
                    extRetERR = Propriedade.Extensao(Propriedade.TipoEnvio.NFGas).RetornoERR;
                    break;

                case Servicos.BPeAutorizacao:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.BPe).EnvioXML;
                    extRetERR = Propriedade.Extensao(Propriedade.TipoEnvio.BPe).RetornoERR;
                    break;

                case Servicos.BPeTAAutorizacao:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.BPeTA).EnvioXML;
                    extRetERR = Propriedade.Extensao(Propriedade.TipoEnvio.BPeTA).RetornoERR;
                    break;

                case Servicos.BPeTMAutorizacao:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.BPeTM).EnvioXML;
                    extRetERR = Propriedade.Extensao(Propriedade.TipoEnvio.BPeTM).RetornoERR;
                    break;
                case Servicos.CIOTCancelamentoOperacaoTransporte:
                case Servicos.CIOTEncerramentoOperacaoTransporte:
                case Servicos.CIOTRetificacaoOperacaoTransporte:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.CIOTPedEve).EnvioXML;
                    extRetERR = Propriedade.Extensao(Propriedade.TipoEnvio.CIOTPedEve).RetornoERR;
                    break;

                case Servicos.CIOTConsultarCIOTGerado:
                case Servicos.CIOTConsultarExcecao:
                case Servicos.CIOTConsultarFrotaTransportador:
                case Servicos.CIOTConsultarSituacaoTransportador:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.CIOTConsultar).EnvioXML;
                    extRetERR = Propriedade.Extensao(Propriedade.TipoEnvio.CIOTConsultar).RetornoERR;
                    break;

                case Servicos.CIOTDeclaracaoOperacaoTransporte:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.CIOT).EnvioXML;
                    extRetERR = Propriedade.Extensao(Propriedade.TipoEnvio.CIOT).RetornoERR;
                    break;

                case Servicos.CIOTGravarMotorista:
                case Servicos.CIOTGravarProprietario:
                case Servicos.CIOTGravarVeiculo:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.CIOTCadastro).EnvioXML;
                    extRetERR = Propriedade.Extensao(Propriedade.TipoEnvio.CIOTCadastro).RetornoERR;
                    break;

                case Servicos.CIOTObterOperacaoTransportePdf:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.CIOTPdf).EnvioXML;
                    extRetERR = Propriedade.Extensao(Propriedade.TipoEnvio.CIOTPdf).RetornoERR;
                    break;

                case Servicos.CIOTGerarIdOperacaoTransporte:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.CIOTGerarIdOperacaoTransporte).EnvioXML;
                    extRetERR = Propriedade.Extensao(Propriedade.TipoEnvio.CIOTGerarIdOperacaoTransporte).RetornoERR;
                    break;

                case Servicos.NFeMontarLoteVarias:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.MontarLote).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.MontarLote_ERR;
                    break;

                case Servicos.NFeEnviarLote:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.EnvLot).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Rec_ERR;
                    break;

                case Servicos.CTeAssinarValidarEnvioEmLote:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.CTe).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Cte_ERR;
                    break;

                case Servicos.MDFeAssinarValidarEnvioEmLote:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.MDFe).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.MDFe_ERR;
                    break;

                case Servicos.NFeAssinarValidarEnvioEmLote:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.NFe).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Nfe_ERR;
                    break;

                case Servicos.EventoRecepcao:
                case Servicos.CTeRecepcaoEvento:
                case Servicos.MDFeRecepcaoEvento:
                case Servicos.BPeRecepcaoEvento:
                case Servicos.EventoEPEC:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedEve).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Eve_ERR;
                    break;

                case Servicos.EventoCCe:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.EnvCCe).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.retEnvCCe_ERR;
                    break;

                case Servicos.EventoManifestacaoDest:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.EnvManifestacao).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.retManifestacao_ERR;
                    break;

                case Servicos.EventoCancelamento:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.EnvCancelamento).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.retCancelamento_ERR;
                    break;

                case Servicos.NFCeDownloadXML:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.DownloadNFCe).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.DownloadNFCe_ERR;
                    break;

                case Servicos.NFCeConsultaChaves:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.ConsultaChavesNFCe).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.ConsultaChavesNFCe_ERR;
                    break;

                #endregion NFe / CTe / MDFe

                #region NFSe

                case Servicos.NFSeRecepcionarLoteRps:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.EnvLoteRps).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.RetEnvLoteRps_ERR;
                    break;

                case Servicos.NFSeConsultarSituacaoLoteRps:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedSitLoteRps).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.SitLoteRps_ERR;
                    break;

                case Servicos.NFSeConsultarPorRps:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedSitNFSeRps).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.SitNfseRps_ERR;
                    break;

                case Servicos.NFSeConsultar:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedSitNFSe).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.SitNfse_ERR;
                    break;

                case Servicos.NFSeConsultarLoteRps:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedLoteRps).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.LoteRps_ERR;
                    break;

                case Servicos.NFSeConsultarRpsDisponivel:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedConsRpsDisp).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.ConsRpsDisp_ERR;
                    break;

                case Servicos.NFSeCancelar:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedCanNFSe).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.CanNfse_ERR;
                    break;

                case Servicos.NFSeConsultarConvenioMunicipal:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedConvenio).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Convenio_ERR;
                    break;

                case Servicos.NFSeConsultarAliquotasMunicipais:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedAliquotas).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Aliquotas_ERR;
                    break;

                case Servicos.NFSeConsultarHistoricoAliquotasMunicipais:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedHistorico).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Historico_ERR;
                    break;

                case Servicos.NFSeConsultarRegimesEspeciaisMunicipais:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedRegimes).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Regimes_ERR;
                    break;

                case Servicos.NFSeConsultarRetencoesMunicipais:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedRetencoes).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Retencoes_ERR;
                    break;

                case Servicos.NFSeConsultarBeneficioMunicipal:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedBeneficio).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.Beneficio_ERR;
                    break;

                case Servicos.NFSeRecepcionarEventosDiversos:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedRegEvento).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.PedRegEvento_ERR;
                    break;

                case Servicos.NFSeConsultarEventosDiversos:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedConsEventosNfse).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.ConsEventosNfse_ERR;
                    break;

                case Servicos.NFSeConsultarDistribuicaoNFSeNSU:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedConsNsuNfse).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.ConsNsuNfse_ERR;
                    break;

                case Servicos.NFSeConsultarEventosNFSeChaveAcesso:
                    extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedConsEventosNFSeChaveAcesso).EnvioXML;
                    extRetERR = Propriedade.ExtRetorno.ConsEventosNFSeChaveAcesso_ERR;
                    break;

                #endregion NFSe

                #region Diversos

                //case Servicos.UniNFeAlterarConfiguracoes:
                //case Servicos.AssinarValidar:
                //case Servicos.UniNFeConsultaInformacoes:
                case Servicos.NFeConverterTXTparaXML:

                //case Servicos.EmProcessamento:
                //case Servicos.NFeGerarChave:
                case Servicos.UniNFeLimpezaTemporario:

                    //Não tem definição pois não gera arquivo .ERR
                    break;

                #endregion Diversos

                default:
                    if (arquivo.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.PedSit).EnvioXML))
                    {
                        extRet = Propriedade.Extensao(Propriedade.TipoEnvio.PedSit).EnvioXML;
                        extRetERR = Propriedade.ExtRetorno.Sit_ERR;
                    }
                    else
                    {
                        //Como não foi possível identificar o tipo do servico vou mudar somente a extensão para .err pois isso pode acontecer caso exista erro na estrutura do XML.
                        //Renan - 05/03/2014
                        extRet = ".xml";
                        extRetERR = ".err";
                    }
                    break;
                }
            }
            if (!string.IsNullOrEmpty(extRet))
            {
                try
                {
                    //Gravar o arquivo de erro de retorno para o ERP, caso ocorra
                    TFunctions.GravarArqErroServico(arquivo, extRet, extRetERR, ex, erroPadrao, true);
                }
                catch
                {
                    //Se falhou algo na hora de gravar o retorno .ERR (de erro) para o ERP, infelizmente não posso fazer mais nada.
                    //Wandrey 02/06/2011
                }
            }
        }

        #endregion GravaErroERP()

        #region ConsultaGeral()

        protected void ConsultarGeral(string arquivo)
        {
            var arq = arquivo.ToLower().Trim();

            if (arq.IndexOf(Propriedade.Extensao(Propriedade.TipoEnvio.ConsCertificado).EnvioXML) >= 0)
            {
                ConsultaCertificados(arquivo);
            }
        }

        protected void ConsultaCertificados(string arquivo)
        {
            var oConfig = new ConfiguracaoApp();
            oConfig.CertificadosInstalados(arquivo);
        }

        #endregion ConsultaGeral()

        #region ConsultaDFe()

        /// <summary>
        /// Executa o processo de consulta DFe das empresas cadastradas no UniNFe e já deixa tudo disponibilizado para o ERP.
        /// </summary>
        public void ConsultaDFe()
        {
            var hasAll = false;

            while (!ControleEncerramento.Solicitado)
            {
                for (var i = 0; i < Empresas.Configuracoes.Count; i++)
                {
                    if (Empresas.Configuracoes[i].Servico != TipoAplicativo.Nfe &&
                        Empresas.Configuracoes[i].Servico != TipoAplicativo.Cte &&
                        Empresas.Configuracoes[i].Servico != TipoAplicativo.Todos)
                    {
                        continue;
                    }

                    var gerarXML = new GerarXML(i);
                    gerarXML.XMLDistribuicaoDFe(Servicos.DFeEnviar, Empresas.Configuracoes[i].AmbienteCodigo, Empresas.Configuracoes[i].UnidadeFederativaCodigo, "1.01", Empresas.Configuracoes[i].CNPJ, "000000000000000");

                    hasAll = true;
                }
                if (hasAll)
                {
                    if (ControleEncerramento.Aguardar(720000)) return; //Dorme por 12 minutos
                }
                else
                {
                    break;
                }
            }
        }

        #endregion ConsultaDFe()

        #region Definir Proxy

        private IWebProxy DefinirProxy()
        {
            IWebProxy result = null;

            if (ConfiguracaoApp.Proxy)
            {
                result = Unimake.Net.Utility.GetProxy(ConfiguracaoApp.ProxyServidor,
                    ConfiguracaoApp.ProxyUsuario,
                    ConfiguracaoApp.ProxySenha,
                    ConfiguracaoApp.ProxyPorta,
                    ConfiguracaoApp.DetectarConfiguracaoProxyAuto);
            }

            return result;
        }

        #endregion Definir Proxy
    }
}
