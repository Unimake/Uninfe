# Apuração Assistida da CBS (AACBS)

A integração AACBS permite ao ERP solicitar à Receita Federal os dados de débitos ou créditos da CBS. A Receita prepara o resultado de forma assíncrona. O ERP recebe um tíquete na abertura, acompanha esse tíquete e obtém os dados fiscais em XML na etapa de download.

<a id="configuracao-da-empresa"></a>

## Configuração da empresa

No menu principal, abra **Configurações > Empresas**, selecione a empresa e abra a aba **AACBS**. Marque **Habilitar integração AACBS**, preencha os campos e clique em **Salvar**. A integração vem desabilitada por padrão e está disponível para todos os tipos de empresa cadastrados.

| Campo | Como preencher |
|---|---|
| CNPJ da matriz (14 dígitos) | Informe o CNPJ da matriz com acesso autorizado pela Receita para essa integração. Nos pedidos de abertura e download, use os oito dígitos iniciais e preserve os zeros à esquerda. |
| ClientID | Informe o identificador da credencial AACBS da empresa exatamente como fornecido. |
| ClientSecret | Informe o segredo do mesmo par de credenciais. O campo é mascarado e o UniNFe armazena o segredo protegido na máquina. |
| Ambiente | Selecione **Produção Beta da Receita Federal**. O ambiente do AACBS é independente do ambiente fiscal principal da empresa. |

Use a aba **AACBS** também para renovar o par de credenciais. Os pedidos de configuração automática `-alt-con.xml` e `-alt-con.txt` ignoram os campos AACBS e preservam a configuração da empresa já cadastrada. [Configuração automática pelo ERP](../../configuracao/configuracao-automatica-por-arquivo.md)

Na aba **Pastas** da empresa, confira as pastas de envio, retorno e erro. Cada pedido usa a configuração da empresa dona da pasta de envio. Se a rede exigir proxy, a integração usa o proxy da configuração geral do UniNFe. [Tela Configurações](../../configuracao/telas-cadastros-configuracoes.md)

A autenticação usa `ClientID` e `ClientSecret`. O UniNFe obtém e reutiliza o token automaticamente nas chamadas autenticadas. O ERP começa pela abertura de uma consulta. No download, a própria URL assinada autoriza o acesso ao arquivo no armazenamento.

## Operações

| Operação | O que o ERP envia | O que o UniNFe devolve quando a operação é bem-sucedida |
|---|---|---|
| [Consultar débitos](consultar-debitos.md) | A base de oito dígitos do CNPJ da matriz. | O tíquete da solicitação de débitos e a estimativa de processamento. |
| [Consultar créditos](consultar-creditos.md) | A base de oito dígitos do CNPJ da matriz. | O tíquete da solicitação de créditos e a estimativa de processamento. |
| [Consultar situação da solicitação](consultar-situacao-solicitacao.md) | O tíquete. | A situação do processamento. |
| [Consultar link de download](consultar-link-download.md) | O tíquete de uma solicitação concluída. | A URL assinada do arquivo e, quando informada, sua expiração. |
| [Baixar arquivo de retorno](baixar-arquivo-retorno.md) | O tipo de consulta, a base do CNPJ, o tíquete e a URL assinada. | O XML fiscal com a apuração da família solicitada. |

## Contrato de arquivos

Use XML UTF-8 com o namespace `http://www.unimake.com.br/dfe/aacbs` e o atributo `versao="1.00"`. Atribua um identificador único a cada pedido e acrescente o sufixo específico da operação. O UniNFe preserva o identificador no retorno. Use identificadores internos do ERP e mantenha CNPJ, tíquete, URL e credenciais fora do nome do arquivo.

O pedido `debito-0001-ped-aacbs-consultar-debitos.xml`, por exemplo, gera `debito-0001-ret-ped-aacbs-consultar-debitos.xml` ou `debito-0001-ret-ped-aacbs-consultar-debitos.err`. As referências de cada operação mostram o sufixo e o XML completos.

| Pasta | Arquivo | Uso |
|---|---|---|
| Envio | `<identificador>-ped-aacbs-*.xml` | Pedido gerado pelo ERP para executar uma operação. |
| `Temp` do envio | Pedido em processamento | Pasta de trabalho do UniNFe. Para submeter pedidos, use a pasta de envio. |
| Retorno | `<identificador>-ret-ped-aacbs-*.xml` | Resposta da operação. Leia os elementos do XML para distinguir sucesso, processamento em andamento e erro retornado pela Receita. |
| Retorno | `<identificador>-ret-ped-aacbs-*.err` | Falha de arquivo, configuração, autenticação, transporte ou validação do retorno. |
| Erro | XML original do pedido rejeitado com `.err` | O UniNFe arquiva o pedido após publicar o `.err`. Pedidos de abertura com resultado indeterminado são preservados em `Erro\AACBS`. |

## Fluxo pelo ERP

1. Grave um pedido de débitos ou créditos na pasta de envio. Quando a abertura for aceita, guarde o `tiqueteSolicitacao` e a estimativa de processamento. Associe o tíquete à empresa, ao ambiente e ao tipo da consulta e prossiga com a mesma credencial.
2. Grave um pedido de situação com o tíquete. Para `PENDENTE` ou `EM_PROCESSAMENTO`, programe outra consulta no ERP com o mesmo tíquete e um novo identificador de arquivo. Cada XML de situação corresponde a uma consulta.
3. Depois de `CONCLUIDA`, grave um pedido de link contendo somente o tíquete. Guarde a `urlAssinada` e, quando disponível, a expiração.
4. Grave um pedido de download com `tipoConsulta` igual a `DEBITOS` ou `CREDITOS`, a mesma base de CNPJ, o mesmo tíquete e a URL assinada completa. Preserve parâmetros e escapes da URL, representando `&` como `&amp;` no XML.
5. Leia o XML do download na pasta de retorno. O envelope `retBaixarArquivoRetorno` contém `retArquivoDebitos` ou `retArquivoCreditos`. Trate `<apuracao />` como uma consulta concluída com resultado vazio para aquele tíquete.

```mermaid
flowchart TD
    A["ERP grava XML em Envio"] --> B["UniNFe processa<br/>o pedido"]
    B --> C["ERP lê o arquivo<br/>em Retorno"]
    C -->|Abertura aceita| D["Guardar tíquete e<br/>consultar situação"]
    C -->|Em andamento| D
    C -->|CONCLUIDA| E["Pedir o link"]
    C -->|Link obtido| F["Pedir o download"]
    C -->|Download concluído| G["Ler o XML fiscal"]
    C -->|Erro ou expiração| H["Tratar o XML ou .err"]
    D --> A
    E --> A
    F --> A
```

<a id="erros-e-retomada"></a>

## Erros e retomada

No retorno XML, leia `codigoErro` e `mensagemErro` quando presentes. Na consulta de situação, `ERRO` e `EXPIRADA` encerram o acompanhamento daquele tíquete. Em um `.err`, consulte `Message` e `Categoria` para identificar a falha. Os campos adicionais aparecem conforme a causa.

| Campo do `.err` | Como interpretar |
|---|---|
| `HttpStatusCode` | Status HTTP, quando disponível. Com `Categoria` igual a `Autenticação`, refere-se ao emissor do token. |
| `CodigoOAuth` | Código de erro OAuth reconhecido. Para `invalid_client`, confira na aba **AACBS** se o `ClientID` e o `ClientSecret` salvos pertencem ao mesmo par e correspondem ao ambiente. Após corrigir e salvar, use um novo identificador para testar a abertura. |
| `ResultadoIndeterminado` | Quando `true`, a Receita pode ter recebido a abertura antes da falha. Verifique o desfecho antes de decidir por outra abertura. |

Trecho de um `.err` de abertura com falha de autenticação.

```text
Message|AACBS ConsultarCreditos - Falha na autenticação interna da integração.
Categoria|Autenticação
HttpStatusCode|400
CodigoOAuth|invalid_client
```

Se houver uma falha temporária ao mover um pedido para `Envio\Temp`, ele permanece em Envio para a próxima verificação. Com um resultado já registrado, o UniNFe tenta publicar o XML ou `.err` quando as pastas voltam a ficar acessíveis. A retomada usa o registro local. Se um pedido interrompido ficar sem resultado recuperável, o UniNFe publica um `.err`.

Uma reapresentação com o mesmo identificador pode recuperar um resultado já registrado, inclusive após uma alteração nas credenciais. Controle os retornos já consumidos pelo identificador, pois uma interrupção durante a publicação pode fazer o mesmo arquivo reaparecer. Preserve os registros em `Erro\AACBS` enquanto os pedidos puderem reaparecer na fila e transfira a subpasta ao mudar o caminho de Erro.

O UniNFe limpa registros temporários de consulta e cópias auxiliares após a confirmação da entrega e a retirada do pedido. A limpeza automática também alcança esses arquivos quando a entrega foi confirmada há pelo menos dez dias e o pedido já saiu de Envio e de `Envio\Temp`.

Limite o acesso às pastas de integração. A URL assinada dá acesso temporário ao arquivo fiscal. Mantenha as credenciais, URLs assinadas, tíquetes e XMLs fiscais em canais e pastas com acesso controlado.

O AACBS opera por XML local na pasta de envio da empresa e cobre as operações de débitos e créditos descritas neste guia.

## Exemplos

O repositório inclui os oito pedidos e os retornos correspondentes. Use os dois fluxos sintéticos para entender o formato dos arquivos e a ordem das etapas. Substitua os valores de demonstração pelos dados obtidos em cada etapa antes de operar com a Receita. [Modelos de envio e retorno AACBS](https://github.com/Unimake/Uninfe/tree/main/exemplos%20xml/AACBS)
