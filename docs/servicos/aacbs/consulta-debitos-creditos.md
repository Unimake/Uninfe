# Apuração Assistida da CBS (AACBS)

A integração AACBS permite ao ERP solicitar os dados de débitos ou de créditos da CBS à Receita Federal. O ERP recebe um tíquete na abertura, acompanha o processamento e, depois de obter o link, recebe os dados fiscais em XML.

## Configuração da empresa

Na configuração de uma empresa cadastrada no UniNFe, abra a aba **AACBS**, marque **Habilitar integração AACBS** e preencha os campos abaixo. A aba está disponível para todos os tipos de empresa existentes. A integração vem desabilitada por padrão.

| Campo | Como preencher |
|---|---|
| CNPJ da matriz (14 dígitos) | Informe o CNPJ da matriz com acesso autorizado pela Receita para essa integração. Nos pedidos de abertura e download, use os oito dígitos iniciais e preserve os zeros à esquerda. |
| ClientID | Informe o identificador da credencial AACBS da empresa. |
| ClientSecret | Informe o segredo da mesma credencial. O campo é mascarado e o valor é armazenado protegido na máquina. Restrinja as permissões de acesso aos arquivos de configuração. |
| Ambiente | Selecione **Produção Beta da Receita Federal**. O ambiente do AACBS é independente do ambiente fiscal principal da empresa. |

Use as pastas de envio e retorno da própria empresa. Cada operação usa a configuração da empresa dona da pasta. As pastas Geral, Lote e Contingência ficam fora do fluxo de envio AACBS.

A biblioteca obtém e reutiliza o token de acesso em memória no processo do UniNFe. A aba e os arquivos do ERP dispensam qualquer operação explícita de autenticação. O download usa a autorização contida na URL assinada, sem encaminhar o token da Receita ao armazenamento.

## Contrato de arquivos

Use XML UTF-8 com o namespace `http://www.unimake.com.br/dfe/aacbs` e o atributo `versao="1.00"`. Coloque um identificador único e opaco atribuído pelo ERP antes do sufixo. O UniNFe preserva esse identificador no retorno. Mantenha CNPJ, tíquete, URL e credenciais fora do nome do arquivo.

| Operação | Sufixo de envio | Raiz de envio | Sufixo de retorno XML | Raiz do retorno | Sufixo de erro |
|---|---|---|---|---|---|
| Consultar débitos | `-ped-aacbs-consultar-debitos.xml` | `consultarDebitos` | `-ret-ped-aacbs-consultar-debitos.xml` | `retConsultarDebitos` | `-ret-ped-aacbs-consultar-debitos.err` |
| Consultar créditos | `-ped-aacbs-consultar-creditos.xml` | `consultarCreditos` | `-ret-ped-aacbs-consultar-creditos.xml` | `retConsultarCreditos` | `-ret-ped-aacbs-consultar-creditos.err` |
| Consultar situação | `-ped-aacbs-consultar-situacao-solicitacao.xml` | `consultarSituacaoSolicitacao` | `-ret-ped-aacbs-consultar-situacao-solicitacao.xml` | `retConsultarSituacaoSolicitacao` | `-ret-ped-aacbs-consultar-situacao-solicitacao.err` |
| Consultar link | `-ped-aacbs-consultar-link-download.xml` | `consultarLinkDownload` | `-ret-ped-aacbs-consultar-link-download.xml` | `retConsultarLinkDownload` | `-ret-ped-aacbs-consultar-link-download.err` |
| Baixar arquivo | `-ped-aacbs-baixar-arquivo.xml` | `baixarArquivoRetorno` | `-ret-ped-aacbs-baixar-arquivo.xml` | `retBaixarArquivoRetorno` | `-ret-ped-aacbs-baixar-arquivo.err` |

O pedido `pedido-0001-ped-aacbs-consultar-debitos.xml` gera `pedido-0001-ret-ped-aacbs-consultar-debitos.xml` ou o `.err` correspondente.

| Pasta | Arquivo | Uso |
|---|---|---|
| Envio | `<identificador>-ped-aacbs-*.xml` | Pedido gerado pelo ERP para executar uma operação. |
| `Temp` do envio | Pedido em processamento | Pasta de trabalho do UniNFe. Para submeter pedidos, use a pasta de envio. |
| Retorno | `<identificador>-ret-ped-aacbs-*.xml` | Resposta XML da operação, inclusive quando a Receita devolve uma situação de erro. |
| Retorno | `<identificador>-ret-ped-aacbs-*.err` | Falha de arquivo, configuração, autenticação, transporte ou validação do retorno. |

## Fluxo pelo ERP

1. Grave um pedido de débitos ou créditos na pasta de envio. Quando a abertura for aceita, o retorno informa o `tiqueteSolicitacao` e a estimativa de processamento. Associe o tíquete à mesma empresa, credencial e ambiente para as etapas seguintes.
2. Quando decidir acompanhar a solicitação, grave um pedido de situação contendo somente o tíquete. Cada arquivo executa uma consulta. Para `PENDENTE` ou `EM_PROCESSAMENTO`, mantenha o tíquete e programe outro pedido de situação no ERP.
3. Depois de `CONCLUIDA`, grave um pedido de link contendo somente o tíquete. Guarde a `urlAssinada` e, quando disponível, a expiração.
4. Grave um pedido de download com `tipoConsulta` igual a `DEBITOS` ou `CREDITOS`, a mesma base de CNPJ, o mesmo tíquete e a URL assinada completa. Preserve parâmetros e escapes da URL, representando `&` como `&amp;` no XML.
5. Leia o XML do download na pasta de retorno. O envelope `retBaixarArquivoRetorno` contém `retArquivoDebitos` ou `retArquivoCreditos`. Uma apuração vazia pode ser um resultado válido.

```mermaid
flowchart TD
    A["ERP grava pedido<br/>na pasta de envio"] --> B["UniNFe executa<br/>uma operação"]
    B --> C["UniNFe grava XML<br/>ou .err em Retorno"]
    C --> D["ERP lê a resposta"]
    D -->|Abertura aceita| E["ERP guarda o tíquete<br/>e pede a situação"]
    D -->|Em andamento| E
    D -->|CONCLUIDA| F["ERP solicita o link"]
    D -->|Link obtido| G["ERP pede o download"]
    D -->|Download concluído| H["ERP lê o XML fiscal"]
    E --> A
    F --> A
    G --> A
```

## Erros e retomada

- `ERRO` e `EXPIRADA` são situações finais da solicitação. Trate o código e a mensagem recebidos no XML.
- Em uma falha local, leia o `.err` e verifique o pedido, a configuração e o acesso às pastas.
- Em uma falha de autenticação, `HttpStatusCode` indica o status recebido do emissor do token, quando conhecido. O campo `CodigoOAuth` aparece quando o emissor devolve um código OAuth reconhecido. Um status HTTP sem esse campo indica que o retorno disponível não permite identificar o código OAuth.
- Se houver uma falha temporária ao mover um pedido para `Envio\Temp`, ele permanece na pasta de envio. O UniNFe volta a tentar a movimentação nas próximas verificações da pasta.
- Durante o monitoramento, o UniNFe verifica os pedidos AACBS interrompidos em `Envio\Temp`, inclusive quando a pasta volta a ficar acessível após a inicialização. Publica em Retorno o XML válido ou o `.err` preservado no registro local. Se a interrupção deixou o pedido sem resultado recuperável, grava um `.err`. A recuperação é local e dispensa outra chamada à Receita.
- O campo `ResultadoIndeterminado` no `.err` indica que a Receita pode ter recebido a abertura antes da falha. Verifique o desfecho antes de decidir por uma nova abertura. Para abrir a operação novamente, gere um pedido explícito com outro identificador.
- Se Envio, Retorno ou Erro estiver indisponível, o UniNFe mantém o resultado já registrado para a retomada local. O monitor tenta publicar novamente durante a execução, e o log local registra um diagnóstico sem os dados do pedido. Uma reapresentação do mesmo pedido recupera o resultado já registrado mesmo após uma alteração nas credenciais ou na configuração AACBS do cadastro.
- Após confirmar a entrega e a retirada do pedido, o UniNFe descarta o registro temporário das consultas e a cópia auxiliar do XML, quando houver. A limpeza também descarta esses arquivos quando a entrega tiver confirmação de pelo menos dez dias e o pedido já tiver saído de Envio e de `Envio\Temp`.
- Identifique no ERP os retornos já lidos pelo identificador do pedido. Uma interrupção entre a publicação do arquivo e o registro local da entrega pode fazer o mesmo retorno reaparecer.
- Preserve os registros internos em `Erro\AACBS` enquanto houver pedidos que possam reaparecer na fila. As tentativas continuam vinculadas ao cadastro quando o tipo fiscal da empresa muda. Ao mudar a pasta de erros da empresa, transfira também a subpasta `AACBS` com seus registros.
- Limite o acesso às pastas de envio, retorno e erro às contas que processam a integração. Guarde apenas pelo período necessário. A URL assinada dá acesso temporário ao arquivo fiscal. Mantenha URLs, tíquetes e XMLs fiscais fora de logs, chamados e mensagens.

O AACBS usa exclusivamente XML local. Consultas de pagamentos e recolhimentos e a geração de DARFs do adquirente e do contribuinte ficam fora desta integração, assim como TXT, FTP e impressão pelo UniDANFE. Os recursos do documento principal continuam disponíveis conforme sua configuração.

## Exemplos

O repositório inclui os oito pedidos e os retornos correspondentes. Use os dois fluxos sintéticos para entender o formato dos arquivos e a ordem das etapas. Substitua os valores de demonstração pelos dados obtidos em cada etapa antes de operar com a Receita. [Modelos de envio e retorno AACBS](https://github.com/Unimake/Uninfe/tree/main/exemplos%20xml/AACBS)
