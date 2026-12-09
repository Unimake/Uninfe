# Gerar DARF do contribuinte (PCONT)

Use PCONT para solicitar à Receita Federal a geração de DARF do contribuinte para um período de apuração. O ERP recebe um recibo com tíquete e acompanha a solicitação até o arquivo final. Use as pastas de envio e retorno da empresa habilitada para AACBS. [Configuração da empresa](consulta-debitos-creditos.md#configuracao-da-empresa)

## Arquivos da operação

Use um identificador próprio do ERP sem dados fiscais. O UniNFe preserva o identificador nos arquivos de retorno.

| Pasta | Nome | Conteúdo |
|---|---|---|
| Envio | `<identificador>-ped-aacbs-gerar-darf-contribuinte.xml` | Pedido de abertura. |
| Retorno | `<identificador>-ret-ped-aacbs-gerar-darf-contribuinte.xml` | Recibo da abertura ou erro fiscal reconhecido. |
| Retorno | `<identificador>-ret-ped-aacbs-gerar-darf-contribuinte.err` | Falha ao processar o pedido. |

## Pedido XML

Grave o XML UTF-8 com a raiz `gerarDarfContribuinte`, o namespace `http://www.unimake.com.br/dfe/aacbs` e a versão `1.00`.

| Campo | Como preencher |
|---|---|
| `cnpj` | Oito primeiros dígitos do CNPJ da matriz configurada para AACBS, com zeros à esquerda. |
| `urlRetorno` | Opcional. URL HTTPS para aviso de conclusão, quando o ERP tiver um endereço para recebê-lo. O ERP também pode acompanhar pelo tíquete. |
| `pa` | Período de apuração no formato `MM/AAAA`, com mês de `01` a `12`. |
| `opcaoPagamento` | `PAGAMENTO_TOTAL` ou `PAGAMENTO_PARCIAL`. |
| `valorDarfParcial` | No parcial, informe um único valor no nível da raiz. Use ponto como separador decimal. No total, omita o campo. |

No parcial, o contrato admite zero explícito e valores com até 16 dígitos inteiros e duas casas decimais significativas. A elegibilidade fiscal é avaliada pela Receita.

O exemplo abaixo usa valores sintéticos e corresponde a `pcont-parcial-0001-ped-aacbs-gerar-darf-contribuinte.xml`. O ciclo com `PAGAMENTO_TOTAL` começa em `pcont-0001-ped-aacbs-gerar-darf-contribuinte.xml`.

```xml
<?xml version="1.0" encoding="utf-8"?>
<gerarDarfContribuinte xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <cnpj>00000001</cnpj>
  <pa>02/2028</pa>
  <opcaoPagamento>PAGAMENTO_PARCIAL</opcaoPagamento>
  <valorDarfParcial>0</valorDarfParcial>
</gerarDarfContribuinte>
```

## Recibo e acompanhamento

Em uma abertura aceita, `retGerarDarfContribuinte` contém `tiqueteSolicitacao` e `tEASegundos`. O valor `-1` indica estimativa indisponível. O recibo confirma a abertura da solicitação.

```xml
<retGerarDarfContribuinte xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <tiqueteSolicitacao>TÍQUETE-SINTÉTICO-PCONT-PARCIAL-01</tiqueteSolicitacao>
  <tEASegundos>120</tEASegundos>
</retGerarDarfContribuinte>
```

1. Guarde o tíquete, a família `DARF_CONTRIBUINTE`, a empresa, a base do CNPJ, o ambiente e o contexto de acesso.
2. Acompanhe a solicitação pelo mesmo tíquete. Em `CONCLUIDA`, obtenha a URL assinada. [Consultar situação](consultar-situacao-solicitacao.md) · [Consultar link](consultar-link-download.md)
3. Envie o pedido de download com `tipoConsulta` igual a `DARF_CONTRIBUINTE`. Leia o `cdRetorno` em `retArquivoDarfContribuinte`, dentro de `retBaixarArquivoRetorno`. Quando `cdRetorno` for `DARF_GERADO`, o grupo contém `darf` e `informacoesPagamento`. [Baixar arquivo de retorno](baixar-arquivo-retorno.md)

O XML de recusa da abertura informa `codigoErro` e `mensagemErro`. Se vier `dadosInvalidos`, cada `item` identifica `campo`, `valor` e o tipo `texto` ou `numero`. Se um `.err` indicar `ResultadoIndeterminado|true`, preserve a tentativa para conciliação e retome pelo tíquete se ele estiver disponível. [Erros e retomada](consulta-debitos-creditos.md#erros-e-retomada)
