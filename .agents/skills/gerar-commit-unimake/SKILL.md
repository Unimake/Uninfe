---
name: gerar-commit-unimake
description: Gera mensagens Conventional Commits em português do Brasil com o rodapé ID do ticket e cria commits locais, em sequência, somente com alterações pendentes feitas pelo Codex no chat atual. Use ao pedir commits da sessão. Se o usuário pedir apenas os textos ou sugestões, devolva as mensagens.
---

# Gerar mensagens e criar commits da sessão

Gere as mensagens para as alterações ainda pendentes feitas pelo Codex no chat atual e, em seguida, crie os commits locais com esses mesmos textos, na ordem dos grupos. Siga [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/) e as regras locais abaixo.

## Exigir o ticket antes de gerar a mensagem

O número do ticket é uma entrada obrigatória. Antes de analisar as alterações ou gerar qualquer texto de commit:

- Procurar no pedido atual do usuário um único ticket informado explicitamente no formato `ID #99999`, aceitando qualquer sequência de algarismos depois de `ID #`.
- Se o pedido não contiver o ticket, pedir ao usuário que informe o número no formato `ID #99999` e interromper a execução da skill. Não analisar as alterações nem gerar mensagem de commit até receber essa informação.
- Se houver mais de um ticket e não estiver inequívoco qual deve constar no commit, pedir ao usuário que indique um único ticket e interromper a execução da skill.
- Depois que o usuário informar o ticket em uma resposta subsequente, usar exatamente esse número em todas as mensagens geradas para o pedido em andamento.
- Nunca descobrir, inferir, corrigir ou substituir o ticket com base em branch, código, comentário, arquivo, histórico Git ou qualquer outra fonte.

Quando faltar o ticket, responder somente:

```text
Informe o número do ticket no formato ID #99999 para que eu possa gerar o texto do commit.
```

## Modo de execução

- A invocação explícita da skill ou um pedido para gerar ou criar os commits autoriza criar os commits locais na branch atual após gerar os textos, sem pedir aprovação adicional das mensagens. Se o usuário pedir somente mensagens, sugestões, revisão do texto ou disser para não commitar, mantenha o Git em modo de leitura.
- Limite as mutações a preparar no índice as alterações elegíveis e criar os commits correspondentes. Preserve o conteúdo dos arquivos, o staging de terceiros e o histórico existente. Push, criação de branch, Pull Request e edição do `.gitignore` exigem pedido próprio.
- Use `git status --short`, `git diff`, `git diff --cached`, `git diff HEAD`, `git log` e `git show` para inspecionar o estado. Abra apenas os arquivos necessários para compreender e delimitar as mudanças.

## Delimitar as alterações da sessão atual

A unidade de análise não é todo o working tree. Considerar exclusivamente a interseção entre:

1. alterações ainda pendentes no Git, estejam elas staged, unstaged ou untracked; e
2. alterações comprovadamente realizadas pelo Codex no chat atual, incluindo trabalho de agentes pertencentes a este mesmo chat quando houver.

Usar como fonte de proveniência o histórico disponível da conversa, seu eventual resumo após compactação, os patches aplicados e as saídas das ferramentas desta sessão. Não usar horário do arquivo, ordem do `git status`, branch atual ou simples presença no diff como prova de autoria da sessão.

Aplicar estas regras:

- Excluir alterações que já existiam antes desta sessão.
- Excluir alterações feitas pelo usuário, por outro chat, por outro processo ou por agentes que não pertençam a este chat.
- Excluir mudanças realizadas nesta sessão que já não estejam pendentes, por exemplo porque foram revertidas ou commitadas.
- Incluir arquivos novos somente quando sua criação nesta sessão estiver comprovada e eles continuarem untracked ou staged.
- Quando um arquivo contiver alterações da sessão misturadas com alterações anteriores ou externas, analisar somente os hunks atribuíveis à sessão. Usar o diff ou snapshot anterior à edição, quando disponível, e os patches registrados na conversa para separar a proveniência.
- Não abrir nem analisar o conteúdo de alterações externas à sessão além do mínimo necessário para confirmar que devem ser excluídas.
- Se a proveniência exata de uma mudança não puder ser demonstrada, não a incluir nem inferir que pertence à sessão.

Se não houver alteração pendente comprovadamente feita nesta sessão, retornar exatamente:

```text
Não foram encontradas alterações locais pendentes realizadas nesta sessão para gerar uma mensagem de commit.
```

## Analisar semanticamente

Antes de propor mensagens:

1. Verificar somente as alterações locais atribuíveis à sessão, incluindo staged, unstaged, untracked, exclusões e renomeações.
2. Ler os diffs elegíveis e, quando não bastarem, ler arquivos relacionados, chamadas, testes e histórico pertinente.
3. Identificar a finalidade do trabalho, o problema resolvido, a funcionalidade adicionada ou a melhoria realizada.
4. Diferenciar o objetivo funcional dos detalhes de implementação.
5. Identificar responsabilidades lógicas independentes e decidir se devem resultar em uma ou mais mensagens.
6. Basear cada afirmação em evidência do código, dos testes, da documentação ou do histórico; não inventar nem extrapolar funcionalidades.
7. Priorizar o que mudou e por que isso é relevante, não uma lista mecânica de arquivos, classes, métodos ou linhas.

Não gerar mensagem fictícia nem completar a análise com alterações externas à sessão.

Se uma incerteza relevante continuar impedindo a classificação depois de analisar diff, arquivos relacionados, chamadas, testes e histórico, informá-la brevemente. Não pedir esclarecimentos por questões triviais que possam ser resolvidas no repositório.

## Proteger informações sensíveis

Nunca reproduzir em mensagens de commit senhas, tokens, API keys, certificados, PINs, secrets, connection strings com credenciais, chaves privadas, dados pessoais sensíveis ou qualquer segredo encontrado. Ignorar o conteúdo sensível ao descrever a alteração.

## Estrutura Conventional Commits 1.0.0

Usar esta estrutura:

```text
<tipo>[escopo opcional][! opcional]: <descrição>

[corpo opcional]

[BREAKING CHANGE: descrição, quando aplicável]
ID #<número-do-ticket-informado>
```

O footer `ID #<número-do-ticket-informado>` é obrigatório. Ele usa o token `ID`, o separador ` #` e exatamente o número fornecido pelo usuário, portanto deve ficar na seção de footers e nunca no título, na descrição ou no corpo.

### Tipo

- Usar `feat` obrigatoriamente quando o commit adicionar uma funcionalidade.
- Usar `fix` obrigatoriamente quando o commit corrigir um bug.
- Para outras intenções, escolher um tipo coerente. Os tipos convencionais usuais são `build`, `chore`, `ci`, `docs`, `style`, `refactor`, `perf`, `test` e `revert`.
- Manter o tipo em inglês e minúsculo para consistência.
- Não usar um tipo local ou inventado quando um tipo convencional expressar corretamente a intenção.
- Classificar pela finalidade predominante, não pela extensão do arquivo. Uma alteração de segurança que corrige vulnerabilidade, por exemplo, é `fix`; uma nova proteção funcional pode ser `feat`.

### Escopo

- O escopo é opcional e deve aparecer entre parênteses imediatamente após o tipo: `feat(nfse): ...`.
- Quando usado, deve ser um substantivo curto que identifique uma seção coerente do código, como o DFe, componente ou subsistema afetado.
- Omitir o escopo quando ele não acrescentar contexto claro ou quando a mudança abranger várias áreas sem um escopo único.

### Descrição

- Inserir `: ` obrigatoriamente após o tipo, escopo e eventual `!`.
- Escrever imediatamente depois uma descrição curta, específica e compreensível isoladamente.
- Escrever em português do Brasil e descrever somente alterações já realizadas.
- Não incluir o ticket na descrição.
- Evitar ponto final, emoji, Markdown, aspas desnecessárias, tutorial e termos vagos como `alterações`, `ajustes gerais`, `melhorias` ou `correções diversas`.

Exemplo sem corpo:

```text
fix(certificados): corrige a aquisição da chave privada de certificados A3

ID #99999
```

### Corpo

- O corpo é opcional, livre e pode ter vários parágrafos.
- Usá-lo apenas quando contexto relevante não couber claramente na descrição, como motivação, decisão arquitetural, compatibilidade, fallback ou consequência não evidente.
- Iniciá-lo exatamente uma linha em branco depois da descrição.
- Não repetir o título, produzir changelog, listar arquivos ou transformar a mensagem em tutorial.

### Footers e ticket

- Iniciar os footers uma linha em branco depois do corpo ou, sem corpo, uma linha em branco depois da descrição.
- Escrever cada footer como um token seguido de `: ` ou ` #` e de seu valor.
- Substituir espaços do token por `-`, exceto no token especial `BREAKING CHANGE`.
- Manter `ID #<número-do-ticket-informado>` como footer obrigatório em todas as mensagens.
- Quando houver vários footers, colocá-los em linhas consecutivas na seção final.

Exemplo com corpo e mais de um footer:

```text
fix(servicos): evita concorrência entre consultas simultâneas

Mantém somente a resposta associada à requisição mais recente.

Refs: #123
ID #99999
```

### Breaking changes

- Indicar toda mudança incompatível por `!` imediatamente antes de `:` ou por um footer `BREAKING CHANGE: <descrição>`.
- Permitir `!` depois do tipo (`feat!:`) ou do escopo (`feat(api)!:`).
- Preferir incluir o footer `BREAKING CHANGE:` quando ele explicar melhor o impacto e a migração; ele pode coexistir com `!`.
- Escrever `BREAKING CHANGE` exatamente em maiúsculas. `BREAKING-CHANGE` é um token sinônimo válido, mas preferir a grafia canônica com espaço.
- O footer do ticket continua obrigatório e deve permanecer na mesma seção.

Exemplo:

```text
feat(config)!: remove suporte ao formato legado de configuração

BREAKING CHANGE: arquivos no formato anterior devem ser convertidos antes da atualização
ID #99999
```

## Agrupar ou separar responsabilidades

Gerar mais de uma mensagem quando houver responsabilidades logicamente distintas, por exemplo:

- funcionalidade e conjunto significativo de testes;
- correção e testes independentes;
- funcionalidade e documentação independente;
- refatoração e atualização de exemplos;
- código de produção e alteração independente de CI ou build;
- alteração visual independente e correção de regra de negócio.

Manter alterações juntas quando pertencerem ao mesmo objetivo, forem necessárias para a mesma correção ou funcionalidade, compartilharem a mesma intenção e a separação não melhorar o histórico.

Não misturar responsabilidades independentes para reduzir o número de commits. Não fragmentar artificialmente pequenas alterações inseparáveis. Tratar testes ou documentação como commit próprio quando constituírem responsabilidade clara; manter ajustes mínimos junto do trabalho principal quando a separação não trouxer clareza.

Mantenha cada grupo limitado a mudanças da sessão. Se um arquivo tiver trechos de origens diferentes, inclua apenas os trechos da sessão que puder atribuir e isolar com segurança.

## Criar e verificar os commits

1. Associe cada mensagem validada aos arquivos ou trechos do grupo e apresente os textos na ordem de execução. Na solicitação de commits, publique-os como atualização de progresso e prossiga com o Git. Confira a branch atual e o estado do índice e dos caminhos do grupo antes de cada commit.
2. Quando a versão do working tree de cada caminho do grupo contiver exatamente as alterações a commitar e esses caminhos não tiverem staging externo, use `git commit --only -F <mensagem> -- <caminhos>` com caminhos explícitos. Inclua ambos os caminhos de um rename e use `git add -- <caminhos-novos>` apenas para arquivos novos comprovadamente elegíveis que o Git ainda não conhece. Grave a mensagem em arquivo temporário fora do repositório, em UTF-8 sem BOM, para preservar acentos e quebras de linha. Use o texto exibido integralmente.
3. Para commits parciais de um arquivo ou para usar uma versão staged diferente da versão de trabalho, verifique `git diff --cached` e só faça um commit pelo índice quando ele contiver exclusivamente o grupo. Quando necessário, aplique ao índice apenas um patch dos trechos elegíveis e confirme o resultado com `git diff --cached`. Se houver staging externo que impeça isolar o grupo com segurança, deixe o grupo pendente e continue os grupos independentes. Nunca use `git add .`, `git add -A` ou `git commit -a`.
4. Após cada commit, confira com `git show` o hash, a mensagem gravada e os caminhos ou trechos incluídos. Se houver erro, verifique `HEAD` e o índice antes de tentar novamente. Preserve os commits já criados e prossiga com grupos independentes que continuem seguros. Respeite os hooks do Git.
5. Ao terminar, confira `git status --short` e informe os hashes na ordem das mensagens. Identifique os grupos que ficaram pendentes e o motivo. Remova os arquivos temporários da operação.

## Produzir a saída

Mostre cada mensagem em um bloco `text` próprio, na ordem planejada. Quando o pedido for apenas pelos textos, devolva somente esses blocos. Quando o pedido incluir commits, apresente os textos antes da execução e informe o resultado verificado ao final.

```text
fix(sped): corrige a geração do registro 1010 que produzia XML inválido

ID #99999
```

Quando houver várias responsabilidades, mantenha uma mensagem por bloco e a mesma ordem dos commits. Não inserir números ou bullets dentro das mensagens.

```text
feat(nfe): adiciona suporte ao novo serviço de consulta

ID #99999
```

```text
test(nfe): adiciona testes unitários para o novo serviço de consulta

ID #99999
```

```text
docs(nfe): documenta os parâmetros do novo serviço de consulta

ID #99999
```

Antes de apresentar os textos e executar os commits, confirme que cada mensagem:

1. contém somente trabalho pendente comprovadamente realizado nesta sessão;
2. segue a gramática `<tipo>[escopo opcional][! opcional]: <descrição>`;
3. usa `feat` para funcionalidade e `fix` para correção;
4. representa uma responsabilidade coerente e demonstrada;
5. contém o footer `ID #<número-do-ticket-informado>`, com exatamente o número fornecido pelo usuário e separado do título;
6. identifica qualquer breaking change conforme a especificação;
7. não expõe informações sensíveis.
