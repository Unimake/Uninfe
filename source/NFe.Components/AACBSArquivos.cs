using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace NFe.Components
{
    /// <summary>Identifica os pedidos AACBS pelo contrato de arquivos do UniNFe.</summary>
    public static class AACBSArquivos
    {
        public const string NamespaceXml = "http://www.unimake.com.br/dfe/aacbs";
        public const string Versao = "1.00";
        private const string MarcadorPedido = "-ped-aacbs-";

        private static readonly Dictionary<Servicos, Propriedade.TipoEnvio> TiposEnvio =
            new Dictionary<Servicos, Propriedade.TipoEnvio>
            {
                { Servicos.AACBSConsultarDebitos, Propriedade.TipoEnvio.AACBSConsultarDebitos },
                { Servicos.AACBSConsultarCreditos, Propriedade.TipoEnvio.AACBSConsultarCreditos },
                { Servicos.AACBSConsultarSituacaoSolicitacao, Propriedade.TipoEnvio.AACBSConsultarSituacaoSolicitacao },
                { Servicos.AACBSConsultarLinkDownload, Propriedade.TipoEnvio.AACBSConsultarLinkDownload },
                { Servicos.AACBSBaixarArquivoRetorno, Propriedade.TipoEnvio.AACBSBaixarArquivoRetorno },
                { Servicos.AACBSGerarDarfAdquirente, Propriedade.TipoEnvio.AACBSGerarDarfAdquirente },
                { Servicos.AACBSGerarDarfContribuinte, Propriedade.TipoEnvio.AACBSGerarDarfContribuinte },
                { Servicos.AACBSConsultarPagamentos, Propriedade.TipoEnvio.AACBSConsultarPagamentos },
                { Servicos.AACBSConsultarRecolhimentos, Propriedade.TipoEnvio.AACBSConsultarRecolhimentos }
            };

        public static Propriedade.ExtensaoClass Extensao(Servicos servico) =>
            TiposEnvio.TryGetValue(servico, out var tipo) ? Propriedade.Extensao(tipo) : null;

        /// <summary>Identifica também a operação de um TXT para devolver sua rejeição local.</summary>
        public static Servicos IdentificarServico(string caminho)
        {
            var nome = Path.GetFileName(caminho);
            if (!string.IsNullOrEmpty(nome) && nome.IndexOf(MarcadorPedido, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                foreach (var item in TiposEnvio)
                {
                    var sufixo = Propriedade.Extensao(item.Value).EnvioXML;
                    if (nome.EndsWith(sufixo, StringComparison.OrdinalIgnoreCase) ||
                        nome.EndsWith(Path.ChangeExtension(sufixo, ".txt"), StringComparison.OrdinalIgnoreCase))
                    {
                        return item.Key;
                    }
                }
            }

            return Servicos.Nulo;
        }

        public static bool IdentificarNome(string caminho)
        {
            var nome = Path.GetFileName(caminho);
            if (string.IsNullOrEmpty(nome) ||
                nome.IndexOf(MarcadorPedido, StringComparison.OrdinalIgnoreCase) < 0 ||
                !TemExtensaoDePedido(nome))
            {
                return false;
            }

            // Um erro na grafia da operação ainda requer rejeição local. Um sufixo de outro
            // serviço continua válido quando o marcador AACBS pertence ao identificador do ERP.
            return IdentificarSufixoExplicito(nome) || !Propriedade.PossuiSufixoEnvio(nome);
        }

        /// <summary>Identifica os sufixos que representam uma operação AACBS admitida ou expressamente excluída.</summary>
        public static bool IdentificarSufixoExplicito(string caminho)
        {
            var nome = Path.GetFileName(caminho);
            if (string.IsNullOrEmpty(nome) || !TemExtensaoDePedido(nome))
            {
                return false;
            }

            var marcador = nome.LastIndexOf(MarcadorPedido, StringComparison.OrdinalIgnoreCase);
            if (marcador < 0)
            {
                return false;
            }
            if (IdentificarServico(nome) != Servicos.Nulo)
            {
                return true;
            }

            var operacao = Path.GetFileNameWithoutExtension(nome).Substring(marcador + MarcadorPedido.Length);
            return string.Equals(operacao, "autenticar", StringComparison.OrdinalIgnoreCase);
        }

        private static bool TemExtensaoDePedido(string nome) =>
            nome.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) ||
            nome.EndsWith(".txt", StringComparison.OrdinalIgnoreCase);

        /// <summary>Reconhece o namespace para rejeitar XML AACBS sob um sufixo de outra integração.</summary>
        public static bool IdentificarXml(string caminho) =>
            TentarIdentificarXml(caminho, out var ehAACBS) && ehAACBS;

        /// <summary>Informa se a classificação foi concluída, mesmo quando o conteúdo não é XML válido.</summary>
        public static bool TentarIdentificarXml(string caminho, out bool ehAACBS)
        {
            var identificado = TentarLerRaizAACBS(caminho, out var raiz);
            ehAACBS = raiz != null;
            return identificado;
        }

        /// <summary>Distingue o XML publicado de um pedido cujo identificador termina em -ret.</summary>
        public static bool TentarIdentificarRetornoXml(string caminho, out bool ehRetorno)
        {
            ehRetorno = false;
            var servico = IdentificarServico(caminho);
            var extensao = Extensao(servico);
            if (extensao == null || !Path.GetFileName(caminho).EndsWith(extensao.RetornoXML, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            var identificado = TentarLerRaizAACBS(caminho, out var raiz);
            ehRetorno = raiz == "ret" + servico.ToString().Substring("AACBS".Length);
            return identificado;
        }

        private static bool TentarLerRaizAACBS(string caminho, out string raiz)
        {
            raiz = null;
            if (!string.Equals(Path.GetExtension(caminho), ".xml", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            try
            {
                using (var stream = new FileStream(caminho, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (var leitor = XmlReader.Create(stream, new XmlReaderSettings
                {
                    // Só identifica a raiz. A leitura do pedido rejeita DTDs e entidades.
                    DtdProcessing = DtdProcessing.Ignore,
                    XmlResolver = null
                }))
                {
                    if (leitor.MoveToContent() == XmlNodeType.Element && leitor.NamespaceURI == NamespaceXml)
                    {
                        raiz = leitor.LocalName;
                    }
                    return true;
                }
            }
            catch (XmlException) { return true; }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        /// <summary>Confirma que o arquivo ausente estava em um diretório acessível.</summary>
        public static bool AusenciaConfirmada(string caminho)
        {
            try
            {
                var caminhoCompleto = Path.GetFullPath(caminho);
                try
                {
                    File.GetAttributes(caminhoCompleto);
                    return false;
                }
                catch (FileNotFoundException)
                {
                    return (File.GetAttributes(Path.GetDirectoryName(caminhoCompleto)) & FileAttributes.Directory) != 0;
                }
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }
    }
}
