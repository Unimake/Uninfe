using System.Xml;
using NFe.Components;
using NFe.Service.NFSe;
using NFe.Settings;
using Unimake.Business.DFe;
using Unimake.Business.DFe.Servicos;
using Xunit;

namespace UniNFe.Test.NFSe
{
    public class NFSeResolucaoCentralizadaTests
    {
        private const string Ns = "http://www.sped.fazenda.gov.br/nfse";

        [Theory]
        [InlineData(3550308)]
        [InlineData(4125506)]
        [InlineData(2304400)]
        [InlineData(1001058)]
        public void EncaminhaDpsAoNacionalMesmoComExcecaoMunicipal(int municipio)
        {
            var xml = CriarXml(NFSeNacionalTestContext.Dps);
            var empresa = new Empresa { UnidadeFederativaCodigo = municipio, AmbienteCodigo = 2 };
            var resolucao = ResolucaoCentralizadaNFSe.ResolverOperacao(xml, Servicos.NFSeRecepcionarLoteRps, empresa, null);

            Assert.Equal(PadraoNFSe.NACIONAL, resolucao.Padrao);
            Assert.Equal(1001058, resolucao.CodigoAutorizador);
            Assert.Equal(municipio, empresa.UnidadeFederativaCodigo);
        }

        [Theory]
        [InlineData(Servicos.NFSeConsultar,
            "<n:NFSe xmlns:n=\"" + Ns + "\"><n:infNFSe Id=\"NFS123\"/></n:NFSe>", Servico.NFSeConsultarNfse)]
        [InlineData(Servicos.NFSeConsultarPorRps,
            "<DPS xmlns=\"" + Ns + "\"><infDPS Id=\"DPS123\"/></DPS>", Servico.NFSeConsultarNfsePorRps)]
        [InlineData(Servicos.NFSeCancelar,
            "<pedRegEvento xmlns=\"" + Ns + "\"><infPedReg Id=\"PRE123\"><tpAmb>2</tpAmb><chNFSe>123</chNFSe><e101101><xDesc>TESTE</xDesc></e101101></infPedReg></pedRegEvento>", Servico.NFSeCancelarNfse)]
        [InlineData(Servicos.NFSeRecepcionarEventosDiversos,
            "<pedRegEvento xmlns=\"" + Ns + "\"><infPedReg Id=\"PRE123\"><tpAmb>2</tpAmb><chNFSe>123</chNFSe><e202201/></infPedReg></pedRegEvento>", Servico.NFSeRecepcionarEventosDiversos)]
        [InlineData(Servicos.NFSeConsultarEventosDiversos,
            "<consPedRegEvento xmlns=\"" + Ns + "\"><infConsPedRegEvento><chNFSe>123</chNFSe><tipoEvento>101101</tipoEvento><numSeqEvento>1</numSeqEvento></infConsPedRegEvento></consPedRegEvento>", Servico.NFSeConsultarEventosDiversos)]
        [InlineData(Servicos.NFSeConsultarEventosNFSeChaveAcesso,
            "<consultaEventosNFSeChaveAcesso><ChaveNFSe>123</ChaveNFSe></consultaEventosNFSeChaveAcesso>", Servico.NFSeConsultarEventosNFSeChaveAcesso)]
        [InlineData(Servicos.NFSeConsultarEventosNFSeChaveAcesso,
            "<consultaEventosNFSeChaveAcesso xmlns=\"" + Ns + "\"><ChaveNFSe>123</ChaveNFSe></consultaEventosNFSeChaveAcesso>", Servico.NFSeConsultarEventosNFSeChaveAcesso)]
        [InlineData(Servicos.NFSeConsultarEventosNFSeChaveAcesso,
            "<n:consultaEventosNFSeChaveAcesso xmlns:n=\"" + Ns + "\"><n:ChaveNFSe>123</n:ChaveNFSe></n:consultaEventosNFSeChaveAcesso>", Servico.NFSeConsultarEventosNFSeChaveAcesso)]
        [InlineData(Servicos.NFSeConsultarDistribuicaoNFSeNSU,
            "<distribuicaoNFSe><NSU>1</NSU></distribuicaoNFSe>", Servico.NFSeConsultarDistribuicaoNFSeNSU)]
        [InlineData(Servicos.NFSeConsultarDistribuicaoNFSeNSU,
            "<distribuicaoNFSe xmlns=\"" + Ns + "\"><NSU>1</NSU></distribuicaoNFSe>", Servico.NFSeConsultarDistribuicaoNFSeNSU)]
        [InlineData(Servicos.NFSeConsultarDistribuicaoNFSeNSU,
            "<n:distribuicaoNFSe xmlns:n=\"" + Ns + "\"><n:NSU>1</n:NSU></n:distribuicaoNFSe>", Servico.NFSeConsultarDistribuicaoNFSeNSU)]
        public void EncaminhaConsultaCancelamentoEEventoPelaEstruturaEServico(Servicos operacao, string xml, Servico servico)
        {
            var empresa = new Empresa { UnidadeFederativaCodigo = 3550308, AmbienteCodigo = 2 };
            var resultado = ResolucaoCentralizadaNFSe.ResolverOperacao(CriarXml(xml), operacao, empresa, null);

            Assert.Equal(servico, resultado.Servico);
            Assert.Equal(PadraoNFSe.NACIONAL, resultado.Padrao);
            Assert.Equal(1001058, resultado.CodigoAutorizador);
        }

        [Fact]
        public void PreservaConsultaMunicipalERejeitaDpsNoPedidoDeSubstituicao()
        {
            var empresa = new Empresa { UnidadeFederativaCodigo = 3550308, AmbienteCodigo = 2 };
            var pedido = CriarXml("<PedidoConsultaNFe xmlns=\"http://www.prefeitura.sp.gov.br/nfe\"><Cabecalho Versao=\"1\"/>" +
                "<Detalhe><ChaveNFe><NumeroNFe>12345678901234567890123456789012345678901234567890</NumeroNFe></ChaveNFe></Detalhe></PedidoConsultaNFe>");
            var resultado = ResolucaoCentralizadaNFSe.ResolverOperacao(pedido, Servicos.NFSeConsultar, empresa, null);
            Assert.Equal(PadraoNFSe.PAULISTANA, resultado.Padrao);

            var dps = CriarXml(NFSeNacionalTestContext.Dps);
            var erro = Assert.Throws<System.InvalidOperationException>(() =>
                ResolucaoCentralizadaNFSe.ResolverOperacao(dps, Servicos.NFSeSubstituirNfse, empresa, null, Servico.NFSeSubstituirNfse));
            Assert.Contains("incompatível", erro.Message);
        }

        [Fact]
        public void UsaInstrucaoNacionalSomenteQuandoErpIndicaODestinoCompartilhado()
        {
            var empresa = new Empresa { UnidadeFederativaCodigo = 4303905, AmbienteCodigo = 2 };
            var xml = CriarXml(NFSeNacionalTestContext.Dps);
            var legado = ResolucaoCentralizadaNFSe.ResolverOperacao(xml, Servicos.NFSeRecepcionarLoteRps, empresa, null);
            Assert.Equal(PadraoNFSe.GIF, legado.Padrao);
            Assert.Equal(4303905, legado.CodigoAutorizador);

            xml = CriarXml("<?uninfe-nfse nacional?>" + NFSeNacionalTestContext.Dps);
            var nacional = ResolucaoCentralizadaNFSe.ResolverOperacao(xml, Servicos.NFSeRecepcionarLoteRps, empresa, null);
            Assert.Equal(PadraoNFSe.NACIONAL, nacional.Padrao);
            Assert.Equal(1001058, nacional.CodigoAutorizador);
            Assert.IsType<XmlElement>(xml.FirstChild);
        }

        [Theory]
        [InlineData(PadraoNFSe.DSF, "<ns1:ConsultaSeqRps xmlns:ns1=\"urn:dsf\"><Cabecalho Versao=\"1.00\" /></ns1:ConsultaSeqRps>", 0, Servico.NFSeConsultarSequenciaLoteNotaRPS)]
        [InlineData(PadraoNFSe.PAULISTANA, "<p1:PedidoInformacoesLote xmlns:p1=\"http://www.prefeitura.sp.gov.br/nfe\"><Cabecalho Versao=\"1\" /></p1:PedidoInformacoesLote>", 3550308, Servico.NFSeConsultaInformacoesLote)]
        [InlineData(PadraoNFSe.GIF, "<pedRegEvento versao=\"1.01\"><infPedReg /></pedRegEvento>", 0, Servico.NFSeCancelarNfse)]
        [InlineData(PadraoNFSe.GIF, "<pedCancelaNFSe><CNPJ>1</CNPJ></pedCancelaNFSe>", 0, Servico.NFSeCancelarNotaFiscal)]
        [InlineData(PadraoNFSe.DSF, "<ns1:ReqConsultaNotas xmlns:ns1=\"urn:dsf\"><Cabecalho Versao=\"1.00\" /></ns1:ReqConsultaNotas>", 0, Servico.NFSeConsultarNotaValida)]
        [InlineData(PadraoNFSe.SMARAPD, "<EnviarLoteRpsSincronoEnvio xmlns=\"http://www.abrasf.org.br/nfse.xsd\"><LoteRps versao=\"2.04\" /></EnviarLoteRpsSincronoEnvio>", 0, Servico.NFSeRecepcionarLoteRpsSincrono)]
        [InlineData(PadraoNFSe.SMARAPD, "<EnviarLoteRpsSincronoEnvio xmlns=\"http://www.abrasf.org.br/nfse.xsd\"><LoteRps versao=\"2.04\" /></EnviarLoteRpsSincronoEnvio>", 2111300, Servico.NFSeRecepcionarLoteRps)]
        [InlineData(PadraoNFSe.FIORILLI, "<ConsultarNfseEnvio versao=\"1.01\"><Prestador /></ConsultarNfseEnvio>", 0, Servico.NFSeConsultarNfse)]
        [InlineData(PadraoNFSe.SIGCORP, "<ConsultarRpsServicoPrestadoEnvio><numero_rps>1</numero_rps></ConsultarRpsServicoPrestadoEnvio>", 4113700, Servico.NFSeConsultarNfsePorRps)]
        [InlineData(PadraoNFSe.WEBFISCO, "<CancelaNfe><pass>TESTE</pass></CancelaNfe>", 3518602, Servico.NFSeCancelarNfse)]
        [InlineData(PadraoNFSe.GIF, "<pedConsultaTrans><CNPJ>1</CNPJ></pedConsultaTrans>", 0, Servico.NFSeConsultarNotaFiscal)]
        public void DeveResolverServicoUsadoPelasTasksNFSe(PadraoNFSe padraoNFSe, string conteudoXML, int codigoMunicipio, Servico servicoEsperado)
        {
            var xml = CriarXml(conteudoXML);
            var resolucao = ResolucaoCentralizadaNFSe.Resolver(xml, padraoNFSe, codigoMunicipio);

            Assert.False(string.IsNullOrWhiteSpace(resolucao.Versao));
            Assert.Equal(servicoEsperado, resolucao.Servico);
        }

        [Theory]
        [InlineData(TipoAmbiente.Producao, Servico.NFSeEnvioLoteRps)]
        [InlineData(TipoAmbiente.Homologacao, Servico.NFSeTesteEnvioLoteRps)]
        public void DeveResolverEnvioPaulistanaConformeAmbiente(TipoAmbiente tipoAmbiente, Servico servicoEsperado)
        {
            const string conteudoXML = "<PedidoEnvioLoteRPS xmlns=\"http://www.prefeitura.sp.gov.br/nfe\"><Cabecalho Versao=\"1\" /><RPS /></PedidoEnvioLoteRPS>";
            var xml = CriarXml(conteudoXML);
            var resolucao = ResolucaoCentralizadaNFSe.Resolver(xml, PadraoNFSe.PAULISTANA, 3550308, tipoAmbiente);

            Assert.Equal("1.00", resolucao.Versao);
            Assert.Equal(servicoEsperado, resolucao.Servico);
        }

        [Theory]
        [InlineData("<ConsultarDpsDisponivelEnvio xmlns=\"http://www.sped.fazenda.gov.br/nfse\"><IM>1</IM></ConsultarDpsDisponivelEnvio>", "1.01")]
        [InlineData("<ConsultarRpsDisponivelEnvio xmlns=\"http://www.abrasf.org.br/nfse.xsd\"><Pedido /></ConsultarRpsDisponivelEnvio>", "2.04")]
        public void DeveUsarVersaoConfiguradaNaConsultaRpsDisponivelISSNET(string conteudoXML, string versaoEsperada)
        {
            var xml = CriarXml(conteudoXML);

            var versao = ResolucaoCentralizadaNFSe.DefinirVersao(xml, PadraoNFSe.ISSNET, 0);

            Assert.Equal(versaoEsperada, versao);
        }

        [Fact]
        public void DeveUsarVersaoConfiguradaParaSmarapd3530607()
        {
            var xml = CriarXml("<ConsultarNfseRpsEnvio xmlns=\"http://www.abrasf.org.br/nfse.xsd\"><Prestador /><IdentificacaoRps /></ConsultarNfseRpsEnvio>");

            var versao = ResolucaoCentralizadaNFSe.DefinirVersao(xml, PadraoNFSe.SMARAPD, 3530607);

            Assert.Equal("2.03", versao);
        }

        private static XmlDocument CriarXml(string conteudoXML)
        {
            var xml = new XmlDocument();
            xml.LoadXml(conteudoXML);

            return xml;
        }
    }
}
