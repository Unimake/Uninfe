# Consultar recolhimentos da CBS

Use esta operação para solicitar à Receita Federal a preparação dos registros de recolhimentos da CBS da empresa. A abertura devolve um tíquete para acompanhar a solicitação. Os registros ficam disponíveis no XML final do download.

## Configuração

Habilite a integração na aba **AACBS** da empresa e confira o CNPJ da matriz, as credenciais e as pastas de envio e retorno. [Configuração da empresa para AACBS](consulta-debitos-creditos.md#configuracao-da-empresa)

## Arquivos da abertura

Use um identificador único por pedido, como `recolhimentos-0001`. O UniNFe preserva esse identificador no retorno.

| Pasta | Nome do arquivo | Conteúdo |
|---|---|---|
| Envio | `<identificador>-ped-aacbs-consultar-recolhimentos.xml` | Pedido de abertura. |
| Retorno | `<identificador>-ret-ped-aacbs-consultar-recolhimentos.xml` | Recibo com o tíquete ou erro de negócio devolvido pela Receita. |
| Retorno | `<identificador>-ret-ped-aacbs-consultar-recolhimentos.err` | Falha no processamento pelo UniNFe. |

## Pedido XML

Grave o pedido em UTF-8 usando a raiz `consultarRecolhimentos`, o namespace `http://www.unimake.com.br/dfe/aacbs` e o atributo `versao="1.00"`.

| Campo | Como preencher |
|---|---|
| `cnpj` | Informe os oito primeiros dígitos do CNPJ da matriz configurada, sem máscara e com os zeros iniciais. |
| `urlRetorno` | Campo opcional para indicar uma URL HTTPS que receba o aviso de conclusão. Omita o campo quando o ERP usar a consulta de situação para acompanhar o tíquete. |

```xml
<?xml version="1.0" encoding="utf-8"?>
<consultarRecolhimentos xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <cnpj>00000001</cnpj>
</consultarRecolhimentos>
```

## Recibo da abertura

Quando a Receita aceita a abertura, o UniNFe devolve `tiqueteSolicitacao` e a estimativa de processamento em segundos, em `tEASegundos`. O valor `-1` indica estimativa indisponível. Acompanhe a situação pelo tíquete inclusive quando a estimativa for `0`.

```xml
<?xml version="1.0" encoding="utf-8"?>
<retConsultarRecolhimentos xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <tiqueteSolicitacao>TÍQUETE-SINTÉTICO-RECOLHIMENTOS-01</tiqueteSolicitacao>
  <tEASegundos>60</tEASegundos>
</retConsultarRecolhimentos>
```

## Acompanhamento e arquivo final

1. Guarde o tíquete com a família `RECOLHIMENTOS`, a base do CNPJ, a empresa e o contexto de acesso usados na abertura.
2. Use o mesmo tíquete para [consultar a situação da solicitação](consultar-situacao-solicitacao.md). O ERP decide quando enviar cada pedido.
3. Depois de `CONCLUIDA`, [consulte o link de download](consultar-link-download.md) com o mesmo tíquete.
4. [Baixe o arquivo](baixar-arquivo-retorno.md#pagamentos-e-recolhimentos) com `tipoConsulta=RECOLHIMENTOS`, a mesma base e o mesmo tíquete. Use a URL completa e copie a expiração quando informada.

```mermaid
flowchart TD
    A["ERP grava XML<br/>em Envio"] --> B["UniNFe processa<br/>o pedido"]
    B -->|Abertura aceita| C["ERP lê o recibo<br/>em Retorno"]
    B -->|Falha| E["ERP lê o XML ou .err<br/>em Retorno"]
    C --> D["ERP pede situação,<br/>link e download"]
```

No XML final, leia `retBaixarArquivoRetorno/retArquivoRecolhimentos`. Os registros ficam em `apuracao/item/pagamentos/item`, agrupados por `dataArrecadacao`. Cada item identifica um DARF do tipo `1` (RAD). Dentro de `composicao/item`, `niFornecedor` identifica o fornecedor. Preserve `numeroDARF` e `ni` como texto para manter os zeros iniciais. O `ni` do retorno pode ter oito ou 14 dígitos. `<apuracao />` indica uma consulta concluída sem registros.

## Falhas

Quando o XML da abertura trouxer `codigoErro` e `mensagemErro`, registre a rejeição antes de decidir sobre um novo pedido. Em caso de `.err`, consulte `Message` e `Categoria`. Se `ResultadoIndeterminado` estiver como `true`, preserve a tentativa para conciliação. Se já tiver o tíquete, use-o para consultar a solicitação. [Erros e retomada](consulta-debitos-creditos.md#erros-e-retomada)

[Ciclo sintético de recolhimentos com os quatro pedidos e retornos](https://github.com/Unimake/Uninfe/tree/main/exemplos%20xml/AACBS#ciclo-de-recolhimentos)
