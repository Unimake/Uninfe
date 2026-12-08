using NFe.Components;
using NFe.Settings;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace NFe.Service.NFSe
{
    /// <summary>Recupera a publicação da NFS-e autorizada e o acionamento opcional do UniDANFE.</summary>
    internal static class UniDanfeNfsePendente
    {
        private const string ExtensaoPendente = ".pendente";
        private const string ExtensaoEmExecucao = ".executando";
        private const string PrefixoRegistroRecuperacao = ".danfe-";
        private const string FormatoData = "O";
        private const string PrefixoXml = "xml:";
        private const byte EmExecucao = (byte)'0';
        private const byte PodeAcionar = (byte)'1';
        private const byte SomentePublicar = (byte)'2';
        private static readonly ConcurrentDictionary<string, byte> Reservas =
            new ConcurrentDictionary<string, byte>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Registra o XML completo e a opção de impressão antes da publicação em Enviados.</summary>
        internal static string Preparar(string arquivo, string xml, DateTime emissao, Empresa empresa, bool solicitarImpressao, out bool acionarImediatamente)
        {
            acionarImediatamente = false;
            var estado = solicitarImpressao ? PodeAcionar : SomentePublicar;
            var id = IdentificarRegistro(arquivo);
            var filaPrincipal = Path.Combine(PastaPendentes(empresa), id);
            var filaRecuperacao = Path.Combine(PastaRecuperacao(empresa), PrefixoRecuperacao(empresa) + id);
            var registroRetorno = Path.Combine(PastaRecuperacaoRetorno(empresa), PrefixoRecuperacao(empresa) + id);
            if (new[] { filaPrincipal, filaRecuperacao, registroRetorno }.Any(caminho =>
                File.Exists(caminho + ExtensaoPendente) || File.Exists(caminho + ExtensaoEmExecucao)))
            {
                // Uma tentativa de publicação anterior já registrou a intenção. A recuperação a usará.
                return null;
            }

            var conteudo = arquivo + Environment.NewLine + emissao.ToString(FormatoData, CultureInfo.InvariantCulture) +
                Environment.NewLine + PrefixoXml + Convert.ToBase64String(Encoding.UTF8.GetBytes(xml)) + Environment.NewLine + (char)estado;
            try
            {
                var pendente = Registrar(filaPrincipal, conteudo);
                acionarImediatamente = true;
                return pendente;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Auxiliar.WriteLogComEsperaLimitada($"NFS-e Nacional. Falha na fila principal do UniDANFE. {ex.Message}");
            }

            try
            {
                return Registrar(filaRecuperacao, conteudo);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                var registro = Registrar(registroRetorno, conteudo);
                Auxiliar.WriteLogComEsperaLimitada($"NFS-e Nacional. Pendência do UniDANFE preservada na pasta de recuperação em Retorno '{registro}'. {ex.Message}");
                return registro;
            }
        }

        /// <summary>Conclui a pendência após a publicação e aciona o UniDANFE quando configurado.</summary>
        internal static void Acionar(string pendente, Empresa empresa, Action<string, DateTime, Empresa> executar) =>
            Processar(pendente, empresa, executar, reservar: true);

        /// <summary>Obtém o caminho curto da cópia preparada e reconhece cópias gravadas com o nome anterior.</summary>
        internal static string CaminhoXmlPreparado(string arquivo)
        {
            var caminho = CaminhoAuxiliar(arquivo, ".udtmp");
            var legado = Path.ChangeExtension(arquivo, ".udtmp");
            return !File.Exists(caminho) && File.Exists(legado) ? legado : caminho;
        }

        /// <summary>Serializa a publicação em uma pasta acessível mesmo quando Enviados está indisponível.</summary>
        internal static FileStream ReservarPublicacao(string arquivo, Empresa empresa) =>
            new FileStream(Path.Combine(empresa.PastaXmlRetorno, IdentificarRegistro(arquivo) + ".lock"), FileMode.OpenOrCreate, FileAccess.Write,
                FileShare.None, 1, FileOptions.DeleteOnClose);

        /// <summary>Deriva um nome curto e estável para os arquivos auxiliares da publicação.</summary>
        private static string CaminhoAuxiliar(string arquivo, string extensao) =>
            Path.Combine(Path.GetDirectoryName(arquivo), IdentificarRegistro(arquivo) + extensao);

        /// <summary>Publica o XML completo sob a reserva do documento, reaproveitando uma cópia preparada.</summary>
        internal static void PublicarXml(string arquivo, string xml)
        {
            var preparado = CaminhoXmlPreparado(arquivo);
            if (!File.Exists(preparado))
            {
                if (xml == null)
                    throw new FileNotFoundException("A cópia preparada do XML autorizado não está disponível.", preparado);

                var pasta = Path.GetDirectoryName(arquivo);
                Directory.CreateDirectory(pasta);
                var temporario = Path.Combine(pasta, Guid.NewGuid().ToString("N") + ".tmp");
                try
                {
                    File.WriteAllText(temporario, xml);
                    File.Move(temporario, preparado);
                }
                finally
                {
                    Functions.DeletarArquivo(temporario);
                }
            }
            File.Move(preparado, arquivo);
        }

        /// <summary>Conclui a publicação local pelo XML da pendência ou pela cópia preparada de um registro legado.</summary>
        private static bool GarantirXmlPublicado(string arquivo, string xmlCodificado, Empresa empresa)
        {
            if (File.Exists(arquivo))
                return true;

            if (xmlCodificado == null && !File.Exists(CaminhoXmlPreparado(arquivo)))
                return File.Exists(arquivo);

            using (ReservarPublicacao(arquivo, empresa))
            {
                if (!File.Exists(arquivo))
                {
                    if (xmlCodificado == null && !File.Exists(CaminhoXmlPreparado(arquivo)))
                        return false;

                    var xml = xmlCodificado == null ? null : Encoding.UTF8.GetString(Convert.FromBase64String(xmlCodificado));
                    PublicarXml(arquivo, xml);
                    Auxiliar.WriteLogComEsperaLimitada($"NFS-e Nacional. XML autorizado publicado na recuperação do UniDANFE em '{arquivo}'.");
                }
            }
            return true;
        }

        /// <summary>Identifica de forma estável a pendência pelo caminho completo do documento autorizado.</summary>
        internal static string IdentificarRegistro(string caminho)
        {
            using (var hash = SHA256.Create())
            {
                var caminhoNormalizado = Path.GetFullPath(caminho).ToUpperInvariant();
                var bytes = hash.ComputeHash(Encoding.UTF8.GetBytes(caminhoNormalizado));
                return BitConverter.ToString(bytes, 0, 12).Replace("-", string.Empty);
            }
        }

        /// <summary>Publica o registro completo antes de disponibilizá-lo para a rotina de recuperação.</summary>
        private static string Registrar(string caminho, string conteudo)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(caminho));
            var temporario = Path.Combine(Path.GetDirectoryName(caminho), Guid.NewGuid().ToString("N") + ".tmp");
            var pendente = caminho + ExtensaoPendente;
            try
            {
                using (var fluxo = new FileStream(temporario, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    var bytes = Encoding.UTF8.GetBytes(conteudo);
                    fluxo.Write(bytes, 0, bytes.Length);
                    fluxo.Flush(flushToDisk: true);
                }
                File.Move(temporario, pendente);
            }
            catch
            {
                Functions.DeletarArquivo(temporario);
                throw;
            }

            return pendente;
        }

        /// <summary>Retoma publicações e acionamentos registrados como pendentes no disco.</summary>
        internal static void Reprocessar(Empresa empresa, Action<string, DateTime, Empresa> executar = null)
        {
            if (string.IsNullOrWhiteSpace(empresa.PastaXmlEnviado))
                return;

            ReprocessarPasta(PastaPendentes(empresa), "*", empresa, executar);
            ReprocessarPasta(PastaRecuperacao(empresa), PrefixoRecuperacao(empresa) + "*", empresa, executar);
            ReprocessarPasta(PastaRecuperacaoRetorno(empresa), PrefixoRecuperacao(empresa) + "*", empresa, executar);
        }

        /// <summary>Processa somente registros locais destinados ao cadastro e à fila informados.</summary>
        private static void ReprocessarPasta(string pasta, string filtro, Empresa empresa, Action<string, DateTime, Empresa> executar)
        {
            if (!Directory.Exists(pasta))
                return;

            try
            {
                var emExecucao = Directory.GetFiles(pasta, filtro + ExtensaoEmExecucao);
                var pendentes = Directory.GetFiles(pasta, filtro + ExtensaoPendente);
                foreach (var arquivo in emExecucao)
                {
                    if (ControleEncerramento.Solicitado)
                        return;

                    Processar(arquivo, empresa, executar, reservar: false);
                }

                foreach (var arquivo in pendentes)
                {
                    if (ControleEncerramento.Solicitado)
                        return;

                    Processar(arquivo, empresa, executar, reservar: true);
                }
            }
            catch (Exception ex)
            {
                Auxiliar.WriteLogComEsperaLimitada($"NFS-e Nacional. Falha ao consultar acionamentos pendentes do UniDANFE em '{pasta}'. {ex.Message}");
            }
        }

        /// <summary>Executa a impressão conforme o cadastro e sinaliza um executável configurado indisponível.</summary>
        private static void Executar(string arquivo, DateTime emissao, Empresa empresa)
        {
            var iniciou = false;
            try
            {
                UniDanfe.ExecutarComLancador(arquivo, emissao, empresa, null, (executavel, argumentos) =>
                {
                    using (var processo = Process.Start(executavel, argumentos))
                    {
                        iniciou = processo != null;
                    }
                });
            }
            catch (Exception ex) when (iniciou)
            {
                Auxiliar.WriteLogComEsperaLimitada($"NFS-e Nacional. UniDANFE iniciado para '{arquivo}', com falha posterior ao acionamento. {ex.Message}");
            }

            if (!iniciou)
                throw new InvalidOperationException("O UniDANFE não foi iniciado. Verifique a pasta e o executável configurados.");
        }

        /// <summary>Garante a exclusão concorrente e conserva o estado da tentativa durante a execução.</summary>
        private static void Processar(string registro, Empresa empresa, Action<string, DateTime, Empresa> executar, bool reservar)
        {
            var emExecucao = Path.GetFullPath(Path.ChangeExtension(registro, ExtensaoEmExecucao));
            if (!Reservas.TryAdd(emExecucao, 0))
                return;

            try
            {
                if (!File.Exists(registro))
                    return;

                if (reservar)
                    File.Move(registro, emExecucao);

                if (TentarConcluir(emExecucao, empresa, executar, reservar))
                    File.Delete(emExecucao);
            }
            catch (Exception ex)
            {
                Auxiliar.WriteLogComEsperaLimitada($"NFS-e Nacional. Falha ao processar acionamento do UniDANFE em '{registro}'. {ex.Message}");
            }
            finally
            {
                Reservas.TryRemove(emExecucao, out _);
            }
        }

        /// <summary>Publica o XML e atualiza o registro de acordo com a configuração e o resultado da impressão.</summary>
        private static bool TentarConcluir(string registro, Empresa empresa, Action<string, DateTime, Empresa> executar, bool primeiraTentativa)
        {
            using (var fluxo = new FileStream(registro, FileMode.Open, FileAccess.ReadWrite, FileShare.Read))
            {
                string arquivo;
                string data;
                string estado;
                string xmlCodificado = null;
                using (var leitor = new StreamReader(fluxo, Encoding.UTF8, true, 1024, leaveOpen: true))
                {
                    arquivo = leitor.ReadLine();
                    data = leitor.ReadLine();
                    estado = leitor.ReadLine();
                    if (estado != null && estado.StartsWith(PrefixoXml, StringComparison.Ordinal))
                    {
                        xmlCodificado = estado.Substring(PrefixoXml.Length);
                        estado = leitor.ReadLine();
                    }
                }

                var estadoAcionavel = ((char)PodeAcionar).ToString();
                var posicaoEstado = estado == null ? fluxo.Length : fluxo.Length - 1;
                // Somente um .pendente recém-reservado pode migrar do formato antigo, sem estado.
                if (estado == null && primeiraTentativa)
                {
                    GravarEstado(fluxo, posicaoEstado, PodeAcionar);
                    estado = estadoAcionavel;
                }

                var somentePublicar = estado == ((char)SomentePublicar).ToString();
                if ((!somentePublicar && estado != estadoAcionavel) || string.IsNullOrWhiteSpace(arquivo))
                    return false;

                arquivo = Path.GetFullPath(arquivo);
                var pastaAutorizados = Path.GetFullPath(PastaRecuperacao(empresa))
                    .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
                if (!arquivo.StartsWith(pastaAutorizados, StringComparison.OrdinalIgnoreCase))
                {
                    Auxiliar.WriteLogComEsperaLimitada($"NFS-e Nacional. Pendência '{registro}' preservada porque o destino '{arquivo}' está fora da pasta Autorizados vigente '{pastaAutorizados}'.");
                    return false;
                }

                if (!GarantirXmlPublicado(arquivo, xmlCodificado, empresa))
                    return false;

                if (somentePublicar)
                {
                    GravarEstado(fluxo, posicaoEstado, EmExecucao);
                    return true;
                }

                if (executar == null && string.IsNullOrWhiteSpace(empresa.PastaExeUniDanfe))
                    return false;

                var emissao = DateTime.ParseExact(data, FormatoData, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
                GravarEstado(fluxo, posicaoEstado, EmExecucao);
                try
                {
                    (executar ?? Executar)(arquivo, emissao, empresa);
                    return true;
                }
                catch (Exception ex)
                {
                    GravarEstado(fluxo, posicaoEstado, PodeAcionar);
                    Auxiliar.WriteLogComEsperaLimitada($"NFS-e Nacional. Falha na execução do UniDANFE. Acionamento pendente em '{registro}'. {ex.Message}");
                    return false;
                }
            }
        }

        /// <summary>Atualiza o estado sem renomear o registro ou criar outro arquivo.</summary>
        private static void GravarEstado(FileStream fluxo, long posicao, byte estado)
        {
            fluxo.Position = posicao;
            fluxo.WriteByte(estado);
            fluxo.Flush(flushToDisk: true);
        }

        /// <summary>Obtém o diretório de acionamentos do CNPJ e ambiente, inclusive quando Enviados é compartilhada.</summary>
        private static string PastaPendentes(Empresa empresa) => Path.Combine(empresa.PastaXmlEnviado, "UniDANFE",
            empresa.CNPJ + "-" + empresa.AmbienteCodigo.ToString(CultureInfo.InvariantCulture));

        /// <summary>Usa a pasta Autorizados para recuperar registros quando a fila principal está indisponível.</summary>
        private static string PastaRecuperacao(Empresa empresa) =>
            Path.Combine(empresa.PastaXmlEnviado, PastaEnviados.Autorizados.ToString());

        /// <summary>Identifica os registros de recuperação do CNPJ e ambiente na pasta Autorizados.</summary>
        private static string PrefixoRecuperacao(Empresa empresa) =>
            PrefixoRegistroRecuperacao + empresa.CNPJ + "-" + empresa.AmbienteCodigo.ToString(CultureInfo.InvariantCulture) + "-";

        /// <summary>Identifica registros de recuperação alcançados pela limpeza de uma pasta configurada.</summary>
        internal static bool EhRegistroRecuperacao(FileInfo arquivo, Empresa empresa)
        {
            if (empresa.Servico != TipoAplicativo.Nfse ||
                (!string.Equals(arquivo.Extension, ExtensaoPendente, StringComparison.OrdinalIgnoreCase) &&
                 !string.Equals(arquivo.Extension, ExtensaoEmExecucao, StringComparison.OrdinalIgnoreCase)))
                return false;

            var temEnviados = !string.IsNullOrWhiteSpace(empresa.PastaXmlEnviado);
            if (temEnviados && ConfiguracaoApp.CaminhosIguais(arquivo.DirectoryName, PastaPendentes(empresa)))
                return true;

            return arquivo.Name.StartsWith(PrefixoRegistroRecuperacao, StringComparison.OrdinalIgnoreCase) &&
                ((temEnviados && ConfiguracaoApp.CaminhosIguais(arquivo.DirectoryName, PastaRecuperacao(empresa))) ||
                 (!string.IsNullOrWhiteSpace(empresa.PastaXmlRetorno) &&
                  ConfiguracaoApp.CaminhosIguais(arquivo.DirectoryName, PastaRecuperacaoRetorno(empresa))));
        }

        /// <summary>Usa uma subpasta de Retorno quando os dois locais de Enviados estão indisponíveis.</summary>
        private static string PastaRecuperacaoRetorno(Empresa empresa) => Path.Combine(empresa.PastaXmlRetorno, "UniDANFE");
    }
}
