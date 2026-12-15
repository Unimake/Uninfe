using NFe.Components;
using NFe.Settings;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using Unimake.Business.DFe.Servicos;

namespace NFe.Service.AACBS
{
    /// <summary>Vincula o tíquete à abertura local e os links emitidos ao mesmo contexto.</summary>
    internal sealed class AACBSContextoSolicitacao
    {
        internal const string ExtensaoOrigem = ".origem.xml";
        private readonly XElement origem;

        private AACBSContextoSolicitacao(XElement origem) => this.origem = origem;

        internal static AACBSContextoSolicitacao Capturar(Empresa empresa, Configuracao configuracao, string cnpjBase) =>
            new AACBSContextoSolicitacao(CriarOrigem(empresa.ObterIdentidadeTentativasAACBS(), cnpjBase,
                XmlConvert.ToString((int)configuracao.TipoAmbiente), Resumo(configuracao.ClientID, configuracao.ClientSecret)));

        private static XElement CriarOrigem(string empresa, string contribuinte, string ambiente, string credencial) =>
            new XElement("contextoAACBS",
                new XAttribute("versao", "1"),
                new XElement("empresa", empresa),
                new XElement("contribuinte", contribuinte),
                new XElement("ambiente", ambiente),
                new XElement("credencial", credencial));

        internal void GuardarOrigem(string registro, string familia, string tiquete = null)
        {
            var comprovante = ComTiquete(familia, tiquete);
            comprovante.SetAttributeValue("pedido", Path.GetFileNameWithoutExtension(registro));
            Gravar(Path.ChangeExtension(registro, ExtensaoOrigem), comprovante);
        }

        /// <summary>Confirma a origem antes de publicar um XML que permite avançar no fluxo.</summary>
        internal static void RegistrarRetorno(Empresa empresa, string registro, string retorno, bool abertura,
            bool exigeOrigem = false, string familiaAbertura = null)
        {
            XElement resultado;
            using (var texto = new StringReader(retorno))
            {
                resultado = LerXml(texto);
            }

            XNamespace ns = AACBSArquivos.NamespaceXml;
            var valor = (string)resultado.Element(ns + (abertura ? "tiqueteSolicitacao" : "urlAssinada"));
            if (string.IsNullOrEmpty(valor))
            {
                // O XML de erro da operação não permite iniciar outra etapa.
                return;
            }

            var comprovante = Ler(Path.ChangeExtension(registro, ExtensaoOrigem), exigirResumo: exigeOrigem);
            if (comprovante == null)
            {
                if (exigeOrigem)
                {
                    throw OrigemInvalida(abertura);
                }
                return;
            }

            var tiqueteOriginal = ValidarOrigem(empresa, registro, comprovante, abertura, exigeOrigem, familiaAbertura);
            if (abertura)
            {
                comprovante.SetElementValue("tiquete", CodificarTiquete(valor));
                RegistrarComprovante(CaminhoTiquete(empresa, valor), comprovante, abertura: true);
            }
            else
            {
                if (!XNode.DeepEquals(comprovante, Ler(CaminhoTiquete(empresa, tiqueteOriginal))))
                {
                    throw OrigemInvalida(abertura: false);
                }
                RegistrarComprovante(CaminhoLink(empresa, tiqueteOriginal, valor), comprovante, abertura: false);
            }
        }

        private static string ValidarOrigem(Empresa empresa, string registro, XElement comprovante, bool abertura,
            bool exigeOrigem, string familiaAbertura)
        {
            var pedido = (string)comprovante.Attribute("pedido");
            var identidade = empresa.ObterIdentidadeTentativasAACBS();
            var contribuinte = (string)comprovante.Element("contribuinte");
            var ambiente = (string)comprovante.Element("ambiente");
            var credencial = (string)comprovante.Element("credencial");
            var familia = (string)comprovante.Element("familia");
            var tiquete = AACBSRetornos.Utf8.GetString(Convert.FromBase64String((string)comprovante.Element("tiquete") ?? string.Empty));
            if (((exigeOrigem || pedido != null) && pedido != Path.GetFileNameWithoutExtension(registro)) ||
                contribuinte == null || contribuinte.Length != 8 || !contribuinte.All(c => c >= '0' && c <= '9') ||
                (ambiente != "1" && ambiente != "2") || credencial == null || credencial.Length != 64 ||
                !credencial.All(Uri.IsHexDigit) || string.IsNullOrEmpty(familia) ||
                (familiaAbertura != null && familia != familiaAbertura) || abertura != string.IsNullOrEmpty(tiquete))
            {
                throw OrigemInvalida(abertura);
            }

            comprovante.Attribute("pedido")?.Remove();
            var origemEsperada = new AACBSContextoSolicitacao(CriarOrigem(identidade, contribuinte, ambiente, credencial));
            if (!XNode.DeepEquals(comprovante, origemEsperada.ComTiquete(familia, tiquete)))
            {
                throw OrigemInvalida(abertura);
            }
            return tiquete;
        }

        private static AACBSFalha OrigemInvalida(bool abertura) =>
            new AACBSFalha("Contexto", "A comprovação de origem do resultado AACBS está ausente ou inválida.", abertura);

        /// <summary>Preserva o XML recebido, separado dos registros usados para avançar no fluxo.</summary>
        internal static string PreservarParaConciliacao(string registro, string retorno)
        {
            string origemLocal = null;
            try
            {
                origemLocal = File.ReadAllText(Path.ChangeExtension(registro, ExtensaoOrigem), AACBSRetornos.Utf8);
            }
            catch (FileNotFoundException) { }
            catch (DecoderFallbackException) { }

            // O diário de abertura é permanente, então o recibo continua localizável pelo mesmo identificador.
            var caminho = string.Equals(Path.GetExtension(registro), AACBSTentativa.ExtensaoAbertura, StringComparison.OrdinalIgnoreCase)
                ? Path.ChangeExtension(registro, AACBSTentativa.ExtensaoConciliacao)
                : Path.Combine(Path.GetDirectoryName(registro),
                    Resumo(Path.GetFileName(registro), retorno, origemLocal ?? string.Empty) + AACBSTentativa.ExtensaoConciliacao);
            if (origemLocal != null)
            {
                TFunctions.GravarRetornoLocal(Path.ChangeExtension(caminho, ExtensaoOrigem), origemLocal, atomico: true);
            }
            TFunctions.GravarRetornoLocal(caminho, retorno, atomico: true);
            return Path.GetFileName(caminho);
        }

        internal string Validar(Empresa empresa, string tiquete, string familia = null, string url = null)
        {
            var original = LerComprovante(CaminhoTiquete(empresa, tiquete));
            if (original == null)
            {
                throw new AACBSFalha("Contexto",
                    "Tíquete sem abertura local comprovada para esta empresa. Confira a origem da solicitação e o histórico AACBS.");
            }

            var familiaOriginal = (string)original.Element("familia");
            var esperado = ComTiquete(familia ?? familiaOriginal, tiquete);
            if (string.IsNullOrEmpty(familiaOriginal) || !XNode.DeepEquals(esperado, original))
            {
                throw new AACBSFalha("Contexto",
                    "O tíquete pertence a outro contexto AACBS. Confira a empresa, o contribuinte e a família da solicitação. Para retomar, restaure o ambiente e as credenciais da abertura.");
            }

            if (url != null && !XNode.DeepEquals(original, LerComprovante(CaminhoLink(empresa, tiquete, url))))
            {
                throw new AACBSFalha("Contexto",
                    "A URL assinada não foi registrada para este tíquete. Obtenha o link para a mesma solicitação e informe a URL integral.");
            }

            return familiaOriginal;
        }

        private XElement ComTiquete(string familia, string tiquete)
        {
            var comprovante = new XElement(origem);
            comprovante.Add(new XElement("familia", familia), new XElement("tiquete", CodificarTiquete(tiquete)));
            return comprovante;
        }

        private static string CodificarTiquete(string tiquete) =>
            Convert.ToBase64String(AACBSRetornos.Utf8.GetBytes(tiquete ?? string.Empty));

        private static void RegistrarComprovante(string caminho, XElement comprovante, bool abertura)
        {
            // Serializa a primeira gravação sem reatribuir comprovantes existentes a outro contexto.
            using (new FileStream(Path.ChangeExtension(caminho, ".lock"), FileMode.OpenOrCreate,
                FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose))
            {
                var existente = Ler(caminho);
                if (existente == null)
                {
                    Gravar(caminho, comprovante);
                }
                else if (!XNode.DeepEquals(existente, comprovante))
                {
                    var mensagem = abertura
                        ? "A Receita devolveu um tíquete já registrado em outro contexto desta empresa. Concilie a abertura antes de solicitar novamente."
                        : "O registro local do link é incompatível com o tíquete. Confira o histórico AACBS antes de retomar.";
                    throw new AACBSFalha("Contexto", mensagem, abertura);
                }
            }
        }

        private static string CaminhoTiquete(Empresa empresa, string tiquete) =>
            Caminho(empresa, ".contexto.xml", tiquete);

        private static string CaminhoLink(Empresa empresa, string tiquete, string url) =>
            Caminho(empresa, ".link.xml", tiquete, url);

        private static string Caminho(Empresa empresa, string extensao, params string[] partes)
        {
            if (string.IsNullOrWhiteSpace(empresa.PastaXmlErro))
            {
                throw new AACBSFalha("Contexto", "Configure a pasta Erro para que o UniNFe possa guardar e conferir o contexto AACBS.");
            }
            var identidade = empresa.ObterIdentidadeTentativasAACBS();
            return Path.Combine(empresa.PastaXmlErro, AACBSRetornos.PastaRegistros,
                Resumo(identidade, Resumo(partes)) + extensao);
        }

        private static string Resumo(params string[] partes)
        {
            using (var dados = new MemoryStream())
            using (var gravador = new BinaryWriter(dados, AACBSRetornos.Utf8, leaveOpen: true))
            using (var sha = SHA256.Create())
            {
                foreach (var parte in partes)
                {
                    gravador.Write(parte);
                }
                gravador.Flush();
                dados.Position = 0;
                return BitConverter.ToString(sha.ComputeHash(dados)).Replace("-", "");
            }
        }

        private static void Gravar(string caminho, XElement elemento)
        {
            var comprovante = new XElement(elemento);
            comprovante.SetAttributeValue("resumo", Resumo(elemento.ToString(SaveOptions.DisableFormatting)));
            TFunctions.GravarRetornoLocal(caminho, comprovante.ToString(SaveOptions.DisableFormatting), atomico: true);
        }

        private static XElement LerComprovante(string caminho)
        {
            try
            {
                return Ler(caminho);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                       ex is XmlException || ex is DecoderFallbackException)
            {
                throw new AACBSFalha("Contexto",
                    "Não foi possível ler o histórico local do tíquete. Confira os registros AACBS na pasta Erro antes de retomar.");
            }
        }

        private static XElement Ler(string caminho, bool exigirResumo = true)
        {
            try
            {
                using (var texto = new StreamReader(caminho, AACBSRetornos.Utf8))
                {
                    var comprovante = LerXml(texto);
                    var resumo = comprovante.Attribute("resumo");
                    var esperado = resumo?.Value;
                    resumo?.Remove();
                    if ((exigirResumo || esperado != null) &&
                        esperado != Resumo(comprovante.ToString(SaveOptions.DisableFormatting)))
                    {
                        throw new XmlException("Resumo inválido no comprovante AACBS.");
                    }
                    return comprovante;
                }
            }
            catch (FileNotFoundException) { return null; }
            catch (DirectoryNotFoundException) { return null; }
        }

        private static XElement LerXml(TextReader texto)
        {
            using (var leitor = XmlReader.Create(texto, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null
            }))
            {
                return XElement.Load(leitor, LoadOptions.PreserveWhitespace);
            }
        }
    }
}
