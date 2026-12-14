using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Unimake.Business.DFe;
using Unimake.Business.DFe.Servicos;
using Unimake.Business.DFe.Utility;
using Unimake.Business.DFe.Xml;
using Unimake.Business.DFe.Xml.AACBS;
using Xunit;

namespace UniNFe.Test.AACBS
{
    public sealed class AACBSCompatibilidadeDominiosPacoteTests
    {
        private static readonly XNamespace Ns = AACBSModelosTests.Ns;

        // Valores esperados pelo contrato, independentes do parser e dos XSDs do pacote.
        private static readonly int[] OrigensDebitos = { 0, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 50, 51, 52, 53, 54, 55, 56 };
        private static readonly int[] OrigensCreditos = { 0, 20, 23, 32, 52 };
        private static readonly int[] Documentos = { 55, 57, 62, 63, 65, 66, 67, 83, 91, 92, 93, 97, 98 };
        private static readonly int[] OrigensInvalidas = { -1, 1, 19, 35, 49, 57, 999 };
        private static readonly int[] DocumentosInvalidos = { -1, 0, 54, 56, 64, 68, 94, 99, 999 };

        [TeoriaDominiosAtuaisAACBS]
        [InlineData(TipoConsultaAACBS.Debitos)]
        [InlineData(TipoConsultaAACBS.Creditos)]
        public void ArquivoEEnvelopeValidamDominiosAtuaisEPreservamCodigosNoRoundTrip(TipoConsultaAACBS familia)
        {
            var origens = familia == TipoConsultaAACBS.Debitos ? OrigensDebitos : OrigensCreditos;
            var esperados = origens.Select(origem => (Origem: origem, Documento: 55))
                .Concat(Documentos.Select(documento => (Origem: 0, Documento: documento))).ToArray();
            ValidarRoundTrip(familia, esperados);
        }

        [Theory]
        [InlineData(TipoConsultaAACBS.Debitos)]
        [InlineData(TipoConsultaAACBS.Creditos)]
        public void ArquivoEEnvelopeMantemApuracaoVaziaValida(TipoConsultaAACBS familia) =>
            ValidarRoundTrip(familia, Array.Empty<(int Origem, int Documento)>());

        private static void ValidarRoundTrip(TipoConsultaAACBS familia, (int Origem, int Documento)[] esperados)
        {
            var arquivo = CriarArquivo(familia, esperados);
            var envelope = EnveloparArquivo(arquivo);
            ValidarSchema(arquivo, esperado: true);
            ValidarSchema(envelope, esperado: true);

            var arquivoTipado = DesserializarArquivo(arquivo, familia);
            Assert.Equal(esperados, CodigosTipados(arquivoTipado));
            var arquivoRegenerado = XElement.Parse(arquivoTipado.GerarXML().OuterXml);
            ValidarSchema(arquivoRegenerado, esperado: true);
            ConferirCodigosXml(arquivoRegenerado, familia, esperados);

            var envelopeTipado = XMLUtility.Deserializar<RetBaixarArquivoRetorno>(envelope.ToString());
            XMLBase ramoTipado;
            if (familia == TipoConsultaAACBS.Debitos)
            {
                Assert.Null(envelopeTipado.ArquivoCreditos);
                ramoTipado = envelopeTipado.ArquivoDebitos;
            }
            else
            {
                Assert.Null(envelopeTipado.ArquivoDebitos);
                ramoTipado = envelopeTipado.ArquivoCreditos;
            }
            Assert.Equal(esperados, CodigosTipados(ramoTipado));
            var envelopeRegenerado = XElement.Parse(envelopeTipado.GerarXML().OuterXml);
            ValidarSchema(envelopeRegenerado, esperado: true);
            ConferirCodigosXml(Assert.Single(envelopeRegenerado.Elements()), familia, esperados);
        }

        public static TheoryData<TipoConsultaAACBS, string, int> CodigosForaDoDominio()
        {
            var dados = new TheoryData<TipoConsultaAACBS, string, int>();
            foreach (var familia in new[] { TipoConsultaAACBS.Debitos, TipoConsultaAACBS.Creditos })
            {
                foreach (var origem in OrigensInvalidas)
                {
                    dados.Add(familia, "origem", origem);
                }
                foreach (var documento in DocumentosInvalidos)
                {
                    dados.Add(familia, "documento", documento);
                }
            }
            foreach (var origem in OrigensDebitos.Except(OrigensCreditos))
            {
                dados.Add(TipoConsultaAACBS.Creditos, "origem", origem);
            }
            return dados;
        }

        [TeoriaDominiosAtuaisAACBS]
        [MemberData(nameof(CodigosForaDoDominio))]
        public void ArquivoEEnvelopeRejeitamCodigoForaDoDominioMesmoAposItemValido(TipoConsultaAACBS familia, string campo, int codigo)
        {
            // Os dois itens-base são válidos também no pacote anterior. Só o campo alterado pode causar a rejeição.
            var arquivo = CriarArquivo(familia, (0, 55), (20, 57));
            Itens(arquivo, familia).Last().SetElementValue(Ns + campo, codigo);

            ValidarSchema(arquivo, esperado: false);
            ValidarSchema(EnveloparArquivo(arquivo), esperado: false);
        }

        private static XElement CriarArquivo(TipoConsultaAACBS familia, params (int Origem, int Documento)[] codigos)
        {
            var lista = NomeLista(familia);
            var caminho = AACBSModelosTests.Caminho(lista + "-0004-ret-ped-aacbs-baixar-arquivo.xml", true);
            var arquivo = new XElement(Assert.Single(XElement.Load(caminho).Elements()));
            var apuracao = arquivo.Element(Ns + "apuracao");
            apuracao.RemoveNodes();
            if (codigos.Length > 0)
            {
                var itens = codigos.Select((codigo, indice) => new XElement(Ns + "item",
                    new XElement(Ns + "origem", codigo.Origem),
                    new XElement(Ns + "documento", codigo.Documento),
                    new XElement(Ns + "chave", "CHAVE-SINTETICA-" + (indice + 1).ToString(CultureInfo.InvariantCulture)),
                    new XElement(Ns + "emissao", "2028-02-29T12:00:00Z"),
                    new XElement(Ns + "registro", "2028-02-29T12:00:00.0100+00:00"),
                    new XElement(Ns + "atualizacao", "2028-02-29T23:59:59.123456799-03:00"),
                    CriarCbs(familia)));
                apuracao.Add(new XElement(Ns + "item", new XElement(Ns + "pa", "02/2028"), new XElement(Ns + lista, itens)));
            }
            return arquivo;
        }

        private static XElement CriarCbs(TipoConsultaAACBS familia) =>
            new XElement(Ns + "cbs", new XElement(Ns + "apurado", 1.23m),
                familia == TipoConsultaAACBS.Debitos
                    ? new XElement(Ns + "saldoDevedor", 1.23m)
                    : new XElement(Ns + "apropriacao",
                        new XElement(Ns + "utilizacao",
                            new XElement(Ns + "naoUtilizado", new XElement(Ns + "saldoCredor", 0m)))));

        private static XElement EnveloparArquivo(XElement arquivo) =>
            new XElement(Ns + "retBaixarArquivoRetorno", new XAttribute("versao", "1.00"), new XElement(arquivo));

        private static string NomeLista(TipoConsultaAACBS familia) => familia.ToString().ToLowerInvariant();

        private static IEnumerable<XElement> Itens(XElement arquivo, TipoConsultaAACBS familia) =>
            arquivo.Element(Ns + "apuracao").Elements(Ns + "item").Elements(Ns + NomeLista(familia)).Elements(Ns + "item");

        private static void ConferirCodigosXml(XElement arquivo, TipoConsultaAACBS familia, (int Origem, int Documento)[] esperados)
        {
            Assert.Equal(Ns + ("retArquivo" + familia), arquivo.Name);
            Assert.Equal(esperados, Itens(arquivo, familia)
                .Select(item => ((int)item.Element(Ns + "origem"), (int)item.Element(Ns + "documento"))).ToArray());
        }

        private static XMLBase DesserializarArquivo(XElement arquivo, TipoConsultaAACBS familia) =>
            familia == TipoConsultaAACBS.Debitos
                ? (XMLBase)XMLUtility.Deserializar<RetArquivoDebitos>(arquivo.ToString())
                : XMLUtility.Deserializar<RetArquivoCreditos>(arquivo.ToString());

        private static (int Origem, int Documento)[] CodigosTipados(XMLBase arquivo)
        {
            Assert.NotNull(arquivo);
            if (arquivo is RetArquivoDebitos debitos)
            {
                return debitos.Apuracao.SelectMany(periodo => periodo.Debitos)
                    .Select(item => (item.Origem, item.Documento)).ToArray();
            }
            return Assert.IsType<RetArquivoCreditos>(arquivo).Apuracao.SelectMany(periodo => periodo.Creditos)
                .Select(item => (item.Origem, item.Documento)).ToArray();
        }

        private static void ValidarSchema(XElement elemento, bool esperado)
        {
            var documento = new XmlDocument { XmlResolver = null };
            documento.LoadXml(elemento.ToString());
            var validador = new ValidarSchema();
            validador.Validar(documento, "AACBS." + elemento.Name.LocalName + "_v1.00.xsd", Ns.NamespaceName);
            Assert.True(esperado == validador.Success, $"Validação inesperada de {elemento.Name.LocalName}. {validador.ErrorMessage}");
        }
    }
}
