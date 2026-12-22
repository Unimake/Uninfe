# Itens, produtos e detalhes específicos — referência do TXT de NF-e/NFC-e

Abertura do item, produto, importação, exportação, rastreabilidade, veículos, medicamentos, armas e combustíveis.

A ordem dos campos é a ordem dos pipes. Um pipe final encerra o último campo. Uma posição vazia entre dois pipes indica um campo não informado; `0` ou `0.00` é valor informado e pode produzir tag zero. A presença de um campo no catálogo não dispensa as regras de obrigatoriedade, exclusividade, precisão e validação do XML.

As descrições dos campos acompanham o XSD incorporado à DLL; quando a coluna Tag/campo XML inclui um subgrupo, leia o caminho a partir do grupo da seção. Alguns campos do TXT são auxiliares ou variantes históricas e não correspondem literalmente a uma tag: confirme o XML resultante ao integrar.

Consulte também o [guia de uso](../conversao-txt-para-xml.md), o [índice dos blocos](./README.md) e o [leiaute oficial da NF-e/NFC-e](https://moc.sped.fazenda.pr.gov.br/NFe_NFCe/Leiaute.html).

## H — NFe/infNFe/det

```text
H|nItem|infAdProd|
```

Segmento no arquivo: `H`. Grupo XML relacionado: `NFe/infNFe/det`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `nItem` | `nItem` | Número do item do documento referenciado. |
| 2 | `infAdProd` | `infAdProd` | Informações adicionais do produto (norma referenciada, informações complementares, etc) |

## I_28 — NFe/infNFe/det/prod

```text
I|cProd|cEAN|XProd|NCM|NVE|CEST|indEscala|CNPJFab|cBenef|EXTIPI|CFOP|UCom|QCom|VUnCom|VProd|CEANTrib|UTrib|QTrib|VUnTrib|VFrete|VSeg|VDesc|vOutro|indTot|xPed|nItemPed|nFCI|
```

Segmento no arquivo: `I`. Grupo XML relacionado: `NFe/infNFe/det/prod`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cProd` | `cProd` | Código do produto ou serviço. |
| 2 | `cEAN` | `cEAN` | GTIN (Global Trade Item Number) do produto, antigo código EAN ou código de barras |
| 3 | `XProd` | `xProd` | Descrição do produto ou serviço |
| 4 | `NCM` | `NCM` | Código NCM (8 posições), será permitida a informação do gênero (posição do capítulo do NCM) quando a operação não for de comércio exterior (importação/exportação) ou o produto não seja tributado pelo IPI. |
| 5 | `NVE` | `NVE` | Nomenclatura de Valor aduaneio e Estatístico |
| 6 | `CEST` | `CEST` | Codigo especificador da Substuicao Tributaria - CEST, que identifica a mercadoria sujeita aos regimes de substituicao tributária e de antecipação do recolhimento do imposto |
| 7 | `indEscala` | `indEscala` | Indicador de produção em escala relevante do fabricante. |
| 8 | `CNPJFab` | `CNPJFab` | CNPJ do Fabricante da Mercadoria, obrigatório para produto em escala NÃO relevante. |
| 9 | `cBenef` | `cBenef` | Código de benefício fiscal da operação, quando aplicável. |
| 10 | `EXTIPI` | `EXTIPI` | Código EX TIPI (3 posições) |
| 11 | `CFOP` | `CFOP` | Cfop |
| 12 | `UCom` | `uCom` | Unidade comercial |
| 13 | `QCom` | `qCom` | Quantidade Comercial do produto, alterado para aceitar de 0 a 4 casas decimais e 11 inteiros. |
| 14 | `VUnCom` | `vUnCom` | Valor unitário de comercialização - alterado para aceitar 0 a 10 casas decimais e 11 inteiros |
| 15 | `VProd` | `vProd` | Valor bruto do produto ou serviço. |
| 16 | `CEANTrib` | `cEANTrib` | GTIN (Global Trade Item Number) da unidade tributável, antigo código EAN ou código de barras |
| 17 | `UTrib` | `uTrib` | Unidade Tributável |
| 18 | `QTrib` | `qTrib` | Quantidade Tributável - alterado para aceitar de 0 a 4 casas decimais e 11 inteiros |
| 19 | `VUnTrib` | `vUnTrib` | Valor unitário de tributação - alterado para aceitar 0 a 10 casas decimais e 11 inteiros |
| 20 | `VFrete` | `vFrete` | Valor Total do Frete |
| 21 | `VSeg` | `vSeg` | Valor Total do Seguro |
| 22 | `VDesc` | `vDesc` | Valor do Desconto |
| 23 | `vOutro` | `vOutro` | Outras despesas acessórias |
| 24 | `indTot` | `indTot` | Este campo deverá ser preenchido com: 0 – o valor do item (vProd) não compõe o valor total da NF-e (vProd) 1 – o valor do item (vProd) compõe o valor total da NF-e (vProd) |
| 25 | `xPed` | `xPed` | pedido de compra - Informação de interesse do emissor para controle do B2B. |
| 26 | `nItemPed` | `nItemPed` | Número do Item do Pedido de Compra - Identificação do número do item do pedido de Compra |
| 27 | `nFCI` | `nFCI` | Número de controle da FCI - Ficha de Conteúdo de Importação. |

## I_30 — NFe/infNFe/det/prod

```text
I|cProd|cEAN|cBarra|XProd|NCM|NVE|CEST|indEscala|CNPJFab|cBenef|EXTIPI|CFOP|UCom|QCom|VUnCom|VProd|CEANTrib|cBarraTrib|UTrib|QTrib|VUnTrib|VFrete|VSeg|VDesc|vOutro|indTot|xPed|nItemPed|nFCI|
```

Segmento no arquivo: `I`. Grupo XML relacionado: `NFe/infNFe/det/prod`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cProd` | `cProd` | Código do produto ou serviço. |
| 2 | `cEAN` | `cEAN` | GTIN (Global Trade Item Number) do produto, antigo código EAN ou código de barras |
| 3 | `cBarra` | `cBarra` | Codigo de barras diferente do padrão GTIN |
| 4 | `XProd` | `xProd` | Descrição do produto ou serviço |
| 5 | `NCM` | `NCM` | Código NCM (8 posições), será permitida a informação do gênero (posição do capítulo do NCM) quando a operação não for de comércio exterior (importação/exportação) ou o produto não seja tributado pelo IPI. |
| 6 | `NVE` | `NVE` | Nomenclatura de Valor aduaneio e Estatístico |
| 7 | `CEST` | `CEST` | Codigo especificador da Substuicao Tributaria - CEST, que identifica a mercadoria sujeita aos regimes de substituicao tributária e de antecipação do recolhimento do imposto |
| 8 | `indEscala` | `indEscala` | Indicador de produção em escala relevante do fabricante. |
| 9 | `CNPJFab` | `CNPJFab` | CNPJ do Fabricante da Mercadoria, obrigatório para produto em escala NÃO relevante. |
| 10 | `cBenef` | `cBenef` | Código de benefício fiscal da operação, quando aplicável. |
| 11 | `EXTIPI` | `EXTIPI` | Código EX TIPI (3 posições) |
| 12 | `CFOP` | `CFOP` | Cfop |
| 13 | `UCom` | `uCom` | Unidade comercial |
| 14 | `QCom` | `qCom` | Quantidade Comercial do produto, alterado para aceitar de 0 a 4 casas decimais e 11 inteiros. |
| 15 | `VUnCom` | `vUnCom` | Valor unitário de comercialização - alterado para aceitar 0 a 10 casas decimais e 11 inteiros |
| 16 | `VProd` | `vProd` | Valor bruto do produto ou serviço. |
| 17 | `CEANTrib` | `cEANTrib` | GTIN (Global Trade Item Number) da unidade tributável, antigo código EAN ou código de barras |
| 18 | `cBarraTrib` | `cBarraTrib` | Código de barras da unidade tributável diferente do padrão GTIN |
| 19 | `UTrib` | `uTrib` | Unidade Tributável |
| 20 | `QTrib` | `qTrib` | Quantidade Tributável - alterado para aceitar de 0 a 4 casas decimais e 11 inteiros |
| 21 | `VUnTrib` | `vUnTrib` | Valor unitário de tributação - alterado para aceitar 0 a 10 casas decimais e 11 inteiros |
| 22 | `VFrete` | `vFrete` | Valor Total do Frete |
| 23 | `VSeg` | `vSeg` | Valor Total do Seguro |
| 24 | `VDesc` | `vDesc` | Valor do Desconto |
| 25 | `vOutro` | `vOutro` | Outras despesas acessórias |
| 26 | `indTot` | `indTot` | Este campo deverá ser preenchido com: 0 – o valor do item (vProd) não compõe o valor total da NF-e (vProd) 1 – o valor do item (vProd) compõe o valor total da NF-e (vProd) |
| 27 | `xPed` | `xPed` | pedido de compra - Informação de interesse do emissor para controle do B2B. |
| 28 | `nItemPed` | `nItemPed` | Número do Item do Pedido de Compra - Identificação do número do item do pedido de Compra |
| 29 | `nFCI` | `nFCI` | Número de controle da FCI - Ficha de Conteúdo de Importação. |

## I11A — NFe/infNFe/det/prod

```text
I11A|vUnComLiq|vProdLiq|
```

Segmento no arquivo: `I11A`. Grupo XML relacionado: `NFe/infNFe/det/prod`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vUnComLiq` | `vUnComLiq` | Valor Líquido Unitário do Produto ou Serviço (sem tributos) |
| 2 | `vProdLiq` | `vProdLiq` | Valor Líquido do Produto ou Serviço (sem tributos) |

## I11B — NFe/infNFe/det/prod

```text
I11B|nDPI|
```

Segmento no arquivo: `I11B`. Grupo XML relacionado: `NFe/infNFe/det/prod`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `nDPI` | `nDPI` | Número do DPI - Demonstrativo de Produto Internado |

## I05G — NFe/infNFe/det/prod

```text
I05g|cCredPresumido|pCredPresumido|vCredPresumido|
```

Segmento no arquivo: `I05g`. Grupo XML relacionado: `NFe/infNFe/det/prod`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cCredPresumido` | `cCredPresumido` | Código de Benefício Fiscal de Crédito Presumido na UF aplicado ao item |
| 2 | `pCredPresumido` | `pCredPresumido` | Percentual do Crédito Presumido |
| 3 | `vCredPresumido` | `vCredPresumido` | Valor do Crédito Presumido |

## I05A — NFe/infNFe/det/prod

```text
I05a|NVE|
```

Segmento no arquivo: `I05a`. Grupo XML relacionado: `NFe/infNFe/det/prod`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `NVE` | `NVE` | Nomenclatura de Valor aduaneio e Estatístico |

## I05K — NFe/infNFe/det/prod

```text
I05k|tpCredPresIBSZFM|
```

Segmento no arquivo: `I05k`. Grupo XML relacionado: `NFe/infNFe/det/prod`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `tpCredPresIBSZFM` | `tpCredPresIBSZFM` | Classificação para subapuração do IBS na ZFM |

## I05W — NFe/infNFe/det/prod

```text
I05w|CEST|
```

Segmento no arquivo: `I05w`. Grupo XML relacionado: `NFe/infNFe/det/prod`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CEST` | `CEST` | Codigo especificador da Substuicao Tributaria - CEST, que identifica a mercadoria sujeita aos regimes de substituicao tributária e de antecipação do recolhimento do imposto |

## I05W_4 — NFe/infNFe/det/prod

```text
I05w|CEST|indEscala|CNPJFab|
```

Segmento no arquivo: `I05w`. Grupo XML relacionado: `NFe/infNFe/det/prod`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CEST` | `CEST` | Codigo especificador da Substuicao Tributaria - CEST, que identifica a mercadoria sujeita aos regimes de substituicao tributária e de antecipação do recolhimento do imposto |
| 2 | `indEscala` | `indEscala` | Indicador de produção em escala relevante do fabricante. |
| 3 | `CNPJFab` | `CNPJFab` | CNPJ do Fabricante da Mercadoria, obrigatório para produto em escala NÃO relevante. |

## I05C — NFe/infNFe/det/prod

```text
I05c|CEST|
```

Segmento no arquivo: `I05c`. Grupo XML relacionado: `NFe/infNFe/det/prod`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CEST` | `CEST` | Codigo especificador da Substuicao Tributaria - CEST, que identifica a mercadoria sujeita aos regimes de substituicao tributária e de antecipação do recolhimento do imposto |

## I05C_4 — NFe/infNFe/det/prod

```text
I05c|CEST|indEscala|CNPJFab|
```

Segmento no arquivo: `I05c`. Grupo XML relacionado: `NFe/infNFe/det/prod`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CEST` | `CEST` | Codigo especificador da Substuicao Tributaria - CEST, que identifica a mercadoria sujeita aos regimes de substituicao tributária e de antecipação do recolhimento do imposto |
| 2 | `indEscala` | `indEscala` | Indicador de produção em escala relevante do fabricante. |
| 3 | `CNPJFab` | `CNPJFab` | CNPJ do Fabricante da Mercadoria, obrigatório para produto em escala NÃO relevante. |

## I17 — NFe/infNFe/det/prod

```text
I17|indBemMovelUsado|
```

Segmento no arquivo: `I17`. Grupo XML relacionado: `NFe/infNFe/det/prod`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `indBemMovelUsado` | `indBemMovelUsado` | Indicador de fornecimento de bem móvel usado: 1 - Aquisição ou revenda de Bem Móvel Usado: somente para aquisição ou fornecimento de bem móvel usado adquirido de pessoa física que não seja contribuinte ou que seja inscrita como MEI, nos… |

## I17A — NFe/infNFe/det/prod

```text
I17A|cAtivSN|
```

Segmento no arquivo: `I17A`. Grupo XML relacionado: `NFe/infNFe/det/prod`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cAtivSN` | `cAtivSN` | Código de atividade do Simples Nacional: 01 - Revenda de mercadorias, venda de mercadorias industrializadas pelo contribuinte - Anexo I. |

## I17B — NFe/infNFe/det/prod/identProd

```text
I17B|tpIdentProd|cIdentProd|indAutomotor|
```

Segmento no arquivo: `I17B`. Grupo XML relacionado: `NFe/infNFe/det/prod/identProd`.

Informe ao menos um campo por linha. Para enviar vários códigos, repita `I17B` com um `cIdentProd` por linha, até 500 por item. A ordem das linhas é a ordem dos códigos em `identProd`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `tpIdentProd` | `tpIdentProd` | Tipo de identificação. Aceita `01` a `05`, `90`, `91` ou `99`. Quando repetido no mesmo item, deve manter o mesmo valor. |
| 2 | `cIdentProd` | `cIdentProd` | Código de identificação do produto, com 2 a 50 caracteres quando informado. Cada linha acrescenta um código. |
| 3 | `indAutomotor` | `indAutomotor` | Indicador de veículo automotor (`0` ou `1`). Quando repetido no mesmo item, deve manter o mesmo valor. |

## I18_400_12 — NFe/infNFe/det/prod/DI

```text
I18|nDI|dDI|xLocDesemb|UFDesemb|dDesemb|tpViaTransp|vAFRMM|tpIntermedio|CNPJ|UFTerceiro|cExportador|
```

Segmento no arquivo: `I18`. Grupo XML relacionado: `NFe/infNFe/det/prod/DI`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `nDI` | `nDI` | Número do Documento de Importação (DI, DSI, DIRE, DUImp) (NT2011/004) |
| 2 | `dDI` | `dDI` | Data de registro da DI/DSI/DA (AAAA-MM-DD) |
| 3 | `xLocDesemb` | `xLocDesemb` | Local do desembaraço aduaneiro |
| 4 | `UFDesemb` | `UFDesemb` | UF onde ocorreu o desembaraço aduaneiro |
| 5 | `dDesemb` | `dDesemb` | Data do desembaraço aduaneiro (AAAA-MM-DD) |
| 6 | `tpViaTransp` | `tpViaTransp` | Via de transporte internacional informada na DI ou na Declaração Única de Importação (DUImp): 1-Maritima;2-Fluvial;3-Lacustre;4-Aerea;5-Postal;6-Ferroviaria;7-Rodoviaria;8-Conduto;9-Meios Proprios;10-Entrada/Saida Ficta; 11-Courier;12-Em… |
| 7 | `vAFRMM` | `vAFRMM` | Valor Adicional ao frete para renovação de marinha mercante |
| 8 | `tpIntermedio` | `tpIntermedio` | Forma de Importação quanto a intermediação 1-por conta propria;2-por conta e ordem;3-encomenda |
| 9 | `CNPJ` | `CNPJ` | CNPJ do adquirente ou encomendante da importação. |
| 10 | `UFTerceiro` | `UFTerceiro` | Sigla da UF do adquirente ou do encomendante |
| 11 | `cExportador` | `cExportador` | Código do exportador (usado nos sistemas internos de informação do emitente da NF-e) |

## I18_400_13 — NFe/infNFe/det/prod/DI

```text
I18|nDI|dDI|xLocDesemb|UFDesemb|dDesemb|tpViaTransp|vAFRMM|tpIntermedio|CNPJ|CPF|UFTerceiro|cExportador|
```

Segmento no arquivo: `I18`. Grupo XML relacionado: `NFe/infNFe/det/prod/DI`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `nDI` | `nDI` | Número do Documento de Importação (DI, DSI, DIRE, DUImp) (NT2011/004) |
| 2 | `dDI` | `dDI` | Data de registro da DI/DSI/DA (AAAA-MM-DD) |
| 3 | `xLocDesemb` | `xLocDesemb` | Local do desembaraço aduaneiro |
| 4 | `UFDesemb` | `UFDesemb` | UF onde ocorreu o desembaraço aduaneiro |
| 5 | `dDesemb` | `dDesemb` | Data do desembaraço aduaneiro (AAAA-MM-DD) |
| 6 | `tpViaTransp` | `tpViaTransp` | Via de transporte internacional informada na DI ou na Declaração Única de Importação (DUImp): 1-Maritima;2-Fluvial;3-Lacustre;4-Aerea;5-Postal;6-Ferroviaria;7-Rodoviaria;8-Conduto;9-Meios Proprios;10-Entrada/Saida Ficta; 11-Courier;12-Em… |
| 7 | `vAFRMM` | `vAFRMM` | Valor Adicional ao frete para renovação de marinha mercante |
| 8 | `tpIntermedio` | `tpIntermedio` | Forma de Importação quanto a intermediação 1-por conta propria;2-por conta e ordem;3-encomenda |
| 9 | `CNPJ` | `CNPJ` | CNPJ do adquirente ou encomendante da importação. |
| 10 | `CPF` | `CPF` | CPF do adquirente ou encomendante da importação. |
| 11 | `UFTerceiro` | `UFTerceiro` | Sigla da UF do adquirente ou do encomendante |
| 12 | `cExportador` | `cExportador` | Código do exportador (usado nos sistemas internos de informação do emitente da NF-e) |

## I25_400 — NFe/infNFe/det/prod/DI/adi

```text
I25|NAdicao|NSeqAdic|CFabricante|VDescDI|nDraw|
```

Segmento no arquivo: `I25`. Grupo XML relacionado: `NFe/infNFe/det/prod/DI/adi`.

Informe `I25` após o `I18` da declaração correspondente. Em uma DUImp, mantenha a primeira posição vazia, como em `I25||12345|FAB-TESTE|||`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `NAdicao` | `nAdicao` | Número da adição, de 1 a 999 quando preenchido. Para DUImp, deixe vazio para omitir a tag. |
| 2 | `NSeqAdic` | `nSeqAdic` | Número sequencial do item, de 1 a 99999. |
| 3 | `CFabricante` | `cFabricante` | Código do fabricante estrangeiro (usado nos sistemas internos de informação do emitente da NF-e) |
| 4 | `VDescDI` | `vDescDI` | Valor do desconto do item |
| 5 | `nDraw` | `nDraw` | Número do ato concessório de drawback. O campo aceita até 20 caracteres. |

## I50 — NFe/infNFe/det/prod/detExport

```text
I50|nDraw|
```

Segmento no arquivo: `I50`. Grupo XML relacionado: `NFe/infNFe/det/prod/detExport`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `nDraw` | `nDraw` | Número do ato concessório de Drawback |

## I52 — NFe/infNFe/det/prod/detExport/exportInd

```text
I52|nRE|chNFe|qExport|
```

Segmento no arquivo: `I52`. Grupo XML relacionado: `NFe/infNFe/det/prod/detExport/exportInd`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `nRE` | `nRE` | Registro de exportação |
| 2 | `chNFe` | `chNFe` | Chave de acesso da NF-e recebida para exportação |
| 3 | `qExport` | `qExport` | Quantidade do item efetivamente exportado |

## I80 — NFe/infNFe/det/prod/rastro

```text
I80|nLote|qLote|dFab|dVal|cAgreg|
```

Segmento no arquivo: `I80`. Grupo XML relacionado: `NFe/infNFe/det/prod/rastro`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `nLote` | `nLote` | Número do lote do produto. |
| 2 | `qLote` | `qLote` | Quantidade de produto no lote. |
| 3 | `dFab` | `dFab` | Data de fabricação/produção. |
| 4 | `dVal` | `dVal` | Data de validade. |
| 5 | `cAgreg` | `cAgreg` | Código de agregação para rastreabilidade do produto. |

## IRT — NFe/infNFe/infRespTec

```text
IRT|CNPJ|xContato|email|fone|idCSRT|hashCSRT|
```

Segmento no arquivo: `IRT`. Grupo XML relacionado: `NFe/infNFe/infRespTec`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CNPJ` | `CNPJ` | CNPJ do responsável técnico. |
| 2 | `xContato` | `xContato` | Informar o nome da pessoa a ser contatada na empresa desenvolvedora do sistema utilizado na emissão do documento fiscal eletrônico. |
| 3 | `email` | `email` | Informar o e-mail do destinatário. |
| 4 | `fone` | `fone` | Telefone |
| 5 | `idCSRT` | `idCSRT` | Identificador do CSRT utilizado para montar o hash do CSRT |
| 6 | `hashCSRT` | `hashCSRT` | O hashCSRT é o resultado da função hash (SHA-1 – Base64) do CSRT fornecido pelo fisco mais a Chave de Acesso da NFe. |

## J — NFe/infNFe/det/prod/veicProd

```text
J|tpOp|Chassi|CCor|XCor|Pot|cilin|pesoL|pesoB|NSerie|TpComb|NMotor|CMT|Dist|anoMod|anoFab|tpPint|tpVeic|espVeic|VIN|condVeic|cMod|cCorDENATRAN|lota|tpRest|
```

Segmento no arquivo: `J`. Grupo XML relacionado: `NFe/infNFe/det/prod/veicProd`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `tpOp` | `tpOp` | Tipo da Operação (1 - Venda concessionária; 2 - Faturamento direto; 3 - Venda direta; 0 - Outros) |
| 2 | `Chassi` | `chassi` | Chassi do veículo - VIN (código-identificação-veículo) |
| 3 | `CCor` | `cCor` | Cor do veículo (código de cada montadora) |
| 4 | `XCor` | `xCor` | Descrição da cor |
| 5 | `Pot` | `pot` | Potência máxima do motor do veículo em cavalo vapor (CV). |
| 6 | `cilin` | `cilin` | Capacidade voluntária do motor expressa em centímetros cúbicos (CC). |
| 7 | `pesoL` | `pesoL` | Peso líquido |
| 8 | `pesoB` | `pesoB` | Peso bruto |
| 9 | `NSerie` | `nSerie` | Serial (série) |
| 10 | `TpComb` | `tpComb` | Tipo de combustível-Tabela RENAVAM: 01-Álcool; 02-Gasolina; 03-Diesel; 16-Álcool/Gas.; 17-Gas./Álcool/GNV; 18-Gasolina/Elétrico |
| 11 | `NMotor` | `nMotor` | Número do motor |
| 12 | `CMT` | `CMT` | CMT-Capacidade Máxima de Tração - em Toneladas 4 casas decimais |
| 13 | `Dist` | `dist` | Distância entre eixos |
| 14 | `anoMod` | `anoMod` | Ano Modelo de Fabricação |
| 15 | `anoFab` | `anoFab` | Ano de Fabricação |
| 16 | `tpPint` | `tpPint` | Tipo de pintura |
| 17 | `tpVeic` | `tpVeic` | Tipo de veículo (utilizar tabela RENAVAM) |
| 18 | `espVeic` | `espVeic` | Espécie de veículo (utilizar tabela RENAVAM) |
| 19 | `VIN` | `VIN` | Informa-se o veículo tem VIN (chassi) remarcado. |
| 20 | `condVeic` | `condVeic` | Condição do veículo (1 - acabado; 2 - inacabado; 3 - semi-acabado) |
| 21 | `cMod` | `cMod` | Código Marca Modelo (utilizar tabela RENAVAM) |
| 22 | `cCorDENATRAN` | `cCorDENATRAN` | Código da Cor Segundo as regras de pré-cadastro do DENATRAN: 01-AMARELO;02-AZUL;03-BEGE;04-BRANCA;05-CINZA;06-DOURADA;07-GRENA 08-LARANJA;09-MARROM;10-PRATA;11-PRETA;12-ROSA;13-ROXA;14-VERDE;15-VERMELHA;16-FANTASIA |
| 23 | `lota` | `lota` | Quantidade máxima de permitida de passageiros sentados, inclusive motorista. |
| 24 | `tpRest` | `tpRest` | Restrição 0 - Não há; 1 - Alienação Fiduciária; 2 - Arrendamento Mercantil; 3 - Reserva de Domínio; 4 - Penhor de Veículos; 9 - outras. |

## JA — NFe/infNFe/det/prod/veicProd

```text
JA|tpOp|Chassi|CCor|XCor|Pot|cilin|pesoL|pesoB|NSerie|TpComb|NMotor|CMT|Dist|anoMod|anoFab|tpPint|tpVeic|espVeic|VIN|condVeic|cMod|cCorDENATRAN|lota|tpRest|
```

Segmento no arquivo: `JA`. Grupo XML relacionado: `NFe/infNFe/det/prod/veicProd`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `tpOp` | `tpOp` | Tipo da Operação (1 - Venda concessionária; 2 - Faturamento direto; 3 - Venda direta; 0 - Outros) |
| 2 | `Chassi` | `chassi` | Chassi do veículo - VIN (código-identificação-veículo) |
| 3 | `CCor` | `cCor` | Cor do veículo (código de cada montadora) |
| 4 | `XCor` | `xCor` | Descrição da cor |
| 5 | `Pot` | `pot` | Potência máxima do motor do veículo em cavalo vapor (CV). |
| 6 | `cilin` | `cilin` | Capacidade voluntária do motor expressa em centímetros cúbicos (CC). |
| 7 | `pesoL` | `pesoL` | Peso líquido |
| 8 | `pesoB` | `pesoB` | Peso bruto |
| 9 | `NSerie` | `nSerie` | Serial (série) |
| 10 | `TpComb` | `tpComb` | Tipo de combustível-Tabela RENAVAM: 01-Álcool; 02-Gasolina; 03-Diesel; 16-Álcool/Gas.; 17-Gas./Álcool/GNV; 18-Gasolina/Elétrico |
| 11 | `NMotor` | `nMotor` | Número do motor |
| 12 | `CMT` | `CMT` | CMT-Capacidade Máxima de Tração - em Toneladas 4 casas decimais |
| 13 | `Dist` | `dist` | Distância entre eixos |
| 14 | `anoMod` | `anoMod` | Ano Modelo de Fabricação |
| 15 | `anoFab` | `anoFab` | Ano de Fabricação |
| 16 | `tpPint` | `tpPint` | Tipo de pintura |
| 17 | `tpVeic` | `tpVeic` | Tipo de veículo (utilizar tabela RENAVAM) |
| 18 | `espVeic` | `espVeic` | Espécie de veículo (utilizar tabela RENAVAM) |
| 19 | `VIN` | `VIN` | Informa-se o veículo tem VIN (chassi) remarcado. |
| 20 | `condVeic` | `condVeic` | Condição do veículo (1 - acabado; 2 - inacabado; 3 - semi-acabado) |
| 21 | `cMod` | `cMod` | Código Marca Modelo (utilizar tabela RENAVAM) |
| 22 | `cCorDENATRAN` | `cCorDENATRAN` | Código da Cor Segundo as regras de pré-cadastro do DENATRAN: 01-AMARELO;02-AZUL;03-BEGE;04-BRANCA;05-CINZA;06-DOURADA;07-GRENA 08-LARANJA;09-MARROM;10-PRATA;11-PRETA;12-ROSA;13-ROXA;14-VERDE;15-VERMELHA;16-FANTASIA |
| 23 | `lota` | `lota` | Quantidade máxima de permitida de passageiros sentados, inclusive motorista. |
| 24 | `tpRest` | `tpRest` | Restrição 0 - Não há; 1 - Alienação Fiduciária; 2 - Arrendamento Mercantil; 3 - Reserva de Domínio; 4 - Penhor de Veículos; 9 - outras. |

## K — NFe/infNFe/det/prod/med

```text
K|nLote|qLote|dFab|dVal|vPMC|
```

Segmento no arquivo: `K`. Grupo XML relacionado: `NFe/infNFe/det/prod/med`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `nLote` | `nLote` | Número do lote do produto. |
| 2 | `qLote` | `qLote` | Quantidade de produto no lote. |
| 3 | `dFab` | `dFab` | Data de fabricação/produção. |
| 4 | `dVal` | `dVal` | Data de validade. |
| 5 | `vPMC` | `vPMC` | Preço Máximo ao Consumidor. |

## K_3 — NFe/infNFe/det/prod/med

```text
K|cProdANVISA|vPMC|
```

Segmento no arquivo: `K`. Grupo XML relacionado: `NFe/infNFe/det/prod/med`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cProdANVISA` | `cProdANVISA` | Utilizar o número do registro ANVISA ou preencher com o literal “ISENTO”, no caso de medicamento isento de registro na ANVISA. |
| 2 | `vPMC` | `vPMC` | Preço Máximo ao Consumidor. |

## K_4 — NFe/infNFe/det/prod/med

```text
K|cProdANVISA|xMotivoIsencao|vPMC|
```

Segmento no arquivo: `K`. Grupo XML relacionado: `NFe/infNFe/det/prod/med`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cProdANVISA` | `cProdANVISA` | Utilizar o número do registro ANVISA ou preencher com o literal “ISENTO”, no caso de medicamento isento de registro na ANVISA. |
| 2 | `xMotivoIsencao` | `xMotivoIsencao` | Obs.: Para medicamento isento de registro na ANVISA, informar o número da decisão que o isenta, como por exemplo o número da Resolução da Diretoria Colegiada da ANVISA (RDC). |
| 3 | `vPMC` | `vPMC` | Preço Máximo ao Consumidor. |

## L — NFe/infNFe/det/prod (grupo específico)

```text
L|tpArma|nSerie|nCano|descr|
```

Segmento no arquivo: `L`. Grupo XML relacionado: `NFe/infNFe/det/prod (grupo específico)`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `tpArma` | `tpArma` | Indicador do tipo de arma de fogo (0 - Uso permitido; 1 - Uso restrito) |
| 2 | `nSerie` | `nSerie` | Serial (série) |
| 3 | `nCano` | `nCano` | Número de série do cano |
| 4 | `descr` | `descr` | Descrição completa da arma, compreendendo: calibre, marca, capacidade, tipo de funcionamento, comprimento e demais elementos que permitam a sua perfeita identificação. |

## LA_10 — NFe/infNFe/det/prod (grupo específico)

```text
LA|cProdANP|descANP|pGLP|pGNn|pGNi|vPart|CODIF|qTemp|UFCons|
```

Segmento no arquivo: `LA`. Grupo XML relacionado: `NFe/infNFe/det/prod (grupo específico)`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cProdANP` | `cProdANP` | Código de produto da ANP. |
| 2 | `descANP` | `descANP` | Descrição do Produto conforme ANP. |
| 3 | `pGLP` | `pGLP` | Percentual do GLP derivado do petróleo no produto GLP (cProdANP=210203001). |
| 4 | `pGNn` | `pGNn` | Percentual de gás natural nacional - GLGNn para o produto GLP (cProdANP=210203001). |
| 5 | `pGNi` | `pGNi` | Percentual de gás natural importado GLGNi para o produto GLP (cProdANP=210203001). |
| 6 | `vPart` | `vPart` | Valor de partida (cProdANP=210203001). |
| 7 | `CODIF` | `CODIF` | Código de autorização / registro do CODIF. |
| 8 | `qTemp` | `qTemp` | Quantidade de combustível faturada à temperatura ambiente. |
| 9 | `UFCons` | `UFCons` | Sigla da UF de Consumo |

## L01_10 — NFe/infNFe/det/prod (grupo específico)

```text
L01|cProdANP|descANP|pGLP|pGNn|pGNi|vPart|CODIF|qTemp|UFCons|
```

Segmento no arquivo: `L01`. Grupo XML relacionado: `NFe/infNFe/det/prod (grupo específico)`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cProdANP` | `cProdANP` | Código de produto da ANP. |
| 2 | `descANP` | `descANP` | Descrição do Produto conforme ANP. |
| 3 | `pGLP` | `pGLP` | Percentual do GLP derivado do petróleo no produto GLP (cProdANP=210203001). |
| 4 | `pGNn` | `pGNn` | Percentual de gás natural nacional - GLGNn para o produto GLP (cProdANP=210203001). |
| 5 | `pGNi` | `pGNi` | Percentual de gás natural importado GLGNi para o produto GLP (cProdANP=210203001). |
| 6 | `vPart` | `vPart` | Valor de partida (cProdANP=210203001). |
| 7 | `CODIF` | `CODIF` | Código de autorização / registro do CODIF. |
| 8 | `qTemp` | `qTemp` | Quantidade de combustível faturada à temperatura ambiente. |
| 9 | `UFCons` | `UFCons` | Sigla da UF de Consumo |

## LA_11 — NFe/infNFe/det/prod (grupo específico)

```text
LA|cProdANP|descANP|pGLP|pGNn|pGNi|vPart|CODIF|qTemp|UFCons|pBio|
```

Segmento no arquivo: `LA`. Grupo XML relacionado: `NFe/infNFe/det/prod (grupo específico)`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cProdANP` | `cProdANP` | Código de produto da ANP. |
| 2 | `descANP` | `descANP` | Descrição do Produto conforme ANP. |
| 3 | `pGLP` | `pGLP` | Percentual do GLP derivado do petróleo no produto GLP (cProdANP=210203001). |
| 4 | `pGNn` | `pGNn` | Percentual de gás natural nacional - GLGNn para o produto GLP (cProdANP=210203001). |
| 5 | `pGNi` | `pGNi` | Percentual de gás natural importado GLGNi para o produto GLP (cProdANP=210203001). |
| 6 | `vPart` | `vPart` | Valor de partida (cProdANP=210203001). |
| 7 | `CODIF` | `CODIF` | Código de autorização / registro do CODIF. |
| 8 | `qTemp` | `qTemp` | Quantidade de combustível faturada à temperatura ambiente. |
| 9 | `UFCons` | `UFCons` | Sigla da UF de Consumo |
| 10 | `pBio` | `pBio` | Percentual do índice de mistura do Biodiesel (B100) no Óleo Diesel B instituído pelo órgão regulamentador |

## L01_11 — NFe/infNFe/det/prod (grupo específico)

```text
L01|cProdANP|descANP|pGLP|pGNn|pGNi|vPart|CODIF|qTemp|UFCons|pBio|
```

Segmento no arquivo: `L01`. Grupo XML relacionado: `NFe/infNFe/det/prod (grupo específico)`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cProdANP` | `cProdANP` | Código de produto da ANP. |
| 2 | `descANP` | `descANP` | Descrição do Produto conforme ANP. |
| 3 | `pGLP` | `pGLP` | Percentual do GLP derivado do petróleo no produto GLP (cProdANP=210203001). |
| 4 | `pGNn` | `pGNn` | Percentual de gás natural nacional - GLGNn para o produto GLP (cProdANP=210203001). |
| 5 | `pGNi` | `pGNi` | Percentual de gás natural importado GLGNi para o produto GLP (cProdANP=210203001). |
| 6 | `vPart` | `vPart` | Valor de partida (cProdANP=210203001). |
| 7 | `CODIF` | `CODIF` | Código de autorização / registro do CODIF. |
| 8 | `qTemp` | `qTemp` | Quantidade de combustível faturada à temperatura ambiente. |
| 9 | `UFCons` | `UFCons` | Sigla da UF de Consumo |
| 10 | `pBio` | `pBio` | Percentual do índice de mistura do Biodiesel (B100) no Óleo Diesel B instituído pelo órgão regulamentador |

## LA1 — NFe/infNFe/det/prod (grupo específico)

```text
LA1|nBico|nBomba|nTanque|vEncIni|vEncFin|
```

Segmento no arquivo: `LA1`. Grupo XML relacionado: `NFe/infNFe/det/prod (grupo específico)`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `nBico` | `nBico` | Numero de identificação do Bico utilizado no abastecimento |
| 2 | `nBomba` | `nBomba` | Numero de identificação da bomba ao qual o bico está interligado |
| 3 | `nTanque` | `nTanque` | Numero de identificação do tanque ao qual o bico está interligado |
| 4 | `vEncIni` | `vEncIni` | Valor do Encerrante no ínicio do abastecimento |
| 5 | `vEncFin` | `vEncFin` | Valor do Encerrante no final do abastecimento |

## LA07 — NFe/infNFe/det/prod (grupo específico)

```text
LA07|qBCProd|vAliqProd|vCIDE|
```

Segmento no arquivo: `LA07`. Grupo XML relacionado: `NFe/infNFe/det/prod (grupo específico)`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qBCProd` | `qBCProd` | BC do CIDE ( Quantidade comercializada) |
| 2 | `vAliqProd` | `vAliqProd` | Alíquota do CIDE (em reais) |
| 3 | `vCIDE` | `vCIDE` | Valor do CIDE |

## LA18 — NFe/infNFe/det/prod (grupo específico)

```text
LA18|indImport|cUFOrig|pOrig|
```

Segmento no arquivo: `LA18`. Grupo XML relacionado: `NFe/infNFe/det/prod (grupo específico)`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `indImport` | `indImport` | Indicador de importação 0=Nacional; 1=Importado; |
| 2 | `cUFOrig` | `cUFOrig` | UF de origem do produtor ou do importado |
| 3 | `pOrig` | `pOrig` | Percentual originário para a UF |

## L105 — NFe/infNFe/det/prod (grupo específico)

```text
L105|qBCProd|vAliqProd|vCIDE|
```

Segmento no arquivo: `L105`. Grupo XML relacionado: `NFe/infNFe/det/prod (grupo específico)`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qBCProd` | `qBCProd` | BC do CIDE ( Quantidade comercializada) |
| 2 | `vAliqProd` | `vAliqProd` | Alíquota do CIDE (em reais) |
| 3 | `vCIDE` | `vCIDE` | Valor do CIDE |

## LB — NFe/infNFe/det/prod (grupo específico)

```text
LB|nRECOPI|
```

Segmento no arquivo: `LB`. Grupo XML relacionado: `NFe/infNFe/det/prod (grupo específico)`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `nRECOPI` | `nRECOPI` | Número do RECOPI |

## L109 — NFe/infNFe/det/prod (grupo específico)

```text
L109|nRECOPI|
```

Segmento no arquivo: `L109`. Grupo XML relacionado: `NFe/infNFe/det/prod (grupo específico)`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `nRECOPI` | `nRECOPI` | Número do RECOPI |
