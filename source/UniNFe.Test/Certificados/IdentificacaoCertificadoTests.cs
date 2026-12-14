using NFe.Settings;
using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Xunit;

namespace UniNFe.Test.Certificados
{
    public class IdentificacaoCertificadoTests
    {
        [Theory]
        [InlineData("123.456.789-09", true)]
        [InlineData("123.456.789-00", false)]
        [InlineData("11.222.333/0001-81", false)]
        public void CertificadoPessoaFisicaUsaCpfDoTitular(string documento, bool esperado)
        {
            const string assunto = "CN=PRODUTOR TESTE:12345678909, OU=11222333000181, OU=Certificado Digital PF, O=ICP-Brasil";

            Assert.Equal(esperado, new ConfiguracaoApp().EhIgualDocumento(assunto, documento));
        }

        [Theory]
        [InlineData("CN=EMPRESA TESTE:11222333000181+OU=UNIDADE DE DEMONSTRACAO FISCAL:12345678909, O=EMPRESA TESTE", " + OU=")]
        [InlineData("CN=EMPRESA TESTE:11222333000181, CN=DEPARTAMENTO TESTE:12345678909, O=EMPRESA TESTE", ", CN=")]
        public void UsaDocumentoDoNomePrincipalDoCertificado(string nomeDistinto, string separador)
        {
            using (var rsa = RSA.Create(2048))
            {
                var requisicao = new CertificateRequest(new X500DistinguishedName(nomeDistinto), rsa,
                    HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                var agora = DateTimeOffset.UtcNow;

                using (var certificado = requisicao.CreateSelfSigned(agora.AddMinutes(-1), agora.AddMinutes(1)))
                {
                    var assunto = certificado.Subject;
                    var configuracao = new ConfiguracaoApp();

                    Assert.Contains(separador, assunto);
                    Assert.Equal("EMPRESA TESTE:11222333000181", certificado.GetNameInfo(X509NameType.SimpleName, false));
                    Assert.True(configuracao.EhIgualDocumento(assunto, "11.222.333/0001-81"));
                    Assert.False(configuracao.EhIgualDocumento(assunto, "123.456.789-09"));
                }
            }
        }

        [Theory]
        [InlineData("OU=11222333000181, CN=\"PRODUTOR, TESTE:1234567890\"", "012.345.678-90", true)]
        [InlineData("CN=\"PRODUTOR + TESTE:12345678909\", OU=11222333000181", "123.456.789-09", true)]
        [InlineData("OU=\"UNIDADE, CN=OUTRO TITULAR:98765432100\", CN=PRODUTOR TESTE:12345678909", "98765432100", false)]
        [InlineData("CN=EMPRESA TESTE:11222333000181, OU=98765432000100", "11.222.333/0002-62", true)]
        [InlineData("CN=EMPRESA TESTE:11222333000181, OU=98765432000100", "98.765.432/0001-00", false)]
        [InlineData("CN=EMPRESA TESTE:AB123CD4000155", "AB.123.CD4/0002-36", true)]
        [InlineData("CN=EMPRESA TESTE, CN=DEPARTAMENTO TESTE:12345678909, OU=11222333000181", "11.222.333/0001-81", true)]
        [InlineData("CN=EMPRESA TESTE, CN=DEPARTAMENTO TESTE:12345678909, OU=11222333000181", "123.456.789-09", false)]
        [InlineData("CN=EMPRESA TESTE 11222333000181", "11.222.333/0002-62", true)]
        [InlineData("CN=PRODUTOR TESTE 12345678909", "123.456.789-09", true)]
        [InlineData("12345678909", "123.456.789-09", true)]
        public void ComparaDocumentoEmFormatosDeCertificadoSuportados(string assunto, string documento, bool esperado)
        {
            Assert.Equal(esperado, new ConfiguracaoApp().EhIgualDocumento(assunto, documento));
        }
    }
}
