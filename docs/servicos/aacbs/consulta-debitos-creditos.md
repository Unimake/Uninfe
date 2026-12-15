# Apuração Assistida da CBS (AACBS)

A integração AACBS permite ao ERP consultar débitos, créditos, pagamentos e recolhimentos da CBS. Ela permite também solicitar a geração de DARF do adquirente (RAD) ou do contribuinte (PCONT). A Receita prepara o resultado de forma assíncrona. O ERP recebe um tíquete na abertura, acompanha a solicitação e obtém o XML fiscal no download.

<a id="configuracao-da-empresa"></a>

## Configuração da empresa

No menu principal, abra **Configurações > Empresas**, selecione a empresa e abra a aba **AACBS**. Marque **Habilitar integração AACBS**, preencha os campos e clique em **Salvar**. A integração vem desabilitada por padrão e está disponível para todos os tipos de empresa cadastrados.

| Campo | Como preencher |
|---|---|
| CNPJ da matriz (14 dígitos) | Informe o CNPJ da matriz com acesso autorizado pela Receita para essa integração. Nos pedidos de abertura e download, use os oito dígitos iniciais e preserve os zeros à esquerda. |
| ClientID | Informe o identificador da credencial AACBS da empresa exatamente como fornecido. |
| ClientSecret | Informe o segredo do mesmo par de credenciais. O campo é mascarado e o UniNFe armazena o segredo protegido na máquina. |
| Ambiente | Selecione **Produção** (`1`) ou **Produção Restrita (Piloto)** (`2`), conforme a habilitação do par de credenciais. |

O ambiente é salvo no cadastro da empresa no campo `AACBSAmbiente`. A configuração vale para todas as operações AACBS, independentemente do ambiente de NF-e/NFC-e e da edição do UniNFe em uso. **Beta** identifica uma edição do aplicativo.

Na atualização, o valor `1` identifica **Produção**. Na versão anterior, a validação de ambiente bloqueava o envio de cadastros com `2`. O UniNFe agora usa o valor `2` já salvo para encaminhar pedidos à **Produção Restrita (Piloto)** quando a integração está habilitada e a configuração é válida. Se o campo estiver ausente, zerado ou com valor inválido, selecione o ambiente explicitamente na aba **AACBS** e salve. O envio fica bloqueado até haver uma configuração válida.

Use a aba **AACBS** também para renovar o par de credenciais. Os pedidos de configuração automática `-alt-con.xml` e `-alt-con.txt` ignoram os campos AACBS e preservam a configuração da empresa já cadastrada. [Configuração automática pelo ERP](../../configuracao/configuracao-automatica-por-arquivo.md)

Na aba **Pastas** da empresa, confira as pastas de envio, retorno e erro. Cada pedido usa a configuração da empresa dona da pasta de envio. Se a rede exigir proxy, a integração usa o proxy da configuração geral do UniNFe. [Tela Configurações](../../configuracao/telas-cadastros-configuracoes.md)

A autenticação usa `ClientID` e `ClientSecret` no ambiente selecionado. O UniNFe obtém e reutiliza o token automaticamente nas chamadas autenticadas. O ERP começa pela abertura da solicitação. No download, a própria URL assinada autoriza o acesso ao arquivo no armazenamento.

## Operações

| Operação | O que o ERP envia | O que o UniNFe devolve quando a operação é bem-sucedida |
|---|---|---|
| [Consultar débitos](consultar-debitos.md) | A base de oito dígitos do CNPJ da matriz. | O tíquete da solicitação de débitos e a estimativa de processamento. |
| [Consultar créditos](consultar-creditos.md) | A base de oito dígitos do CNPJ da matriz. | O tíquete da solicitação de créditos e a estimativa de processamento. |
| [Consultar pagamentos](consultar-pagamentos.md) | A base de oito dígitos do CNPJ da matriz. | O tíquete da solicitação de pagamentos e a estimativa de processamento. |
| [Consultar recolhimentos](consultar-recolhimentos.md) | A base de oito dígitos do CNPJ da matriz. | O tíquete da solicitação de recolhimentos e a estimativa de processamento. |
| [Gerar DARF do adquirente (RAD)](gerar-darf-adquirente.md) | A base do CNPJ, as chaves de DF-e, a opção de pagamento e a lista de valores no parcial. | O tíquete da solicitação RAD e a estimativa de processamento. |
| [Gerar DARF do contribuinte (PCONT)](gerar-darf-contribuinte.md) | A base do CNPJ, o período de apuração, a opção de pagamento e o valor no parcial. | O tíquete da solicitação PCONT e a estimativa de processamento. |
| [Consultar situação da solicitação](consultar-situacao-solicitacao.md) | O tíquete. | A situação do processamento. |
| [Consultar link de download](consultar-link-download.md) | O tíquete de uma solicitação concluída. | A URL assinada do arquivo e, quando informada, sua expiração. |
| [Baixar arquivo de retorno](baixar-arquivo-retorno.md) | A família, a base do CNPJ, o tíquete e a URL assinada. | O XML da apuração consultada ou do resultado de DARF. |

## Contrato de arquivos

Use XML UTF-8 com o namespace `http://www.unimake.com.br/dfe/aacbs` e o atributo `versao="1.00"`. Atribua um identificador único a cada pedido e acrescente o sufixo específico da operação. O UniNFe preserva o identificador no retorno. Como os nomes dos arquivos podem aparecer nos logs, use identificadores internos do ERP sem CNPJ, chave de DF-e, tíquete, URL ou credenciais.

O pedido `debito-0001-ped-aacbs-consultar-debitos.xml`, por exemplo, gera `debito-0001-ret-ped-aacbs-consultar-debitos.xml` ou `debito-0001-ret-ped-aacbs-consultar-debitos.err`. As referências de cada operação mostram o sufixo e o XML completos.

| Pasta | Arquivo | Uso |
|---|---|---|
| Envio | `<identificador>-ped-aacbs-*.xml` | Pedido gerado pelo ERP para executar uma operação. |
| `Temp` do envio | Pedido em processamento | Pasta de trabalho do UniNFe. Para submeter pedidos, use a pasta de envio. |
| Retorno | `<identificador>-ret-ped-aacbs-*.xml` | Resposta da operação. Leia os elementos do XML para distinguir sucesso, processamento em andamento e erro retornado pela Receita. |
| Retorno | `<identificador>-ret-ped-aacbs-*.err` | Falha de arquivo, configuração, contexto do tíquete, autenticação, transporte ou validação do retorno. |
| Erro | XML original do pedido rejeitado com `.err` | O UniNFe arquiva o pedido após publicar o `.err`. Pedidos de abertura com resultado indeterminado são preservados em `Erro\AACBS`. |

## Fluxo pelo ERP

1. Grave na pasta de envio um pedido de abertura de uma das seis famílias. Quando a abertura for aceita, guarde o `tiqueteSolicitacao` e a estimativa de processamento. Junto ao tíquete, registre a família, a base do CNPJ, a empresa, o ambiente e o contexto de acesso. O recibo confirma a abertura.
2. Grave um pedido de situação com o tíquete quando o ERP decidir acompanhar. Para `PENDENTE` ou `EM_PROCESSAMENTO`, programe outra consulta no ERP com o mesmo tíquete e um novo identificador de arquivo. Cada XML de situação corresponde a uma consulta.
3. Depois de `CONCLUIDA`, grave um pedido de link contendo somente o tíquete. Guarde a `urlAssinada` devolvida pelo UniNFe para esse tíquete e, quando disponível, a expiração.
4. Grave um pedido de download com o `tipoConsulta` da família original, a mesma base de CNPJ, o mesmo tíquete e a URL assinada registrada na etapa anterior. Preserve parâmetros e escapes da URL, representando `&` como `&amp;` no XML. Quando o link trouxer a expiração, copie o valor para o pedido.
5. Leia o `retBaixarArquivoRetorno` na pasta de retorno. Nas consultas de débitos, créditos, pagamentos e recolhimentos, `<apuracao />` indica uma consulta com resultado vazio. Em DARF, leia `cdRetorno` e confira os grupos presentes no XML para interpretar o resultado fiscal. [Ramos do arquivo de retorno](baixar-arquivo-retorno.md)

O ERP decide quando enviar cada arquivo. Antes de entregar o recibo de abertura, o UniNFe registra o tíquete com a empresa, a base do CNPJ da matriz, a família, o ambiente e uma referência à credencial usada. Esse registro permite conferir a sequência após reiniciar o aplicativo. Os pedidos de situação e link contêm somente o tíquete. O fluxo termina quando o UniNFe entrega o XML final ao ERP.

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

<a id="retomada-por-ambiente-e-tiquete"></a>

## Retomada por ambiente e tíquete

Em situação, link e download, o UniNFe confere o contexto registrado para o tíquete antes de acessar a Receita ou o armazenamento. Para continuar, use a empresa, a base do CNPJ, o ambiente e o par de credenciais da abertura. No download, informe também a família original e copie uma URL assinada devolvida e registrada no fluxo desse tíquete.

Se o ambiente ou a credencial tiver mudado, a próxima chamada desse tíquete fica bloqueada. Quando o contexto original ainda estiver válido, restaure-o na aba **AACBS**, salve e envie o pedido da etapa pendente com um novo identificador de arquivo. Continue pelo mesmo tíquete.

Tíquetes legados ou recebidos por outro sistema, sem contexto comprovado no UniNFe, ficam bloqueados para chamadas. Esse bloqueio também vale para URLs ou tíquetes cujo ambiente pareça identificável pelo texto. Encaminhe esses casos para conciliação. Uma nova abertura de consulta ou de DARF cria outra solicitação.

<a id="erros-e-retomada"></a>

## Erros e retomada

No retorno XML, leia `codigoErro` e `mensagemErro` quando presentes. Em uma abertura de DARF ou consulta de situação, `dadosInvalidos` pode trazer os campos e valores rejeitados. Na consulta de situação, `ERRO` e `EXPIRADA` encerram o acompanhamento daquele tíquete. No arquivo final de DARF, leia `cdRetorno`, a `mensagem` e a lista textual de `dadosInvalidos` quando fornecida. Em um `.err`, consulte `Message` e `Categoria` para identificar a falha. Os campos adicionais aparecem conforme a causa.

| Campo do `.err` | Como interpretar |
|---|---|
| `Categoria` | O valor `Contexto` indica que o UniNFe bloqueou a chamada porque o vínculo do tíquete está ausente ou incompatível. Confira também, no download, a família e a URL da consulta de link. |
| `HttpStatusCode` | Status HTTP, quando disponível. Com `Categoria` igual a `Autenticação`, refere-se ao emissor do token. |
| `CodigoOAuth` | Código de erro OAuth reconhecido. Para `invalid_client`, confira na aba **AACBS** se o `ClientID` e o `ClientSecret` salvos pertencem ao mesmo par e correspondem ao ambiente. A rejeição OAuth anterior à abertura indica que o pedido fiscal ainda precisava de autenticação. |
| `ResultadoIndeterminado` | Quando `true`, a Receita pode ter recebido a abertura. Retome pelo tíquete se houver contexto comprovado no UniNFe. Caso contrário, encaminhe a tentativa para conciliação. Um identificador diferente pode abrir outra solicitação e duplicar seu efeito fiscal. |

Trecho de um `.err` de abertura com falha de autenticação.

```text
Message|AACBS ConsultarCreditos - Falha na autenticação interna da integração.
Categoria|Autenticação
HttpStatusCode|400
CodigoOAuth|invalid_client
```

Se houver uma falha temporária ao mover um pedido para `Envio\Temp`, ele permanece em Envio para a próxima verificação. Com um resultado já registrado, o UniNFe tenta publicar o XML ou `.err` quando as pastas voltam a ficar acessíveis. Se uma abertura, inclusive de débitos ou créditos, estiver em `Envio\Temp` sem desfecho recuperável, o UniNFe reserva o pedido para conciliação e publica um `.err` com `ResultadoIndeterminado|true`. Se já houver um tíquete com contexto comprovado, retome pelo mesmo tíquete.

A reapresentação do mesmo arquivo pode republicar um resultado já registrado localmente, inclusive após uma alteração de ambiente ou de credencial. Uma nova etapa com o tíquete verifica o contexto original antes de qualquer chamada. Controle os retornos já consumidos pelo identificador, pois uma interrupção durante a publicação pode fazer o mesmo arquivo reaparecer. Preserve os registros em `Erro\AACBS` enquanto houver solicitações em andamento ou pedidos que possam reaparecer na fila. Ao mudar o caminho de Erro, transfira essa subpasta.

Quando chega uma resposta cujo contexto está inválido ou em conflito, o UniNFe preserva o XML em `Erro\AACBS` e informa o nome do arquivo de conciliação no `.err`. Mantenha o arquivo em local protegido e encaminhe o caso para conciliação antes de decidir sobre outra abertura.

O UniNFe limpa registros temporários de consulta e cópias auxiliares após a confirmação da entrega e a retirada do pedido. A limpeza automática também alcança esses arquivos quando a entrega foi confirmada há pelo menos dez dias e o pedido já saiu de Envio e de `Envio\Temp`.

Limite o acesso às pastas de integração. A URL assinada dá acesso temporário ao arquivo fiscal. Mantenha as credenciais, URLs assinadas, tíquetes e XMLs fiscais em canais e pastas com acesso controlado.

O AACBS oferece nove operações por XML local na pasta de envio da empresa. As seis famílias compartilham os pedidos de situação, link e download. As consultas de pagamentos e recolhimentos recuperam dados já registrados pela Receita.

## Exemplos

Use os exemplos sintéticos de débitos, créditos, pagamentos, recolhimentos, RAD e PCONT para conferir os arquivos de cada ciclo. Nos modelos de DARF, os arquivos `0001` usam a opção total e os arquivos `parcial-0001` mostram a abertura parcial, cada um com seu recibo. [Modelos de envio e retorno AACBS](https://github.com/Unimake/Uninfe/tree/main/exemplos%20xml/AACBS)
