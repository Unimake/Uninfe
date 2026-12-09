using NFe.Components;
using NFe.Settings;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace NFe.Service.AACBS
{
    internal sealed class AACBSFalha : Exception
    {
        internal string Categoria { get; }
        internal bool ResultadoIndeterminado { get; }
        internal int Http { get; }
        internal string CodigoOAuth { get; }

        internal AACBSFalha(string categoria, string mensagem, bool indeterminado = false, int http = 0,
            string codigoOAuth = null)
            : base(mensagem)
        {
            Categoria = categoria;
            ResultadoIndeterminado = indeterminado;
            Http = http;
            CodigoOAuth = codigoOAuth;
        }
    }

    internal static class AACBSRetornos
    {
        internal const string PastaRegistros = "AACBS";
        internal static readonly Encoding Utf8 = new UTF8Encoding(false, true);

        internal static bool OrigemGeral(string arquivo)
        {
            var pasta = Path.GetDirectoryName(arquivo);
            return Processar.CaminhosIguais(pasta, Propriedade.PastaGeral) ||
                   Processar.CaminhosIguais(pasta, Propriedade.PastaGeralTemporaria);
        }

        internal static bool NaPastaOuTemp(string arquivo, string pasta) =>
            Empresa.EhPastaOuTempAACBS(Path.GetDirectoryName(arquivo), pasta);

        internal static Empresa CapturarEmpresa(int indice, string arquivo)
        {
            var empresa = CapturarEmpresa(indice, arquivo, out var origemConflitante);
            return origemConflitante ? null : empresa;
        }

        internal static bool TentarCapturarEmpresa(int indice, string arquivo, Servicos servico, out Empresa empresa)
        {
            empresa = CapturarEmpresa(indice, arquivo, out var origemConflitante);
            if (!origemConflitante)
            {
                return true;
            }

            Rejeitar(empresa, arquivo, servico, new AACBSFalha("Origem",
                "A pasta tem origens incompatíveis para AACBS. Regularize as pastas das empresas antes de reenviar o pedido."));
            return false;
        }

        private static Empresa CapturarEmpresa(int indice, string arquivo, out bool origemConflitante)
        {
            origemConflitante = false;
            if (OrigemGeral(arquivo))
            {
                return null;
            }

            var diretorio = Path.GetDirectoryName(arquivo);
            var cadastros = Empresas.Configuracoes.ToArray().Select(empresa => empresa?.CapturarConfiguracaoAACBS()).ToArray();
            var indicada = indice >= 0 && indice < cadastros.Length ? cadastros[indice] : null;
            var envios = cadastros.Where(empresa => Empresa.EhPastaOuTempAACBS(diretorio, empresa?.PastaXmlEnvio)).ToArray();
            var reservas = cadastros.Where(empresa => empresa?.EhPastaReservadaParaOutroServicoAACBS(diretorio) == true).ToArray();
            if (envios.Length > 0)
            {
                var habilitadas = envios.Where(empresa => empresa.AACBSHabilitado).ToArray();
                origemConflitante = reservas.Length > 0 || (envios.Length > 1 && habilitadas.Length != 1);
                if (origemConflitante)
                {
                    // Só há destino seguro para um erro quando a pasta pertence a um único Envio.
                    return envios.Length == 1 ? envios[0] : null;
                }

                return habilitadas.FirstOrDefault() ?? (envios.Contains(indicada) ? indicada : envios[0]);
            }

            if (reservas.Length > 1)
            {
                origemConflitante = true;
                return null;
            }
            if (reservas.Length == 1)
            {
                return reservas[0];
            }

            if (!string.IsNullOrWhiteSpace(indicada?.PastaXmlEnvio))
            {
                var envio = Path.GetFullPath(indicada.PastaXmlEnvio)
                    .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
                if (Path.GetFullPath(arquivo).StartsWith(envio, StringComparison.OrdinalIgnoreCase))
                {
                    // Subpastas indevidas sob o envio só podem gerar a rejeição local.
                    return indicada;
                }
            }

            return null;
        }

        internal static void PublicarXml(string arquivo, Servicos servico, Empresa empresa, string xml)
        {
            Publicar(CaminhoXml(empresa, arquivo, servico), xml);
            RemoverErroAnterior(empresa, arquivo, servico);
        }

        internal static void RemoverErroAnterior(Empresa empresa, string arquivo, Servicos servico)
        {
            var erroAnterior = CaminhoErro(empresa, arquivo, servico);
            Excluir(erroAnterior, servico, "Não foi possível remover o erro anterior da pasta Retorno.");
        }

        internal static string FormatarErro(Servicos servico, AACBSFalha falha)
        {
            var operacao = servico == Servicos.Nulo ? "operação não suportada" : servico.ToString().Substring("AACBS".Length);
            var erro = TFunctions.FormatarCabecalhoErro(ErroPadrao.ErroNaoDetectado,
                "AACBS " + operacao + " - " + falha.Message, VersaoAplicacao()) + "\r\nCategoria|" + falha.Categoria;

            if (falha.ResultadoIndeterminado)
            {
                erro += "\r\nResultadoIndeterminado|true";
            }

            if (falha.Http >= 100 && falha.Http <= 599)
            {
                erro += "\r\nHttpStatusCode|" + falha.Http.ToString(CultureInfo.InvariantCulture);
            }

            if (!string.IsNullOrEmpty(falha.CodigoOAuth))
            {
                erro += "\r\nCodigoOAuth|" + falha.CodigoOAuth;
            }

            return erro;
        }

        internal static bool ErroFormatado(string conteudo) =>
            conteudo.StartsWith("Versão UniNFe|", StringComparison.Ordinal) &&
            conteudo.IndexOf("\r\nCategoria|", StringComparison.Ordinal) >= 0;

        internal static void Rejeitar(Empresa empresa, string arquivo, Servicos servico, AACBSFalha falha)
        {
            var erro = FormatarErro(servico, falha);
            if (PublicarErro(empresa, arquivo, servico, erro))
            {
                ArquivarErro(empresa, arquivo, servico, erro);
            }
        }

        internal static bool PublicarErro(Empresa empresa, string arquivo, Servicos servico, string erro, bool recuperado = false)
        {
            Registrar(servico, recuperado ? "Rejeição anterior recuperada do registro da tentativa." : erro);
            try
            {
                var destino = CaminhoErro(empresa, arquivo, servico);
                if (destino == null)
                {
                    return false;
                }

                Publicar(destino, erro);
                return true;
            }
            catch (Exception)
            {
                Registrar(servico, "Não foi possível gravar o erro na pasta Retorno.");
                return false;
            }
        }

        internal static string CaminhoErro(Empresa empresa, string arquivo, Servicos servico)
        {
            var pasta = empresa == null && OrigemGeral(arquivo) ? Propriedade.PastaGeralRetorno : empresa?.PastaXmlRetorno;
            if (string.IsNullOrWhiteSpace(pasta))
            {
                return null;
            }

            var extensao = AACBSArquivos.Extensao(servico);
            var nome = extensao == null
                ? Path.ChangeExtension(Path.GetFileName(arquivo), ".err")
                : NomeRetorno(arquivo, extensao, extensao.RetornoERR);
            return Path.Combine(pasta, nome);
        }

        internal static void ArquivarErro(Empresa empresa, string arquivo, Servicos servico, string erro)
        {
            if (!File.Exists(arquivo))
            {
                return;
            }

            if (empresa == null)
            {
                if (OrigemGeral(arquivo))
                {
                    RemoverPedido(arquivo, servico);
                }
                return;
            }

            try
            {
                var pastaErro = erro.Contains("\r\nResultadoIndeterminado|true")
                    ? Path.Combine(empresa.PastaXmlErro, PastaRegistros)
                    : empresa.PastaXmlErro;
                MoverParaErro(arquivo, pastaErro);
            }
            catch (Exception)
            {
                Registrar(servico, "Não foi possível movimentar o pedido rejeitado.");
            }
        }

        internal static bool ArquivarXmlIncompativel(Empresa empresa, string arquivo, Servicos servico)
        {
            try
            {
                var pastaErro = Path.Combine(empresa.PastaXmlErro, PastaRegistros);
                if (Processar.CaminhosIguais(pastaErro, empresa.PastaXmlRetorno))
                {
                    pastaErro = Path.Combine(pastaErro, "RetornosInvalidos");
                }
                MoverParaErro(arquivo, pastaErro);
                return true;
            }
            catch (FileNotFoundException) when (AACBSArquivos.AusenciaConfirmada(arquivo)) { return true; }
            catch (Exception)
            {
                Registrar(servico, "Não foi possível arquivar o XML de retorno incompatível.");
                return false;
            }
        }

        private static void MoverParaErro(string arquivo, string pastaErro)
        {
            Directory.CreateDirectory(pastaErro);
            var nome = Path.GetFileName(arquivo);
            var destino = Path.Combine(pastaErro, nome);
            if (File.Exists(destino))
            {
                destino = Path.Combine(pastaErro, Guid.NewGuid().ToString("N") + "-" + nome);
            }
            File.Move(arquivo, destino);
        }

        internal static void RemoverPedido(string arquivo, Servicos servico) =>
            Excluir(arquivo, servico, "Não foi possível remover o pedido processado.");

        internal static string CaminhoXml(Empresa empresa, string arquivo, Servicos servico)
        {
            var extensao = AACBSArquivos.Extensao(servico);
            return Path.Combine(empresa.PastaXmlRetorno, NomeRetorno(arquivo, extensao, extensao.RetornoXML));
        }

        private static void Publicar(string destino, string conteudo)
        {
            // Uma publicação interrompida pode já ter deixado a resposta idêntica disponível ao ERP.
            if (File.Exists(destino))
            {
                try
                {
                    if (string.Equals(File.ReadAllText(destino, Utf8), conteudo, StringComparison.Ordinal))
                    {
                        return;
                    }
                }
                catch (FileNotFoundException) { }
                catch (DecoderFallbackException) { }
            }

            TFunctions.GravarRetornoLocal(destino, conteudo, atomico: true);
        }

        internal static void Registrar(Servicos servico, string mensagem)
        {
            try
            {
                Functions.WriteLog("AACBS (" + servico + ") - " + mensagem, false, true, string.Empty,
                    limiteGravacaoMs: 0, versao: VersaoAplicacao());
            }
            catch (Exception) { }
        }

        private static string VersaoAplicacao()
        {
            try { return Propriedade.Versao + " - " + Propriedade.DataHoraUltimaModificacaoAplicacao; }
            catch (Exception) { return typeof(Processar).Assembly.GetName().Version.ToString(); }
        }

        private static string NomeRetorno(string arquivo, Propriedade.ExtensaoClass extensao, string sufixo)
        {
            var nome = Path.GetFileName(arquivo);
            return nome.Substring(0, nome.Length - extensao.EnvioXML.Length) + sufixo;
        }

        private static void Excluir(string arquivo, Servicos servico, string diagnostico)
        {
            try { File.Delete(arquivo); }
            catch (IOException) { Registrar(servico, diagnostico); }
            catch (UnauthorizedAccessException) { Registrar(servico, diagnostico); }
        }
    }
}
