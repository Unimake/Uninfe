# Baixar o arquivo de retorno da AACBS

Use esta operação para obter o XML de débitos, créditos ou do resultado de DARF após receber a URL assinada. Envie o pedido pela mesma empresa que abriu a solicitação. O download usa a autorização da própria URL assinada. [Guia da AACBS](consulta-debitos-creditos.md) · [Consultar o link de download](consultar-link-download.md)

## Arquivos

Use um identificador único por pedido, como em `creditos-0004-ped-aacbs-baixar-arquivo.xml`. O UniNFe preserva esse identificador no retorno.

| Pasta | Nome | Uso |
|---|---|---|
| Envio | `<identificador>-ped-aacbs-baixar-arquivo.xml` | Pedido de download |
| Retorno | `<identificador>-ret-ped-aacbs-baixar-arquivo.xml` | XML com o arquivo fiscal |
| Retorno | `<identificador>-ret-ped-aacbs-baixar-arquivo.err` | Falha no processamento do pedido |

## XML de envio

Use a raiz `baixarArquivoRetorno`, o namespace `http://www.unimake.com.br/dfe/aacbs` e o atributo `versao="1.00"`.

| Campo | Como preencher |
|---|---|
| `tipoConsulta` | Informe `DEBITOS`, `CREDITOS`, `DARF_ADQUIRENTE` ou `DARF_CONTRIBUINTE` conforme a família registrada na abertura. |
| `cnpj` | Informe os oito primeiros dígitos do CNPJ da matriz configurada para AACBS, com os zeros à esquerda. Use a mesma base da abertura. |
| `tiqueteSolicitacao` | Informe o tíquete recebido na abertura e usado para obter o link. |
| `urlAssinada` | Use a URL HTTPS absoluta recebida na consulta de link. Preserve o caminho, os parâmetros e os escapes. No XML, represente `&` como `&amp;`. Use um endereço sem usuário, senha ou fragmento (`#`). |
| `urlAssinadaExpiraEm` | Campo opcional. Quando a consulta de link devolver a expiração, copie o valor com o fuso para o pedido. Se a expiração informada já tiver sido atingida, o download é recusado. |

O exemplo de pedido usa um tíquete e uma URL sintéticos.

```xml
<?xml version="1.0" encoding="utf-8"?>
<baixarArquivoRetorno xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <tipoConsulta>CREDITOS</tipoConsulta>
  <cnpj>00000001</cnpj>
  <tiqueteSolicitacao>TÍQUETE-SINTÉTICO-CREDITOS-01</tiqueteSolicitacao>
  <urlAssinada>https://example.com/a%2Fb/creditos?teste=a%2Bb&amp;v=2</urlAssinada>
  <urlAssinadaExpiraEm>2028-03-02T12:00:00-03:00</urlAssinadaExpiraEm>
</baixarArquivoRetorno>
```

## XML de retorno

O envelope `retBaixarArquivoRetorno` contém um grupo da família pedida. Use o tíquete do pedido para identificar o resultado. O UniNFe exige que o ramo do retorno corresponda à família solicitada, inclusive durante uma recuperação local.

| Família | Grupo fiscal | Conteúdo |
|---|---|---|
| `DEBITOS` | `retArquivoDebitos` | Itens em `apuracao/item/debitos/item`. |
| `CREDITOS` | `retArquivoCreditos` | Itens em `apuracao/item/creditos/item`. |
| `DARF_ADQUIRENTE` | `retArquivoDarfAdquirente` | Resultado da solicitação do adquirente, com `cdRetorno`. |
| `DARF_CONTRIBUINTE` | `retArquivoDarfContribuinte` | Resultado da solicitação do contribuinte, com `cdRetorno`. |

### Débitos e créditos

Os grupos de débitos e créditos informam o tíquete, `ni` com oito ou 14 dígitos, `niConsumidor` com 11 ou 14 dígitos, a geração em `geradoEm` e o grupo `apuracao`. O download confere o tíquete e a base de `ni` com o pedido.

Cada `item` diretamente em `apuracao` representa um período identificado por `pa` no formato `MM/AAAA`. Cada período presente contém pelo menos um item fiscal. O ERP pode ler `origem`, `documento` e `chave` para identificar o registro, `emissao`, `registro` e `atualizacao` para obter as datas e `cbs` para ler os valores da família consultada.

### Exemplo de créditos com dados

O retorno contém um crédito em um período. Dentro de `cbs`, o XML informa o valor `apurado` e os grupos de apropriação e utilização.

```xml
<?xml version="1.0" encoding="utf-8"?>
<retBaixarArquivoRetorno xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <retArquivoCreditos versao="1.00">
    <tiqueteSolicitacao>TÍQUETE-SINTÉTICO-CREDITOS-01</tiqueteSolicitacao>
    <ni>00000001000136</ni>
    <niConsumidor>00000001000136</niConsumidor>
    <geradoEm>2028-02-29T23:59:59.123456799-03:00</geradoEm>
    <apuracao>
      <item>
        <pa>02/2028</pa>
        <creditos>
          <item>
            <origem>0</origem>
            <documento>55</documento>
            <chave>00000000000000000000000000000000000000000001</chave>
            <emissao>2028-02-29T12:00:00Z</emissao>
            <registro>2028-02-29T12:00:00.0100+00:00</registro>
            <atualizacao>2028-02-29T23:59:59.123456799-03:00</atualizacao>
            <cbs>
              <apurado>99.99</apurado>
              <apropriacao>
                <apropriado>5.04</apropriado>
                <utilizacao>
                  <naoUtilizado>
                    <saldoCredor>0</saldoCredor>
                  </naoUtilizado>
                </utilizacao>
              </apropriacao>
            </cbs>
          </item>
        </creditos>
      </item>
    </apuracao>
  </retArquivoCreditos>
</retBaixarArquivoRetorno>
```

### Exemplo de débitos com apuração vazia

Trate `<apuracao />` como consulta concluída com zero períodos e zero itens. O grupo `retArquivoCreditos` também pode ter apuração vazia.

```xml
<?xml version="1.0" encoding="utf-8"?>
<retBaixarArquivoRetorno xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <retArquivoDebitos versao="1.00">
    <tiqueteSolicitacao>TÍQUETE-SINTÉTICO-DEBITOS-01</tiqueteSolicitacao>
    <ni>00000001</ni>
    <niConsumidor>00000001000136</niConsumidor>
    <geradoEm>2028-02-29T23:59:59.123456799-03:00</geradoEm>
    <apuracao />
  </retArquivoDebitos>
</retBaixarArquivoRetorno>
```

Quando houver débitos, leia `cbs/apurado` e `cbs/saldoDevedor` de cada item e os demais valores quando presentes.

### DARF do adquirente e do contribuinte

Nos dois ramos DARF, `tiqueteSolicitacao` identifica a solicitação e `cdRetorno` informa o desfecho fiscal. Um arquivo entregue com HTTP 200 pode conter um erro fiscal. Leia `cdRetorno` para saber o resultado dentro dele.

Em `DARF_GERADO`, PCONT exige `darf` e `informacoesPagamento`. Em RAD, cada grupo pode vir ausente. Confira a presença dos dados que o ERP precisa e trate o resultado RAD como um desfecho do lote inteiro.

| Grupo | Campos |
|---|---|
| `darf` | `chavePIX`, `codigoBarras` e `linkDarfPDF`. Preserve o código de barras como texto e a URL completa. |
| `informacoesPagamento` | `valorDarfPrincipal` e `valorDarfTotal` em ambas as famílias. PCONT inclui também `valorDarfMulta` e `valorDarfJuros`. O grupo contém uma data civil no formato `AAAA-MM-DD`, em `dataMaximaPagamento` ou `dataVencimento`, conforme recebida. |

Use os valores decimais tal como vieram no XML. `chavePIX`, `codigoBarras` e `linkDarfPDF` são dados de retorno para interpretação pelo ERP. O fluxo do UniNFe termina com a entrega desse XML. [Abertura RAD](gerar-darf-adquirente.md) · [Abertura PCONT](gerar-darf-contribuinte.md)

Quando `cdRetorno` indicar erro, leia `mensagem` e os itens textuais `dadosInvalidos/item`, quando fornecidos. O código `DADOS_DE_ENTRADA_INVALIDOS` inclui essa lista. O trecho abaixo exemplifica um erro no arquivo final.

```xml
<retBaixarArquivoRetorno xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <retArquivoDarfAdquirente versao="1.00">
    <tiqueteSolicitacao>TÍQUETE-SINTÉTICO-RAD-01</tiqueteSolicitacao>
    <cdRetorno>DADOS_DE_ENTRADA_INVALIDOS</cdRetorno>
    <mensagem>Dados inválidos no exemplo sintético.</mensagem>
    <dadosInvalidos>
      <item>chaveDFE[0]</item>
    </dadosInvalidos>
  </retArquivoDarfAdquirente>
</retBaixarArquivoRetorno>
```

## Erros

Se o UniNFe gravar o `.err`, consulte `Message` e `Categoria` para distinguir falhas no pedido, na comunicação ou na validação do retorno. O campo `HttpStatusCode` aparece quando o status HTTP está disponível. Para um link com expiração conhecida já atingida, preserve o tíquete. A possibilidade de obter outro link depende da Receita. A situação remota `EXPIRADA` informa o desfecho da própria solicitação. Mantenha a URL assinada e os dados fiscais fora de logs, chamados e mensagens.
