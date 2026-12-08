using Microsoft.Win32.SafeHandles;
using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using FILETIME = System.Runtime.InteropServices.ComTypes.FILETIME;

namespace NFe.Service
{
    internal static class XMLSemRaiz
    {
        private const uint GenericRead = 0x80000000;
        private const uint DeleteAccess = 0x00010000;
        private const uint ReadAttributes = 0x00000080;
        private const uint OpenExisting = 3;
        private const uint BackupSemantics = 0x02000000;
        private const uint OpenReparsePoint = 0x00200000;
        private const int FileRenameInfo = 3;
        private const int ErrorFileNotFound = 2;
        private const int ErrorPathNotFound = 3;
        private const int ErrorFileExists = 80;
        private const int ErrorAlreadyExists = 183;

        internal static FileStream AbrirParaConferencia(string caminho)
        {
            // O mesmo handle mantém o arquivo exclusivo da leitura até a movimentação.
            var handle = CreateFileW(caminho, GenericRead | DeleteAccess, FileShare.None, IntPtr.Zero,
                OpenExisting, OpenReparsePoint, IntPtr.Zero);
            try
            {
                if (handle.IsInvalid)
                {
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                }

                return new FileStream(handle, FileAccess.Read);
            }
            catch
            {
                handle.Dispose();
                throw;
            }
        }

        internal static SafeFileHandle AbrirDiretorio(string caminho, bool aceitarAusente = false)
        {
            // Segue os aliases e impede a remoção do diretório enquanto o handle estiver aberto.
            var caminhoCompleto = Path.GetFullPath(caminho);
            if (caminhoCompleto.Length > Path.GetPathRoot(caminhoCompleto).Length)
            {
                caminhoCompleto = caminhoCompleto.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            }

            var handle = CreateFileW(caminhoCompleto, ReadAttributes,
                FileShare.ReadWrite, IntPtr.Zero, OpenExisting, BackupSemantics, IntPtr.Zero);
            if (!handle.IsInvalid)
            {
                return handle;
            }

            var erro = Marshal.GetLastWin32Error();
            handle.Dispose();
            if (aceitarAusente && (erro == ErrorFileNotFound || erro == ErrorPathNotFound))
            {
                return null;
            }

            throw new Win32Exception(erro);
        }

        internal static Arquivo IdentificarDiretorio(SafeFileHandle diretorio)
        {
            var informacoes = Identificar(diretorio);
            if (!informacoes.TemIdentidade || (informacoes.Atributos & FileAttributes.Directory) == 0)
            {
                throw new IOException("Não foi possível confirmar a identidade física do diretório.");
            }

            return informacoes;
        }

        internal static Arquivo Identificar(FileStream arquivo) => Identificar(arquivo.SafeFileHandle);

        internal static string DiretorioDoArquivo(FileStream arquivo) =>
            Path.GetDirectoryName(ObterCaminhoFinal(arquivo.SafeFileHandle));

        internal static string ObterCaminhoFinal(SafeFileHandle handle)
        {
            var caminho = new StringBuilder(260);
            while (true)
            {
                var tamanho = GetFinalPathNameByHandleW(handle, caminho, (uint)caminho.Capacity, 0);
                if (tamanho == 0)
                {
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                }

                if (tamanho < caminho.Capacity)
                {
                    return caminho.ToString();
                }

                caminho.EnsureCapacity(checked((int)tamanho + 1));
            }
        }

        private static Arquivo Identificar(SafeFileHandle handle)
        {
            if (!GetFileInformationByHandle(handle, out var informacoes))
            {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }

            return informacoes;
        }

        internal static bool Confirmar(Stream arquivo, out string impedimento)
        {
            impedimento = null;
            // Um fragmento bem formado permite reconhecer o fim sem raiz sem depender do idioma da exceção.
            var ajustes = new XmlReaderSettings { ConformanceLevel = ConformanceLevel.Fragment, DtdProcessing = DtdProcessing.Prohibit };
            try
            {
                using (var leitor = XmlReader.Create(arquivo, ajustes))
                {
                    while (leitor.Read())
                    {
                        switch (leitor.NodeType)
                        {
                            case XmlNodeType.XmlDeclaration:
                            case XmlNodeType.Whitespace:
                            case XmlNodeType.Comment:
                            case XmlNodeType.ProcessingInstruction:
                                continue;
                            default:
                                impedimento = leitor.NodeType == XmlNodeType.Element
                                    ? "A segunda leitura encontrou um elemento XML."
                                    : "A segunda leitura encontrou conteúdo fora dos tipos permitidos para um XML sem raiz.\r\nTipoNoXML|" + leitor.NodeType;
                                return false;
                        }
                    }
                }

                return true;
            }
            catch (XmlException ex)
            {
                impedimento = "O leitor recusou o XML na segunda leitura, antes de confirmar que está sem raiz.\r\n" +
                    "MensagemConfirmacaoXML|" + ex.Message + "\r\nLinhaConfirmacaoXML|" + ex.LineNumber +
                    "\r\nPosicaoConfirmacaoXML|" + ex.LinePosition;
                return false;
            }
        }

        internal static string MoverParaErro(FileStream arquivo, string pastaConfirmada, string pasta, string nome)
        {
            var erro = Renomear(arquivo.SafeFileHandle, Path.Combine(pastaConfirmada, nome));
            if (erro == ErrorFileExists || erro == ErrorAlreadyExists)
            {
                nome = Path.GetFileNameWithoutExtension(nome) + "." + Guid.NewGuid().ToString("N") + Path.GetExtension(nome);
                erro = Renomear(arquivo.SafeFileHandle, Path.Combine(pastaConfirmada, nome));
            }

            if (erro != 0)
            {
                throw new Win32Exception(erro);
            }

            return Path.Combine(pasta, nome);
        }

        private static int Renomear(SafeFileHandle arquivo, string destino)
        {
            var nome = Encoding.Unicode.GetBytes(destino + '\0');
            var posicaoNome = Marshal.OffsetOf(typeof(Destino), nameof(Destino.PrimeiroCaractere)).ToInt32();
            var tamanho = Math.Max(Marshal.SizeOf(typeof(Destino)), posicaoNome + nome.Length);
            var buffer = Marshal.AllocHGlobal(tamanho);
            try
            {
                var cabecalho = new Destino { TamanhoNome = nome.Length - sizeof(char) };
                Marshal.StructureToPtr(cabecalho, buffer, false);
                Marshal.Copy(nome, 0, IntPtr.Add(buffer, posicaoNome), nome.Length);
                return SetFileInformationByHandle(arquivo, FileRenameInfo, buffer, tamanho) ? 0 : Marshal.GetLastWin32Error();
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Destino
        {
            public uint Substituir;
            public IntPtr DiretorioRaiz;
            public int TamanhoNome;
            public ushort PrimeiroCaractere;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct Arquivo
        {
            public FileAttributes Atributos;
            public FILETIME Criacao;
            public FILETIME UltimoAcesso;
            public FILETIME UltimaGravacao;
            public uint Volume;
            public uint TamanhoAlto;
            public uint TamanhoBaixo;
            public uint TotalVinculos;
            public uint IdAlto;
            public uint IdBaixo;

            internal bool TemIdentidade => IdAlto != 0 || IdBaixo != 0;

            internal string ObterImpedimentoDeMovimentacao()
            {
                if ((Atributos & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0)
                {
                    return "O caminho aponta para um diretório ou ponto de reanálise.\r\nAtributosEntrada|" + Atributos;
                }

                if (!TemIdentidade)
                {
                    return "O sistema de arquivos não forneceu uma identidade válida para confirmar que é o mesmo arquivo.";
                }

                return TotalVinculos == 1 ? null : "A quantidade de vínculos do arquivo é diferente de um.\r\nVinculosEntrada|" + TotalVinculos;
            }

            internal bool MesmaIdentidade(Arquivo outro) => Volume == outro.Volume && IdAlto == outro.IdAlto && IdBaixo == outro.IdBaixo;

            internal bool MesmoArquivo(Arquivo anterior) => MesmaIdentidade(anterior) &&
                Criacao.Equals(anterior.Criacao) && UltimaGravacao.Equals(anterior.UltimaGravacao) &&
                TamanhoAlto == anterior.TamanhoAlto && TamanhoBaixo == anterior.TamanhoBaixo;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        private static extern SafeFileHandle CreateFileW(string nome, uint acesso, FileShare compartilhamento,
            IntPtr seguranca, uint modo, uint atributos, IntPtr modelo);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetFileInformationByHandle(SafeFileHandle arquivo, out Arquivo informacoes);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        private static extern uint GetFinalPathNameByHandleW(SafeFileHandle arquivo, StringBuilder caminho, uint capacidade, uint flags);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetFileInformationByHandle(SafeFileHandle arquivo, int classe, IntPtr informacoes, int tamanho);
    }
}
