using NFe.Components;
using NFe.Settings;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Unimake.Business.DFe.Security;

namespace NFe.Threadings
{
    public class FileSystemWatcher : IDisposable    //<<<danasa 1-5-2011
    {
        #region Propriedades

        public delegate void FileChangedHandler(FileInfo fi);

        public event FileChangedHandler OnFileChanged;

        internal event Action<FileInfo, bool> OnFileChangedClassificado;

        private readonly List<string> Directorys = new List<string>();
        public string Directory { get; set; }
        public string Filter { get; set; }

        private volatile bool CancelProcess = false;
        private readonly object bloqueioCaptura = new object();
        private volatile int pausasCaptura;
        private bool CapturaPausada => pausasCaptura > 0;

        private bool _disposed = false;

        public static System.Threading.Semaphore _pool = new System.Threading.Semaphore(20, 40);
        public static int _padding;

        private static readonly ConcurrentDictionary<string, byte> PedidosAACBSAtivos =
            new ConcurrentDictionary<string, byte>(StringComparer.OrdinalIgnoreCase);

        private static readonly ConcurrentDictionary<string, DateTime> PedidosAACBSPendentes =
            new ConcurrentDictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        private static readonly TimeSpan IntervaloReconciliacaoAACBS = TimeSpan.FromSeconds(3);
        private static readonly TimeSpan IntervaloDescobertaAACBS = TimeSpan.FromSeconds(5);
        private const int PedidosAACBSPorVarredura = 16;

        #endregion Propriedades

        #region Destrutores

        ~FileSystemWatcher()
        {
            Dispose(false);
        }

        private void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                CancelProcess = true;
            }
            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion Destrutores

        #region Construtores

        public FileSystemWatcher(string directory, string filter)
        {
            Directorys.Clear();
            Directorys.Add(directory);
            Filter = filter;
        }

        public FileSystemWatcher(List<string> directorys, string filter)
        {
            Directorys.Clear();
            foreach (var item in directorys)
            {
                Directorys.Add(item);
            }

            Filter = filter;
        }

        #endregion Construtores

        public void StartWatch(int empresa)
        {
            ControleThreads.Iniciar(() => ProcessFiles(empresa));
        }

        internal bool MonitoraPastas(IEnumerable<string> pastas) =>
            Directorys.SequenceEqual(pastas, StringComparer.OrdinalIgnoreCase);

        internal void PausarCaptura()
        {
            lock (bloqueioCaptura)
            {
                pausasCaptura++;
            }
        }

        internal void RetomarCaptura()
        {
            lock (bloqueioCaptura)
            {
                pausasCaptura--;
            }
        }

        #region Metodos

        private void ProcessFiles(object empresa)
        {
            var pastaGeral = false;
            var pastasTemp = new Dictionary<string, Dictionary<string, ClassificacaoXml>>(StringComparer.OrdinalIgnoreCase);
            var pastasIndisponiveis = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var diretorio in Directorys)
            {
                if (string.IsNullOrWhiteSpace(diretorio))
                {
                    continue;
                }
                if (diretorio.EndsWith("\\geral", StringComparison.OrdinalIgnoreCase))
                {
                    pastaGeral = true;
                }
                try
                {
                    var temp = Path.GetFullPath(Path.Combine(diretorio, "Temp"));
                    if (!pastasTemp.ContainsKey(temp))
                    {
                        pastasTemp.Add(temp, new Dictionary<string, ClassificacaoXml>(StringComparer.OrdinalIgnoreCase));
                    }
                }
                catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is IOException)
                {
                    Functions.WriteLog("Não foi possível identificar a pasta Temp para a reconciliação AACBS.", false,
                        true, string.Empty, limiteGravacaoMs: 0);
                }
            }
            var emp = pastaGeral ? -1 : (int)empresa;

            var arqTemp = "";
            Thread workerSerializado = null;
            Thread workerReconciliacao = null;
            var proximaDescoberta = DateTime.MinValue;
            var classificacoesXml = new Dictionary<string, ClassificacaoXml>(StringComparer.OrdinalIgnoreCase);
            var varredura = 0;

            while (!CancelProcess)
            {
                varredura++;
                var adiouArquivoSerializado = false;
                try
                {
                    lock (bloqueioCaptura)
                    {
                        if (CancelProcess || CapturaPausada)
                        {
                            continue;
                        }

                        if (workerReconciliacao?.IsAlive != true && !EmpresaSemConfiguracao(emp))
                        {
                            var agora = DateTime.UtcNow;
                            var descobrir = agora >= proximaDescoberta;
                            workerReconciliacao = ReconciliarPedidosPendentesAACBS(pastasTemp, pastasIndisponiveis, agora, descobrir, varredura);
                            if (descobrir)
                            {
                                proximaDescoberta = agora + IntervaloDescobertaAACBS;
                            }
                        }
                    }

                    foreach (var item in Directorys)
                    {
                        Directory = item;

                        if (!string.IsNullOrEmpty(Directory) && System.IO.Directory.Exists(Directory))
                        {
                            var dirInfo = new DirectoryInfo(Directory);
                            var files = dirInfo.GetFiles("*.*", SearchOption.TopDirectoryOnly)
                                                                .Where(s => s.Extension.Length != 0 && Filter.Contains(s.Extension.ToLower()))
                                                                .OrderBy(o => o.CreationTime)
                                                                .ToArray(); //Retorna o conteúdo já ordenado por data de modificação, do menor para o maior. Wandrey 26/03/2015

                            if (files != null)
                            {
                                if (files.Length > 0)
                                {
                                    //cria todos os fileinfos
                                    foreach (var fi in files)
                                    {
                                        if (CancelProcess || CapturaPausada)
                                        {
                                            break;
                                        }

                                        if (EmpresaSemConfiguracao(emp) && !EhPedidoAdministrativo(fi.Name))
                                        {
                                            continue;
                                        }

                                        if (File.Exists(fi.FullName))
                                        {
                                            if (!Functions.FileInUse(fi.FullName))
                                            {
                                                var destino = Path.Combine(fi.DirectoryName, "Temp", fi.Name);
                                                if (!TentarClassificarAACBS(emp, fi, classificacoesXml, varredura, out var ehAACBS))
                                                {
                                                    continue;
                                                }

                                                var empresaSuspensa = ObterEmpresaSuspensa(emp);
                                                if (empresaSuspensa != null && Empresas.PastaPossuiLockDeOutraInstancia(empresaSuspensa))
                                                {
                                                    continue;
                                                }

                                                if (ehAACBS)
                                                {
                                                    if (ProcessarAACBS(fi, destino))
                                                    {
                                                        classificacoesXml.Remove(fi.FullName);
                                                    }
                                                    continue;
                                                }

                                                if (adiouArquivoSerializado || workerSerializado?.IsAlive == true)
                                                {
                                                    // Os demais arquivos permanecem na origem e serão reconsiderados em ordem na próxima varredura.
                                                    adiouArquivoSerializado = true;
                                                    continue;
                                                }

                                                arqTemp = destino;
                                                if (PedidosAACBSAtivos.ContainsKey(arqTemp) || PedidosAACBSPendentes.ContainsKey(arqTemp))
                                                {
                                                    continue;
                                                }

                                                if (File.Exists(arqTemp))
                                                {
                                                    var tempoDesdeCriacao = DateTime.Now - fi.CreationTime;

                                                    if (tempoDesdeCriacao.TotalMinutes >= 1)
                                                    {
                                                        if (emp < 0)
                                                        {
                                                            var arquivoArquivado = MoverDuplicadoDaPastaGeralParaErro(arqTemp, fi.Extension);
                                                            Auxiliar.WriteLog($"O arquivo '{arqTemp}' foi arquivado em '{arquivoArquivado}' para liberar o pedido de mesmo nome na pasta Geral.", false);
                                                        }
                                                        else if (TentarMoverArquivo(arqTemp, Path.Combine(Empresas.Configuracoes[emp].PastaXmlErro, fi.Name)))
                                                        {
                                                            Auxiliar.WriteLog($"O arquivo '{arqTemp}' permaneceu na pasta 'Temp' por mais de 1 minuto sem ser processado. Por isso, foi movido para a pasta de XMLs com erro.", false);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        // Gravar log e aguardar para tentar novamente na próxima execução
                                                        Auxiliar.WriteLog($"O arquivo '{arqTemp}' já está em processamento. Aguarde a conclusão antes de tentar gerar um novo XML com o mesmo nome.", false);
                                                    }
                                                }
                                                else if (TentarMoverArquivo(fi.FullName, arqTemp))
                                                {
                                                    classificacoesXml.Remove(fi.FullName);
                                                    workerSerializado = RaiseFileChanged(new FileInfo(arqTemp), emp);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Auxiliar.WriteLog(ex.Message + "\r\n" + ex.StackTrace, false);
                    if (emp >= 0 && !CancelProcess && !CapturaPausada)
                    {
                        Functions.GravarErroMover(arqTemp, Empresas.Configuracoes[emp].PastaXmlRetorno, ex.ToString());
                    }
                }
                finally
                {
                    foreach (var item in classificacoesXml.Where(item => item.Value.Varredura != varredura).ToArray())
                    {
                        classificacoesXml.Remove(item.Key);
                    }

                    if (!CancelProcess)
                    {
                        if (adiouArquivoSerializado)
                        {
                            workerSerializado.Join(1000);
                        }
                        else
                        {
                            Thread.Sleep(1000);
                        }
                    }
                }
            }
        }

        private static string MoverDuplicadoDaPastaGeralParaErro(string arquivoTemporario, string extensao)
        {
            var pastaDuplicados = Propriedade.PastaGeralDuplicados;
            System.IO.Directory.CreateDirectory(pastaDuplicados);

            var destino = Path.Combine(pastaDuplicados, Propriedade.NomeArquivoDuplicadoGeral(extensao));
            File.Move(arquivoTemporario, destino);
            return destino;
        }

        private static bool TentarClassificarAACBS(int empresa, FileInfo arquivo,
            Dictionary<string, ClassificacaoXml> classificacoes, int varredura, out bool ehAACBS)
        {
            ehAACBS = AACBSArquivos.IdentificarSufixoExplicito(arquivo.Name);
            if (ehAACBS || !string.Equals(arquivo.Extension, ".xml", StringComparison.OrdinalIgnoreCase))
            {
                ehAACBS = ehAACBS || AACBSArquivos.IdentificarNome(arquivo.Name);
                return true;
            }

            if (!classificacoes.TryGetValue(arquivo.FullName, out var classificacao) || !classificacao.MesmoArquivo(arquivo))
            {
                classificacao = new ClassificacaoXml(arquivo);
                if (!Service.Processar.TentarClassificarAACBS(empresa, arquivo.FullName, out ehAACBS))
                {
                    return false;
                }

                arquivo.Refresh();
                if (!arquivo.Exists || !classificacao.MesmoArquivo(arquivo))
                {
                    return false;
                }

                classificacao.EhAACBS = ehAACBS;
                classificacoes[arquivo.FullName] = classificacao;
            }

            classificacao.Varredura = varredura;
            ehAACBS = classificacao.EhAACBS;
            return true;
        }

        private static bool EmpresaSemConfiguracao(int indice) => ObterEmpresaSuspensa(indice) != null;

        private static Empresa ObterEmpresaSuspensa(int indice)
        {
            var empresas = Empresas.Configuracoes;
            var empresa = indice >= 0 && indice < empresas.Count ? empresas[indice] : null;
            return empresa?.ConfiguracaoAusente == true ? empresa : null;
        }

        private static bool EhPedidoAdministrativo(string nome)
        {
            var tipos = new[]
            {
                Propriedade.TipoEnvio.AltCon, Propriedade.TipoEnvio.ConsCertificado,
                Propriedade.TipoEnvio.ConsInf, Propriedade.TipoEnvio.Update
            };
            return tipos.Any(tipo =>
            {
                var extensao = Propriedade.Extensao(tipo);
                return (!string.IsNullOrEmpty(extensao.EnvioXML) && nome.EndsWith(extensao.EnvioXML, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(extensao.EnvioTXT) && nome.EndsWith(extensao.EnvioTXT, StringComparison.OrdinalIgnoreCase));
            });
        }

        private bool TentarMoverArquivo(string origem, string destino)
        {
            lock (bloqueioCaptura)
            {
                if (CancelProcess || CapturaPausada)
                {
                    return false;
                }

                Functions.Move(origem, destino);
                return true;
            }
        }

        private bool ProcessarAACBS(FileInfo fi, string arqTemp)
        {
            if (CancelProcess || (OnFileChanged == null && OnFileChangedClassificado == null) || File.Exists(arqTemp))
            {
                return false;
            }

            var caminho = Path.GetFullPath(arqTemp);
            if (!PedidosAACBSAtivos.TryAdd(caminho, 0))
            {
                return false;
            }

            var reivindicado = false;
            var despachoIniciado = false;
            try
            {
                lock (bloqueioCaptura)
                {
                    if (CancelProcess || CapturaPausada)
                    {
                        return false;
                    }

                    System.IO.Directory.CreateDirectory(Path.GetDirectoryName(caminho));
                    File.Move(fi.FullName, caminho);
                    reivindicado = true;
                }

                ControleThreads.Iniciar(() =>
                {
                    try
                    {
                        NotificarArquivo(new FileInfo(caminho), ehAACBS: true);
                    }
                    catch (Exception)
                    {
                        ReconciliarPedidoAssumidoAACBS(caminho);
                    }
                    finally
                    {
                        LiberarPedidoAACBS(caminho);
                    }
                });
                despachoIniciado = true;
            }
            catch (Exception)
            {
                if (reivindicado)
                {
                    ReconciliarPedidoAssumidoAACBS(caminho);
                }
                else
                {
                    Functions.WriteLog("Falha temporária no ingresso de um pedido AACBS. O pedido permanece em Envio.", false,
                        ConfiguracaoApp.GravarLogOperacoesRealizadas, string.Empty, limiteGravacaoMs: 0);
                }
            }
            finally
            {
                if (reivindicado && !despachoIniciado)
                {
                    LiberarPedidoAACBS(caminho);
                }
                else if (!reivindicado)
                {
                    PedidosAACBSAtivos.TryRemove(caminho, out _);
                }
            }

            return reivindicado;
        }

        private static void ReconciliarPedidoOrfaoAACBS(string caminho, DateTime agora)
        {
            if (!PedidosAACBSAtivos.TryAdd(caminho, 0))
            {
                return;
            }

            if (!PedidosAACBSPendentes.TryGetValue(caminho, out var proxima) || proxima > agora)
            {
                // Outro monitor pode ter concluído ou reagendado o pedido depois da seleção do lote.
                PedidosAACBSAtivos.TryRemove(caminho, out _);
                return;
            }

            try
            {
                ReconciliarPedidoAssumidoAACBS(caminho);
            }
            finally
            {
                LiberarPedidoAACBS(caminho);
            }
        }

        private static void LiberarPedidoAACBS(string caminho)
        {
            // Registra uma entrega ainda pendente antes de liberar o mesmo caminho para outro worker.
            try
            {
                if (AACBSArquivos.AusenciaConfirmada(caminho))
                {
                    PedidosAACBSPendentes.TryRemove(caminho, out _);
                }
                else
                {
                    PedidosAACBSPendentes[caminho] = DateTime.UtcNow + IntervaloReconciliacaoAACBS;
                }
            }
            finally
            {
                PedidosAACBSAtivos.TryRemove(caminho, out _);
            }
        }

        private Thread ReconciliarPedidosPendentesAACBS(Dictionary<string, Dictionary<string, ClassificacaoXml>> pastasTemp,
            HashSet<string> pastasIndisponiveis, DateTime agora, bool descobrir, int varredura)
        {
            var pendentes = PedidosAACBSPendentes.Where(item => item.Value <= agora &&
                pastasTemp.ContainsKey(Path.GetDirectoryName(item.Key)) && !PedidosAACBSAtivos.ContainsKey(item.Key));
            if (pastasTemp.Count == 0 || (!descobrir && !pendentes.Any()))
            {
                return null;
            }

            // A reconciliação usa apenas o resultado local e a mesma reserva do ingresso.
            return ControleThreads.Iniciar(() =>
            {
                if (descobrir)
                {
                    DescobrirPedidosOrfaosAACBS(pastasTemp, pastasIndisponiveis, agora, varredura);
                }

                foreach (var item in pendentes.OrderBy(pendente => pendente.Value).Take(PedidosAACBSPorVarredura))
                {
                    if (CancelProcess || CapturaPausada)
                    {
                        break;
                    }
                    ReconciliarPedidoOrfaoAACBS(item.Key, agora);
                }
            });
        }

        private void DescobrirPedidosOrfaosAACBS(Dictionary<string, Dictionary<string, ClassificacaoXml>> pastasTemp,
            HashSet<string> pastasIndisponiveis, DateTime agora, int varredura)
        {
            var cadastros = Empresas.Configuracoes.ToArray();
            foreach (var item in pastasTemp)
            {
                if (CancelProcess || CapturaPausada)
                {
                    return;
                }

                try
                {
                    var pasta = item.Key;
                    var classificacoes = item.Value;
                    var tambemRetorno = cadastros.Any(empresa => ConfiguracaoApp.CaminhosIguais(pasta, empresa?.PastaXmlRetorno));
                    var descobertos = 0;
                    foreach (var arquivo in new DirectoryInfo(pasta).EnumerateFiles())
                    {
                        if (CancelProcess || CapturaPausada)
                        {
                            return;
                        }
                        var caminho = arquivo.FullName;
                        if (PedidosAACBSAtivos.ContainsKey(caminho) || PedidosAACBSPendentes.ContainsKey(caminho))
                        {
                            continue;
                        }
                        // Para nomes ambíguos, a classificação pode depender do cadastro e do ambiente atuais.
                        bool ehAACBS;
                        var classificou = AACBSArquivos.IdentificarNome(arquivo.Name)
                            ? Service.Processar.TentarClassificarAACBS(-1, caminho, out ehAACBS)
                            : TentarClassificarAACBS(-1, arquivo, classificacoes, varredura, out ehAACBS);
                        if (classificou && ehAACBS &&
                            (!tambemRetorno || (AACBSArquivos.TentarIdentificarRetornoXml(caminho, out var ehRetorno) && !ehRetorno)) &&
                            PedidosAACBSPendentes.TryAdd(caminho, agora))
                        {
                            descobertos++;
                            if (descobertos == PedidosAACBSPorVarredura)
                            {
                                break;
                            }
                        }
                    }
                    if (descobertos < PedidosAACBSPorVarredura)
                    {
                        foreach (var ausente in classificacoes.Where(c => c.Value.Varredura != varredura).ToArray())
                        {
                            classificacoes.Remove(ausente.Key);
                        }
                    }
                    pastasIndisponiveis.Remove(pasta);
                }
                catch (DirectoryNotFoundException)
                {
                    // Temp pode ainda não existir ou ficar indisponível até a próxima varredura.
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    if (pastasIndisponiveis.Add(item.Key))
                    {
                        Functions.WriteLog("Falha local ao procurar pedidos AACBS interrompidos em Temp.", false,
                            true, string.Empty, limiteGravacaoMs: 0);
                    }
                }
            }
        }

        internal static void ReconciliarPedidoAssumidoAACBS(string arquivo)
        {
            try
            {
                if (File.Exists(arquivo))
                {
                    // A origem também identifica a empresa quando mais de um monitor acompanha a mesma pasta.
                    Service.Processar.ReconciliarPedidoAACBS(-1, arquivo);
                }
            }
            catch (Exception)
            {
                Functions.WriteLog("Falha local ao reconciliar um pedido AACBS. O pedido permanece em Temp.", false,
                    true, string.Empty, limiteGravacaoMs: 0);
            }
        }

        private void NotificarArquivo(FileInfo arquivo, bool ehAACBS)
        {
            OnFileChangedClassificado?.Invoke(arquivo, ehAACBS);
            OnFileChanged?.Invoke(arquivo);
        }

        private Thread RaiseFileChanged(FileInfo fi, int emp)
        {
            string msgError = null;

            if (File.Exists(fi.FullName))
            {
                ///
                /// TODO: entre este processo e o RaiseEvent está tendo uma demora considerável
                ///
                if (fi.Length > 0 || (fi.Name.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.sair_XML).EnvioTXT, StringComparison.OrdinalIgnoreCase) ||
                                      fi.Name.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.pedUpdatewsdl).EnvioTXT, StringComparison.OrdinalIgnoreCase) ||
                                      fi.Name.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.pedRestart).EnvioTXT, StringComparison.OrdinalIgnoreCase)))
                {
                    var tworker = ControleThreads.Iniciar(
                            delegate
                            {
                                try
                                {
                                    NotificarArquivo(fi, ehAACBS: false);
                                }
                                catch (Exception ex)
                                {
                                    System.Diagnostics.Debug.WriteLine(ex.ToString());
                                }
                            });

                    if (emp >= 0)
                    {
                        var ehArquivoAlteracaoConfiguracao =
                            fi.Name.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.AltCon).EnvioXML, StringComparison.OrdinalIgnoreCase) ||
                            fi.Name.EndsWith(Propriedade.Extensao(Propriedade.TipoEnvio.AltCon).EnvioTXT, StringComparison.OrdinalIgnoreCase);

                        if (Empresas.Configuracoes[emp].DeveSerializarOperacaoA3() || ehArquivoAlteracaoConfiguracao)
                        {
                            return tworker;
                        }
                    }
                    else
                    {
                        return tworker;
                    }
                }
                else
                {
                    msgError = fi.FullName + " - Arquivo com tamanho zerado.";
                }
            }
            else
            {
                msgError = fi.FullName + " - Arquivo não existe.";
            }
            if (msgError != null)
            {
                if (fi.Directory.Name.ToLower().EndsWith("geral\\temp"))
                {
                    Functions.WriteLog(msgError, false, true, "");
                }
                else
                {
                    Auxiliar.WriteLog(msgError, true);
                }
            }
            return null;
        }

        /// <summary>
        /// StopWatch
        /// </summary>
        public bool StopWatch
        {
            get => CancelProcess; set => CancelProcess = value;
        }

        private sealed class ClassificacaoXml
        {
            private readonly long tamanho;
            private readonly DateTime criacao;
            private readonly DateTime alteracao;

            internal bool EhAACBS { get; set; }
            internal int Varredura { get; set; }

            internal ClassificacaoXml(FileInfo arquivo)
            {
                tamanho = arquivo.Length;
                criacao = arquivo.CreationTimeUtc;
                alteracao = arquivo.LastWriteTimeUtc;
            }

            internal bool MesmoArquivo(FileInfo arquivo) =>
                tamanho == arquivo.Length && criacao == arquivo.CreationTimeUtc && alteracao == arquivo.LastWriteTimeUtc;
        }

        #endregion Metodos
    }
}
