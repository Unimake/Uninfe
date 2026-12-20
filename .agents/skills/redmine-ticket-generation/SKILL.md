---
name: redmine-ticket-generation
description: Cadastra tickets de Bug e Funcionalidade no projeto UniNFe do Redmine pelo navegador autenticado e devolve o link do ticket criado. Use quando o DEV pedir para abrir, criar, registrar ou redigir um ticket no Redmine.
---

## Preparar o ticket

1. Ao ser acionada para um ticket, abra uma nova aba no navegador em que o DEV já está autenticado e vá direto ao [formulário de nova tarefa do projeto UniNFe](http://redmine.unimake.com.br/projects/uninfe/issues/new). Use a ferramenta de navegador da sessão. Se o DEV pedir somente um rascunho, prepare o texto sem abrir ou enviar o formulário.
2. Use o tipo pedido pelo DEV. Para correção de um comportamento existente, selecione **Bug**. Para uma capacidade nova, selecione **Funcionalidade**. O pedido de cadastro autoriza preencher e clicar em **Criar** no mesmo fluxo, sem uma rodada de aprovação do texto.
3. Use [as regras de redação e os modelos Textile](../../rules/redmine-issues-rules.md). Aproveite os detalhes do pedido, da conversa e das evidências disponíveis. Cadastre um ticket por demanda independente e mantenha o título separado do corpo da descrição.

## Preencher e cadastrar

1. Confirme que o formulário aberto é do projeto **UniNFe**. Se a sessão tiver expirado, solicite a retomada manual para login no navegador e continue no formulário após a autenticação.
2. Selecione **Tipo** primeiro, pois o Redmine recarrega os campos quando o tipo muda. Inspecione o formulário atualizado e preencha **Título** e **Descrição**.
   - **Funcionalidade**. Selecione **Tamanho** igual a **0**, mesmo que já venha preenchido. Preencha **Critério de validação** com os critérios de aceitação testáveis do ticket.
   - **Bug**. Registre o problema, os passos de reprodução, o resultado observado e o esperado, a correção e a validação na **Descrição**. O campo **Tamanho** é exclusivo de Funcionalidade. Preserve o valor padrão do formulário para **Tamanho Anterior**, que é um campo distinto. Mantenha **Tipo do BUG** em `--A Definir--` quando o DEV não indicar o subtipo.
3. Para **Bug** e **Funcionalidade**, selecione sempre `backlog` em **Sprint**. Se **Banco de Dados** estiver disponível no formulário, preencha com `não se aplica`. Na configuração atual do projeto UniNFe, esse campo não aparece em nenhum dos dois tipos. Quando estiver ausente, registre `Banco de Dados: não se aplica` ao final da **Descrição**. Preserve os valores padrão dos demais campos e preencha campos opcionais quando o pedido trouxer os dados correspondentes.
4. Confira projeto, tipo, título, descrição e campos obrigatórios. Clique em **Criar**. Se o Redmine retornar um erro de validação, corrija o que puder com os dados disponíveis e envie novamente. Se o resultado do envio for incerto, verifique nas tarefas do projeto se já existe um ticket recém-criado com o título e tipo esperados antes de considerar outro envio.
5. Confirme a criação pela página do ticket ou pelo link da confirmação do Redmine. Confira que o projeto, o título e o tipo correspondem ao pedido. Deixe a página do ticket aberta e devolva o número e o link direto em Markdown. Se houver um bloqueio ou se a criação continuar incerta, informe o estado real e o motivo.
