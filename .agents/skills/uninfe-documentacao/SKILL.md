---
name: uninfe-documentacao
description: Gerar, revisar, organizar e manter documentacao Markdown do UniNFe de forma incremental. Use quando Codex precisar documentar o UniNFe, documentar um servico, tela/formulario, configuracao, integracao por troca de arquivos, modelos XML, retornos, erros, pastas, FAQ/perguntas frequentes, recursos externos para desenvolvedores, atualizar indice/catalogo de documentacao, revisar documentacao Markdown existente, ou criar/organizar paginas .md do UniNFe.
---

# UniNFe Documentacao

## Principio central

Documente o UniNFe de forma incremental, rastreavel e baseada em evidencia do repositorio. Nao gere a documentacao completa de uma vez. Cada tarefa deve cobrir um modulo, servico, tela, configuracao ou assunto especifico.

Toda pagina publica em `/docs` deve sair como documentacao final para publicacao, pronta para usuario, suporte ou desenvolvedor integrador usar. Nao inclua na pagina publica secoes de controle do processo, como `Status`, `Evidencias analisadas`, `Pendencias`, notas do Codex, comentarios sobre estar "em elaboracao", ou listas de arquivos consultados.

Use portugues do Brasil, Markdown simples e links relativos. Quando algo nao puder ser confirmado em codigo, formularios, configuracoes, exemplos, schemas ou documentacao existente, nao publique como comportamento. Se a informacao for essencial e ainda incerta, registre a pendencia somente no catalogo interno (`docs/_catalogo-documentacao.md`) ou em inventario interno, nao na pagina final.

Escreva para o leitor final. Para telas, explique o caminho de menu, o nome visivel do botao/campo e o efeito pratico. Nao cite nomes de eventos, metodos, classes, controles, arquivos `.cs` ou detalhes internos como `cmConsultaCadastro_Click`, salvo em documentacao explicitamente voltada a manutencao tecnica do codigo.

## Quando usar

Use esta skill para documentacao do UniNFe, incluindo servicos fiscais, telas WinForms, configuracoes, integracao por troca de arquivos, XML/TXT, retornos, erros, pastas, logs, FAQ/perguntas frequentes, indice, catalogo e revisao de paginas Markdown.

## Quando nao usar

Nao use esta skill para alterar codigo de producao, criar testes, implementar servicos, revisar ticket de codigo, modernizar projetos, ou gerar documentacao de outro produto.

## Modos

Escolha um modo antes de editar:

- `MODO_MAPEAR_PROJETO`: mapear menus, formularios, configuracoes, servicos, modelos XML, pastas, classes e fluxos relevantes. Gerar ou atualizar inventario documental.
- `MODO_CRIAR_ESTRUTURA_DOCS`: criar `/docs`, `docs/index.md` e `docs/_catalogo-documentacao.md` se nao existirem.
- `MODO_DOCUMENTAR_TELA`: documentar uma tela/formulario especifico.
- `MODO_DOCUMENTAR_CONFIGURACAO`: documentar uma configuracao especifica.
- `MODO_DOCUMENTAR_INTEGRACAO_ARQUIVOS`: documentar integracao por troca de arquivos.
- `MODO_DOCUMENTAR_LAYOUT_TXT_NFE`: criar ou atualizar a referência detalhada dos segmentos TXT de NF-e/NFC-e mantida a partir da DLL Unimake.DFe.
- `MODO_DOCUMENTAR_SERVICO`: documentar um servico especifico, como NFe, NFCe, CTe, MDFe, NFCom, NF3e, BPe, CIOT, GNRE ou outro encontrado no codigo.
- `MODO_DOCUMENTAR_FAQ`: criar ou atualizar perguntas frequentes com perguntas e respostas fornecidas pelo usuario, refinando a redacao e validando no repositorio quando a resposta depender de comportamento tecnico.
- `MODO_DOCUMENTAR_ERROS_SOLUCOES`: criar ou atualizar a seção separada de erros e soluções, preservando mensagens reconhecíveis, explicando causas prováveis e oferecendo procedimentos seguros e verificáveis de diagnóstico e correção.
- `MODO_ATUALIZAR_NOTAS_TECNICAS_VIGENTES`: reconstruir integralmente a página de notas técnicas vigentes a partir da seleção atual da planilha. Ler [references/notas-tecnicas-vigentes.md](references/notas-tecnicas-vigentes.md) antes de executar este modo.
- `MODO_ATUALIZAR_INDICE`: ler os `.md` existentes em `/docs` e atualizar indice/catalogo, sem criar conteudo funcional novo.
- `MODO_REVISAR_DOCUMENTACAO`: verificar links quebrados, duplicidades, documentos orfaos, inconsistencias, lacunas e trechos sem evidencia; corrigir apenas problemas seguros.

## Fluxo incremental

1. Identificar o modo e o escopo exato pedido.
2. Verificar se `/docs`, `docs/index.md` e `docs/_catalogo-documentacao.md` existem.
3. Localizar evidencias no repositorio antes de escrever explicacoes funcionais.
4. Ler arquivos vizinhos e exemplos equivalentes antes de definir nomes, fluxos e estrutura.
5. Criar ou editar somente os `.md` necessarios ao escopo.
6. Registrar evidencias analisadas no catalogo interno, nunca como secao da pagina publica.
7. Atualizar `docs/index.md` e `docs/_catalogo-documentacao.md`.
8. Revisar links relativos e remover da pagina publica qualquer observacao de processo, pendencia interna ou referencia desnecessaria a codigo.
9. Quando qualquer `.md` em `docs` for criado, removido, renomeado ou tiver titulo/estrutura relevante alterado, regenere o viewer com `node viewer/build-docs-index.js` a partir da pasta `docs`.

## Evidencias aceitas

Use como fonte: codigo C#, formularios `.cs` e `.Designer.cs`, arquivos de configuracao, schemas, modelos XML/TXT, `exemplos xml`, scripts, README, documentos existentes e nomes reais de pastas/arquivos.

As evidencias orientam a geracao, mas nao devem aparecer na pagina publica como lista de arquivos, colunas `Evidencia`, nome de metodo/evento ou justificativa tecnica. Registre caminhos e lacunas no catalogo interno quando for util para manutencao da documentacao.

Se uma afirmacao nao tiver fonte, remova. Se a lacuna impedir documentar uma funcionalidade importante, crie uma pendencia no catalogo interno e deixe a pagina publica apenas com o comportamento confirmado.

## Estrutura sugerida

Mantenha a documentacao em `/docs`:

- `index.md`
- `_catalogo-documentacao.md`
- `introducao/`
- `instalacao/`
- `configuracao/`
- `integracao/`
- `contingencia/`
- `erros-e-solucoes/`
- `servicos/<servico>/`
- `referencias/`

### Referências da Reforma Tributária

Quando houver manuais sobre a Reforma Tributária, mantenha-os em `docs/referencias/` com nomes descritivos e estáveis. Os manuais atualmente previstos são:

- `reforma-tributaria-nfe-nfce.md`, exibido como `Reforma Tributária - NFe/NFCe`;
- `reforma-tributaria-nfse.md`, exibido como `Reforma Tributária - NFSe`.

O visualizador cria automaticamente as opções dentro da categoria `referencias` a partir dos arquivos Markdown. Para novos materiais, preserve o prefixo `reforma-tributaria-`, use um título visível no formato `Reforma Tributária - <assunto>`, atualize `docs/referencias/README.md`, `docs/index.md` e `docs/_catalogo-documentacao.md`, e regenere o índice do visualizador.

### Referência detalhada do TXT de NF-e/NFC-e

Quando o usuário pedir para criar, recriar, atualizar ou explicar **cada bloco/campo do TXT de NF-e/NFC-e ligado ao XML**, use `MODO_DOCUMENTAR_LAYOUT_TXT_NFE`. Não peça novamente o caminho nem use o conversor legado do UniNFe como fonte. A referência pública fica em `docs/servicos/nfe/layout-txt/README.md` e nas quatro páginas numeradas da mesma pasta. A página `docs/servicos/nfe/conversao-txt-para-xml.md` continua explicando o fluxo operacional e deve apontar para a referência detalhada.

A fonte do layout e da ordem dos pipes é `C:\projetos\github\Unimake.DFe\source\.NET Standard\Unimake.Business.DFe\Xml\NFe\Txt\NFeTxtLayoutCatalog.cs`. As descrições técnicas vêm dos XSDs `leiauteNFe_v4.00.xsd` e `DFeTiposBasicos_v1.00.xsd` incorporados à DLL, complementados pelo MOC/NT oficial. A geração mecânica das quatro páginas deve ser feita **no repositório da DLL** com `scripts/Generate-NFeTxtDeveloperGuide.ps1 -OutputDirectory 'C:\projetos\github\UniNFe\docs\servicos\nfe\layout-txt'`. Execute depois o mesmo comando com `-Check`, confira variantes, grupos e campos auxiliares e revise manualmente descrições ambíguas no contexto do XML. Se o catálogo mudar e o gerador apontar uma quantidade diferente, atualize o gerador após conferir o diff; nunca publique cobertura parcial.

Mantenha `README.md` como guia de navegação e de interpretação; o gerador não o substitui. Ao atualizar as páginas, confira os links em `docs/servicos/nfe/README.md`, `docs/index.md` e o registro em `docs/_catalogo-documentacao.md`. Regenere o viewer com `node viewer/build-docs-index.js` a partir de `docs`. Não altere a DLL, o catálogo ou o conversor legado apenas para ajustar a documentação.

### Recursos para desenvolvedores

Para o comando **`$uninfe-documentacao atualizar notas técnicas vigentes`**, ou pedido equivalente de atualização do conteúdo da planilha, use `MODO_ATUALIZAR_NOTAS_TECNICAS_VIGENTES` e leia [references/notas-tecnicas-vigentes.md](references/notas-tecnicas-vigentes.md). Esse modo usa a planilha como fonte externa autorizada para a página específica `docs/referencias/notas-tecnicas-vigentes.md`; não altera as exigências de evidência para documentar o comportamento do UniNFe. Toda execução reconstrói a seleção atual, removendo registros que deixaram de ser SIM, em vez de apenas acrescentar notas. A consulta rápida deve sempre ser ordenada por Documento (crescente) e, dentro de cada documento, por Produção (cronológica crescente), conforme os critérios da referência; manter as fichas na mesma ordem.

Mantenha em `docs/referencias/notas-tecnicas-e-noticias-para-desenvolvedores.md` os recursos externos usados por desenvolvedores para acompanhar notas técnicas, prazos, mudanças na legislação e novidades das integrações fiscais. A página deve aparecer no menu como `Notas técnicas e notícias para desenvolvedores` e reunir, atualmente:

- a planilha `Notas técnicas e prazos`: `https://docs.google.com/spreadsheets/d/1vW6Gu_joO2mvua4rGjnBQ5LccVUVljvEpUtYin30BFs/edit?usp=sharing`;
- o canal de WhatsApp `Wandrey Descomplica`: `https://whatsapp.com/channel/0029VaCYoen3gvWRRRbKve40`.

Ao incluir, remover ou substituir um recurso, confirme o nome e a finalidade no destino, preserve uma explicação curta sobre quando usá-lo e deixe claro que decisões fiscais e implementações devem ser validadas nas publicações oficiais do órgão responsável. Atualize também `docs/referencias/README.md`, `docs/index.md` e `docs/_catalogo-documentacao.md`, e regenere `docs/viewer/docs-manifest.json` e `docs/viewer/search-index.json` com `node viewer/build-docs-index.js` a partir da pasta `docs`. Se somente o conteúdo ou o endereço de um recurso mudar, mantenha o mesmo caminho da página para não quebrar links diretos.

### Diagramas Mermaid

Em fluxogramas Mermaid, mantenha os rótulos dos nós curtos e inclua quebras explícitas com `<br/>` nos textos que possam ultrapassar aproximadamente 25 caracteres. Exemplo: `A["Selecionar o serviço<br/>efetivamente prestado"]`. Isso permite que o visualizador calcule a altura do nó e evita que o texto fique cortado em telas menores. Em diagramas largos, com várias ramificações ou muitos rótulos, inclua antes de `flowchart` a diretiva `%%{init: {"flowchart": {"useMaxWidth": false}} }%%`; o visualizador mostrará rolagem horizontal em vez de reduzir a fonte do SVG.

Prefira documentos pequenos e linkados. Nao mova documentacao existente sem necessidade.

### Contingência

Mantenha as orientações de contingência em `docs/contingencia/`. As páginas atualmente previstas são:

- `formulario-de-seguranca.md`, exibida como `Contingência em formulário de segurança`;
- `svc.md`, exibida como `Contingência SVC (RS, AN e SP)`;
- `off-line.md`, exibida como `Contingência Off-line`;
- `epec.md`, exibida como `Contingência EPEC`.

Para criar ou revisar uma página dessa seção, confirme no repositório o valor de `tpEmis`, os documentos fiscais aceitos, as pastas de validação e de envio e o tratamento posterior. Preserve a distinção entre validação local, homologação de evento e autorização de uso. Atualize `docs/contingencia/README.md`, `docs/index.md`, `docs/_catalogo-documentacao.md` e regenere o índice do visualizador. Quando for necessária uma nova modalidade, crie-a em `docs/contingencia/`, inclua-a no README e no índice, e ajuste o rótulo/ordem do menu do visualizador se isso for necessário.

Na página `off-line.md`, documente a NFC-e com `tpEmis=9` e também a NF-e em contingência Off-line quando `tpEmis=9` estiver combinado com `tpImp=6` (DANFE Simplificado Tipo 2). Deixe explícita essa combinação para impedir que o integrador aplique a modalidade Off-line a NF-e com outro tipo de impressão.

## Regras por tipo

- Telas: analisar classe do formulario, designer, eventos, validacoes, propriedades persistidas e chamadas de servico. Na pagina publica, explicar finalidade, caminho de acesso, campos, botoes visiveis, mensagens, efeitos praticos e relacao com arquivos/configuracoes, sem expor nomes internos de codigo.
- Configuracoes: analisar `NFe.Settings`, `ConfiguracaoApp`, `Empresas`, `Empresa`, telas relacionadas e arquivos de configuracao. Na pagina publica, explicar onde configurar, como preencher, impacto operacional e cuidados, usando nomes que aparecem na tela ou nos arquivos de integracao.
- Integracao por arquivos: analisar `Processar`, `Propriedade`, enums, tasks, validadores, geradores de retorno, exemplos XML/TXT e pastas configuradas. Preservar sufixos e nomes reais.
- Servicos: analisar enum, tipo de envio, extensoes, `Task*`, validacao, schemas, exemplos, retornos e erros. Na pagina publica, explicar visao geral, configuracao, envio, retorno, erros comuns, arquivos envolvidos e exemplos existentes sem transformar a arquitetura interna em instrucao de uso.
- FAQ/perguntas frequentes: manter preferencialmente `docs/referencias/perguntas-frequentes.md`. Inserir perguntas em linguagem natural, com respostas curtas e objetivas, publicaveis, sem tom de rascunho. Adaptar a pergunta/resposta do usuario para clareza, mas preservar a intencao. Quando a resposta envolver comportamento do UniNFe, arquivos, pastas, servicos, retornos, configuracoes ou telas, confirmar no codigo/documentacao existente antes de afirmar. Agrupar por assunto quando houver muitas perguntas; se houver poucas, manter uma lista simples. Nao criar perguntas inventadas para preencher a pagina.
- Erros e soluções: manter em `docs/erros-e-solucoes/erros-e-solucoes.md`, separado do FAQ. Preservar no resumo a mensagem ou o sintoma que o usuário precisa localizar, mas revisar causas e procedimentos para clareza e segurança. Confirmar no repositório as orientações sobre arquivos, pastas, versões, configurações e serviços; para Windows, .NET, TLS e outros componentes externos, preferir documentação oficial atual. Não recomendar desativação permanente de proteções, protocolos obsoletos, IP fixo no arquivo `hosts`, alteração ampla do Registro ou exclusão indiscriminada de arquivos. Quando uma ação exigir privilégio administrativo ou afetar a máquina, orientar backup e participação da infraestrutura.
- Indice: refletir somente os arquivos reais em `/docs`, organizar por publico/assunto e corrigir links relativos.
- Revisao: apontar lacunas, duplicidades, links quebrados, documentos orfaos e trechos sem evidencia; corrigir apenas quando a evidencia for clara.

## Visualizador estatico e links diretos

O site publicado usa o visualizador estatico em `docs/viewer`. Ao manter documentacao, preserve a capacidade de compartilhar links diretos para paginas especificas.

- O link publico curto da documentacao e `https://www.unimake.com.br/uninfe/docs`, redirecionando para `viewer/`.
- O visualizador deve atualizar a URL ao abrir um item de menu, resultado de busca ou link interno, usando o parametro `doc`.
- O formato de link direto e `?doc=<caminho-do-md>`, por exemplo `viewer/?doc=servicos/bpe/autorizacao-sincrona.md`.
- Para apontar uma seção ou pergunta expansível dentro da pagina, acrescente uma ancora estavel: `?doc=<caminho-do-md>#<identificador>`. No FAQ, por exemplo: `viewer/?doc=referencias/perguntas-frequentes.md#faq-dfe-parado-em-processamento`.
- Para apontar um erro expansível, use o mesmo formato com um identificador iniciado por `erro-`, por exemplo: `viewer/?doc=erros-e-solucoes/erros-e-solucoes.md#erro-elemento-raiz-inexistente`.
- O caminho no parametro `doc` deve ser relativo a `docs`, usar `/`, terminar em `.md`, e nunca conter `..` ou barras invertidas.
- Links antigos no formato `#/servicos/...` podem ser aceitos por compatibilidade, mas novas alteracoes do viewer devem preservar e preferir `?doc=...`.
- Ao alterar `docs/viewer/app.js`, atualize o cache-buster do script em `docs/viewer/index.html`.
- Ao alterar paginas, titulos, caminhos, manifesto, busca ou comportamento do viewer, execute `node viewer/build-docs-index.js` a partir da pasta `docs` e inclua `docs/viewer/docs-manifest.json` e `docs/viewer/search-index.json` alterados.

## Padrao para FAQ/perguntas frequentes

Use este padrao quando o usuario enviar perguntas e respostas para compor o FAQ do UniNFe.

- A pagina padrao e `docs/referencias/perguntas-frequentes.md`.
- Se a pagina nao existir, crie com H1 `Perguntas frequentes` e uma breve introducao dizendo que a pagina reune duvidas comuns sobre instalacao, configuracao, operacao e integracao do UniNFe.
- Cada pergunta deve ficar em um bloco expansivel fechado por padrao, usando `<details id="faq-identificador-estavel">` e `<summary><strong>pergunta?</strong></summary>`. Nao use o atributo `open`.
- O `id` deve ser unico na pagina, comecar por `faq-` e usar somente letras minusculas sem acentos, numeros e hifens. Escolha um identificador curto baseado no assunto da pergunta.
- Trate o `id` como parte do link publico: nao o altere ao revisar apenas a redacao da pergunta ou da resposta. Se a pergunta for substituida por outro assunto, crie um novo `id`.
- Confirme que o link `viewer/?doc=referencias/perguntas-frequentes.md#<id>` abre a pagina com a pergunta correspondente expandida.
- A resposta deve ser direta, em portugues do Brasil, orientada ao usuario, suporte ou integrador.
- Se a resposta tiver passos, use lista numerada curta.
- Quando fizer sentido, inclua links relativos para paginas existentes, como instalacao, configuracao, servicos ou apoio e suporte.
- Dentro de `<details>`, mantenha uma linha em branco apos `</summary>` e antes de `</details>` para preservar a renderizacao Markdown.
- Nao inclua observacoes internas, origem da pergunta, autoria, data de inclusao, status, evidencias analisadas ou pendencias na pagina publica.
- Registre no catalogo interno que o FAQ foi criado ou atualizado. Na coluna de evidencias, cite `Pergunta/resposta fornecida pelo usuario` e os arquivos do repositorio consultados quando houver validacao tecnica.
- Atualize `docs/index.md`, `docs/_catalogo-documentacao.md` e, se o arquivo for criado ou alterado, regenere o indice do viewer com `node viewer/build-docs-index.js` a partir da pasta `docs`.

## Padrao para erros e soluções

Use este padrão quando o usuário pedir documentação de mensagens de erro, rejeições, sintomas operacionais ou procedimentos de correção do UniNFe.

- A página padrão é `docs/erros-e-solucoes/erros-e-solucoes.md`, separada de `docs/referencias/perguntas-frequentes.md`.
- Se a página não existir, crie com H1 `Erros e soluções` e uma introdução curta orientando o leitor a localizar a mensagem e executar as verificações na ordem.
- Cada erro deve ficar em um bloco expansível fechado por padrão, usando `<details id="erro-identificador-estavel">` e `<summary><strong>mensagem ou sintoma reconhecível</strong></summary>`. Não use o atributo `open`.
- O `id` deve ser único, começar por `erro-` e usar somente letras minúsculas sem acentos, números e hífens. Trate-o como parte do link público e não o altere em revisões apenas editoriais.
- Estruture a resposta com `Causa provável` e `Solução`. Quando houver várias causas, ordene as verificações das menos invasivas para as mais invasivas.
- Preserve mensagens literais curtas que ajudem o usuário a encontrar o erro, mas explique e reescreva o restante em português claro.
- Mudanças em certificado, rede, firewall, antivírus, Registro, políticas, TLS, sistema operacional ou exclusão de arquivos devem trazer o cuidado operacional correspondente. Prefira diagnóstico reversível, backup e participação da infraestrutura.
- Não publique procedimento externo desatualizado quando a versão atual do projeto exigir outro ambiente. Verifique o alvo do projeto e fontes oficiais atuais.
- Dentro de `<details>`, mantenha uma linha em branco após `</summary>` e antes de `</details>`.
- Atualize `docs/index.md`, `docs/_catalogo-documentacao.md`, o README da seção e regenere o índice do viewer. Se a seção criar uma nova categoria no menu, atualize a ordem e o título em `docs/viewer/build-docs-index.js` e `docs/viewer/app.js`; ao alterar `app.js`, atualize também o cache-buster em `docs/viewer/index.html`.

## Padrao para consumo de servico por arquivos

Use este padrao quando o usuario pedir documentacao de um servico processado pelo UniNFe a partir de XML/TXT gravado em pasta monitorada. Este complemento nao altera o padrao de telas, configuracoes ou paginas gerais.

Antes de escrever, confirme no codigo e em exemplos equivalentes:

- Sufixo exato do arquivo de entrada, extensao de retorno, extensao de erro e extensao do XML processado/distribuicao, preservando maiusculas e minusculas.
- Pasta onde o ERP deve gravar o arquivo, pasta onde o UniNFe grava o retorno, e pastas internas que afetam a operacao do usuario, como `EmProcessamento`, `Autorizados`, `Originais` e pasta de erros.
- Elemento XML raiz esperado, tipo de documento fiscal, envio sincrono ou assincrono, certificado, ambiente, proxy e configuracoes da empresa usadas no processamento.
- Possiveis retornos para o ERP: retorno normal do webservice, arquivo de erro local, XML de distribuicao/processado, XML original assinado e movimentacao em caso de rejeicao.

Na pagina publica, inclua quando aplicavel:

- Finalidade do servico e quando usar.
- Pre-requisitos de configuracao no UniNFe.
- Contrato de nomes de arquivos, com exemplos reais no formato `<identificador>-sufixo.xml`.
- Fluxo operacional em passos curtos, escrito para o ERP/integrador.
- Um diagrama em Markdown/Mermaid com bloco ```` ```mermaid ```` e `flowchart TD` para mostrar o caminho do arquivo da pasta de envio ate retorno/autorizacao/erro.
- Tabela de arquivos gerados e movimentados, informando pasta, nome esperado e quando cada arquivo aparece.
- Orientacao de tratamento de sucesso, rejeicao e erro local, sem transformar nomes de classes, metodos ou eventos internos em instrucao de uso.

Quando o servico for sincrono, nao copie a explicacao de lote/recibo de servicos assincronos. Deixe claro que o ERP deve aguardar o retorno direto do webservice na pasta de retorno e o XML de distribuicao na pasta de autorizados quando houver autorizacao.

## Separacao entre pagina publica e controle interno

Pagina publica:

- Deve ser final, limpa e publicavel.
- Deve usar nomes visiveis ao usuario, nomes de arquivos/pastas do contrato, menus, botoes e campos.
- Pode conter secoes como `O que e`, `Quando usar`, `Como configurar`, `Como operar`, `Campos`, `Botoes`, `Arquivos envolvidos`, `Retornos`, `Erros comuns`, `Cuidados`.
- Nao deve conter `Status`, `Evidencias analisadas`, `Pendencias`, `PENDENTE DE VALIDAÇÃO`, nomes de eventos, nomes de metodos, nomes de classes ou comentarios sobre como a documentacao foi gerada.

Controle interno:

- Use `docs/_catalogo-documentacao.md` para registrar status editorial, evidencias consultadas, lacunas e proximas melhorias.
- Use inventarios internos somente quando o usuario pedir mapeamento ou quando isso ajudar a organizar uma entrega grande.
- O catalogo pode mencionar arquivos fonte e pendencias, pois ele nao e a pagina de uso final.

## Recursos

Leia referencias conforme o modo:

- `references/templates.md`: modelos de paginas para servico, tela, configuracao e integracao por arquivos.
- `references/checklist-revisao.md`: checklist para revisar consistencia, links, evidencias e catalogo.
- `references/padrao-editorial.md`: padrao de escrita Markdown para a documentacao.

## Criterios de aceite

- O escopo foi documentado sem inventar comportamento.
- Cada explicacao funcional tem evidencia verificada, com registros internos no catalogo quando necessario.
- A pagina publica esta em portugues do Brasil, clara, navegavel e pronta para publicacao.
- A pagina publica nao contem secoes de status, evidencias analisadas, pendencias ou referencias internas de codigo desnecessarias ao leitor.
- Links relativos foram conferidos.
- `docs/index.md` e `docs/_catalogo-documentacao.md` foram atualizados quando aplicavel.
- A documentacao atende usuario configurador, suporte e desenvolvedor integrador quando o assunto exigir.
