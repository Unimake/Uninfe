using NFe.Service;
using System;
using System.IO;
using UniNFe.Test.Abstractions;
using Unimake.Business.DFe.Servicos;
using Unimake.Business.DFe.Utility;
using Unimake.Business.DFe.Xml.NFe;
using Xunit;

namespace UniNFe.Test.Autorizacao
{
    [Collection("NFe Eventos Serial")]
    public class NFeEventoEConfTxtTests : TaskTestFixtureBase
    {
        [Theory]
        [InlineData("2026-12-01|22:09:07-03:00", "01", "", "", true)]
        [InlineData("2026-12-01|22:09:07-05:00", "01", "", "", true)]
        [InlineData("2026-12-01T22:09:07-03:00", "03", "01", "TESTE01", true)]
        [InlineData("2026-12-01T22:09:07-03:00", "01", "", "", false)]
        public void ConvertePedidoEConfEDesserializaXmlGerado(string dataHoraTxt, string meioPagamento, string bandeira, string autorizacao, bool comDadosOpcionais)
        {
            const string chave = "51261200000000000191550010000000011000000011";
            const string cnpj = "00000000000191";
            var dataHoraXml = dataHoraTxt.Replace('|', 'T');
            using (var contexto = new NFeEventosProxyTestContext("<pedido/>", 51))
            {
                var arquivoTxt = Path.Combine(contexto.Empresa.PastaValidar, "econf-ped-eve.txt");
                var indicador = comDadosOpcionais ? "0" : "";
                var cnpjPagamento = comDadosOpcionais ? cnpj : "";
                var uf = comDadosOpcionais ? "MT" : "";
                File.WriteAllLines(arquivoTxt, new[]
                {
                    "IdLote|1|", "evento|1|", $"Id|ID110750{chave}01|", "cOrgao|92|", "tpAmb|2|",
                    $"CNPJ|{cnpj}|", $"chNfe|{chave}|", $"dhEvento|{dataHoraTxt}|",
                    "tpEvento|110750|", "nSeqEvento|1|", "verEvento|1.00|", "descEvento|ECONF|", "verAplic|TESTE|",
                    "detPag|1|", $"detPag.indPag|{indicador}|", $"detPag.tPag|{meioPagamento}|", "detPag.vPag|70.00|",
                    "detPag.dPag|2026-12-01|", $"detPag.CNPJPag|{cnpjPagamento}|", $"detPag.UFPag|{uf}|",
                    $"detPag.CNPJIF|{cnpjPagamento}|", $"detPag.tBand|{bandeira}|", $"detPag.CAut|{autorizacao}|",
                    $"detPag.CNPJReceb|{cnpjPagamento}|", $"detPag.UFReceb|{uf}|"
                });

                ExecutarEmThread("0", () => new TaskNFeEventos(arquivoTxt).Execute());

                var xml = CarregarXml(Path.ChangeExtension(arquivoTxt, ".xml"));
                var pagamento = Assert.IsType<DetEventoConciliacaoFinanceira>(
                    Assert.Single(XMLUtility.Deserializar<EnvEvento>(xml).Evento).InfEvento.DetEvento);
                var detalhe = Assert.Single(pagamento.DetPag);

                Assert.Equal(dataHoraXml, xml.GetElementsByTagName("dhEvento")[0].InnerText);
                Assert.Equal(comDadosOpcionais ? (IndicadorPagamento?)IndicadorPagamento.PagamentoVista : null, detalhe.IndPag);
                if (!comDadosOpcionais)
                {
                    foreach (var tag in new[] { "indPag", "CNPJPag", "UFPag", "CNPJIF", "CNPJReceb", "UFReceb" })
                    {
                        Assert.Empty(xml.GetElementsByTagName(tag));
                    }
                }
                Assert.Equal(70d, detalhe.VPag);
                Assert.Equal(new DateTime(2026, 12, 1), detalhe.DPag);
                if (bandeira.Length == 0)
                {
                    Assert.Empty(xml.GetElementsByTagName("tBand"));
                    Assert.Empty(xml.GetElementsByTagName("cAut"));
                    Assert.Null(detalhe.TBand);
                }
                else
                {
                    Assert.Equal(BandeiraOperadoraCartao.Visa, detalhe.TBand);
                    Assert.Equal(autorizacao, detalhe.CAut);
                }
            }
        }

        [Theory]
        [InlineData("", "", "detPag.tBand|01\r\ndetPag.CAut|TESTE01", "CNPJPag e UFPag")]
        [InlineData("", "", "detPag.CNPJIF|00000000000191", "CNPJPag e UFPag")]
        [InlineData("00000000000191", "", "", "CNPJPag e UFPag")]
        [InlineData("", "MT", "", "CNPJPag e UFPag")]
        [InlineData("", "", "detPag.CNPJReceb|00000000000191", "CNPJReceb e UFReceb")]
        [InlineData("", "", "detPag.UFReceb|MT", "CNPJReceb e UFReceb")]
        public void RejeitaGrupoDePagamentoOuRecebimentoIncompleto(string cnpjPag, string ufPag, string campos, string mensagem)
        {
            using (var contexto = new NFeEventosProxyTestContext("<pedido/>", 51))
            {
                const string chave = "51261200000000000191550010000000011000000011";
                var arquivoTxt = Path.Combine(contexto.Empresa.PastaValidar, "econf-ped-eve.txt");
                File.WriteAllLines(arquivoTxt, new[]
                {
                    "IdLote|1", "evento|1", $"Id|ID110750{chave}01", "cOrgao|92", "tpAmb|2",
                    "CNPJ|00000000000191", $"chNfe|{chave}", "dhEvento|2026-12-01T22:09:07-03:00",
                    "tpEvento|110750", "nSeqEvento|1", "verEvento|1.00", "descEvento|ECONF", "verAplic|TESTE",
                    "detPag|1", "detPag.tPag|03", "detPag.vPag|70.00", "detPag.dPag|2026-12-01",
                    $"detPag.CNPJPag|{cnpjPag}", $"detPag.UFPag|{ufPag}", campos
                });

                ExecutarEmThread("0", () => new TaskNFeEventos(arquivoTxt).Execute());

                Assert.False(File.Exists(Path.ChangeExtension(arquivoTxt, ".xml")));
                var erro = File.ReadAllText(Path.Combine(contexto.PastaRetorno, "econf-eve.err"));
                Assert.Contains("Message|Informe " + mensagem + " juntos no grupo detPag do eConf.", erro);
            }
        }
    }
}
