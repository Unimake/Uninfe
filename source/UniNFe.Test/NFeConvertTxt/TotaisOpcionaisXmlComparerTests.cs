using Xunit;

namespace UniNFe.Test.NFeConvertTxt
{
    public sealed class TotaisOpcionaisXmlComparerTests
    {
        private static string Xml(string grupos) =>
            "<NFe><infNFe><total><IBSCBSTot><vBCIBSCBS>0.00</vBCIBSCBS>" +
            grupos + "</IBSCBSTot></total></infNFe></NFe>";

        [Fact]
        public void IgnoraSomenteGrupoIbsZeradoCriadoPeloLegadoSemSegmento()
        {
            var legado = Xml("<gIBS><gIBSUF><vDif>0.00</vDif></gIBSUF><vIBS>0.00</vIBS></gIBS>");
            Assert.Null(NFeConvertTxtXmlComparer.CompararComTotaisOpcionais(legado, Xml(""), new[] { "W34|0.00|" }));
            Assert.NotNull(NFeConvertTxtXmlComparer.CompararComTotaisOpcionais(legado, Xml(""), new[] { "W36|0.00|0.00|0.00|" }));
        }

        [Fact]
        public void NaoIgnoraGrupoNaoInformadoComValorDiferenteDeZero()
        {
            var legado = Xml("<gCBS><vCBS>1.00</vCBS></gCBS>");
            Assert.NotNull(NFeConvertTxtXmlComparer.CompararComTotaisOpcionais(legado, Xml(""), new[] { "W34|0.00|" }));
        }

        [Fact]
        public void IgnoraCbsZeradaDoLegadoSomenteSemW50()
        {
            var legado = Xml("<gCBS><vCBS>0.00</vCBS></gCBS>");
            Assert.Null(NFeConvertTxtXmlComparer.CompararComTotaisOpcionais(legado, Xml(""), new[] { "W34|0.00|" }));
            Assert.NotNull(NFeConvertTxtXmlComparer.CompararComTotaisOpcionais(
                legado, Xml(""), new[] { "W50|0.00|0.00|0.00|0.00|0.00|" }));
        }

        [Theory]
        [InlineData("gMono", "vIBSMono", "W57|0.00|0.00|0.00|0.00|0.00|0.00|")]
        [InlineData("gEstornoCred", "vIBSEstCred", "W59e|0.00|0.00|")]
        [InlineData("gEstornoCred", "vIBSEstCred", "W59e||0.00|")]
        [InlineData("gEstornoCred", "vIBSEstCred", "W59e|0.00||")]
        public void AceitaGrupoExplicitamenteZeradoSomenteQuandoSegmentoExiste(string grupo, string campo, string segmento)
        {
            var novo = Xml("<" + grupo + "><" + campo + ">0.00</" + campo + "></" + grupo + ">");
            Assert.Null(NFeConvertTxtXmlComparer.CompararComTotaisOpcionais(Xml(""), novo, new[] { segmento }));
            Assert.NotNull(NFeConvertTxtXmlComparer.CompararComTotaisOpcionais(Xml(""), novo, new[] { "W34|0.00|" }));
        }

        [Fact]
        public void ContinuaDetectandoDiferencasForaDosGruposOpcionais()
        {
            var legado = Xml("<gIBS><vIBS>0.00</vIBS></gIBS>");
            var novo = Xml("").Replace("<vBCIBSCBS>0.00</vBCIBSCBS>", "<vBCIBSCBS>1.00</vBCIBSCBS>");
            Assert.NotNull(NFeConvertTxtXmlComparer.CompararComTotaisOpcionais(legado, novo, new[] { "W34|0.00|" }));
        }

        [Fact]
        public void NaoIgnoraZeroGeradoQuandoSegmentoInformouValorNaoZerado()
        {
            var novo = Xml("<gMono><vIBSMono>0.00</vIBSMono></gMono>");
            Assert.NotNull(NFeConvertTxtXmlComparer.CompararComTotaisOpcionais(
                Xml(""), novo, new[] { "W57|1.00|0.00|0.00|0.00|0.00|0.00|" }));
        }

        [Theory]
        [InlineData("W59e|||")]
        [InlineData("W59e|1.00|0.00|")]
        public void NaoIgnoraEstornoZeradoSemZeroExplicitamenteInformado(string segmento)
        {
            var novo = Xml("<gEstornoCred><vIBSEstCred>0.00</vIBSEstCred><vCBSEstCred>0.00</vCBSEstCred></gEstornoCred>");
            Assert.NotNull(NFeConvertTxtXmlComparer.CompararComTotaisOpcionais(Xml(""), novo, new[] { segmento }));
        }
    }
}
