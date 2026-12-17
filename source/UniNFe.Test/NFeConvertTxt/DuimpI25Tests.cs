using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml;
using NFe.ConvertTxt;
using Xunit;

namespace UniNFe.Test.NFeConvertTxt
{
    [Collection("NFeConvertTxt")]
    public sealed class DuimpI25Tests
    {
        [Theory]
        [InlineData("I25||1|FAB|", null, "1", null)]
        [InlineData("I25||12345|FAB|||", null, "12345", null)]
        [InlineData("I25|7|1|FAB|1.25|12345678901234567890|", "7", "1", "12345678901234567890")]
        public void I25DeveOmitirCamposVaziosEPreservarOsPreenchidos(
            string adicao, string numeroEsperado, string sequencialEsperado, string drawbackEsperado)
        {
            using (var arquivo = ArquivoComI25(adicao))
            {
                var resultado = ConverterLegado(arquivo.Caminho);
                Assert.True(resultado.Sucesso, resultado.MensagemErro);

                var geradorLegado = new NFeW { cMensagemErro = string.Empty };
                typeof(NFeW).GetMethod("GerarXmlLegado", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(geradorLegado, new object[] { resultado.Nota, null, arquivo.Caminho });
                var xmlLegado = new XmlDocument();
                xmlLegado.LoadXml(geradorLegado.XMLString);
                var adicaoLegada = xmlLegado.SelectSingleNode(
                    "//*[local-name()='det']/*[local-name()='prod']/*[local-name()='DI']/*[local-name()='adi']");
                Assert.NotNull(adicaoLegada);
                Assert.Equal(numeroEsperado, adicaoLegada.SelectSingleNode("*[local-name()='nAdicao']")?.InnerText);
                Assert.Equal(sequencialEsperado, adicaoLegada.SelectSingleNode("*[local-name()='nSeqAdic']")?.InnerText);
                Assert.Equal("FAB", adicaoLegada.SelectSingleNode("*[local-name()='cFabricante']")?.InnerText);
                Assert.Equal(drawbackEsperado, adicaoLegada.SelectSingleNode("*[local-name()='nDraw']")?.InnerText);
                Assert.Equal(adicao.Contains("1.25") ? "1.25" : null,
                    adicaoLegada.SelectSingleNode("*[local-name()='vDescDI']")?.InnerText);
            }
        }

        [Theory]
        [InlineData("I25|0|1|FAB|||", "nAdicao")]
        [InlineData("I25||0|FAB|||", "nSeqAdic")]
        [InlineData("I25|||FAB|||", "nSeqAdic")]
        [InlineData("I25||1||||", "cFabricante")]
        [InlineData("I25||||||", "nSeqAdic")]
        [InlineData("I25|1000|1|FAB|||", "nAdicao")]
        [InlineData("I25||100000|FAB|||", "nSeqAdic")]
        [InlineData("I25||1|FAB||123456789012345678901|", "nDraw")]
        public void I25DeveCriticarCamposObrigatoriosOuForaDoLimite(string adicao, string campo)
        {
            using (var arquivo = ArquivoComI25(adicao))
            {
                var resultado = ConverterLegado(arquivo.Caminho);
                Assert.False(resultado.Sucesso);
                Assert.Contains(campo, resultado.MensagemErro);
            }
        }

        private static (bool Sucesso, string MensagemErro, NFe.ConvertTxt.NFe Nota) ConverterLegado(string caminho)
        {
            var conversor = new ConversaoTXT();
            var tipo = typeof(ConversaoTXT);
            var carregar = tipo.GetMethod("CarregarArquivo", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.True((bool)carregar.Invoke(conversor, new object[] { caminho }), conversor.cMensagemErro);
            var conteudo = (Dictionary<int, List<string>>)tipo.GetField("xConteudoArquivo", BindingFlags.Instance | BindingFlags.NonPublic)
                .GetValue(conversor);
            var nota = new NFe.ConvertTxt.NFe();
            tipo.GetField("NFe", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(conversor, nota);
            var processar = tipo.GetMethod("ProcessarRegistros", BindingFlags.Instance | BindingFlags.NonPublic);
            foreach (var registros in conteudo.Values)
            {
                var houveErro = (bool)processar.Invoke(conversor, new object[] { registros });
                if (houveErro) return (false, conversor.cMensagemErro, nota);
            }
            return (string.IsNullOrEmpty(conversor.cMensagemErro), conversor.cMensagemErro, nota);
        }

        private static ArquivoTemporario ArquivoComI25(string adicao)
        {
            var origem = Path.Combine(AppContext.BaseDirectory, "NFeConvertTxt", "Fixtures", "Regressions",
                "000047246-importacao-quatro-itens-nfe.txt");
            var linhas = File.ReadAllLines(origem);
            var indice = Array.FindIndex(linhas, linha => linha.StartsWith("I25|", StringComparison.Ordinal));
            Assert.True(indice >= 0);
            linhas[indice] = adicao;
            var caminho = Path.Combine(Path.GetTempPath(), "UniNFe.Test", "NFeConvertTxt",
                Guid.NewGuid().ToString("N") + "-nfe.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(caminho));
            File.WriteAllLines(caminho, linhas);
            return new ArquivoTemporario(caminho);
        }

        private sealed class ArquivoTemporario : IDisposable
        {
            public ArquivoTemporario(string caminho) { Caminho = caminho; }
            public string Caminho { get; }
            public void Dispose() { File.Delete(Caminho); }
        }
    }
}
