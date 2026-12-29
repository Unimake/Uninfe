using NFe.Components;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using Unimake.Business.DFe.Security;

namespace NFe.Settings
{
    public class Empresas
    {
        /// <summary>
        /// Caminho das pastas com erro no caminho dos diretorios
        /// </summary>
        public static string ErroCaminhoDiretorio { get; set; }
        /// <summary>
        /// Propriedade para exibição  de mensagem de erro referente ao erro no caminho das pastas informadas
        /// </summary>
        public static bool ExisteErroDiretorio { get; set; }

        public static List<Empresa> Configuracoes = new List<Empresa>();

        private const string LockLogPrefix = "Controle de instância do UniNFe:";

        private static string NomeAplicacaoLock
        {
            get
            {
                var nomeAplicacao = Propriedade.NomeAplicacao.ToLower();
                return nomeAplicacao.Contains("servico") || nomeAplicacao.Contains("service") ? "UniNFeServico" : "UniNFe";
            }
        }

        private static string GetCanonicalLockFileName()
        {
            return string.Format("{0}.lock", NomeAplicacaoLock);
        }

        public static string GetLockFile(string dir)
        {
            return Path.Combine(dir, GetCanonicalLockFileName());
        }

        private static IEnumerable<FileInfo> GetLockFiles(string dir)
        {
            return Directory.GetFiles(dir, "UniNFe*.lock")
                .Select(f => new FileInfo(f))
                .Where(f => f.Name.Equals("UniNFe.lock", StringComparison.InvariantCultureIgnoreCase) ||
                    f.Name.Equals("UniNFeServico.lock", StringComparison.InvariantCultureIgnoreCase))
                .GroupBy(f => f.FullName.ToLowerInvariant())
                .Select(g => g.First());
        }

        private static bool IsCurrentInstanceLock(FileInfo file)
        {
            if (!file.Name.Equals(GetCanonicalLockFileName(), StringComparison.InvariantCultureIgnoreCase))
            {
                return false;
            }

            return GetLockOwner(file).Equals(Environment.MachineName, StringComparison.InvariantCultureIgnoreCase);
        }

        private static string GetLockOwner(FileInfo file)
        {
            var owner = file.Name.Replace(".lock", "");

            if (owner.Equals("UniNFeServico", StringComparison.InvariantCultureIgnoreCase) ||
                owner.Equals("UniNFe.Service", StringComparison.InvariantCultureIgnoreCase) ||
                owner.Equals("UniNFe", StringComparison.InvariantCultureIgnoreCase))
            {
                owner = GetLockValue(file, "Estação:", owner);
            }

            return owner;
        }

        private static string GetLockValue(FileInfo file, string prefix, string defaultValue = "")
        {
            try
            {
                foreach (var line in File.ReadAllLines(file.FullName))
                {
                    if (line.StartsWith(prefix, StringComparison.InvariantCultureIgnoreCase))
                    {
                        return line.Substring(prefix.Length).Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                Auxiliar.WriteLog(string.Format("{0} não foi possível ler o lock '{1}'. Erro: {2}", LockLogPrefix, file.FullName, ex.Message), false, true);
            }

            return defaultValue;
        }

        private static int GetLockProcessId(FileInfo file)
        {
            int processId;
            return int.TryParse(GetLockValue(file, "ProcessoId:"), out processId) ? processId : 0;
        }

        private static bool LockPertenceAoProcesso(FileInfo file, int processoAtual) =>
            IsCurrentInstanceLock(file) && GetLockProcessId(file) == processoAtual;

        internal static bool PastaPossuiLockDeOutraInstancia(Empresa empresa)
        {
            var pastaBase = empresa.PastaBase;
            if (string.IsNullOrEmpty(pastaBase))
            {
                return false;
            }

            try
            {
                var processoAtual = Process.GetCurrentProcess().Id;
                return GetLockFiles(pastaBase).Any(file => !LockPertenceAoProcesso(file, processoAtual));
            }
            catch (DirectoryNotFoundException)
            {
                return false;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Auxiliar.WriteLog(string.Format("{0} não foi possível verificar os locks na pasta '{1}'. Erro: {2}",
                    LockLogPrefix, pastaBase, ex.Message), false, true);
                return true;
            }
        }

        private static bool IsUniNFeProcessName(string processName)
        {
            return !string.IsNullOrEmpty(processName) &&
                processName.ToLower().Contains("uninfe");
        }

        private static bool HasOtherUniNFeProcessRunning()
        {
            foreach (var process in Process.GetProcesses())
            {
                try
                {
                    if (process.Id != Process.GetCurrentProcess().Id && IsUniNFeProcessName(process.ProcessName))
                    {
                        return true;
                    }
                }
                catch
                {
                }
                finally
                {
                    process.Dispose();
                }
            }

            return false;
        }

        private static bool IsLockProcessRunning(FileInfo file)
        {
            var processId = GetLockProcessId(file);
            if (processId <= 0)
            {
                return HasOtherUniNFeProcessRunning();
            }

            try
            {
                using (var process = Process.GetProcessById(processId))
                {
                    var processName = GetLockValue(file, "Processo:");

                    return process.Id != Process.GetCurrentProcess().Id &&
                        (string.IsNullOrEmpty(processName) ||
                         process.ProcessName.Equals(processName, StringComparison.InvariantCultureIgnoreCase) ||
                         IsUniNFeProcessName(process.ProcessName));
                }
            }
            catch (ArgumentException)
            {
                return false;
            }
            catch (Exception ex)
            {
                Auxiliar.WriteLog(string.Format("{0} não foi possível verificar o processo do lock '{1}'. Erro: {2}", LockLogPrefix, file.FullName, ex.Message), false, true);
                return true;
            }
        }

        private static bool TryDeleteStaleCurrentMachineLock(FileInfo file)
        {
            if (!GetLockOwner(file).Equals(Environment.MachineName, StringComparison.InvariantCultureIgnoreCase))
            {
                return false;
            }

            if (IsLockProcessRunning(file))
            {
                return false;
            }

            try
            {
                Auxiliar.WriteLog(string.Format("{0} lock órfão removido automaticamente. Lock='{1}'.", LockLogPrefix, file.FullName), false, true);
                file.Delete();
                return true;
            }
            catch (Exception ex)
            {
                Auxiliar.WriteLog(string.Format("{0} não foi possível remover o lock órfão '{1}'. Erro: {2}", LockLogPrefix, file.FullName, ex.Message), false, true);
                return false;
            }
        }

        private static void WriteLockFile(string file)
        {
            using (var sw = new StreamWriter(file, false)
            {
                AutoFlush = true
            })
            {
                sw.WriteLine("Iniciado em: {0:dd/MM/yyyy hh:mm:ss}", DateTime.Now);
                sw.WriteLine("Estação: {0}", Environment.MachineName);
                sw.WriteLine("IP: {0}", Functions.GetIPAddress());
                sw.WriteLine("Aplicativo: {0}", Propriedade.NomeAplicacao);
                sw.WriteLine("Processo: {0}", Process.GetCurrentProcess().ProcessName);
                sw.WriteLine("ProcessoId: {0}", Process.GetCurrentProcess().Id);
                sw.Flush();
                sw.Close();
            }
        }

        private static FileStream CreateCanonicalLockFile(string file)
        {
            return new FileStream(file, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
        }

        /// <summary>
        /// Verifica se já existe alguma instância do UniNFe executando para os diretórios informados
        /// <para>Se existir, retorna uma mensagem com todos os diretórios que estão executando uma instânmcia do UniNFe</para>
        /// </summary>
        /// <param name="showMessage">Se verdadeiro, irá exibir a mensage e retornar o resultado
        /// <para>O padrão é verdadeiro</para></param>
        /// <returns></returns>
        public static void CanRun(Empresa empresaX)
        {
            var empresas = empresaX == null ? Empresas.Configuracoes : new List<Empresa> { empresaX };
            if (empresas == null)
            {
                return;
            }

            //se no diretório de envio existir o arquivo "nome da máquina.locked" o diretório já está sendo atendido por alguma instancia do UniNFe

            foreach (var emp in empresas)
            {
                if (string.IsNullOrEmpty(emp.PastaBase))
                {
                    throw new Components.Exceptions.ProblemaExecucaoUniNFe("Pasta de envio da empresa '" + emp.Nome + "' não está definida.");
                }
                else
                {
                    var dir = emp.PastaBase;

                    if (!Directory.Exists(dir))
                    {
                        throw new Components.Exceptions.ProblemaExecucaoUniNFe("Pasta de envio da empresa '" + emp.Nome + "' não existe.");
                    }
                    else
                    {
                        //se já existe um arquivo de lock e o nome do arquivo for diferente desta máquina
                        //não pode deixar executar                        

                        Auxiliar.WriteLog(string.Format("{0} verificando locks na pasta '{1}'.", LockLogPrefix, dir), false, true);

                        foreach (var fileLock in from x in GetLockFiles(dir)
                                                 where empresaX == null || !IsCurrentInstanceLock(x)
                                                 select x)
                        {
                            if (TryDeleteStaleCurrentMachineLock(fileLock))
                            {
                                continue;
                            }

                            Auxiliar.WriteLog(string.Format("{0} bloqueada execução. Lock encontrado: '{1}'.", LockLogPrefix, fileLock.FullName), false, true);

                            throw new Components.Exceptions.AppJaExecutando("Já existe uma instância do UniNFe em Execução que atende a conjunto de pastas: " +
                                dir + " (*Incluindo subdiretórios).\r\n\r\n" +
                                "Nome da estação que está executando: " + GetLockOwner(fileLock));
                        }
                    }
                }
            }
        }

        public static void CanRunConfiguredFolders()
        {
            if (!File.Exists(Propriedade.NomeArqEmpresas))
            {
                return;
            }

            try
            {
                var axml = XElement.Load(Propriedade.NomeArqEmpresas);
                var empresas = axml.Descendants(NFeStrConstants.Registro);

                foreach (var item in empresas)
                {
                    var cnpj = item.Attribute(TpcnResources.CNPJ.ToString()).Value;
                    var servico = Propriedade.TipoAplicativo;

                    if (item.Attribute(NFeStrConstants.Servico) != null)
                    {
                        servico = (TipoAplicativo)Convert.ToInt16(item.Attribute(NFeStrConstants.Servico).Value.Trim());
                    }

                    var empresa = new Empresa
                    {
                        CNPJ = cnpj,
                        Servico = servico
                    };
                    var arquivoConfig = empresa.NomeArquivoConfig;

                    if (!File.Exists(arquivoConfig))
                    {
                        continue;
                    }

                    var doc = new XmlDocument();
                    doc.Load(arquivoConfig);

                    var nodes = doc.GetElementsByTagName(NFeStrConstants.PastaXmlEnvio);
                    if (nodes.Count == 0 || string.IsNullOrWhiteSpace(nodes[0].InnerText))
                    {
                        continue;
                    }

                    var pastaBase = Path.GetDirectoryName(nodes[0].InnerText.Trim().TrimEnd('\\'));
                    if (string.IsNullOrEmpty(pastaBase) || !Directory.Exists(pastaBase))
                    {
                        continue;
                    }

                    Auxiliar.WriteLog(string.Format("{0} verificação prévia de lock na pasta '{1}'.", LockLogPrefix, pastaBase), false, true);

                    foreach (var fileLock in GetLockFiles(pastaBase))
                    {
                        if (TryDeleteStaleCurrentMachineLock(fileLock))
                        {
                            continue;
                        }

                        Auxiliar.WriteLog(string.Format("{0} bloqueada execução na verificação prévia. Lock encontrado: '{1}'.", LockLogPrefix, fileLock.FullName), false, true);

                        throw new Components.Exceptions.AppJaExecutando("Já existe uma instância do UniNFe em Execução que atende a conjunto de pastas: " +
                            pastaBase + " (*Incluindo subdiretórios).\r\n\r\n" +
                            "Nome da estação que está executando: " + GetLockOwner(fileLock));
                    }
                }
            }
            catch (Components.Exceptions.AppJaExecutando)
            {
                throw;
            }
            catch (Exception ex)
            {
                Auxiliar.WriteLog(string.Format("{0} não foi possível concluir a verificação prévia de locks. Erro: {1}", LockLogPrefix, ex.Message), false, true);
            }
        }

        /// <summary>
        /// Cria os arquivos de lock para os diretórios de envio que esta instância vai atender.
        /// <param name="clearIfExist">Se verdadeiro, irá excluir os arquivos existentes antes de recriar</param>
        /// </summary>
        public static void CreateLockFile(bool clearIfExist = false)
        {
            if (Empresas.Configuracoes == null || Empresas.Configuracoes.Count == 0)
            {
                return;
            }

            if (clearIfExist)
            {
                ClearLockFiles(false);
            }

            var diretorios = (from d in Empresas.Configuracoes
                              where !d.ConfiguracaoAusente
                              select d.PastaBase).Distinct(StringComparer.InvariantCultureIgnoreCase);

            foreach (var dir in diretorios)
            {
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                {
                    CriarLockPasta(dir);
                }
            }
        }

        internal static void RestabelecerLockDaEmpresa(Empresa empresa, bool reativarEmpresa = false)
        {
            if (!Configuracoes.Contains(empresa) ||
                (empresa.ConfiguracaoAusente && (!reativarEmpresa || !File.Exists(empresa.NomeArquivoConfig))))
            {
                return;
            }

            var dir = empresa.PastaBase;
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
            {
                return;
            }

            var processoAtual = Process.GetCurrentProcess().Id;
            foreach (var lockFile in GetLockFiles(dir))
            {
                if (LockPertenceAoProcesso(lockFile, processoAtual))
                {
                    empresa.ConfiguracaoAusente = false;
                    return;
                }

                if (!TryDeleteStaleCurrentMachineLock(lockFile))
                {
                    throw OutroProcessoAtendePasta(dir, lockFile);
                }
            }

            CriarLockPasta(dir);
            empresa.ConfiguracaoAusente = false;
        }

        private static void CriarLockPasta(string dir, bool removerLockOrfao = true)
        {
            var canonicalFile = GetLockFile(dir);

            try
            {
                using (var fs = CreateCanonicalLockFile(canonicalFile))
                {
                    fs.Close();
                }

                WriteLockFile(canonicalFile);

                Auxiliar.WriteLog(string.Format("{0} lock criado. Pasta='{1}', Lock='{2}'.", LockLogPrefix, dir, canonicalFile), false, true);
            }
            catch (IOException)
            {
                var lockFile = new FileInfo(canonicalFile);

                if (removerLockOrfao && TryDeleteStaleCurrentMachineLock(lockFile))
                {
                    using (var fs = CreateCanonicalLockFile(canonicalFile))
                    {
                        fs.Close();
                    }

                    WriteLockFile(canonicalFile);

                    Auxiliar.WriteLog(string.Format("{0} lock recriado após remoção de lock órfão. Pasta='{1}', Lock='{2}'.", LockLogPrefix, dir, canonicalFile), false, true);
                    return;
                }

                Auxiliar.WriteLog(string.Format("{0} não criou lock porque já existe lock canônico. Pasta='{1}', Lock='{2}'.", LockLogPrefix, dir, canonicalFile), false, true);

                throw OutroProcessoAtendePasta(dir, lockFile);
            }
        }

        private static Components.Exceptions.AppJaExecutando OutroProcessoAtendePasta(string dir, FileInfo lockFile) =>
            new Components.Exceptions.AppJaExecutando("Já existe uma instância do UniNFe em Execução que atende a conjunto de pastas: " +
                dir + " (*Incluindo subdiretórios).\r\n\r\n" +
                "Nome da estação que está executando: " + GetLockOwner(lockFile));

        #region CarregaConfiguracao()

        private static bool TentarAdquirirLockNaRecarga(Empresa empresa)
        {
            try
            {
                var pastaBase = empresa.PastaBase;
                if (string.IsNullOrEmpty(pastaBase) || !Directory.Exists(pastaBase))
                {
                    return false;
                }

                var processoAtual = Process.GetCurrentProcess().Id;
                var locks = GetLockFiles(pastaBase).ToList();
                if (locks.Any(arquivo => !LockPertenceAoProcesso(arquivo, processoAtual)))
                {
                    return false;
                }

                if (locks.Count == 0)
                {
                    CriarLockPasta(pastaBase, removerLockOrfao: false);
                }

                return true;
            }
            catch (Exception ex)
            {
                Auxiliar.WriteLog(string.Format("{0} empresa {1} mantida suspensa na recarga. Erro: {2}",
                    LockLogPrefix, empresa.CNPJ, ex.Message), false, true);
                return false;
            }
        }

        internal static void RecarregarEmpresa(Empresa empresa)
        {
            if (!Configuracoes.Contains(empresa))
            {
                return;
            }

            var dados = new Empresa
            {
                CNPJ = empresa.CNPJ,
                Nome = empresa.Nome,
                Servico = empresa.Servico
            };
            var tipoErro = 0;
            var erro = dados.BuscaConfiguracao(ref tipoErro);
            if (tipoErro == 1)
            {
                // Preserve a posição usada pelos monitores e retire apenas este cadastro do processamento.
                empresa.ConfiguracaoAusente = true;
                empresa.X509Certificado = null;
            }
            else if (Configuracoes.Contains(empresa))
            {
                empresa.AplicarConfiguracaoRecarregada(dados);
                if (tipoErro == 0 && empresa.ConfiguracaoAusente)
                {
                    RestabelecerLockDaEmpresa(empresa, reativarEmpresa: true);
                }
            }

            if (tipoErro != 0)
            {
                File.WriteAllText(CriaArquivoDeErro(dados), erro);
            }
        }

        /// <summary>
        /// Carregar as configurações de todas as empresas na coleção "Configuracoes"
        /// </summary>
        /// <remarks>
        /// Autor: Wandrey Mundin Ferreira
        /// Data: 29/07/2010
        /// </remarks>
        public static void CarregaConfiguracao(bool uniNFeServico = false)
        {
            var empresasSemConfiguracao = Configuracoes.FindAll(empresa => empresa.ConfiguracaoAusente);
            foreach (var empresaAnterior in Empresas.Configuracoes)
            {
                GerenciadorPinCertificadoA3.Liberar(empresaAnterior);
            }

            Empresas.Configuracoes.Clear();
            Empresas.ExisteErroDiretorio = false;
            Empresas.CriarPasta(true);

            if (File.Exists(Propriedade.NomeArqEmpresas))
            {
                var nomeArq2 = Propriedade.PastaExecutavel + "\\UniNfeEmpresa2.xml";
                var nomeArq3 = Propriedade.PastaExecutavel + "\\UniNfeEmpresa3.xml";

                #region Testar arquivo de empresa, se erro vai buscar os backups

                if (!AbrirArqEmpresa(nomeArq2))
                {
                    if (!AbrirArqEmpresa(nomeArq3))
                    {
                        AbrirArqEmpresa();
                    }
                }

                #endregion

                XElement axml;

                try
                {
                    axml = XElement.Load(Propriedade.NomeArqEmpresas);
                }
                catch
                {
                    throw;
                }

                try
                {
                    if (TestarArqEmpresa(Propriedade.NomeArqEmpresas, false)) //Segundo parâmetro sempre tem que ser falso quando é o arquivo principal das empresas
                    {
                        if (!TestarArqEmpresa(nomeArq2, true))
                        {
                            File.Copy(Propriedade.NomeArqEmpresas, nomeArq2, true);
                        }

                        if (!TestarArqEmpresa(nomeArq3, true))
                        {
                            File.Copy(Propriedade.NomeArqEmpresas, nomeArq3, true);
                        }
                    }

                    var b1 = axml.Descendants(NFeStrConstants.Registro);
                    foreach (var item in b1)
                    {
                        var empresa = new Empresa
                        {
                            CNPJ = item.Attribute(TpcnResources.CNPJ.ToString()).Value,
                            Nome = item.Element(NFeStrConstants.Nome).Value.Trim(),
                            Servico = Propriedade.TipoAplicativo
                        };
                        if (item.Attribute(NFeStrConstants.Servico) != null)
                        {
                            empresa.Servico = (TipoAplicativo)Convert.ToInt16(item.Attribute(NFeStrConstants.Servico).Value.Trim());
                        }

                        string cArqErro = null;
                        var erro = false;
                        var leuConfiguracao = false;

                        try
                        {
                            var tipoerro = 0;
                            var rc = empresa.BuscaConfiguracao(ref tipoerro);
                            leuConfiguracao = tipoerro == 0;
                            switch (tipoerro)
                            {
                                case 1:
                                    erro = true;
                                    throw new Exception(rc);

                                case 2: //Não localizou o certificado digital na hora de chamar o empresa.BuscaConfiguracao()
                                    //Quando é pelo serviço ele testa o certificado digital em outro ponto, justamente para não gerar o erro, dando tempo para o windows carregar o que é necessário para o bom funcionamento antes.
                                    if (!uniNFeServico)
                                    {
                                        throw new Exception(rc);
                                    }
                                    break;
                            }
                        }
                        catch (Exception ex)
                        {
                            try
                            {
                                ///
                                /// nao acessar o metodo Auxiliar.GravarArqErroERP(string Arquivo, string Erro) já que nela tem a pesquisa da empresa
                                /// com base em "int emp = Empresas.FindEmpresaByThread();" e neste ponto ainda não foi criada
                                /// as thread's
                                cArqErro = CriaArquivoDeErro(empresa);

                                //Grava arquivo de ERRO para o ERP
                                File.WriteAllText(cArqErro, ex.Message);
                            }
                            catch { }
                        }

                        var indisponivel = empresasSemConfiguracao.Find(anterior =>
                            anterior.CNPJ == empresa.CNPJ && anterior.Servico == empresa.Servico);
                        if (indisponivel != null && (!leuConfiguracao || !TentarAdquirirLockNaRecarga(empresa)))
                        {
                            // Mantenha a posição do cadastro suspenso até poder atender a pasta com um lock próprio.
                            empresa.X509Certificado?.Dispose();
                            Configuracoes.Add(indisponivel);
                            continue;
                        }

                        if (!erro)
                        {
                            ///
                            /// mesmo com erro, adicionar a lista para que o usuário possa altera-la
                            empresa.ChecaCaminhoDiretorio();

                            if (!string.IsNullOrEmpty(Empresas.ErroCaminhoDiretorio) && Empresas.ExisteErroDiretorio)
                            {
                                try
                                {
                                    if (cArqErro == null)
                                    {
                                        cArqErro = CriaArquivoDeErro(empresa);
                                    }
                                    //Grava arquivo de ERRO para o ERP
                                    File.AppendAllText(cArqErro, "Erros de diretorios:\r\n\r\n" + Empresas.ErroCaminhoDiretorio, Encoding.Default);
                                }
                                catch { }
                            }
                            Configuracoes.Add(empresa);
                        }
                    }
                }
                catch
                {
                    throw;
                }

            }

            if (!Empresas.ExisteErroDiretorio)
            {
                Empresas.CriarPasta(false);
            }

        }

        /// <summary>
        /// Testar se o arquivo de empresa está integro, sem falhas.
        /// </summary>
        /// <param name="arqEmpresa"></param>
        /// <returns>Arquivo está ok</returns>
        public static bool TestarArqEmpresa(string arqEmpresa, bool testarIgualdadeComArquivoPrincipal)
        {
            var ok = true;

            if (!File.Exists(arqEmpresa))
            {
                ok = false;
            }
            else if (new FileInfo(arqEmpresa).Length <= 100)
            {
                ok = false;
            }
            else
            {
                try
                {
                    var axml = XElement.Load(arqEmpresa);
                }
                catch
                {
                    ok = false;
                }
            }

            if (ok && testarIgualdadeComArquivoPrincipal)
            {
                var doc1 = new XmlDocument();
                var doc2 = new XmlDocument();
                doc1.Load(Propriedade.NomeArqEmpresas); //Arquivo de empresas principal
                doc2.Load(arqEmpresa); //Arquivo de backup do arquivo de empresas

                if (doc2.OuterXml != doc1.OuterXml)
                {
                    ok = false;
                }
            }

            return ok;
        }

        #endregion

        public static bool AbrirArqEmpresa(string nomeArq = "")
        {
            try
            {
                var axml = XElement.Load(Propriedade.NomeArqEmpresas);
                return true;
            }
            catch
            {
                if (!string.IsNullOrWhiteSpace(nomeArq))
                {
                    return CopiarSalvaEmpresa(nomeArq);
                }
            }

            return false;
        }

        private static bool CopiarSalvaEmpresa(string nomeArq)
        {
            if (TestarArqEmpresa(nomeArq, false)) //Neste ponto o segundo parâmetro sempre tem que ser falso, pois não posso testar a igualdade do arquivo principal com o de backup, pois neste ponto entende-se que o principal está danificado, ou nem teria chegado aqui.
            {
                try
                {
                    File.Copy(nomeArq, Propriedade.NomeArqEmpresas, true);
                    var axml = XElement.Load(Propriedade.NomeArqEmpresas);
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            return false;
        }

        private static string CriaArquivoDeErro(Empresa empresa)
        {
            string cArqErro;

            if (string.IsNullOrEmpty(empresa.PastaXmlRetorno))
            {
                cArqErro = Path.Combine(Propriedade.PastaGeralRetorno, string.Format(Propriedade.NomeArqERRUniNFe, DateTime.Now.ToString("yyyyMMddTHHmmss")));
            }
            else
            {
                cArqErro = Path.Combine(empresa.PastaXmlRetorno, string.Format(Propriedade.NomeArqERRUniNFe, DateTime.Now.ToString("yyyyMMddTHHmmss")));
            }

            if (!Directory.Exists(Path.GetDirectoryName(cArqErro)))
            {
                cArqErro = Path.Combine(Propriedade.PastaLog, Path.GetFileName(cArqErro));
            }
            return cArqErro;
        }

        /// <summary>
        /// Exclui todos os arquivos de lock existentes nas configurações de pasta das empresas
        /// <param name="confirm">Se verdadeiro confirma antes de apagar os arquivos</param>
        /// </summary>
        public static bool ClearLockFiles(bool confirm = true)
        {
            if (Empresas.Configuracoes == null || Empresas.Configuracoes.Count == 0)
            {
                return true;
            }

            var result = false;

            if (confirm && MessageBox.Show("Exclui os arquivos de \".lock\" configurados para esta instância?\r\nA aplicação será encerrada ao terminar a exclusão dos arquivos.\r\n\r\n\tTem certeza que deseja continuar? ", "Arquivos de .lock", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return false;
            }

            try
            {
                Cursor.Current = Cursors.WaitCursor;

                var processoAtual = Process.GetCurrentProcess().Id;
                foreach (var empresa in Empresas.Configuracoes)
                {
                    if (empresa.ConfiguracaoAusente)
                    {
                        var pastaBase = empresa.PastaBase;
                        if (!string.IsNullOrEmpty(pastaBase))
                        {
                            var lockFile = new FileInfo(GetLockFile(pastaBase));
                            if (lockFile.Exists && LockPertenceAoProcesso(lockFile, processoAtual))
                            {
                                lockFile.Delete();
                            }
                        }

                        continue;
                    }

                    empresa.DeleteLockFile();
                }
                if (confirm)
                {
                    MessageBox.Show("Arquivos de \".lock\" excluídos com sucesso.", "Aviso!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                result = true;
            }
            catch (Exception ex)
            {
                if (confirm)
                {
                    MessageBox.Show(ex.Message, "Erro!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
            return result;
        }

        #region CriarPasta()
        /// <summary>
        /// Criar as pastas para todas as empresas cadastradas e configuradas no sistema se as mesmas não existirem
        /// </summary>
        /// <by>Wandrey Mundin Ferreira</by>
        /// <date>29/09/2009</date>
        public static void CriarPasta(bool onlygeral)
        {
            if (onlygeral)
            {
                if (!Directory.Exists(Propriedade.PastaGeral))
                {
                    Directory.CreateDirectory(Propriedade.PastaGeral);
                }

                if (!Directory.Exists(Propriedade.PastaGeralRetorno))
                {
                    Directory.CreateDirectory(Propriedade.PastaGeralRetorno);
                }

                if (!Directory.Exists(Propriedade.PastaGeralTemporaria))
                {
                    Directory.CreateDirectory(Propriedade.PastaGeralTemporaria);
                }

                if (!Directory.Exists(Propriedade.PastaLog))
                {
                    Directory.CreateDirectory(Propriedade.PastaLog);
                }
            }
            else
            {
                foreach (var empresa in Empresas.Configuracoes.Where(empresa => !empresa.ConfiguracaoAusente))
                {
                    empresa.CriarPastasDaEmpresa();
                }
                Empresas.CriarSubPastaEnviado();
            }
        }
        #endregion

        #region CriarSubPastaEnviado()
        /// <summary>
        /// Criar as subpastas (Autorizados/Denegados/EmProcessamento) dentro da pasta dos XML´s enviados para todas as empresas cadastradas e configuradas
        /// </summary>
        /// <remarks>
        /// Autor: Wandrey Mundin Ferreira
        /// Date: 20/04/2010
        /// </remarks>
        private static void CriarSubPastaEnviado()
        {
            foreach (var empresa in Empresas.Configuracoes.Where(empresa => !empresa.ConfiguracaoAusente))
            {
                empresa.CriarSubPastaEnviado();
            }
        }
        #endregion

        #region FindConfEmpresa()
        /// <summary>
        /// Procurar o cnpj na coleção das empresas
        /// </summary>
        /// <param name="cnpj">CNPJ a ser pesquisado</param>
        /// <param param name="servico">Serviço a ser pesquisado</param>
        /// <returns>objeto empresa localizado, null se nada for localizado</returns>
        public static Empresa FindConfEmpresa(string cnpj, TipoAplicativo servico)
        {
            Empresa retorna = null;
            foreach (var empresa in Empresas.Configuracoes)
            {
                if (empresa.CNPJ.Equals(cnpj) && empresa.Servico.Equals(servico))
                {
                    retorna = empresa;
                    break;
                }
            }
            return retorna;
        }
        #endregion

        /// <summary>Verifica a titularidade do XML de configuração, inclusive entre tipos fiscais diferentes.</summary>
        public static void ValidarArquivoConfiguracaoExclusivo(Empresa empresa, Empresa anterior = null)
        {
            var conflito = Configuracoes.FirstOrDefault(cadastrada =>
                !ReferenceEquals(cadastrada, anterior) && MesmoArquivoConfiguracao(empresa, cadastrada));
            if (conflito != null)
            {
                throw new InvalidOperationException("A empresa '" + conflito.Nome + "' já utiliza o mesmo arquivo de configuração.");
            }
        }

        internal static bool MesmoArquivoConfiguracao(Empresa primeira, Empresa segunda) =>
            string.Equals(Path.GetFullPath(primeira.NomeArquivoConfig), Path.GetFullPath(segunda.NomeArquivoConfig),
                StringComparison.OrdinalIgnoreCase);

        #region FindConfEmpresaIndex()
        /// <summary>
        /// Procurar o cnpj na coleção das empresas
        /// </summary>
        /// <param name="cnpj">CNPJ a ser pesquisado</param>
        /// <param name="servico">Serviço a ser pesquisado</param>
        /// <returns>Retorna o index do objeto localizado ou null se nada for localizado</returns>
        public static int FindConfEmpresaIndex(string cnpj, TipoAplicativo servico)
        {
            var retorna = -1;

            for (var i = 0; i < Empresas.Configuracoes.Count; i++)
            {
                var empresa = Empresas.Configuracoes[i];

                if (empresa.CNPJ.Equals(cnpj) && empresa.Servico.Equals(servico))
                {
                    retorna = i;
                    break;
                }
            }
            return retorna;
        }
        #endregion

        /// <summary>
        /// Retorna a empresa pela thread atual
        /// </summary>
        /// <returns></returns>
        public static int FindEmpresaByThread() => Convert.ToInt32(Thread.CurrentThread.Name);

        #region verificaPasta
        public static void VerificaPasta(Empresa empresa, XmlElement configElemento, string tagName, string descricao, bool isObrigatoria)
        {
            var node = configElemento.GetElementsByTagName(tagName)[0];
            if (node != null)
            {
                if (!isObrigatoria && node.InnerText.Trim() == "")
                {
                    return;
                }

                if (isObrigatoria && node.InnerText.Trim() == "")
                {
                    Empresas.ExisteErroDiretorio = true;
                    ErroCaminhoDiretorio += "Empresa: " + empresa.Nome + "   : \"" + descricao + "\"\r\n";
                }
                else
                    if (!Directory.Exists(node.InnerText.Trim()) && node.InnerText.Trim() != "")
                    {
                        Empresas.ExisteErroDiretorio = true;
                        ErroCaminhoDiretorio += "Empresa: " + empresa.Nome + "   Pasta: " + node.InnerText.Trim() + "\r\n";
                    }
            }
            else
            {
                if (isObrigatoria)
                {
                    Empresas.ExisteErroDiretorio = true;
                    ErroCaminhoDiretorio += "Empresa: " + empresa.Nome + "   : \"" + descricao + "\"\r\n";
                }
            }
        }
        #endregion

        #region Conta quantas empresas sao para NFe/CTe/MDFe/NFCe
        public static int CountEmpresasNFe
        {
            get
            {
                if (Configuracoes == null)
                {
                    return 0;
                }

                return Configuracoes.Where(x => x.Servico != TipoAplicativo.Nfse).Count();
            }
        }
        #endregion

        #region Conta quantas empresas sao para NFSe
        public static int CountEmpresasNFse
        {
            get
            {
                if (Configuracoes == null)
                {
                    return 0;
                }

                return Configuracoes.Where(x => x.Servico == TipoAplicativo.Nfse).Count();
            }
        }
        #endregion
    }
}
