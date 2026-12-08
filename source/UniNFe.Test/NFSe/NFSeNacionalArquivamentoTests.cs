using System;
using System.IO;
using System.Threading.Tasks;
using NFe.Components;
using Xunit;

namespace UniNFe.Test.NFSe
{
    [Collection("NFSe Nacional Serial")]
    public class NFSeNacionalArquivamentoTests
    {
        private readonly NFSeNacionalTestFixture fixture;

        public NFSeNacionalArquivamentoTests(NFSeNacionalTestFixture fixture)
        {
            this.fixture = fixture;
        }

        [Fact]
        public void DeveArquivarNfseMesmoSeFalharAoRemoverArquivoFtp()
        {
            using (var contexto = new NFSeNacionalTestContext())
            {
                var arquivoFtp = Path.ChangeExtension(contexto.ArquivoRetorno, ".ftp");
                using (File.Open(arquivoFtp, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
                {
                    fixture.Executar(contexto);
                    Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoRetorno));
                    Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoAutorizado));
                    Assert.True(File.Exists(contexto.ArquivoRetornoErro));
                    Assert.False(File.Exists(contexto.ArquivoEnvio));

                    var log = contexto.LerLogs();
                    var gravacao = "XML autorizado gravado em Enviados. cStat=100, ArquivoAutorizado=" + contexto.ArquivoAutorizado;
                    var falhaFtp = "Falha ao remover o arquivo de erro do FTP. ArquivoLocal=" + contexto.ArquivoRetorno;
                    Assert.Contains(gravacao, log);
                    Assert.Contains(falhaFtp, log);
                    Assert.Contains("ArquivoErroFTP=" + arquivoFtp, log);
                    Assert.Contains("ExcecaoCompleta|System.IO.IOException", log);
                    Assert.True(log.IndexOf(falhaFtp, StringComparison.Ordinal) < log.IndexOf(gravacao, StringComparison.Ordinal));
                }
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task DeveArquivarNfseEnquantoLogEstaBloqueado(bool bloquearArquivoFtp)
        {
            using (var contexto = new NFSeNacionalTestContext())
            using (var bloqueioFtp = bloquearArquivoFtp
                ? File.Open(Path.ChangeExtension(contexto.ArquivoRetorno, ".ftp"), FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None)
                : null)
            {
                Functions.WriteLog("Preparação", false, true, contexto.Empresa.CNPJ + "_" + contexto.Empresa.Servico);
                var arquivoLog = Directory.GetFiles(Propriedade.PastaLog, "*.log")[0];
                Task processamento = null;
                try
                {
                    using (File.Open(arquivoLog, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                    {
                        processamento = Task.Run(() => fixture.Executar(contexto));
                        Assert.True(fixture.AguardarArquivo(contexto.ArquivoAutorizado, TimeSpan.FromSeconds(10)));
                    }
                }
                finally
                {
                    if (processamento != null)
                    {
                        await processamento;
                    }
                }

                Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoAutorizado));
            }
        }

        [Fact]
        public void DeveRegistrarPastaEnviadosNaoConfiguradaEGravarRetorno()
        {
            using (var contexto = new NFSeNacionalTestContext())
            {
                contexto.Empresa.PastaXmlEnviado = string.Empty;

                fixture.Executar(contexto);

                Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoRetorno));
                Assert.False(File.Exists(contexto.ArquivoAutorizado));
                Assert.False(File.Exists(contexto.ArquivoRetornoErro));
                Assert.False(File.Exists(contexto.ArquivoEnvio));
                var log = contexto.LerLogs();
                Assert.Contains("pasta Enviados (PastaXmlEnviado) não está configurada", log);
                Assert.Contains("ArquivoEntrada=" + contexto.ArquivoEnvio, log);
                Assert.Contains("ArquivoRetorno=" + contexto.ArquivoRetorno, log);
            }
        }

        [Fact]
        public void DeveRegistrarDestinoEExcecaoQuandoFalharAGravacaoEmEnviados()
        {
            using (var contexto = new NFSeNacionalTestContext())
            {
                File.WriteAllText(contexto.Empresa.PastaXmlEnviado, "DIRETORIO INDISPONIVEL");

                fixture.Executar(contexto);

                Assert.Equal(NFSeNacionalTestContext.XmlAutorizado, File.ReadAllText(contexto.ArquivoRetorno));
                Assert.False(File.Exists(contexto.ArquivoAutorizado));
                Assert.False(File.Exists(contexto.ArquivoRetornoErro));
                Assert.False(File.Exists(contexto.ArquivoEnvio));
                var log = contexto.LerLogs();
                Assert.Contains("Erro ao salvar o XML da NFSe autorizado", log);
                Assert.Contains("ArquivoAutorizado=" + contexto.ArquivoAutorizado, log);
                Assert.Contains("ExcecaoCompleta|System.IO.", log);
            }
        }
    }
}
