# Gerar DARF do adquirente (RAD)

Use a operação RAD para solicitar à Receita Federal a geração de DARF na condição de adquirente, com base em um lote de chaves de DF-e. O ERP recebe um recibo com tíquete e acompanha a solicitação até o arquivo final. Use as pastas de envio e retorno da empresa habilitada para AACBS. [Configuração da empresa](consulta-debitos-creditos.md#configuracao-da-empresa)

## Arquivos da operação

Use um identificador próprio do ERP sem dados fiscais. O UniNFe preserva o identificador nos arquivos de retorno.

| Pasta | Nome | Conteúdo |
|---|---|---|
| Envio | `<identificador>-ped-aacbs-gerar-darf-adquirente.xml` | Pedido de abertura. |
| Retorno | `<identificador>-ret-ped-aacbs-gerar-darf-adquirente.xml` | Recibo da abertura ou erro fiscal reconhecido. |
| Retorno | `<identificador>-ret-ped-aacbs-gerar-darf-adquirente.err` | Falha ao processar o pedido. |

## Pedido XML

Grave o XML UTF-8 com a raiz `gerarDarfAdquirente`, o namespace `http://www.unimake.com.br/dfe/aacbs` e a versão `1.00`.

| Campo | Como preencher |
|---|---|
| `cnpj` | Oito primeiros dígitos do CNPJ da matriz configurada para AACBS, com zeros à esquerda. |
| `urlRetorno` | Opcional. URL HTTPS para aviso de conclusão, quando o ERP tiver um endereço para recebê-lo. O ERP também pode acompanhar pelo tíquete. |
| `chaveDFE/item` | De 1 a 99 chaves de 44 caracteres. Preserve o texto, a ordem e os zeros à esquerda. Cada chave deve aparecer uma única vez. |
| `opcaoPagamento` | `PAGAMENTO_TOTAL` ou `PAGAMENTO_PARCIAL`, aplicável ao lote inteiro. |
| `valorDarfParcial/item` | No parcial, informe um valor para cada chave, na mesma ordem do lote. Use ponto como separador decimal. No total, omita o grupo. |

No parcial, o contrato admite zero explícito e valores com até 16 dígitos inteiros e duas casas decimais significativas. A elegibilidade fiscal é avaliada pela Receita.

O exemplo abaixo usa valores sintéticos e corresponde a `rad-parcial-0001-ped-aacbs-gerar-darf-adquirente.xml`. O ciclo com `PAGAMENTO_TOTAL` começa em `rad-0001-ped-aacbs-gerar-darf-adquirente.xml`.

```xml
<?xml version="1.0" encoding="utf-8"?>
<gerarDarfAdquirente xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <cnpj>00000001</cnpj>
  <chaveDFE>
    <item>00000000000000000000000000000000000000000001</item>
    <item>CHAVE-SINTETICA-RAD-000000000000000000000002</item>
  </chaveDFE>
  <opcaoPagamento>PAGAMENTO_PARCIAL</opcaoPagamento>
  <valorDarfParcial>
    <item>0</item>
    <item>9999999999999999.99</item>
  </valorDarfParcial>
</gerarDarfAdquirente>
```

## Recibo e acompanhamento

Em uma abertura aceita, `retGerarDarfAdquirente` contém `tiqueteSolicitacao` e `tEASegundos`. O valor `-1` indica estimativa indisponível. O recibo confirma a abertura da solicitação.

```xml
<retGerarDarfAdquirente xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <tiqueteSolicitacao>TÍQUETE-SINTÉTICO-RAD-PARCIAL-01</tiqueteSolicitacao>
  <tEASegundos>-1</tEASegundos>
</retGerarDarfAdquirente>
```

1. Guarde o tíquete, a família `DARF_ADQUIRENTE`, a empresa, a base do CNPJ, o ambiente e o contexto de acesso.
2. Acompanhe a solicitação pelo mesmo tíquete. Em `CONCLUIDA`, obtenha a URL assinada. [Consultar situação](consultar-situacao-solicitacao.md) · [Consultar link](consultar-link-download.md)
3. Envie o pedido de download com `tipoConsulta` igual a `DARF_ADQUIRENTE`. Leia o `cdRetorno` e os grupos efetivamente presentes em `retArquivoDarfAdquirente`, dentro de `retBaixarArquivoRetorno`. O resultado representa o lote inteiro. [Baixar arquivo de retorno](baixar-arquivo-retorno.md)

O XML de recusa da abertura informa `codigoErro` e `mensagemErro`. Se vier `dadosInvalidos`, cada `item` identifica `campo`, `valor` e o tipo `texto` ou `numero`. Se um `.err` indicar `ResultadoIndeterminado|true`, preserve a tentativa para conciliação e retome pelo tíquete se ele estiver disponível. [Erros e retomada](consulta-debitos-creditos.md#erros-e-retomada)
