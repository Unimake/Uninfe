using NFe.Components;
using NFe.Settings;
using System;
using System.IO;
using System.Xml;
using Unimake.Business.DFe.Servicos;

namespace NFe.Service.NFSe
{
    internal class TaskConsultarEventosDiversosNfse : TaskAbst
    {
        #region Execute
        public override void Execute()
        {
            var emp = Empresas.FindEmpresaByThread();

            //Definir o serviço que será executado para a classe
            Servico = Servicos.NFSeConsultarEventosDiversos;

            try
            {
                Functions.DeletarArquivo(Empresas.Configuracoes[emp].PastaXmlRetorno + "\\" +
                                         Functions.ExtrairNomeArq(NomeArquivoXML, Propriedade.Extensao(Propriedade.TipoEnvio.PedConsEventosNfse).EnvioXML) + Propriedade.ExtRetorno.ConsEventosNfse_ERR);
                Functions.DeletarArquivo(Empresas.Configuracoes[emp].PastaXmlErro + "\\" + NomeArquivoXML);

                ExecuteDLL(emp);
            }
            catch (Exception ex)
            {
                try
                {
                    TFunctions.GravarArqErroNFSe(NomeArquivoXML, Propriedade.Extensao(Propriedade.TipoEnvio.PedConsEventosNfse).EnvioXML,
                        Propriedade.ExtRetorno.ConsEventosNfse_ERR, ex);
                }
                catch
                {
                    //Se falhou algo na hora de gravar o retorno.ERR(de erro) para o ERP
                }
                return;
            }

            Functions.DeletarArquivo(NomeArquivoXML);
        }
        #endregion

        #region ExecuteDLL

        /// <summary>
        /// Executa o serviço utilizando a DLL do UniNFe.
        /// </summary>
        /// <param name="emp">Empresa que está enviando o XML</param>
        private void ExecuteDLL(int emp)
        {
            var conteudoXML = new XmlDocument();
            conteudoXML.Load(NomeArquivoXML);

            var finalArqEnvio = Propriedade.Extensao(Propriedade.TipoEnvio.PedConsEventosNfse).EnvioXML;
            var finalArqRetorno = Propriedade.Extensao(Propriedade.TipoEnvio.PedConsEventosNfse).RetornoXML;
            var resolucao = ResolucaoCentralizadaNFSe.ResolverOperacao(conteudoXML, Servico, Empresas.Configuracoes[emp], NomeArquivoXML,
                Unimake.Business.DFe.Servicos.Servico.NFSeConsultarEventosDiversos);

            Functions.DeletarArquivo(Empresas.Configuracoes[emp].PastaXmlRetorno + "\\" + Functions.ExtrairNomeArq(NomeArquivoXML, finalArqEnvio) + Functions.ExtractExtension(finalArqRetorno) + ".err");

            var configuracao = resolucao.CriarConfiguracao(Empresas.Configuracoes[emp], usaCredenciaisMunicipais: false);

            var consultarEventos = new Unimake.Business.DFe.Servicos.NFSe.ConsultarEvento(conteudoXML, configuracao);
            consultarEventos.Executar();

            vStrXmlRetorno = consultarEventos.RetornoWSString;

            XmlRetorno(finalArqEnvio, finalArqRetorno);

            var filenameFTP = Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno,
                Functions.ExtrairNomeArq(NomeArquivoXML, Propriedade.Extensao(Propriedade.TipoEnvio.PedConsEventosNfse).EnvioXML) + Propriedade.Extensao(Propriedade.TipoEnvio.PedConsEventosNfse).RetornoXML);
            if (File.Exists(filenameFTP))
            {
                new GerarXML(emp).XmlParaFTP(emp, filenameFTP);
            }

            consultarEventos.Dispose();
        }

        #endregion ExecuteDLL

    }
}
