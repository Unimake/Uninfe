# Referência dos blocos TXT de NF-e e NFC-e

Esta referência liga os segmentos do TXT aceitos pelo conversor atual aos grupos e campos do XML da NF-e/NFC-e. Use-a para encontrar um campo, conferir a posição entre pipes e entender sua finalidade fiscal. Para saber como entregar o arquivo ao UniNFe e acompanhar o retorno, consulte [Conversão de TXT para XML](../conversao-txt-para-xml.md).

Os layouts vêm do catálogo da DLL Unimake.DFe. As descrições dos campos se baseiam no XSD incorporado à DLL e no [leiaute do Manual de Orientação ao Contribuinte](https://moc.sped.fazenda.pr.gov.br/NFe_NFCe/Leiaute.html). A validade de uma combinação depende também das [regras de validação oficiais](https://moc.sped.fazenda.pr.gov.br/NFe_NFCe/RegrasDeValida%C3%A7%C3%A3o.html) e das notas técnicas aplicáveis. Consulte a versão vigente antes de usar campos recém-publicados.

## Escolha a parte do XML

- [Identificação, referências, emitente, destinatário, retirada e entrega — A a G](01-identificacao-e-partes.md)
- [Itens, produtos e detalhes específicos — H a L](02-itens-e-produtos.md)
- [Tributos do item, inclusive IBS/CBS — M a V](03-tributos-do-item.md)
- [Totais, transporte, pagamento e informações adicionais — W a Z](04-totais-e-fechamento.md)

Cada página mostra o layout literal do segmento, a posição de cada campo, sua tag ou campo XML e uma descrição. As chaves com sufixos, como `B_23` e `B_28`, são variantes do **mesmo segmento físico** `B`, com diferentes quantidades de campos. Não escreva o sufixo no TXT: escolha a sequência correspondente ao seu leiaute e confira a quantidade de separadores.

## Acesso rápido a campos comuns

| Segmento TXT | Grupo/tag XML | Uso |
|---|---|---|
| `B25d\|cIndOp\|` | `infNFe/ide/cIndOp` | Código indicador da operação da NF-e modelo 55. |
| `GA02\|CNPJ\|` ou `GA03\|CPF\|` | `infNFe/autXML/CNPJ` ou `infNFe/autXML/CPF` | Autoriza outro interessado a obter o XML. |
| `I11A\|vUnComLiq\|vProdLiq\|` | `infNFe/det/prod` | Valores líquidos unitário e total do produto. |
| `I17B\|tpIdentProd\|cIdentProd\|indAutomotor\|` | `infNFe/det/prod/identProd` | Identificação do produto, com até 500 códigos por item em linhas `I17B` repetidas. |
| `UB132\|pIBSSN\|vIBSSN\|pCBSSN\|vCBSSN\|` | `infNFe/det/imposto/IBSCBS/gTribSN` | IBS/CBS do item para Simples Nacional. Os pares pertencem a `gIBSSN` e `gCBSSN`. |
| `W34\|vBCIBSCBS\|` | `infNFe/total/IBSCBSTot/vBCIBSCBS` | Base total de IBS/CBS. No leiaute atual, campo vazio omite a tag e `0.00` grava a base zerada. |
| `W59F\|vIBSSN\|vCBSSN\|` | `infNFe/total/IBSCBSTot/gTribSN` | Totais de IBS/CBS do Simples Nacional. |
| `YV01\|nPag\|idTransacao\|tpMeioPgto\|CNPJReceb\|CNPJBasePSP\|` | `infNFe/gPgtoVinc/gPgto` | Vinculação da nota à transação de pagamento. |

## Como ler as tabelas

Na linha `I11A|vUnComLiq|vProdLiq|`, `I11A` é o identificador; a primeira posição é `vUnComLiq` e a segunda é `vProdLiq`. O `|` final fecha o segundo campo. O grupo XML indicado nas páginas ajuda a localizar a tag, mas alguns segmentos representam subgrupos, alternativas fiscais ou campos auxiliares: nem todo nome do TXT é uma tag XML literal.

Campos vazios (`||`) e zeros informados (`|0.00|`) não são equivalentes. O conversor pode omitir um campo ausente e preservar um zero explícito conforme a regra do grupo. Não preencha zeros para tentar corrigir obrigatoriedade, nem ajuste bases ou totais sem verificar a apuração fiscal do ERP.

O segmento `H` abre um item. Informe seus dados de produto, tributos e referências antes de abrir o próximo item. ICMS (`N...`), PIS (`Q...`), COFINS (`S...`) e IBS/CBS (`UB...`) têm alternativas e subgrupos próprios. Em totais, os segmentos `W...` se aplicam à nota inteira. Consulte as regras de `W34` no [guia de totais](04-totais-e-fechamento.md) para distinguir base omitida, zero explícito e monofasia legada.

Para as mudanças recentes, consulte também a [referência da Reforma Tributária de NF-e/NFC-e](../../../referencias/reforma-tributaria-nfe-nfce.md), que explica combinações de grupos que não cabem em uma tabela de posições.
