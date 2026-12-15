using NFe.Components;
using NFe.Settings;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace NFe.Service.AACBS
{
    /// <summary>Registra a abertura antes do POST e preserva resultados pendentes de entrega local.</summary>
    internal static class AACBSTentativa
    {
        internal const int EmCurso = 0;
        internal const int Resposta = 1;
        internal const int Falha = 2;
        internal const int RespostaEntregue = 3;
        internal const int FalhaEntregue = 4;

        internal const string ExtensaoAbertura = ".tentativa";
        internal const string ExtensaoEntrega = ".entrega";
        internal const string ExtensaoCopia = ".retorno.xml";
        internal const string ExtensaoCopiaComOrigem = ".retorno-contexto.xml";
        internal const string ExtensaoConciliacao = ".conciliacao.xml";

        private const int BitExigeOrigem = 0x80;
        private static readonly byte[] FormatoDesfechoLegado = Encoding.ASCII.GetBytes("AACBS-R2");
        private static readonly byte[] FormatoDesfechoComOrigem = Encoding.ASCII.GetBytes("AACBS-R3");
        private const int TamanhoResumo = 32;

        internal static string Caminho(Empresa empresa, string arquivo, string extensao, bool criarPasta = true)
        {
            if (string.IsNullOrWhiteSpace(empresa.PastaXmlErro))
            {
                throw new IOException("Pasta Erro indisponível.");
            }

            var pasta = Path.Combine(empresa.PastaXmlErro, AACBSRetornos.PastaRegistros);
            if (criarPasta)
            {
                Directory.CreateDirectory(pasta);
            }

            var identificador = empresa.ObterIdentidadeTentativasAACBS() + "|" + Path.GetFileName(arquivo).ToUpperInvariant();
            using (var algoritmo = SHA256.Create())
            {
                var resumo = algoritmo.ComputeHash(AACBSRetornos.Utf8.GetBytes(identificador));
                return Path.Combine(pasta, BitConverter.ToString(resumo).Replace("-", "") + extensao);
            }
        }

        internal static FileStream Abrir(string caminho, out bool nova)
        {
            try
            {
                var stream = new FileStream(caminho, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None);
                nova = true;
                return stream;
            }
            catch (IOException) when (File.Exists(caminho))
            {
                nova = false;
                return AbrirExistente(caminho, out _);
            }
        }

        internal static FileStream AbrirExistente(string caminho, out bool ocupada)
        {
            ocupada = false;
            try
            {
                return new FileStream(caminho, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            }
            catch (FileNotFoundException) { return null; }
            catch (DirectoryNotFoundException) { return null; }
            catch (IOException ex) when ((ex.HResult & 0xFFFF) == 32 || (ex.HResult & 0xFFFF) == 33)
            {
                // Outro trabalhador ainda é o dono desta tentativa.
                ocupada = true;
                return null;
            }
        }

        internal static void RegistrarInicio(FileStream tentativa, bool exigeOrigem = false)
        {
            tentativa.Position = 0;
            tentativa.WriteByte((byte)(EmCurso | (exigeOrigem ? BitExigeOrigem : 0)));
            tentativa.Flush(true);
        }

        internal static int LerEstado(FileStream tentativa, out bool exigeOrigem)
        {
            tentativa.Position = 0;
            var estado = tentativa.ReadByte();
            // Os valores fora das faixas reconhecidas continuam sendo estados inválidos.
            var marcado = estado >= BitExigeOrigem + EmCurso && estado <= BitExigeOrigem + FalhaEntregue;
            exigeOrigem = marcado;
            if (!marcado && tentativa.Length >= 1 + FormatoDesfechoComOrigem.Length)
            {
                // O cabeçalho redundante conserva a exigência se o byte de confirmação for danificado.
                using (var leitor = new BinaryReader(tentativa, AACBSRetornos.Utf8, true))
                {
                    exigeOrigem = leitor.ReadBytes(FormatoDesfechoComOrigem.Length).SequenceEqual(FormatoDesfechoComOrigem);
                }
                tentativa.Position = 1;
            }
            return marcado ? estado & ~BitExigeOrigem : estado;
        }

        internal static void Guardar(FileStream tentativa, int estado, string conteudo)
        {
            var dados = AACBSRetornos.Utf8.GetBytes(conteudo);
            LerEstado(tentativa, out var exigeOrigem);
            var formato = exigeOrigem ? FormatoDesfechoComOrigem : FormatoDesfechoLegado;
            tentativa.Position = 1;
            using (var escritor = new BinaryWriter(tentativa, AACBSRetornos.Utf8, true))
            {
                escritor.Write(formato);
                escritor.Write((byte)estado);
                escritor.Write(dados.Length);
                escritor.Write(CalcularResumo(estado, dados, exigeOrigem));
                escritor.Write(dados);
            }
            tentativa.SetLength(tentativa.Position);
            // Confirma o desfecho separadamente. Um registro interrompido neste ponto pode ser recuperado pelo resumo.
            tentativa.Flush(true);
            MarcarEstado(tentativa, estado);
        }

        internal static void MarcarEstado(FileStream tentativa, int estado)
        {
            LerEstado(tentativa, out var exigeOrigem);
            tentativa.Position = 0;
            tentativa.WriteByte((byte)(estado | (exigeOrigem ? BitExigeOrigem : 0)));
            tentativa.Flush(true);
        }

        internal static string LerConteudo(FileStream tentativa, ref int estado)
        {
            if (!TentarLerDesfecho(tentativa, out var desfecho, out var conteudo))
            {
                return LerConteudoLegado(tentativa);
            }

            var estadoEsperado = estado == RespostaEntregue || estado == Resposta ? Resposta : Falha;
            if (desfecho != estadoEsperado)
            {
                if (estado != Resposta || desfecho != Falha)
                {
                    throw new InvalidDataException("O desfecho do registro local diverge do estado confirmado.");
                }

                // A falha de entrega pode ter sido gravada antes da confirmação do novo estado.
                estado = Falha;
            }
            return conteudo;
        }

        internal static bool TentarLerDesfecho(FileStream tentativa, out int desfecho, out string conteudo)
        {
            desfecho = EmCurso;
            conteudo = null;
            tentativa.Position = 1;
            using (var leitor = new BinaryReader(tentativa, AACBSRetornos.Utf8, true))
            {
                var formato = leitor.ReadBytes(FormatoDesfechoLegado.Length);
                var exigeOrigem = formato.SequenceEqual(FormatoDesfechoComOrigem);
                if (!exigeOrigem && !formato.SequenceEqual(FormatoDesfechoLegado))
                {
                    return false;
                }

                if (tentativa.Length - tentativa.Position < sizeof(byte) + sizeof(int) + TamanhoResumo)
                {
                    throw new InvalidDataException("Cabeçalho incompleto no registro local.");
                }

                desfecho = leitor.ReadByte();
                var tamanho = leitor.ReadInt32();
                var resumo = leitor.ReadBytes(TamanhoResumo);
                if ((desfecho != Resposta && desfecho != Falha) || tamanho <= 0 ||
                    tamanho != tentativa.Length - tentativa.Position)
                {
                    throw new InvalidDataException("Desfecho incompleto no registro local.");
                }

                var dados = leitor.ReadBytes(tamanho);
                if (dados.Length != tamanho || !CalcularResumo(desfecho, dados, exigeOrigem).SequenceEqual(resumo))
                {
                    throw new InvalidDataException("Desfecho corrompido no registro local.");
                }

                conteudo = AACBSRetornos.Utf8.GetString(dados);
                return true;
            }
        }

        private static byte[] CalcularResumo(int desfecho, byte[] dados, bool exigeOrigem)
        {
            using (var algoritmo = IncrementalHash.CreateHash(HashAlgorithmName.SHA256))
            {
                algoritmo.AppendData(new[] { (byte)(desfecho | (exigeOrigem ? BitExigeOrigem : 0)) });
                algoritmo.AppendData(dados);
                return algoritmo.GetHashAndReset();
            }
        }

        internal static string LerConteudoLegado(FileStream tentativa)
        {
            tentativa.Position = 1;
            using (var leitor = new StreamReader(tentativa, AACBSRetornos.Utf8, false, 1024, true))
            {
                return leitor.ReadToEnd();
            }
        }

        internal static void LimparEntregasConcluidas(IEnumerable<Empresa> empresas, DateTime limiteUtc)
        {
            // Empresas podem compartilhar Erro. Protege os pedidos encontrados em todas as pastas de envio do grupo.
            var porPasta = new Dictionary<string, List<Empresa>>(StringComparer.OrdinalIgnoreCase);
            foreach (var cadastro in empresas)
            {
                var empresa = cadastro.CapturarConfiguracaoAACBS();
                if (string.IsNullOrWhiteSpace(empresa.PastaXmlErro))
                {
                    continue;
                }
                try
                {
                    var pasta = Path.GetFullPath(Path.Combine(empresa.PastaXmlErro, AACBSRetornos.PastaRegistros));
                    if (!porPasta.TryGetValue(pasta, out var grupo))
                    {
                        porPasta.Add(pasta, grupo = new List<Empresa>());
                    }
                    grupo.Add(empresa);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                    ex is ArgumentException || ex is NotSupportedException)
                {
                    AACBSRetornos.Registrar(Servicos.Nulo, "Não foi possível localizar a pasta de registros para limpeza.");
                }
            }

            foreach (var grupo in porPasta)
            {
                try
                {
                    var antigas = ListarRegistros(grupo.Key, "*" + ExtensaoEntrega)
                        .Where(arquivo => NomeRegistro(arquivo, ExtensaoEntrega))
                        .Concat(ListarRegistros(grupo.Key, "*" + ExtensaoCopia)
                            .Where(arquivo => NomeRegistro(arquivo, ExtensaoCopia))
                            .Select(copia => copia.Substring(0, copia.Length - ExtensaoCopia.Length) + ExtensaoAbertura))
                        .Concat(ListarRegistros(grupo.Key, "*" + ExtensaoCopiaComOrigem)
                            .Where(arquivo => NomeRegistro(arquivo, ExtensaoCopiaComOrigem))
                            .SelectMany(copia =>
                            {
                                var nome = copia.Substring(0, copia.Length - ExtensaoCopiaComOrigem.Length);
                                return new[] { nome + ExtensaoAbertura, nome + ExtensaoEntrega };
                            }))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .Where(arquivo => File.GetLastWriteTimeUtc(arquivo) <= limiteUtc)
                        .ToArray();
                    if (antigas.Length == 0)
                    {
                        continue;
                    }

                    var ativas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    if (grupo.Value.Any(empresa => string.IsNullOrWhiteSpace(empresa.PastaXmlEnvio)))
                    {
                        continue;
                    }
                    foreach (var empresa in grupo.Value)
                    {
                        // Uma raiz ou partição indisponível impede concluir se os pedidos ainda existem.
                        foreach (var pedido in Directory.GetFiles(empresa.PastaXmlEnvio, "*.xml")
                            .Concat(Directory.GetFiles(Path.Combine(empresa.PastaXmlEnvio, "Temp"), "*.xml"))
                            .Where(AACBSArquivos.IdentificarNome))
                        {
                            var registro = Caminho(empresa, pedido, ExtensaoEntrega, criarPasta: false);
                            ativas.Add(Path.GetFileNameWithoutExtension(registro));
                        }
                    }

                    foreach (var arquivo in antigas)
                    {
                        if (!ativas.Contains(Path.GetFileNameWithoutExtension(arquivo)))
                        {
                            LimparDesfechoEntregue(arquivo, Servicos.Nulo, limiteUtc: limiteUtc);
                        }
                    }
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                    ex is ArgumentException || ex is NotSupportedException)
                {
                    AACBSRetornos.Registrar(Servicos.Nulo, "Não foi possível verificar os registros de entrega para limpeza.");
                }
            }
        }

        private static bool NomeRegistro(string caminho, string extensao)
        {
            var nome = Path.GetFileName(caminho);
            var tamanhoHash = TamanhoResumo * 2;
            return nome.Length == tamanhoHash + extensao.Length &&
                nome.EndsWith(extensao, StringComparison.OrdinalIgnoreCase) &&
                nome.Take(tamanhoHash).All(Uri.IsHexDigit);
        }

        private static string[] ListarRegistros(string pasta, string filtro)
        {
            try
            {
                return Directory.GetFiles(pasta, filtro, SearchOption.TopDirectoryOnly);
            }
            catch (DirectoryNotFoundException)
            {
                return Array.Empty<string>();
            }
        }

        internal static void LimparDesfechoEntregue(string caminho, Servicos servico, string pedido = null,
            DateTime? limiteUtc = null)
        {
            try
            {
                // Permite excluir o registro sem abrir uma janela para outro trabalhador alterá-lo.
                using (var registro = new FileStream(caminho, FileMode.Open, FileAccess.Read, FileShare.Delete))
                {
                    var estado = LerEstado(registro, out _);
                    if ((estado != RespostaEntregue && estado != FalhaEntregue) ||
                        (pedido != null && !AACBSArquivos.AusenciaConfirmada(pedido)) ||
                        (limiteUtc.HasValue && File.GetLastWriteTimeUtc(caminho) > limiteUtc.Value))
                    {
                        return;
                    }

                    if (estado == RespostaEntregue)
                    {
                        // Mantém o estado confirmado disponível se a exclusão da cópia falhar.
                        File.Delete(Path.ChangeExtension(caminho, ExtensaoCopia));
                    }
                    File.Delete(Path.ChangeExtension(caminho, ExtensaoCopiaComOrigem));
                    File.Delete(Path.ChangeExtension(caminho, AACBSContextoSolicitacao.ExtensaoOrigem));
                    if (string.Equals(Path.GetExtension(caminho), ExtensaoEntrega, StringComparison.OrdinalIgnoreCase))
                    {
                        File.Delete(caminho);
                    }
                }
            }
            catch (FileNotFoundException) { }
            catch (IOException ex) when ((ex.HResult & 0xFFFF) == 32 || (ex.HResult & 0xFFFF) == 33) { }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                AACBSRetornos.Registrar(servico, "Não foi possível remover um registro de entrega concluída.");
            }
        }

    }
}
