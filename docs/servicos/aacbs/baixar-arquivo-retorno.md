# Baixar o arquivo de retorno da AACBS

Use esta operação para obter o XML de débitos, créditos, pagamentos, recolhimentos ou do resultado de DARF. Envie o pedido pela mesma empresa que abriu a solicitação. O UniNFe confere a família, o ambiente, a credencial e a URL de download que registrou para o tíquete. O acesso ao armazenamento usa a autorização contida na própria URL assinada. [Retomada por ambiente e tíquete](consulta-debitos-creditos.md#retomada-por-ambiente-e-tiquete) · [Consultar o link de download](consultar-link-download.md)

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
| `tipoConsulta` | Informe `DEBITOS`, `CREDITOS`, `PAGAMENTOS`, `RECOLHIMENTOS`, `DARF_ADQUIRENTE` ou `DARF_CONTRIBUINTE` conforme a família registrada na abertura. |
| `cnpj` | Informe os oito primeiros dígitos do CNPJ da matriz configurada para AACBS, com os zeros à esquerda. Use a mesma base da abertura. |
| `tiqueteSolicitacao` | Informe o tíquete recebido na abertura e usado para obter o link. |
| `urlAssinada` | Use uma URL HTTPS absoluta devolvida e registrada pelo UniNFe na consulta de link do mesmo tíquete. Preserve o caminho, os parâmetros, os escapes e o comprimento integral, inclusive acima de 255 caracteres. No XML, represente `&` como `&amp;`. Use um endereço sem usuário, senha ou fragmento (`#`). |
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

O envelope `retBaixarArquivoRetorno` contém um grupo da família pedida. O UniNFe exige que o ramo do retorno corresponda à família solicitada, inclusive durante uma recuperação local. Para pagamentos, recolhimentos e os dois tipos de DARF, o tíquete também precisa corresponder exatamente ao do pedido durante a execução e a recuperação local.

| Família | Grupo fiscal | Conteúdo |
|---|---|---|
| `DEBITOS` | `retArquivoDebitos` | Itens em `apuracao/item/debitos/item`. |
| `CREDITOS` | `retArquivoCreditos` | Itens em `apuracao/item/creditos/item`. |
| `PAGAMENTOS` | `retArquivoPagamentos` | Itens em `apuracao/item/pagamentos/item`, agrupados pela data de arrecadação. |
| `RECOLHIMENTOS` | `retArquivoRecolhimentos` | Itens em `apuracao/item/pagamentos/item`, agrupados pela data de arrecadação. |
| `DARF_ADQUIRENTE` | `retArquivoDarfAdquirente` | Resultado da solicitação do adquirente, com `cdRetorno`. |
| `DARF_CONTRIBUINTE` | `retArquivoDarfContribuinte` | Resultado da solicitação do contribuinte, com `cdRetorno`. |

### Débitos e créditos

Os grupos de débitos e créditos informam o tíquete, `ni` com oito ou 14 dígitos, `niConsumidor` com 11 ou 14 dígitos, a geração em `geradoEm` e o grupo `apuracao`. O download confere o tíquete e a base de `ni` com o pedido.

Cada `item` diretamente em `apuracao` representa um período identificado por `pa` no formato `MM/AAAA`. Cada período presente contém pelo menos um item fiscal. O ERP pode ler `origem`, `documento` e `chave` para identificar o registro, `emissao`, `registro` e `atualizacao` para obter as datas e `cbs` para ler os valores da família consultada.

<a id="dominios-de-origem-e-documento"></a>

### Domínios de origem e documento

Interprete `origem` conforme o ramo recebido, `retArquivoDebitos` ou `retArquivoCreditos`. Preserve os valores inteiros de `origem` e `documento` como recebidos no XML, inclusive a origem válida `0`.

| Campo no arquivo final | Códigos aceitos pelo contrato atualizado |
|---|---|
| `origem` em débitos | `0, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 50, 51, 52, 53, 54, 55, 56` |
| `origem` em créditos | `0, 20, 23, 32, 52` |
| `documento` em débitos e créditos | `55, 57, 62, 63, 65, 66, 67, 83, 91, 92, 93, 97, 98` |

Para aceitar todos os códigos da tabela, use uma versão do UniNFe que incorpore o pacote `Unimake.DFe` com os domínios atualizados. O contrato atualizado recusa os documentos `64` e `94` nas duas famílias e as origens antigas de crédito que ficaram fora da tabela, como `31`. Use o XML `1.00` e os pedidos de abertura, situação, link e download descritos no guia. [Fluxo pelo ERP](consulta-debitos-creditos.md)

Na retomada, o UniNFe consulta apenas os registros e arquivos locais da tentativa e valida o XML pelo contrato do pacote instalado. Um arquivo histórico com código removido pode ser recusado nessa etapa. Preserve os resultados históricos tal como foram recebidos.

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

### Pagamentos e recolhimentos

O cabeçalho de cada ramo contém `tiqueteSolicitacao`, `ni`, `niConsumidor` e a data e hora de geração em `geradoEm`. O `ni` do retorno pode ter oito ou 14 dígitos, com os oito primeiros iguais à base do CNPJ do pedido. Preserve o valor completo e os zeros iniciais. No envio, `cnpj` continua sendo a base de oito dígitos. `niConsumidor` contém 11 ou 14 dígitos.

Em ambas as famílias, `apuracao/item` agrupa os registros por `dataArrecadacao` em formato `AAAA-MM-DD`. Em cada dia, leia `pagamentos/item` para obter `numeroDARF`, `tipo` e `composicao`. Preserve `numeroDARF` como texto de 17 dígitos. Em `composicao/item`, leia o sequencial, o período em `pa`, o vencimento e os valores decimais em `principal`, `multa`, `juros` e `total`. Use os valores como recebidos.

| Família e tipo | Identificação e vencimento |
|---|---|
| Pagamentos, `1` (RAD) | O registro identifica `niAdquirente`. Na composição, `niContribuinte` e `chaveDFE` podem vir preenchidos. O vencimento pode ser uma data civil ou um instante com fuso. |
| Pagamentos, `2` (PCONT) | O registro identifica `niContribuinte`. O vencimento da composição é uma data civil. |
| Recolhimentos, `1` (RAD) | A composição identifica `niFornecedor` e pode incluir `chaveDFE`. O vencimento é uma data civil. |

`<apuracao />` indica que a consulta terminou sem registros. [XML final de pagamentos preenchido](https://github.com/Unimake/Uninfe/blob/main/exemplos%20xml/AACBS/Retornos/pagamentos-0004-ret-ped-aacbs-baixar-arquivo.xml) · [XML final de recolhimentos preenchido](https://github.com/Unimake/Uninfe/blob/main/exemplos%20xml/AACBS/Retornos/recolhimentos-0004-ret-ped-aacbs-baixar-arquivo.xml)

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

Se o UniNFe gravar o `.err`, consulte `Message` e `Categoria` para distinguir falhas no pedido, no contexto do tíquete, na comunicação ou na validação do retorno. Para `Categoria|Contexto`, confira a configuração original da empresa, a família e o vínculo da URL com o tíquete. O campo `HttpStatusCode` aparece quando o status HTTP está disponível. Se a URL vencer, solicite outro link com o tíquete e o ambiente originais. A situação remota `EXPIRADA` informa o desfecho da própria solicitação. Mantenha a URL assinada e os dados fiscais fora de logs, chamados e mensagens.

Nos downloads de débitos e créditos, HTTP `404` ou `410` gera um `.err` com aviso de possível lacuna no período. Se a solicitação ainda estiver disponível, obtenha outro link para o mesmo tíquete. Se a solicitação tiver expirado antes de o ERP receber o arquivo, registre a possível lacuna para conciliação. Registre apuração vazia somente quando receber um XML de download válido com o grupo `apuracao` vazio.
