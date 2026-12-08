using NFe.Components;
using NFe.Settings;
using System;
using System.IO;
using System.Xml;
using Unimake.Business.DFe.Servicos;

namespace NFe.Service.NFSe
{
    internal class TaskConsultarDistribuicaoNSUNFSe : TaskAbst
    {
        #region Execute
        public override void Execute()
        {
            var emp = Empresas.FindEmpresaByThread();

            //Definir o serviço que será executado para a classe
            Servico = Servicos.NFSeConsultarDistribuicaoNFSeNSU;

            try
            {
                Functions.DeletarArquivo(Empresas.Configuracoes[emp].PastaXmlRetorno + "\\" +
                                         Functions.ExtrairNomeArq(NomeArquivoXML, Propriedade.Extensao(Propriedade.TipoEnvio.PedConsNsuNfse).EnvioXML) + Propriedade.ExtRetorno.ConsNsuNfse_ERR);
                Functions.DeletarArquivo(Empresas.Configuracoes[emp].PastaXmlErro + "\\" + NomeArquivoXML);

                ExecuteDLL(emp);
            }
            catch (Exception ex)
            {
                try
                {
                    TFunctions.GravarArqErroNFSe(NomeArquivoXML, Propriedade.Extensao(Propriedade.TipoEnvio.PedConsNsuNfse).EnvioXML,
                        Propriedade.ExtRetorno.ConsNsuNfse_ERR, ex);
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

            var finalArqEnvio = Propriedade.Extensao(Propriedade.TipoEnvio.PedConsNsuNfse).EnvioXML;
            var finalArqRetorno = Propriedade.Extensao(Propriedade.TipoEnvio.PedConsNsuNfse).RetornoXML;
            var resolucao = ResolucaoCentralizadaNFSe.ResolverOperacao(conteudoXML, Servico, Empresas.Configuracoes[emp], NomeArquivoXML,
                Unimake.Business.DFe.Servicos.Servico.NFSeConsultarDistribuicaoNFSeNSU);

            Functions.DeletarArquivo(Empresas.Configuracoes[emp].PastaXmlRetorno + "\\" + Functions.ExtrairNomeArq(NomeArquivoXML, finalArqEnvio) + Functions.ExtractExtension(finalArqRetorno) + ".err");

            var configuracao = resolucao.CriarConfiguracao(Empresas.Configuracoes[emp]);

            var consultarNsu = new Unimake.Business.DFe.Servicos.NFSe.ConsultarDistribuicaoNFSeNSU(conteudoXML.OuterXml, configuracao);
            consultarNsu.Executar();

            vStrXmlRetorno = consultarNsu.RetornoWSString;

            XmlRetorno(finalArqEnvio, finalArqRetorno);

            if (consultarNsu.NFSesRecebidas != null && consultarNsu.NFSesRecebidas.Count >= 1)
            {
                var pastaXmlNfse = Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno, "NFSe NSU NACIONAL");
                Directory.CreateDirectory(pastaXmlNfse);

                consultarNsu.GravarXMLNFSe(pastaXmlNfse);
            }

            var filenameFTP = Path.Combine(Empresas.Configuracoes[emp].PastaXmlRetorno,
                Functions.ExtrairNomeArq(NomeArquivoXML, Propriedade.Extensao(Propriedade.TipoEnvio.PedConsNsuNfse).EnvioXML) + Propriedade.Extensao(Propriedade.TipoEnvio.PedConsNsuNfse).RetornoXML);
            if (File.Exists(filenameFTP))
            {
                new GerarXML(emp).XmlParaFTP(emp, filenameFTP);
            }

            consultarNsu.Dispose();
        }

        #endregion ExecuteDLL

    }
}
