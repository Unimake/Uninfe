---
name: redmine-issues-rules
description: Regras de redação e modelos Textile para tickets do Redmine.
---

## Regras de redação

- Gere um ticket por demanda acionável e escreva em português do Brasil. Mantenha termos técnicos em inglês quando ajudarem na precisão.
- Use um título curto que identifique o componente e a mudança ou o sintoma. No formulário, coloque o título em **Título** e somente o corpo em **Descrição**.
- Use Textile. Comece cada linha na primeira coluna, sem recuos ou quebra manual de linha. Deixe uma linha em branco após cabeçalhos `h3.`. Use `*` para listas com marcadores e `#` para passos numerados.
- Use fatos sustentados pelo pedido e pelas evidências disponíveis. Indique lacunas relevantes como `Não informado` ou `Pendente de confirmação`, sem presumir passos, ambiente ou causa.
- Achados de revisão seguem o fluxo de revisão. Um pedido explícito de cadastro autoriza criar o ticket correspondente.
- Quando o DEV pedir um rascunho em arquivo, grave o conteúdo bruto em `.review/ticket-<tipo>-<escopo>-<yyyyMMdd-HHmmss>.textile` com nome único, incluindo o título na primeira linha. O cadastro direto pelo navegador dispensa o arquivo.

## Funcionalidade

Mantenha a história de usuário e os critérios de aceitação. Preencha também o campo obrigatório **Critério de validação** com os critérios objetivos do ticket.

```textile
[DESCRIÇÃO]

Como <tipo de usuário ou sistema>.
Quero <capacidade nova>.
Para que <resultado esperado>.

h3. Contexto técnico

* <detalhes confirmados, componente e impacto>

[CRITÉRIOS DE ACEITAÇÃO]

* Dado <estado inicial>, quando <ação>, então <resultado esperado>.
```

## Bug

Use a descrição para registrar o comportamento atual e o que precisa ser corrigido. Inclua versão, ambiente, dados de exemplo e mensagem de erro quando conhecidos e relevantes. Use passos reproduzíveis e uma verificação que permita confirmar a correção.

```textile
h3. Problema observado

<Sintoma, contexto, frequência ou impacto conhecidos.>

h3. Como reproduzir

# <Pré-condição ou primeiro passo.>
# <Ação que evidencia o problema.>

h3. Resultado observado

<Comportamento atual e mensagem de erro, quando houver.>

h3. Resultado esperado

<Comportamento correto para o mesmo cenário.>

h3. O que corrigir e como validar

* <Correção esperada no fluxo afetado.>
* <Verificação objetiva após o ajuste.>
```
