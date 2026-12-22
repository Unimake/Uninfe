# Tributos do item — referência do TXT de NF-e/NFC-e

ICMS, IPI, II, PIS, COFINS, ISSQN, tributos devolvidos e IBS/CBS. Cada segmento pertence ao item aberto por H.

A ordem dos campos é a ordem dos pipes. Um pipe final encerra o último campo. Uma posição vazia entre dois pipes indica um campo não informado; `0` ou `0.00` é valor informado e pode produzir tag zero. A presença de um campo no catálogo não dispensa as regras de obrigatoriedade, exclusividade, precisão e validação do XML.

As descrições dos campos acompanham o XSD incorporado à DLL; quando a coluna Tag/campo XML inclui um subgrupo, leia o caminho a partir do grupo da seção. Alguns campos do TXT são auxiliares ou variantes históricas e não correspondem literalmente a uma tag: confirme o XML resultante ao integrar.

Consulte também o [guia de uso](../conversao-txt-para-xml.md), o [índice dos blocos](./README.md) e o [leiaute oficial da NF-e/NFC-e](https://moc.sped.fazenda.pr.gov.br/NFe_NFCe/Leiaute.html).

## M — NFe/infNFe/det/imposto

```text
M|vTotTrib|
```

Segmento no arquivo: `M`. Grupo XML relacionado: `NFe/infNFe/det/imposto`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vTotTrib` | `vTotTrib` | Valor estimado total de impostos federais, estaduais e municipais |

## N02_400 — NFe/infNFe/det/imposto/ICMS/ICMS00

```text
N02|Orig|CST|modBC|vBC|pICMS|vICMS|pFCP|vFCP|
```

Segmento no arquivo: `N02`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS00`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `Orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`00`). |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `vBC` | `vBC` | Valor da BC do ICMS |
| 5 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 6 | `vICMS` | `vICMS` | Valor do ICMS |
| 7 | `pFCP` | `pFCP` | Percentual de ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 8 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |

## N02A — NFe/infNFe/det/imposto/ICMS/ICMS02

```text
N02A|Orig|CST|qBCMono|adRemICMS|vICMSMono|
```

Segmento no arquivo: `N02A`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS02`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `Orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`02`). |
| 3 | `qBCMono` | `qBCMono` | Quantidade tributada. |
| 4 | `adRemICMS` | `adRemICMS` | Alíquota ad rem do imposto. |
| 5 | `vICMSMono` | `vICMSMono` | Valor do ICMS própri |

## N03_19 — NFe/infNFe/det/imposto/ICMS/ICMS10

```text
N03|Orig|CST|modBC|vBC|pICMS|vICMS|vBCFCP|pFCP|vFCP|modBCST|pMVAST|pRedBCST|vBCST|pICMSST|vICMSST|vBCFCPST|pFCPST|vFCPST|
```

Segmento no arquivo: `N03`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS10`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `Orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`10`). |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `vBC` | `vBC` | Valor da BC do ICMS |
| 5 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 6 | `vICMS` | `vICMS` | Valor do ICMS |
| 7 | `vBCFCP` | `vBCFCP` | Valor da Base de cálculo do FCP. |
| 8 | `pFCP` | `pFCP` | Percentual de ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 9 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 10 | `modBCST` | `modBCST` | Modalidade de determinação da BC do ICMS ST: 0 – Preço tabelado ou máximo sugerido; 1 - Lista Negativa (valor); 2 - Lista Positiva (valor); 3 - Lista Neutra (valor); 4 - Margem Valor Agregado (%); 5 - Pauta (valor) 6-Valor da Operação; |
| 11 | `pMVAST` | `pMVAST` | Percentual da Margem de Valor Adicionado ICMS ST |
| 12 | `pRedBCST` | `pRedBCST` | Percentual de redução da BC ICMS ST |
| 13 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 14 | `pICMSST` | `pICMSST` | Alíquota do ICMS ST |
| 15 | `vICMSST` | `vICMSST` | Valor do ICMS ST |
| 16 | `vBCFCPST` | `vBCFCPST` | Valor da Base de cálculo do FCP retido por substituicao tributaria. |
| 17 | `pFCPST` | `pFCPST` | Percentual de FCP retido por substituição tributária. |
| 18 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |

## N03_21 — NFe/infNFe/det/imposto/ICMS/ICMS10

```text
N03|Orig|CST|modBC|vBC|pICMS|vICMS|vBCFCP|pFCP|vFCP|modBCST|pMVAST|pRedBCST|vBCST|pICMSST|vICMSST|vBCFCPST|pFCPST|vFCPST|vICMSSTDeson|motDesICMSST|
```

Segmento no arquivo: `N03`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS10`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `Orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`10`). |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `vBC` | `vBC` | Valor da BC do ICMS |
| 5 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 6 | `vICMS` | `vICMS` | Valor do ICMS |
| 7 | `vBCFCP` | `vBCFCP` | Valor da Base de cálculo do FCP. |
| 8 | `pFCP` | `pFCP` | Percentual de ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 9 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 10 | `modBCST` | `modBCST` | Modalidade de determinação da BC do ICMS ST: 0 – Preço tabelado ou máximo sugerido; 1 - Lista Negativa (valor); 2 - Lista Positiva (valor); 3 - Lista Neutra (valor); 4 - Margem Valor Agregado (%); 5 - Pauta (valor) 6-Valor da Operação; |
| 11 | `pMVAST` | `pMVAST` | Percentual da Margem de Valor Adicionado ICMS ST |
| 12 | `pRedBCST` | `pRedBCST` | Percentual de redução da BC ICMS ST |
| 13 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 14 | `pICMSST` | `pICMSST` | Alíquota do ICMS ST |
| 15 | `vICMSST` | `vICMSST` | Valor do ICMS ST |
| 16 | `vBCFCPST` | `vBCFCPST` | Valor da Base de cálculo do FCP retido por substituicao tributaria. |
| 17 | `pFCPST` | `pFCPST` | Percentual de FCP retido por substituição tributária. |
| 18 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |
| 19 | `vICMSSTDeson` | `vICMSSTDeson` | Valor do ICMS-ST desonerado. |
| 20 | `motDesICMSST` | `motDesICMSST` | Motivo da desoneração do ICMS-ST: 3-Uso na agropecuária; 9-Outros; 12-Fomento agropecuário. |

## N03A — NFe/infNFe/det/imposto/ICMS/ICMS15

```text
N03A|Orig|CST|qBCMono|adRemICMS|vICMSMono|qBCMonoReten|adRemICMSReten|vICMSMonoReten|pRedAdRem|motRedAdRem|
```

Segmento no arquivo: `N03A`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS15`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `Orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`15`). |
| 3 | `qBCMono` | `qBCMono` | Quantidade tributada. |
| 4 | `adRemICMS` | `adRemICMS` | Alíquota ad rem do imposto. |
| 5 | `vICMSMono` | `vICMSMono` | Valor do ICMS própri |
| 6 | `qBCMonoReten` | `qBCMonoReten` | Quantidade tributada sujeita a retenção. |
| 7 | `adRemICMSReten` | `adRemICMSReten` | Alíquota ad rem do imposto com retenção. |
| 8 | `vICMSMonoReten` | `vICMSMonoReten` | Valor do ICMS com retenção |
| 9 | `pRedAdRem` | `pRedAdRem` | Percentual de redução do valor da alíquota ad rem do ICMS. |
| 10 | `motRedAdRem` | `motRedAdRem` | Motivo da redução do adrem 1= Transporte coletivo de passageiros; 9=Outros; |

## N04_400_13 — NFe/infNFe/det/imposto/ICMS/ICMS20

```text
N04|orig|CST|modBC|pRedBC|vBC|pICMS|vICMS|vBCFCP|pFCP|vFCP|vICMSDeson|motDesICMS|
```

Segmento no arquivo: `N04`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS20`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`20`). |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `pRedBC` | `pRedBC` | Percentual de redução da BC |
| 5 | `vBC` | `vBC` | Valor da BC do ICMS |
| 6 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 7 | `vICMS` | `vICMS` | Valor do ICMS |
| 8 | `vBCFCP` | `vBCFCP` | Valor da Base de cálculo do FCP. |
| 9 | `pFCP` | `pFCP` | Percentual de ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 10 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 11 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 12 | `motDesICMS` | `motDesICMS` | Motivo da desoneração do ICMS:3-Uso na agropecuária;9-Outros; 10=Deficiente Condutor (Convênio ICMS 38/12); 11=Deficiente Não Condutor (Convênio ICMS 38/12); 12-Fomento agropecuário |

## N04_400_14 — NFe/infNFe/det/imposto/ICMS/ICMS20

```text
N04|orig|CST|modBC|pRedBC|vBC|pICMS|vICMS|vBCFCP|pFCP|vFCP|vICMSDeson|motDesICMS|indDeduzDeson|
```

Segmento no arquivo: `N04`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS20`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`20`). |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `pRedBC` | `pRedBC` | Percentual de redução da BC |
| 5 | `vBC` | `vBC` | Valor da BC do ICMS |
| 6 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 7 | `vICMS` | `vICMS` | Valor do ICMS |
| 8 | `vBCFCP` | `vBCFCP` | Valor da Base de cálculo do FCP. |
| 9 | `pFCP` | `pFCP` | Percentual de ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 10 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 11 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 12 | `motDesICMS` | `motDesICMS` | Motivo da desoneração do ICMS:3-Uso na agropecuária;9-Outros; 10=Deficiente Condutor (Convênio ICMS 38/12); 11=Deficiente Não Condutor (Convênio ICMS 38/12); 12-Fomento agropecuário |
| 13 | `indDeduzDeson` | `indDeduzDeson` | Indica se o valor do ICMS desonerado (vICMSDeson) deduz do valor do item (vProd): 0=Valor do ICMS desonerado (vICMSDeson) não deduz do valor do item (vProd) / total da NF-e; 1=Valor do ICMS desonerado (vICMSDeson) deduz do valor do item… |

## N05_400_14 — NFe/infNFe/det/imposto/ICMS/ICMS30

```text
N05|orig|CST|modBCST|pMVAST|pRedBCST|vBCST|pICMSST|vICMSST|vBCFCPST|pFCPST|vFCPST|vICMSDeson|motDesICMS|
```

Segmento no arquivo: `N05`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS30`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`30`). |
| 3 | `modBCST` | `modBCST` | Modalidade de determinação da BC do ICMS ST: 0 – Preço tabelado ou máximo sugerido; 1 - Lista Negativa (valor); 2 - Lista Positiva (valor); 3 - Lista Neutra (valor); 4 - Margem Valor Agregado (%); 5 - Pauta (valor) 6-Valor da Operação; |
| 4 | `pMVAST` | `pMVAST` | Percentual da Margem de Valor Adicionado ICMS ST |
| 5 | `pRedBCST` | `pRedBCST` | Percentual de redução da BC ICMS ST |
| 6 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 7 | `pICMSST` | `pICMSST` | Alíquota do ICMS ST |
| 8 | `vICMSST` | `vICMSST` | Valor do ICMS ST |
| 9 | `vBCFCPST` | `vBCFCPST` | Valor da Base de cálculo do FCP retido por substituicao tributaria. |
| 10 | `pFCPST` | `pFCPST` | Percentual de FCP retido por substituição tributária. |
| 11 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |
| 12 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 13 | `motDesICMS` | `motDesICMS` | Motivo da desoneração do ICMS:3-Uso na agropecuária;9-Outros; 10=Deficiente Condutor (Convênio ICMS 38/12); 11=Deficiente Não Condutor (Convênio ICMS 38/12); 12-Fomento agropecuário |

## N05_400_15 — NFe/infNFe/det/imposto/ICMS/ICMS30

```text
N05|orig|CST|modBCST|pMVAST|pRedBCST|vBCST|pICMSST|vICMSST|vBCFCPST|pFCPST|vFCPST|vICMSDeson|motDesICMS|indDeduzDeson|
```

Segmento no arquivo: `N05`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS30`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`30`). |
| 3 | `modBCST` | `modBCST` | Modalidade de determinação da BC do ICMS ST: 0 – Preço tabelado ou máximo sugerido; 1 - Lista Negativa (valor); 2 - Lista Positiva (valor); 3 - Lista Neutra (valor); 4 - Margem Valor Agregado (%); 5 - Pauta (valor) 6-Valor da Operação; |
| 4 | `pMVAST` | `pMVAST` | Percentual da Margem de Valor Adicionado ICMS ST |
| 5 | `pRedBCST` | `pRedBCST` | Percentual de redução da BC ICMS ST |
| 6 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 7 | `pICMSST` | `pICMSST` | Alíquota do ICMS ST |
| 8 | `vICMSST` | `vICMSST` | Valor do ICMS ST |
| 9 | `vBCFCPST` | `vBCFCPST` | Valor da Base de cálculo do FCP retido por substituicao tributaria. |
| 10 | `pFCPST` | `pFCPST` | Percentual de FCP retido por substituição tributária. |
| 11 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |
| 12 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 13 | `motDesICMS` | `motDesICMS` | Motivo da desoneração do ICMS:3-Uso na agropecuária;9-Outros; 10=Deficiente Condutor (Convênio ICMS 38/12); 11=Deficiente Não Condutor (Convênio ICMS 38/12); 12-Fomento agropecuário |
| 14 | `indDeduzDeson` | `indDeduzDeson` | Indica se o valor do ICMS desonerado (vICMSDeson) deduz do valor do item (vProd): 0=Valor do ICMS desonerado (vICMSDeson) não deduz do valor do item (vProd) / total da NF-e; 1=Valor do ICMS desonerado (vICMSDeson) deduz do valor do item… |

## N06_400_3 — NFe/infNFe/det/imposto/ICMS/ICMS40

```text
N06|orig|CST|
```

Segmento no arquivo: `N06`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS40`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`40`, `41` ou `50`). |

## N06_400_5 — NFe/infNFe/det/imposto/ICMS/ICMS40

```text
N06|orig|CST|vICMSDeson|motDesICMS|
```

Segmento no arquivo: `N06`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS40`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`40`, `41` ou `50`). |
| 3 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 4 | `motDesICMS` | `motDesICMS` | Motivo da desoneração do ICMS:3-Uso na agropecuária;9-Outros; 10=Deficiente Condutor (Convênio ICMS 38/12); 11=Deficiente Não Condutor (Convênio ICMS 38/12); 12-Fomento agropecuário |

## N06_400_6 — NFe/infNFe/det/imposto/ICMS/ICMS40

```text
N06|orig|CST|vICMSDeson|motDesICMS|indDeduzDeson|
```

Segmento no arquivo: `N06`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS40`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`40`, `41` ou `50`). |
| 3 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 4 | `motDesICMS` | `motDesICMS` | Motivo da desoneração do ICMS:3-Uso na agropecuária;9-Outros; 10=Deficiente Condutor (Convênio ICMS 38/12); 11=Deficiente Não Condutor (Convênio ICMS 38/12); 12-Fomento agropecuário |
| 5 | `indDeduzDeson` | `indDeduzDeson` | Indica se o valor do ICMS desonerado (vICMSDeson) deduz do valor do item (vProd): 0=Valor do ICMS desonerado (vICMSDeson) não deduz do valor do item (vProd) / total da NF-e; 1=Valor do ICMS desonerado (vICMSDeson) deduz do valor do item… |

## N07_14 — NFe/infNFe/det/imposto/ICMS/ICMS51

```text
N07|orig|CST|modBC|pRedBC|vBC|pICMS|vICMSOp|pDif|vICMSDif|vICMS|vBCFCP|pFCP|vFCP|
```

Segmento no arquivo: `N07`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS51`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`51`). |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `pRedBC` | `pRedBC` | Percentual de redução da BC |
| 5 | `vBC` | `vBC` | Valor da BC do ICMS |
| 6 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 7 | `vICMSOp` | `vICMSOp` | Valor do ICMS da Operação |
| 8 | `pDif` | `pDif` | Percentual do diferemento |
| 9 | `vICMSDif` | `vICMSDif` | Valor do ICMS da diferido |
| 10 | `vICMS` | `vICMS` | Valor do ICMS |
| 11 | `vBCFCP` | `vBCFCP` | Valor da Base de cálculo do FCP. |
| 12 | `pFCP` | `pFCP` | Percentual de ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 13 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |

## N07_17 — NFe/infNFe/det/imposto/ICMS/ICMS51

```text
N07|orig|CST|modBC|pRedBC|vBC|pICMS|vICMSOp|pDif|vICMSDif|vICMS|vBCFCP|pFCP|vFCP|pFCPDif|vFCPDif|vFCPEfet|
```

Segmento no arquivo: `N07`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS51`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`51`). |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `pRedBC` | `pRedBC` | Percentual de redução da BC |
| 5 | `vBC` | `vBC` | Valor da BC do ICMS |
| 6 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 7 | `vICMSOp` | `vICMSOp` | Valor do ICMS da Operação |
| 8 | `pDif` | `pDif` | Percentual do diferemento |
| 9 | `vICMSDif` | `vICMSDif` | Valor do ICMS da diferido |
| 10 | `vICMS` | `vICMS` | Valor do ICMS |
| 11 | `vBCFCP` | `vBCFCP` | Valor da Base de cálculo do FCP. |
| 12 | `pFCP` | `pFCP` | Percentual de ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 13 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 14 | `pFCPDif` | `pFCPDif` | Percentual do diferimento do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 15 | `vFCPDif` | `vFCPDif` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP) diferido. |
| 16 | `vFCPEfet` | `vFCPEfet` | Valor efetivo do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |

## N07_18 — NFe/infNFe/det/imposto/ICMS/ICMS51

```text
N07|orig|CST|modBC|pRedBC|cBenefRBC|vBC|pICMS|vICMSOp|pDif|vICMSDif|vICMS|vBCFCP|pFCP|vFCP|pFCPDif|vFCPDif|vFCPEfet|
```

Segmento no arquivo: `N07`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS51`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`51`). |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `pRedBC` | `pRedBC` | Percentual de redução da BC |
| 5 | `cBenefRBC` | `cBenefRBC` | Código de Benefício Fiscal na UF aplicado ao item quando houver RBC. |
| 6 | `vBC` | `vBC` | Valor da BC do ICMS |
| 7 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 8 | `vICMSOp` | `vICMSOp` | Valor do ICMS da Operação |
| 9 | `pDif` | `pDif` | Percentual do diferemento |
| 10 | `vICMSDif` | `vICMSDif` | Valor do ICMS da diferido |
| 11 | `vICMS` | `vICMS` | Valor do ICMS |
| 12 | `vBCFCP` | `vBCFCP` | Valor da Base de cálculo do FCP. |
| 13 | `pFCP` | `pFCP` | Percentual de ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 14 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 15 | `pFCPDif` | `pFCPDif` | Percentual do diferimento do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 16 | `vFCPDif` | `vFCPDif` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP) diferido. |
| 17 | `vFCPEfet` | `vFCPEfet` | Valor efetivo do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |

## N07A — NFe/infNFe/det/imposto/ICMS/ICMS53

```text
N07A|orig|CST|qBCMono|adRemICMS|vICMSMonoOp|pDif|vICMSMonoDif|vICMSMono|
```

Segmento no arquivo: `N07A`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS53`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`53`). |
| 3 | `qBCMono` | `qBCMono` | Quantidade tributada. |
| 4 | `adRemICMS` | `adRemICMS` | Alíquota ad rem do imposto. |
| 5 | `vICMSMonoOp` | `vICMSMonoOp` | Valor do ICMS da operação |
| 6 | `pDif` | `pDif` | Percentual do diferemento |
| 7 | `vICMSMonoDif` | `vICMSMonoDif` | Valor do ICMS diferido |
| 8 | `vICMSMono` | `vICMSMono` | Valor do ICMS própri |

## N08_400_9 — NFe/infNFe/det/imposto/ICMS/ICMS60

```text
N08|Orig|CST|vBCSTRet|pST|vICMSSTRet|vBCFCPSTRet|pFCPSTRet|vFCPSTRet|
```

Segmento no arquivo: `N08`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS60`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `Orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`60`). |
| 3 | `vBCSTRet` | `vBCSTRet` | Valor da BC do ICMS ST retido anteriormente |
| 4 | `pST` | `pST` | Aliquota suportada pelo consumidor final. |
| 5 | `vICMSSTRet` | `vICMSSTRet` | Valor do ICMS ST retido anteriormente |
| 6 | `vBCFCPSTRet` | `vBCFCPSTRet` | Valor da Base de cálculo do FCP retido anteriormente por ST. |
| 7 | `pFCPSTRet` | `pFCPSTRet` | Percentual de FCP retido anteriormente por substituição tributária. |
| 8 | `vFCPSTRet` | `vFCPSTRet` | Valor do FCP retido por substituição tributária. |

## N08_400_10 — NFe/infNFe/det/imposto/ICMS/ICMS60

```text
N08|Orig|CST|vBCSTRet|pST|vICMSSubstituto|vICMSSTRet|vBCFCPSTRet|pFCPSTRet|vFCPSTRet|
```

Segmento no arquivo: `N08`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS60`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `Orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`60`). |
| 3 | `vBCSTRet` | `vBCSTRet` | Valor da BC do ICMS ST retido anteriormente |
| 4 | `pST` | `pST` | Aliquota suportada pelo consumidor final. |
| 5 | `vICMSSubstituto` | `vICMSSubstituto` | Valor do ICMS Próprio do Substituto cobrado em operação anterior |
| 6 | `vICMSSTRet` | `vICMSSTRet` | Valor do ICMS ST retido anteriormente |
| 7 | `vBCFCPSTRet` | `vBCFCPSTRet` | Valor da Base de cálculo do FCP retido anteriormente por ST. |
| 8 | `pFCPSTRet` | `pFCPSTRet` | Percentual de FCP retido anteriormente por substituição tributária. |
| 9 | `vFCPSTRet` | `vFCPSTRet` | Valor do FCP retido por substituição tributária. |

## N08_400_13 — NFe/infNFe/det/imposto/ICMS/ICMS60

```text
N08|Orig|CST|vBCSTRet|pST|vICMSSTRet|vBCFCPSTRet|pFCPSTRet|vFCPSTRet|pRedBCEfet|vBCEfet|pICMSEfet|vICMSEfet|
```

Segmento no arquivo: `N08`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS60`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `Orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`60`). |
| 3 | `vBCSTRet` | `vBCSTRet` | Valor da BC do ICMS ST retido anteriormente |
| 4 | `pST` | `pST` | Aliquota suportada pelo consumidor final. |
| 5 | `vICMSSTRet` | `vICMSSTRet` | Valor do ICMS ST retido anteriormente |
| 6 | `vBCFCPSTRet` | `vBCFCPSTRet` | Valor da Base de cálculo do FCP retido anteriormente por ST. |
| 7 | `pFCPSTRet` | `pFCPSTRet` | Percentual de FCP retido anteriormente por substituição tributária. |
| 8 | `vFCPSTRet` | `vFCPSTRet` | Valor do FCP retido por substituição tributária. |
| 9 | `pRedBCEfet` | `pRedBCEfet` | Percentual de redução da base de cálculo efetiva. |
| 10 | `vBCEfet` | `vBCEfet` | Valor da base de cálculo efetiva. |
| 11 | `pICMSEfet` | `pICMSEfet` | Alíquota do ICMS efetiva. |
| 12 | `vICMSEfet` | `vICMSEfet` | Valor do ICMS efetivo. |

## N08_400_14 — NFe/infNFe/det/imposto/ICMS/ICMS60

```text
N08|Orig|CST|vBCSTRet|pST|vICMSSubstituto|vICMSSTRet|vBCFCPSTRet|pFCPSTRet|vFCPSTRet|pRedBCEfet|vBCEfet|pICMSEfet|vICMSEfet|
```

Segmento no arquivo: `N08`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS60`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `Orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`60`). |
| 3 | `vBCSTRet` | `vBCSTRet` | Valor da BC do ICMS ST retido anteriormente |
| 4 | `pST` | `pST` | Aliquota suportada pelo consumidor final. |
| 5 | `vICMSSubstituto` | `vICMSSubstituto` | Valor do ICMS Próprio do Substituto cobrado em operação anterior |
| 6 | `vICMSSTRet` | `vICMSSTRet` | Valor do ICMS ST retido anteriormente |
| 7 | `vBCFCPSTRet` | `vBCFCPSTRet` | Valor da Base de cálculo do FCP retido anteriormente por ST. |
| 8 | `pFCPSTRet` | `pFCPSTRet` | Percentual de FCP retido anteriormente por substituição tributária. |
| 9 | `vFCPSTRet` | `vFCPSTRet` | Valor do FCP retido por substituição tributária. |
| 10 | `pRedBCEfet` | `pRedBCEfet` | Percentual de redução da base de cálculo efetiva. |
| 11 | `vBCEfet` | `vBCEfet` | Valor da base de cálculo efetiva. |
| 12 | `pICMSEfet` | `pICMSEfet` | Alíquota do ICMS efetiva. |
| 13 | `vICMSEfet` | `vICMSEfet` | Valor do ICMS efetivo. |

## N08A — NFe/infNFe/det/imposto/ICMS/ICMS61

```text
N08A|Orig|CST|qBCMonoRet|adRemICMSRet|vICMSMonoRet|
```

Segmento no arquivo: `N08A`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS61`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `Orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`61`). |
| 3 | `qBCMonoRet` | `qBCMonoRet` | Quantidade tributada retida anteriormente |
| 4 | `adRemICMSRet` | `adRemICMSRet` | Alíquota ad rem do imposto retido anteriormente |
| 5 | `vICMSMonoRet` | `vICMSMonoRet` | Valor do ICMS retido anteriormente |

## N09_22 — NFe/infNFe/det/imposto/ICMS/ICMS70

```text
N09|orig|CST|modBC|pRedBC|vBC|pICMS|vICMS|vBCFCP|pFCP|vFCP|modBCST|pMVAST|pRedBCST|vBCST|pICMSST|vICMSST|vBCFCPST|pFCPST|vFCPST|vICMSDeson|motDesICMS|
```

Segmento no arquivo: `N09`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS70`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`70`). |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `pRedBC` | `pRedBC` | Percentual de redução da BC |
| 5 | `vBC` | `vBC` | Valor da BC do ICMS |
| 6 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 7 | `vICMS` | `vICMS` | Valor do ICMS |
| 8 | `vBCFCP` | `vBCFCP` | Valor da Base de cálculo do FCP. |
| 9 | `pFCP` | `pFCP` | Percentual de ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 10 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 11 | `modBCST` | `modBCST` | Modalidade de determinação da BC do ICMS ST: 0 – Preço tabelado ou máximo sugerido; 1 - Lista Negativa (valor); 2 - Lista Positiva (valor); 3 - Lista Neutra (valor); 4 - Margem Valor Agregado (%); 5 - Pauta (valor) 6-Valor da Operação; |
| 12 | `pMVAST` | `pMVAST` | Percentual da Margem de Valor Adicionado ICMS ST |
| 13 | `pRedBCST` | `pRedBCST` | Percentual de redução da BC ICMS ST |
| 14 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 15 | `pICMSST` | `pICMSST` | Alíquota do ICMS ST |
| 16 | `vICMSST` | `vICMSST` | Valor do ICMS ST |
| 17 | `vBCFCPST` | `vBCFCPST` | Valor da Base de cálculo do FCP retido por substituicao tributaria. |
| 18 | `pFCPST` | `pFCPST` | Percentual de FCP retido por substituição tributária. |
| 19 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |
| 20 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 21 | `motDesICMS` | `motDesICMS` | Motivo da desoneração do ICMS:3-Uso na agropecuária;9-Outros; 10=Deficiente Condutor (Convênio ICMS 38/12); 11=Deficiente Não Condutor (Convênio ICMS 38/12); 12-Fomento agropecuário |

## N09_24 — NFe/infNFe/det/imposto/ICMS/ICMS70

```text
N09|orig|CST|modBC|pRedBC|vBC|pICMS|vICMS|vBCFCP|pFCP|vFCP|modBCST|pMVAST|pRedBCST|vBCST|pICMSST|vICMSST|vBCFCPST|pFCPST|vFCPST|vICMSDeson|motDesICMS|vICMSSTDeson|motDesICMSST|
```

Segmento no arquivo: `N09`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS70`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`70`). |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `pRedBC` | `pRedBC` | Percentual de redução da BC |
| 5 | `vBC` | `vBC` | Valor da BC do ICMS |
| 6 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 7 | `vICMS` | `vICMS` | Valor do ICMS |
| 8 | `vBCFCP` | `vBCFCP` | Valor da Base de cálculo do FCP. |
| 9 | `pFCP` | `pFCP` | Percentual de ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 10 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 11 | `modBCST` | `modBCST` | Modalidade de determinação da BC do ICMS ST: 0 – Preço tabelado ou máximo sugerido; 1 - Lista Negativa (valor); 2 - Lista Positiva (valor); 3 - Lista Neutra (valor); 4 - Margem Valor Agregado (%); 5 - Pauta (valor) 6-Valor da Operação; |
| 12 | `pMVAST` | `pMVAST` | Percentual da Margem de Valor Adicionado ICMS ST |
| 13 | `pRedBCST` | `pRedBCST` | Percentual de redução da BC ICMS ST |
| 14 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 15 | `pICMSST` | `pICMSST` | Alíquota do ICMS ST |
| 16 | `vICMSST` | `vICMSST` | Valor do ICMS ST |
| 17 | `vBCFCPST` | `vBCFCPST` | Valor da Base de cálculo do FCP retido por substituicao tributaria. |
| 18 | `pFCPST` | `pFCPST` | Percentual de FCP retido por substituição tributária. |
| 19 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |
| 20 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 21 | `motDesICMS` | `motDesICMS` | Motivo da desoneração do ICMS:3-Uso na agropecuária;9-Outros; 10=Deficiente Condutor (Convênio ICMS 38/12); 11=Deficiente Não Condutor (Convênio ICMS 38/12); 12-Fomento agropecuário |
| 22 | `vICMSSTDeson` | `vICMSSTDeson` | Valor do ICMS-ST desonerado. |
| 23 | `motDesICMSST` | `motDesICMSST` | Motivo da desoneração do ICMS-ST: 3-Uso na agropecuária; 9-Outros; 12-Fomento agropecuário. |

## N09_25 — NFe/infNFe/det/imposto/ICMS/ICMS70

```text
N09|orig|CST|modBC|pRedBC|vBC|pICMS|vICMS|vBCFCP|pFCP|vFCP|modBCST|pMVAST|pRedBCST|vBCST|pICMSST|vICMSST|vBCFCPST|pFCPST|vFCPST|vICMSDeson|motDesICMS|vICMSSTDeson|motDesICMSST|indDeduzDeson|
```

Segmento no arquivo: `N09`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS70`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`70`). |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `pRedBC` | `pRedBC` | Percentual de redução da BC |
| 5 | `vBC` | `vBC` | Valor da BC do ICMS |
| 6 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 7 | `vICMS` | `vICMS` | Valor do ICMS |
| 8 | `vBCFCP` | `vBCFCP` | Valor da Base de cálculo do FCP. |
| 9 | `pFCP` | `pFCP` | Percentual de ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 10 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 11 | `modBCST` | `modBCST` | Modalidade de determinação da BC do ICMS ST: 0 – Preço tabelado ou máximo sugerido; 1 - Lista Negativa (valor); 2 - Lista Positiva (valor); 3 - Lista Neutra (valor); 4 - Margem Valor Agregado (%); 5 - Pauta (valor) 6-Valor da Operação; |
| 12 | `pMVAST` | `pMVAST` | Percentual da Margem de Valor Adicionado ICMS ST |
| 13 | `pRedBCST` | `pRedBCST` | Percentual de redução da BC ICMS ST |
| 14 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 15 | `pICMSST` | `pICMSST` | Alíquota do ICMS ST |
| 16 | `vICMSST` | `vICMSST` | Valor do ICMS ST |
| 17 | `vBCFCPST` | `vBCFCPST` | Valor da Base de cálculo do FCP retido por substituicao tributaria. |
| 18 | `pFCPST` | `pFCPST` | Percentual de FCP retido por substituição tributária. |
| 19 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |
| 20 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 21 | `motDesICMS` | `motDesICMS` | Motivo da desoneração do ICMS:3-Uso na agropecuária;9-Outros; 10=Deficiente Condutor (Convênio ICMS 38/12); 11=Deficiente Não Condutor (Convênio ICMS 38/12); 12-Fomento agropecuário |
| 22 | `vICMSSTDeson` | `vICMSSTDeson` | Valor do ICMS-ST desonerado. |
| 23 | `motDesICMSST` | `motDesICMSST` | Motivo da desoneração do ICMS-ST: 3-Uso na agropecuária; 9-Outros; 12-Fomento agropecuário. |
| 24 | `indDeduzDeson` | `indDeduzDeson` | Indica se o valor do ICMS desonerado (vICMSDeson) deduz do valor do item (vProd): 0=Valor do ICMS desonerado (vICMSDeson) não deduz do valor do item (vProd) / total da NF-e; 1=Valor do ICMS desonerado (vICMSDeson) deduz do valor do item… |

## N10_22 — NFe/infNFe/det/imposto/ICMS/ICMS90

```text
N10|orig|CST|modBC|vBC|pRedBC|pICMS|vICMS|vBCFCP|pFCP|vFCP|modBCST|pMVAST|pRedBCST|vBCST|pICMSST|vICMSST|vBCFCPST|pFCPST|vFCPST|vICMSDeson|motDesICMS|
```

Segmento no arquivo: `N10`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS90`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`90`). |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `vBC` | `vBC` | Valor da BC do ICMS |
| 5 | `pRedBC` | `pRedBC` | Percentual de redução da BC |
| 6 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 7 | `vICMS` | `vICMS` | Valor do ICMS |
| 8 | `vBCFCP` | `vBCFCP` | Valor da Base de cálculo do FCP. |
| 9 | `pFCP` | `pFCP` | Percentual de ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 10 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 11 | `modBCST` | `modBCST` | Modalidade de determinação da BC do ICMS ST: 0 – Preço tabelado ou máximo sugerido; 1 - Lista Negativa (valor); 2 - Lista Positiva (valor); 3 - Lista Neutra (valor); 4 - Margem Valor Agregado (%); 5 - Pauta (valor) 6-Valor da Operação; |
| 12 | `pMVAST` | `pMVAST` | Percentual da Margem de Valor Adicionado ICMS ST |
| 13 | `pRedBCST` | `pRedBCST` | Percentual de redução da BC ICMS ST |
| 14 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 15 | `pICMSST` | `pICMSST` | Alíquota do ICMS ST |
| 16 | `vICMSST` | `vICMSST` | Valor do ICMS ST |
| 17 | `vBCFCPST` | `vBCFCPST` | Valor da Base de cálculo do FCP retido por substituicao tributaria. |
| 18 | `pFCPST` | `pFCPST` | Percentual de FCP retido por substituição tributária. |
| 19 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |
| 20 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 21 | `motDesICMS` | `motDesICMS` | Motivo da desoneração do ICMS:3-Uso na agropecuária;9-Outros; 10=Deficiente Condutor (Convênio ICMS 38/12); 11=Deficiente Não Condutor (Convênio ICMS 38/12); 12-Fomento agropecuário |

## N10_24 — NFe/infNFe/det/imposto/ICMS/ICMS90

```text
N10|orig|CST|modBC|vBC|pRedBC|pICMS|vICMS|vBCFCP|pFCP|vFCP|modBCST|pMVAST|pRedBCST|vBCST|pICMSST|vICMSST|vBCFCPST|pFCPST|vFCPST|vICMSDeson|motDesICMS|vICMSSTDeson|motDesICMSST|
```

Segmento no arquivo: `N10`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS90`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`90`). |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `vBC` | `vBC` | Valor da BC do ICMS |
| 5 | `pRedBC` | `pRedBC` | Percentual de redução da BC |
| 6 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 7 | `vICMS` | `vICMS` | Valor do ICMS |
| 8 | `vBCFCP` | `vBCFCP` | Valor da Base de cálculo do FCP. |
| 9 | `pFCP` | `pFCP` | Percentual de ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 10 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 11 | `modBCST` | `modBCST` | Modalidade de determinação da BC do ICMS ST: 0 – Preço tabelado ou máximo sugerido; 1 - Lista Negativa (valor); 2 - Lista Positiva (valor); 3 - Lista Neutra (valor); 4 - Margem Valor Agregado (%); 5 - Pauta (valor) 6-Valor da Operação; |
| 12 | `pMVAST` | `pMVAST` | Percentual da Margem de Valor Adicionado ICMS ST |
| 13 | `pRedBCST` | `pRedBCST` | Percentual de redução da BC ICMS ST |
| 14 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 15 | `pICMSST` | `pICMSST` | Alíquota do ICMS ST |
| 16 | `vICMSST` | `vICMSST` | Valor do ICMS ST |
| 17 | `vBCFCPST` | `vBCFCPST` | Valor da Base de cálculo do FCP retido por substituicao tributaria. |
| 18 | `pFCPST` | `pFCPST` | Percentual de FCP retido por substituição tributária. |
| 19 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |
| 20 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 21 | `motDesICMS` | `motDesICMS` | Motivo da desoneração do ICMS:3-Uso na agropecuária;9-Outros; 10=Deficiente Condutor (Convênio ICMS 38/12); 11=Deficiente Não Condutor (Convênio ICMS 38/12); 12-Fomento agropecuário |
| 22 | `vICMSSTDeson` | `vICMSSTDeson` | Valor do ICMS-ST desonerado. |
| 23 | `motDesICMSST` | `motDesICMSST` | Motivo da desoneração do ICMS-ST: 3-Uso na agropecuária; 9-Outros; 12-Fomento agropecuário. |

## N10_25 — NFe/infNFe/det/imposto/ICMS/ICMS90

```text
N10|orig|CST|modBC|vBC|pRedBC|pICMS|vICMS|vBCFCP|pFCP|vFCP|modBCST|pMVAST|pRedBCST|vBCST|pICMSST|vICMSST|vBCFCPST|pFCPST|vFCPST|vICMSDeson|motDesICMS|vICMSSTDeson|motDesICMSST|indDeduzDeson|
```

Segmento no arquivo: `N10`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS90`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`90`). |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `vBC` | `vBC` | Valor da BC do ICMS |
| 5 | `pRedBC` | `pRedBC` | Percentual de redução da BC |
| 6 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 7 | `vICMS` | `vICMS` | Valor do ICMS |
| 8 | `vBCFCP` | `vBCFCP` | Valor da Base de cálculo do FCP. |
| 9 | `pFCP` | `pFCP` | Percentual de ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 10 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 11 | `modBCST` | `modBCST` | Modalidade de determinação da BC do ICMS ST: 0 – Preço tabelado ou máximo sugerido; 1 - Lista Negativa (valor); 2 - Lista Positiva (valor); 3 - Lista Neutra (valor); 4 - Margem Valor Agregado (%); 5 - Pauta (valor) 6-Valor da Operação; |
| 12 | `pMVAST` | `pMVAST` | Percentual da Margem de Valor Adicionado ICMS ST |
| 13 | `pRedBCST` | `pRedBCST` | Percentual de redução da BC ICMS ST |
| 14 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 15 | `pICMSST` | `pICMSST` | Alíquota do ICMS ST |
| 16 | `vICMSST` | `vICMSST` | Valor do ICMS ST |
| 17 | `vBCFCPST` | `vBCFCPST` | Valor da Base de cálculo do FCP retido por substituicao tributaria. |
| 18 | `pFCPST` | `pFCPST` | Percentual de FCP retido por substituição tributária. |
| 19 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |
| 20 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 21 | `motDesICMS` | `motDesICMS` | Motivo da desoneração do ICMS:3-Uso na agropecuária;9-Outros; 10=Deficiente Condutor (Convênio ICMS 38/12); 11=Deficiente Não Condutor (Convênio ICMS 38/12); 12-Fomento agropecuário |
| 22 | `vICMSSTDeson` | `vICMSSTDeson` | Valor do ICMS-ST desonerado. |
| 23 | `motDesICMSST` | `motDesICMSST` | Motivo da desoneração do ICMS-ST: 3-Uso na agropecuária; 9-Outros; 12-Fomento agropecuário. |
| 24 | `indDeduzDeson` | `indDeduzDeson` | Indica se o valor do ICMS desonerado (vICMSDeson) deduz do valor do item (vProd): 0=Valor do ICMS desonerado (vICMSDeson) não deduz do valor do item (vProd) / total da NF-e; 1=Valor do ICMS desonerado (vICMSDeson) deduz do valor do item… |

## N10_32 — NFe/infNFe/det/imposto/ICMS/ICMS90

```text
N10|orig|CST|modBC|vBC|pRedBC|pICMS|vICMS|vBCFCP|pFCP|vFCP|modBCST|pMVAST|pRedBCST|vBCST|pICMSST|vICMSST|vBCFCPST|pFCPST|vFCPST|vICMSDeson|motDesICMS|vICMSSTDeson|motDesICMSST|indDeduzDeson|cBenefRBC|vICMSOp|pDif|vICMSDif|pFCPDif|vFCPDif|vFCPEfet|
```

Segmento no arquivo: `N10`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMS90`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS deste grupo (`90`). |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `vBC` | `vBC` | Valor da BC do ICMS |
| 5 | `pRedBC` | `pRedBC` | Percentual de redução da BC |
| 6 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 7 | `vICMS` | `vICMS` | Valor do ICMS |
| 8 | `vBCFCP` | `vBCFCP` | Valor da Base de cálculo do FCP. |
| 9 | `pFCP` | `pFCP` | Percentual de ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 10 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 11 | `modBCST` | `modBCST` | Modalidade de determinação da BC do ICMS ST: 0 – Preço tabelado ou máximo sugerido; 1 - Lista Negativa (valor); 2 - Lista Positiva (valor); 3 - Lista Neutra (valor); 4 - Margem Valor Agregado (%); 5 - Pauta (valor) 6-Valor da Operação; |
| 12 | `pMVAST` | `pMVAST` | Percentual da Margem de Valor Adicionado ICMS ST |
| 13 | `pRedBCST` | `pRedBCST` | Percentual de redução da BC ICMS ST |
| 14 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 15 | `pICMSST` | `pICMSST` | Alíquota do ICMS ST |
| 16 | `vICMSST` | `vICMSST` | Valor do ICMS ST |
| 17 | `vBCFCPST` | `vBCFCPST` | Valor da Base de cálculo do FCP retido por substituicao tributaria. |
| 18 | `pFCPST` | `pFCPST` | Percentual de FCP retido por substituição tributária. |
| 19 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |
| 20 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 21 | `motDesICMS` | `motDesICMS` | Motivo da desoneração do ICMS:3-Uso na agropecuária;9-Outros; 10=Deficiente Condutor (Convênio ICMS 38/12); 11=Deficiente Não Condutor (Convênio ICMS 38/12); 12-Fomento agropecuário |
| 22 | `vICMSSTDeson` | `vICMSSTDeson` | Valor do ICMS-ST desonerado. |
| 23 | `motDesICMSST` | `motDesICMSST` | Motivo da desoneração do ICMS-ST: 3-Uso na agropecuária; 9-Outros; 12-Fomento agropecuário. |
| 24 | `indDeduzDeson` | `indDeduzDeson` | Indica se o valor do ICMS desonerado (vICMSDeson) deduz do valor do item (vProd): 0=Valor do ICMS desonerado (vICMSDeson) não deduz do valor do item (vProd) / total da NF-e; 1=Valor do ICMS desonerado (vICMSDeson) deduz do valor do item… |
| 25 | `cBenefRBC` | `cBenefRBC` | Código de Benefício Fiscal na UF aplicado ao item quando houver RBC. |
| 26 | `vICMSOp` | `vICMSOp` | Valor do ICMS da Operação |
| 27 | `pDif` | `pDif` | Percentual do diferemento |
| 28 | `vICMSDif` | `vICMSDif` | Valor do ICMS da diferido |
| 29 | `pFCPDif` | `pFCPDif` | Percentual do diferimento do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 30 | `vFCPDif` | `vFCPDif` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP) diferido. |
| 31 | `vFCPEfet` | `vFCPEfet` | Valor efetivo do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |

## N10A_400_16 — NFe/infNFe/det/imposto/ICMS/ICMSPart

```text
N10a|orig|CST|modBC|vBC|pRedBC|pICMS|vICMS|modBCST|pMVAST|pRedBCST|vBCST|pICMSST|vICMSST|pBCOp|UFST|
```

Segmento no arquivo: `N10a`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMSPart`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS. |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `vBC` | `vBC` | Valor da BC do ICMS |
| 5 | `pRedBC` | `pRedBC` | Percentual de redução da BC |
| 6 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 7 | `vICMS` | `vICMS` | Valor do ICMS |
| 8 | `modBCST` | `modBCST` | Modalidade de determinação da BC do ICMS ST: 0 – Preço tabelado ou máximo sugerido; 1 - Lista Negativa (valor); 2 - Lista Positiva (valor); 3 - Lista Neutra (valor); 4 - Margem Valor Agregado (%); 5 - Pauta (valor) 6-Valor da Operação; |
| 9 | `pMVAST` | `pMVAST` | Percentual da Margem de Valor Adicionado ICMS ST |
| 10 | `pRedBCST` | `pRedBCST` | Percentual de redução da BC ICMS ST |
| 11 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 12 | `pICMSST` | `pICMSST` | Alíquota do ICMS ST |
| 13 | `vICMSST` | `vICMSST` | Valor do ICMS ST |
| 14 | `pBCOp` | `pBCOp` | Percentual para determinação do valor da Base de Cálculo da operação própria. |
| 15 | `UFST` | `UFST` | Sigla da UF para qual é devido o ICMS ST da operação. |

## N10A_400_19 — NFe/infNFe/det/imposto/ICMS/ICMSPart

```text
N10a|orig|CST|modBC|vBC|pRedBC|pICMS|vICMS|modBCST|pMVAST|pRedBCST|vBCST|pICMSST|vICMSST|vBCFCPST|pFCPST|vFCPST|pBCOp|UFST|
```

Segmento no arquivo: `N10a`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMSPart`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS. |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `vBC` | `vBC` | Valor da BC do ICMS |
| 5 | `pRedBC` | `pRedBC` | Percentual de redução da BC |
| 6 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 7 | `vICMS` | `vICMS` | Valor do ICMS |
| 8 | `modBCST` | `modBCST` | Modalidade de determinação da BC do ICMS ST: 0 – Preço tabelado ou máximo sugerido; 1 - Lista Negativa (valor); 2 - Lista Positiva (valor); 3 - Lista Neutra (valor); 4 - Margem Valor Agregado (%); 5 - Pauta (valor) 6-Valor da Operação; |
| 9 | `pMVAST` | `pMVAST` | Percentual da Margem de Valor Adicionado ICMS ST |
| 10 | `pRedBCST` | `pRedBCST` | Percentual de redução da BC ICMS ST |
| 11 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 12 | `pICMSST` | `pICMSST` | Alíquota do ICMS ST |
| 13 | `vICMSST` | `vICMSST` | Valor do ICMS ST |
| 14 | `vBCFCPST` | `vBCFCPST` | Valor da Base de cálculo do FCP retido por substituicao tributaria. |
| 15 | `pFCPST` | `pFCPST` | Percentual de FCP retido por substituição tributária. |
| 16 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |
| 17 | `pBCOp` | `pBCOp` | Percentual para determinação do valor da Base de Cálculo da operação própria. |
| 18 | `UFST` | `UFST` | Sigla da UF para qual é devido o ICMS ST da operação. |

## N10B — NFe/infNFe/det/imposto/ICMS/ICMSST

```text
N10b|orig|CST|vBCSTRet|vICMSSTRet|vBCSTDest|vICMSSTDest|
```

Segmento no arquivo: `N10b`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMSST`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS. |
| 3 | `vBCSTRet` | `vBCSTRet` | Valor da BC do ICMS ST retido anteriormente |
| 4 | `vICMSSTRet` | `vICMSSTRet` | Valor do ICMS ST retido anteriormente |
| 5 | `vBCSTDest` | `vBCSTDest` | Informar o valor da BC do ICMS ST da UF destino |
| 6 | `vICMSSTDest` | `vICMSSTDest` | Informar o valor da BC do ICMS ST da UF destino (v2.0) |

## N10B_16 — NFe/infNFe/det/imposto/ICMS/ICMSST

```text
N10b|orig|CST|vBCSTRet|pST|vICMSSubstituto|vICMSSTRet|vBCFCPSTRet|pFCPSTRet|vFCPSTRet|vBCSTDest|vICMSSTDest|pRedBCEfet|vBCEfet|pICMSEfet|vICMSEfet|
```

Segmento no arquivo: `N10b`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMSST`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CST` | `CST` | Código de situação tributária do ICMS. |
| 3 | `vBCSTRet` | `vBCSTRet` | Valor da BC do ICMS ST retido anteriormente |
| 4 | `pST` | `pST` | Aliquota suportada pelo consumidor final. |
| 5 | `vICMSSubstituto` | `vICMSSubstituto` | Valor do ICMS Próprio do Substituto cobrado em operação anterior |
| 6 | `vICMSSTRet` | `vICMSSTRet` | Valor do ICMS ST retido anteriormente |
| 7 | `vBCFCPSTRet` | `vBCFCPSTRet` | Valor da Base de cálculo do FCP retido anteriormente por ST. |
| 8 | `pFCPSTRet` | `pFCPSTRet` | Percentual de FCP retido anteriormente por substituição tributária. |
| 9 | `vFCPSTRet` | `vFCPSTRet` | Valor do FCP retido por substituição tributária. |
| 10 | `vBCSTDest` | `vBCSTDest` | Informar o valor da BC do ICMS ST da UF destino |
| 11 | `vICMSSTDest` | `vICMSSTDest` | Informar o valor da BC do ICMS ST da UF destino (v2.0) |
| 12 | `pRedBCEfet` | `pRedBCEfet` | Percentual de redução da base de cálculo efetiva. |
| 13 | `vBCEfet` | `vBCEfet` | Valor da base de cálculo efetiva. |
| 14 | `pICMSEfet` | `pICMSEfet` | Alíquota do ICMS efetiva. |
| 15 | `vICMSEfet` | `vICMSEfet` | Valor do ICMS efetivo. |

## N10C — NFe/infNFe/det/imposto/ICMS/ICMSSN101

```text
N10c|orig|CSOSN|pCredSN|vCredICMSSN|
```

Segmento no arquivo: `N10c`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMSSN101`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CSOSN` | `CSOSN` | 101- Tributada pelo Simples Nacional com permissão de crédito. |
| 3 | `pCredSN` | `pCredSN` | Alíquota aplicável de cálculo do crédito (Simples Nacional). |
| 4 | `vCredICMSSN` | `vCredICMSSN` | Valor crédito do ICMS que pode ser aproveitado nos termos do art. |

## N10D — NFe/infNFe/det/imposto/ICMS/ICMSSN102

```text
N10d|orig|CSOSN|
```

Segmento no arquivo: `N10d`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMSSN102`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CSOSN` | `CSOSN` | 101- Tributada pelo Simples Nacional com permissão de crédito. |

## N10E_400 — NFe/infNFe/det/imposto/ICMS/ICMSSN201

```text
N10e|orig|CSOSN|modBCST|pMVAST|pRedBCST|vBCST|pICMSST|vICMSST|vBCFCPST|pFCPST|vFCPST|pCredSN|vCredICMSSN|
```

Segmento no arquivo: `N10e`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMSSN201`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CSOSN` | `CSOSN` | 101- Tributada pelo Simples Nacional com permissão de crédito. |
| 3 | `modBCST` | `modBCST` | Modalidade de determinação da BC do ICMS ST: 0 – Preço tabelado ou máximo sugerido; 1 - Lista Negativa (valor); 2 - Lista Positiva (valor); 3 - Lista Neutra (valor); 4 - Margem Valor Agregado (%); 5 - Pauta (valor) 6-Valor da Operação; |
| 4 | `pMVAST` | `pMVAST` | Percentual da Margem de Valor Adicionado ICMS ST |
| 5 | `pRedBCST` | `pRedBCST` | Percentual de redução da BC ICMS ST |
| 6 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 7 | `pICMSST` | `pICMSST` | Alíquota do ICMS ST |
| 8 | `vICMSST` | `vICMSST` | Valor do ICMS ST |
| 9 | `vBCFCPST` | `vBCFCPST` | Valor da Base de cálculo do FCP retido por substituicao tributaria. |
| 10 | `pFCPST` | `pFCPST` | Percentual de FCP retido por substituição tributária. |
| 11 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |
| 12 | `pCredSN` | `pCredSN` | Alíquota aplicável de cálculo do crédito (Simples Nacional). |
| 13 | `vCredICMSSN` | `vCredICMSSN` | Valor crédito do ICMS que pode ser aproveitado nos termos do art. |

## N10F_400 — NFe/infNFe/det/imposto/ICMS/ICMSSN202

```text
N10f|orig|CSOSN|modBCST|pMVAST|pRedBCST|vBCST|pICMSST|vICMSST|vBCFCPST|pFCPST|vFCPST|
```

Segmento no arquivo: `N10f`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMSSN202`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CSOSN` | `CSOSN` | 101- Tributada pelo Simples Nacional com permissão de crédito. |
| 3 | `modBCST` | `modBCST` | Modalidade de determinação da BC do ICMS ST: 0 – Preço tabelado ou máximo sugerido; 1 - Lista Negativa (valor); 2 - Lista Positiva (valor); 3 - Lista Neutra (valor); 4 - Margem Valor Agregado (%); 5 - Pauta (valor) 6-Valor da Operação; |
| 4 | `pMVAST` | `pMVAST` | Percentual da Margem de Valor Adicionado ICMS ST |
| 5 | `pRedBCST` | `pRedBCST` | Percentual de redução da BC ICMS ST |
| 6 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 7 | `pICMSST` | `pICMSST` | Alíquota do ICMS ST |
| 8 | `vICMSST` | `vICMSST` | Valor do ICMS ST |
| 9 | `vBCFCPST` | `vBCFCPST` | Valor da Base de cálculo do FCP retido por substituicao tributaria. |
| 10 | `pFCPST` | `pFCPST` | Percentual de FCP retido por substituição tributária. |
| 11 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |

## N10G_400_5 — NFe/infNFe/det/imposto/ICMS/ICMSSN500

```text
N10g|orig|CSOSN|vBCSTRet|vICMSSTRet|
```

Segmento no arquivo: `N10g`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMSSN500`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CSOSN` | `CSOSN` | 101- Tributada pelo Simples Nacional com permissão de crédito. |
| 3 | `vBCSTRet` | `vBCSTRet` | Valor da BC do ICMS ST retido anteriormente |
| 4 | `vICMSSTRet` | `vICMSSTRet` | Valor do ICMS ST retido anteriormente |

## N10G_400_9 — NFe/infNFe/det/imposto/ICMS/ICMSSN500

```text
N10g|orig|CSOSN|vBCSTRet|pST|vICMSSTRet|vBCFCPSTRet|pFCPSTRet|vFCPSTRet|
```

Segmento no arquivo: `N10g`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMSSN500`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CSOSN` | `CSOSN` | 101- Tributada pelo Simples Nacional com permissão de crédito. |
| 3 | `vBCSTRet` | `vBCSTRet` | Valor da BC do ICMS ST retido anteriormente |
| 4 | `pST` | `pST` | Aliquota suportada pelo consumidor final. |
| 5 | `vICMSSTRet` | `vICMSSTRet` | Valor do ICMS ST retido anteriormente |
| 6 | `vBCFCPSTRet` | `vBCFCPSTRet` | Valor da Base de cálculo do FCP retido anteriormente por ST. |
| 7 | `pFCPSTRet` | `pFCPSTRet` | Percentual de FCP retido anteriormente por substituição tributária. |
| 8 | `vFCPSTRet` | `vFCPSTRet` | Valor do FCP retido por substituição tributária. |

## N10G_400_10 — NFe/infNFe/det/imposto/ICMS/ICMSSN500

```text
N10g|orig|CSOSN|vBCSTRet|pST|vICMSSubstituto|vICMSSTRet|vBCFCPSTRet|pFCPSTRet|vFCPSTRet|
```

Segmento no arquivo: `N10g`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMSSN500`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CSOSN` | `CSOSN` | 101- Tributada pelo Simples Nacional com permissão de crédito. |
| 3 | `vBCSTRet` | `vBCSTRet` | Valor da BC do ICMS ST retido anteriormente |
| 4 | `pST` | `pST` | Aliquota suportada pelo consumidor final. |
| 5 | `vICMSSubstituto` | `vICMSSubstituto` | Valor do ICMS Próprio do Substituto cobrado em operação anterior |
| 6 | `vICMSSTRet` | `vICMSSTRet` | Valor do ICMS ST retido anteriormente |
| 7 | `vBCFCPSTRet` | `vBCFCPSTRet` | Valor da Base de cálculo do FCP retido anteriormente por ST. |
| 8 | `pFCPSTRet` | `pFCPSTRet` | Percentual de FCP retido anteriormente por substituição tributária. |
| 9 | `vFCPSTRet` | `vFCPSTRet` | Valor do FCP retido por substituição tributária. |

## N10G_400_13 — NFe/infNFe/det/imposto/ICMS/ICMSSN500

```text
N10g|orig|CSOSN|vBCSTRet|pST|vICMSSTRet|vBCFCPSTRet|pFCPSTRet|vFCPSTRet|pRedBCEfet|vBCEfet|pICMSEfet|vICMSEfet|
```

Segmento no arquivo: `N10g`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMSSN500`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CSOSN` | `CSOSN` | 101- Tributada pelo Simples Nacional com permissão de crédito. |
| 3 | `vBCSTRet` | `vBCSTRet` | Valor da BC do ICMS ST retido anteriormente |
| 4 | `pST` | `pST` | Aliquota suportada pelo consumidor final. |
| 5 | `vICMSSTRet` | `vICMSSTRet` | Valor do ICMS ST retido anteriormente |
| 6 | `vBCFCPSTRet` | `vBCFCPSTRet` | Valor da Base de cálculo do FCP retido anteriormente por ST. |
| 7 | `pFCPSTRet` | `pFCPSTRet` | Percentual de FCP retido anteriormente por substituição tributária. |
| 8 | `vFCPSTRet` | `vFCPSTRet` | Valor do FCP retido por substituição tributária. |
| 9 | `pRedBCEfet` | `pRedBCEfet` | Percentual de redução da base de cálculo efetiva. |
| 10 | `vBCEfet` | `vBCEfet` | Valor da base de cálculo efetiva. |
| 11 | `pICMSEfet` | `pICMSEfet` | Alíquota do ICMS efetiva. |
| 12 | `vICMSEfet` | `vICMSEfet` | Valor do ICMS efetivo. |

## N10G_400_14 — NFe/infNFe/det/imposto/ICMS/ICMSSN500

```text
N10g|orig|CSOSN|vBCSTRet|pST|vICMSSubstituto|vICMSSTRet|vBCFCPSTRet|pFCPSTRet|vFCPSTRet|pRedBCEfet|vBCEfet|pICMSEfet|vICMSEfet|
```

Segmento no arquivo: `N10g`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMSSN500`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CSOSN` | `CSOSN` | 101- Tributada pelo Simples Nacional com permissão de crédito. |
| 3 | `vBCSTRet` | `vBCSTRet` | Valor da BC do ICMS ST retido anteriormente |
| 4 | `pST` | `pST` | Aliquota suportada pelo consumidor final. |
| 5 | `vICMSSubstituto` | `vICMSSubstituto` | Valor do ICMS Próprio do Substituto cobrado em operação anterior |
| 6 | `vICMSSTRet` | `vICMSSTRet` | Valor do ICMS ST retido anteriormente |
| 7 | `vBCFCPSTRet` | `vBCFCPSTRet` | Valor da Base de cálculo do FCP retido anteriormente por ST. |
| 8 | `pFCPSTRet` | `pFCPSTRet` | Percentual de FCP retido anteriormente por substituição tributária. |
| 9 | `vFCPSTRet` | `vFCPSTRet` | Valor do FCP retido por substituição tributária. |
| 10 | `pRedBCEfet` | `pRedBCEfet` | Percentual de redução da base de cálculo efetiva. |
| 11 | `vBCEfet` | `vBCEfet` | Valor da base de cálculo efetiva. |
| 12 | `pICMSEfet` | `pICMSEfet` | Alíquota do ICMS efetiva. |
| 13 | `vICMSEfet` | `vICMSEfet` | Valor do ICMS efetivo. |

## N10H_400 — NFe/infNFe/det/imposto/ICMS/ICMSSN900

```text
N10h|orig|CSOSN|modBC|vBC|pRedBC|pICMS|vICMS|modBCST|pMVAST|pRedBCST|vBCST|pICMSST|vICMSST|vBCFCPST|pFCPST|vFCPST|pCredSN|vCredICMSSN|
```

Segmento no arquivo: `N10h`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMSSN900`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `orig` | `orig` | origem da mercadoria: 0 - Nacional 1 - Estrangeira - Importação direta 2 - Estrangeira - Adquirida no mercado interno |
| 2 | `CSOSN` | `CSOSN` | 101- Tributada pelo Simples Nacional com permissão de crédito. |
| 3 | `modBC` | `modBC` | Modalidade de determinação da BC do ICMS: 0 - Margem Valor Agregado (%); 1 - Pauta (valor); 2 - Preço Tabelado Máximo (valor); 3 - Valor da Operação. |
| 4 | `vBC` | `vBC` | Valor da BC do ICMS |
| 5 | `pRedBC` | `pRedBC` | Percentual de redução da BC |
| 6 | `pICMS` | `pICMS` | Alíquota do ICMS |
| 7 | `vICMS` | `vICMS` | Valor do ICMS |
| 8 | `modBCST` | `modBCST` | Modalidade de determinação da BC do ICMS ST: 0 – Preço tabelado ou máximo sugerido; 1 - Lista Negativa (valor); 2 - Lista Positiva (valor); 3 - Lista Neutra (valor); 4 - Margem Valor Agregado (%); 5 - Pauta (valor) 6-Valor da Operação; |
| 9 | `pMVAST` | `pMVAST` | Percentual da Margem de Valor Adicionado ICMS ST |
| 10 | `pRedBCST` | `pRedBCST` | Percentual de redução da BC ICMS ST |
| 11 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 12 | `pICMSST` | `pICMSST` | Alíquota do ICMS ST |
| 13 | `vICMSST` | `vICMSST` | Valor do ICMS ST |
| 14 | `vBCFCPST` | `vBCFCPST` | Valor da Base de cálculo do FCP retido por substituicao tributaria. |
| 15 | `pFCPST` | `pFCPST` | Percentual de FCP retido por substituição tributária. |
| 16 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |
| 17 | `pCredSN` | `pCredSN` | Alíquota aplicável de cálculo do crédito (Simples Nacional). |
| 18 | `vCredICMSSN` | `vCredICMSSN` | Valor crédito do ICMS que pode ser aproveitado nos termos do art. |

## NB01 — NFe/infNFe/det/imposto/ICMS/ICMSPrevistoPagtoAntecip

```text
NB01|vICMSPrevisto|
```

Segmento no arquivo: `NB01`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMS/ICMSPrevistoPagtoAntecip`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vICMSPrevisto` | `vICMSPrevisto` | Valor do ICMS que incidirá no momento do fornecimento futuro |

## NA_400 — NFe/infNFe/det/imposto/ICMSUFDest

```text
NA|vBCUFDest|vBCFCPUFDest|pFCPUFDest|pICMSUFDest|pICMSInter|pICMSInterPart|vFCPUFDest|vICMSUFDest|vICMSUFRemet|
```

Segmento no arquivo: `NA`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ICMSUFDest`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBCUFDest` | `vBCUFDest` | Valor da Base de Cálculo do ICMS na UF do destinatário. |
| 2 | `vBCFCPUFDest` | `vBCFCPUFDest` | Valor da Base de Cálculo do FCP na UF do destinatário. |
| 3 | `pFCPUFDest` | `pFCPUFDest` | Percentual adicional inserido na alíquota interna da UF de destino, relativo ao Fundo de Combate à Pobreza (FCP) naquela UF. |
| 4 | `pICMSUFDest` | `pICMSUFDest` | Alíquota adotada nas operações internas na UF do destinatário para o produto / mercadoria. |
| 5 | `pICMSInter` | `pICMSInter` | Alíquota interestadual das UF envolvidas: - 4% alíquota interestadual para produtos importados; - 7% para os Estados de origem do Sul e Sudeste (exceto ES), destinado para os Estados do Norte e Nordeste ou ES; - 12% para os demais casos. |
| 6 | `pICMSInterPart` | `pICMSInterPart` | Percentual de partilha para a UF do destinatário: - 40% em 2016; - 60% em 2017; - 80% em 2018; - 100% a partir de 2019. |
| 7 | `vFCPUFDest` | `vFCPUFDest` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP) da UF de destino. |
| 8 | `vICMSUFDest` | `vICMSUFDest` | Valor do ICMS de partilha para a UF do destinatário. |
| 9 | `vICMSUFRemet` | `vICMSUFRemet` | Valor do ICMS de partilha para a UF do remetente. |

## O_400 — NFe/infNFe/det/imposto/IPI

```text
O|CNPJProd|cSelo|qSelo|cEnq|
```

Segmento no arquivo: `O`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IPI`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CNPJProd` | `CNPJProd` | CNPJ do produtor da mercadoria, quando diferente do emitente. |
| 2 | `cSelo` | `cSelo` | Código do selo de controle do IPI |
| 3 | `qSelo` | `qSelo` | Quantidade de selo de controle do IPI |
| 4 | `cEnq` | `cEnq` | Código de Enquadramento Legal do IPI (tabela a ser criada pela RFB) |

## O07 — NFe/infNFe/det/imposto/IPI

```text
O07|CST|vIPI|
```

Segmento no arquivo: `O07`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IPI`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CST` | `CST` | Código de situação tributária do IPI. |
| 2 | `vIPI` | `vIPI` | Valor Total do IPI |

## O08 — NFe/infNFe/det/imposto/IPI

```text
O08|CST|
```

Segmento no arquivo: `O08`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IPI`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CST` | `CST` | Código de situação tributária do IPI. |

## O10 — NFe/infNFe/det/imposto/IPI

```text
O10|vBC|pIPI|
```

Segmento no arquivo: `O10`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IPI`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBC` | `vBC` | Valor da BC do ICMS |
| 2 | `pIPI` | `pIPI` | Alíquota do IPI |

## O11_400 — NFe/infNFe/det/imposto/IPI

```text
O11|qUnid|vUnid|vIPI|
```

Segmento no arquivo: `O11`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IPI`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qUnid` | `qUnid` | Quantidade total na unidade padrão para tributação |
| 2 | `vUnid` | `vUnid` | Valor por Unidade Tributável. |
| 3 | `vIPI` | `vIPI` | Valor Total do IPI |

## P — NFe/infNFe/det/imposto/II

```text
P|vBC|vDespAdu|vII|vIOF|
```

Segmento no arquivo: `P`. Grupo XML relacionado: `NFe/infNFe/det/imposto/II`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBC` | `vBC` | Valor da BC do ICMS |
| 2 | `vDespAdu` | `vDespAdu` | Valor das despesas aduaneiras |
| 3 | `vII` | `vII` | Valor do Imposto de Importação |
| 4 | `vIOF` | `vIOF` | Valor do Imposto sobre Operações Financeiras |

## Q02 — NFe/infNFe/det/imposto/PIS

```text
Q02|CST|VBC|PPIS|VPIS|
```

Segmento no arquivo: `Q02`. Grupo XML relacionado: `NFe/infNFe/det/imposto/PIS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CST` | `CST` | Código de situação tributária do PIS. |
| 2 | `VBC` | `vBC` | Valor da BC do ICMS |
| 3 | `PPIS` | `pPIS` | Alíquota do PIS (em percentual) |
| 4 | `VPIS` | `vPIS` | Valor do PIS |

## Q03 — NFe/infNFe/det/imposto/PIS

```text
Q03|CST|QBCProd|VAliqProd|VPIS|
```

Segmento no arquivo: `Q03`. Grupo XML relacionado: `NFe/infNFe/det/imposto/PIS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CST` | `CST` | Código de situação tributária do PIS. |
| 2 | `QBCProd` | `qBCProd` | BC do CIDE ( Quantidade comercializada) |
| 3 | `VAliqProd` | `vAliqProd` | Alíquota do CIDE (em reais) |
| 4 | `VPIS` | `vPIS` | Valor do PIS |

## Q04 — NFe/infNFe/det/imposto/PIS

```text
Q04|CST|
```

Segmento no arquivo: `Q04`. Grupo XML relacionado: `NFe/infNFe/det/imposto/PIS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CST` | `CST` | Código de situação tributária do PIS. |

## Q05 — NFe/infNFe/det/imposto/PIS

```text
Q05|CST|vPIS|
```

Segmento no arquivo: `Q05`. Grupo XML relacionado: `NFe/infNFe/det/imposto/PIS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CST` | `CST` | Código de situação tributária do PIS. |
| 2 | `vPIS` | `vPIS` | Valor do PIS |

## Q07_400 — NFe/infNFe/det/imposto/PIS

```text
Q07|vBC|pPIS|vPIS|
```

Segmento no arquivo: `Q07`. Grupo XML relacionado: `NFe/infNFe/det/imposto/PIS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBC` | `vBC` | Valor da BC do ICMS |
| 2 | `pPIS` | `pPIS` | Alíquota do PIS (em percentual) |
| 3 | `vPIS` | `vPIS` | Valor do PIS |

## Q10 — NFe/infNFe/det/imposto/PIS

```text
Q10|qBCProd|vAliqProd|
```

Segmento no arquivo: `Q10`. Grupo XML relacionado: `NFe/infNFe/det/imposto/PIS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qBCProd` | `qBCProd` | BC do CIDE ( Quantidade comercializada) |
| 2 | `vAliqProd` | `vAliqProd` | Alíquota do CIDE (em reais) |

## R — NFe/infNFe/det/imposto/PISST

```text
R|vPIS|
```

Segmento no arquivo: `R`. Grupo XML relacionado: `NFe/infNFe/det/imposto/PISST`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vPIS` | `vPIS` | Valor do PIS |

## R02 — NFe/infNFe/det/imposto/PISST

```text
R02|vBC|pPIS|
```

Segmento no arquivo: `R02`. Grupo XML relacionado: `NFe/infNFe/det/imposto/PISST`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBC` | `vBC` | Valor da BC do ICMS |
| 2 | `pPIS` | `pPIS` | Alíquota do PIS (em percentual) |

## R04_4 — NFe/infNFe/det/imposto/PISST

```text
R04|qBCProd|vAliqProd|vPIS|
```

Segmento no arquivo: `R04`. Grupo XML relacionado: `NFe/infNFe/det/imposto/PISST`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qBCProd` | `qBCProd` | BC do CIDE ( Quantidade comercializada) |
| 2 | `vAliqProd` | `vAliqProd` | Alíquota do CIDE (em reais) |
| 3 | `vPIS` | `vPIS` | Valor do PIS |

## R04_5 — NFe/infNFe/det/imposto/PISST

```text
R04|qBCProd|vAliqProd|vPIS|indSomaPISST|
```

Segmento no arquivo: `R04`. Grupo XML relacionado: `NFe/infNFe/det/imposto/PISST`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qBCProd` | `qBCProd` | BC do CIDE ( Quantidade comercializada) |
| 2 | `vAliqProd` | `vAliqProd` | Alíquota do CIDE (em reais) |
| 3 | `vPIS` | `vPIS` | Valor do PIS |
| 4 | `indSomaPISST` | `indSomaPISST` | Indica se o valor do PISST compõe o valor total da NF-e |

## S02 — NFe/infNFe/det/imposto/COFINS

```text
S02|CST|vBC|pCOFINS|vCOFINS|
```

Segmento no arquivo: `S02`. Grupo XML relacionado: `NFe/infNFe/det/imposto/COFINS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CST` | `CST` | Código de situação tributária do COFINS. |
| 2 | `vBC` | `vBC` | Valor da BC do ICMS |
| 3 | `pCOFINS` | `pCOFINS` | Alíquota do COFINS (em percentual) |
| 4 | `vCOFINS` | `vCOFINS` | Valor do COFINS |

## S03 — NFe/infNFe/det/imposto/COFINS

```text
S03|CST|QBCProd|VAliqProd|VCOFINS|
```

Segmento no arquivo: `S03`. Grupo XML relacionado: `NFe/infNFe/det/imposto/COFINS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CST` | `CST` | Código de situação tributária do COFINS. |
| 2 | `QBCProd` | `qBCProd` | BC do CIDE ( Quantidade comercializada) |
| 3 | `VAliqProd` | `vAliqProd` | Alíquota do CIDE (em reais) |
| 4 | `VCOFINS` | `vCOFINS` | Valor do COFINS |

## S04 — NFe/infNFe/det/imposto/COFINS

```text
S04|CST|
```

Segmento no arquivo: `S04`. Grupo XML relacionado: `NFe/infNFe/det/imposto/COFINS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CST` | `CST` | Código de situação tributária do COFINS. |

## S05 — NFe/infNFe/det/imposto/COFINS

```text
S05|CST|VCOFINS|
```

Segmento no arquivo: `S05`. Grupo XML relacionado: `NFe/infNFe/det/imposto/COFINS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CST` | `CST` | Código de situação tributária do COFINS. |
| 2 | `VCOFINS` | `vCOFINS` | Valor do COFINS |

## S07 — NFe/infNFe/det/imposto/COFINS

```text
S07|VBC|PCOFINS|
```

Segmento no arquivo: `S07`. Grupo XML relacionado: `NFe/infNFe/det/imposto/COFINS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `VBC` | `vBC` | Valor da BC do ICMS |
| 2 | `PCOFINS` | `pCOFINS` | Alíquota do COFINS (em percentual) |

## S09 — NFe/infNFe/det/imposto/COFINS

```text
S09|QBCProd|VAliqProd|
```

Segmento no arquivo: `S09`. Grupo XML relacionado: `NFe/infNFe/det/imposto/COFINS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `QBCProd` | `qBCProd` | BC do CIDE ( Quantidade comercializada) |
| 2 | `VAliqProd` | `vAliqProd` | Alíquota do CIDE (em reais) |

## T — NFe/infNFe/det/imposto/COFINSST

```text
T|VCOFINS|
```

Segmento no arquivo: `T`. Grupo XML relacionado: `NFe/infNFe/det/imposto/COFINSST`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `VCOFINS` | `vCOFINS` | Valor do COFINS |

## T02 — NFe/infNFe/det/imposto/COFINSST

```text
T02|VBC|PCOFINS|
```

Segmento no arquivo: `T02`. Grupo XML relacionado: `NFe/infNFe/det/imposto/COFINSST`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `VBC` | `vBC` | Valor da BC do ICMS |
| 2 | `PCOFINS` | `pCOFINS` | Alíquota do COFINS (em percentual) |

## T04_4 — NFe/infNFe/det/imposto/COFINSST

```text
T04|QBCProd|VAliqProd|vCOFINS|
```

Segmento no arquivo: `T04`. Grupo XML relacionado: `NFe/infNFe/det/imposto/COFINSST`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `QBCProd` | `qBCProd` | BC do CIDE ( Quantidade comercializada) |
| 2 | `VAliqProd` | `vAliqProd` | Alíquota do CIDE (em reais) |
| 3 | `vCOFINS` | `vCOFINS` | Valor do COFINS |

## T04_5 — NFe/infNFe/det/imposto/COFINSST

```text
T04|QBCProd|VAliqProd|vCOFINS|indSomaCOFINSST|
```

Segmento no arquivo: `T04`. Grupo XML relacionado: `NFe/infNFe/det/imposto/COFINSST`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `QBCProd` | `qBCProd` | BC do CIDE ( Quantidade comercializada) |
| 2 | `VAliqProd` | `vAliqProd` | Alíquota do CIDE (em reais) |
| 3 | `vCOFINS` | `vCOFINS` | Valor do COFINS |
| 4 | `indSomaCOFINSST` | `indSomaCOFINSST` | Indica se o valor da COFINS ST compõe o valor total da NFe |

## U_400 — NFe/infNFe/det/imposto/ISSQN

```text
U|VBC|VAliq|VISSQN|CMunFG|CListServ|vDeducao|vOutro|vDescIncond|vDescCond|vISSRet|indISS|cServico|cMun|cPais|nProcesso|indIncentivo|
```

Segmento no arquivo: `U`. Grupo XML relacionado: `NFe/infNFe/det/imposto/ISSQN`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `VBC` | `vBC` | Valor da BC do ICMS |
| 2 | `VAliq` | `vAliq` | Alíquota do ISSQN |
| 3 | `VISSQN` | `vISSQN` | Valor da do ISSQN |
| 4 | `CMunFG` | `cMunFG` | Código do Município de Ocorrência do Fato Gerador (utilizar a tabela do IBGE) |
| 5 | `CListServ` | `cListServ` | Informar o Item da lista de serviços da LC 116/03 em que se classifica o serviço. |
| 6 | `vDeducao` | `vDeducao` | Valor dedução para redução da base de cálculo |
| 7 | `vOutro` | `vOutro` | Outras despesas acessórias |
| 8 | `vDescIncond` | `vDescIncond` | Valor desconto incondicionado |
| 9 | `vDescCond` | `vDescCond` | Valor desconto condicionado |
| 10 | `vISSRet` | `vISSRet` | Valor Retenção ISS |
| 11 | `indISS` | `indISS` | Exibilidade do ISS:1-Exigível;2-Não incidente;3-Isenção;4-Exportação;5-Imunidade;6-Exig.Susp. |
| 12 | `cServico` | `cServico` | Código do serviço prestado dentro do município |
| 13 | `cMun` | `cMun` | Código do Município de Incidência do Imposto |
| 14 | `cPais` | `cPais` | Código de Pais |
| 15 | `nProcesso` | `nProcesso` | Número do Processo administrativo ou judicial de suspenção do processo |
| 16 | `indIncentivo` | `indIncentivo` | Indicador de Incentivo Fiscal. |

## UA — NFe/infNFe/det/impostoDevol

```text
UA|pDevol|vIPIDevol|
```

Segmento no arquivo: `UA`. Grupo XML relacionado: `NFe/infNFe/det/impostoDevol`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `pDevol` | `pDevol` | Percentual de mercadoria devolvida |
| 2 | `vIPIDevol` | `vIPIDevol` | Valor do IPI devolvido |

## UB01 — NFe/infNFe/det/imposto/IS

```text
UB01|CSTIS|cClassTribIS|vBCIS|pIS|adRemIS|uTrib|qTrib|vIS|
```

Segmento no arquivo: `UB01`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IS`.

Informe `CSTIS` e `cClassTribIS`. Se preencher qualquer campo de cálculo, informe também `vBCIS`, `pIS` e `vIS`. Preencha `uTrib` e `qTrib` juntos quando aplicáveis.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CSTIS` | `CSTIS` | Código Situação Tributária do Imposto Seletivo |
| 2 | `cClassTribIS` | `cClassTribIS` | Código de classificação tributária do Imposto Seletivo. |
| 3 | `vBCIS` | `vBCIS` | Valor do BC |
| 4 | `pIS` | `PIS` | Dados do PIS |
| 5 | `adRemIS` | `adRemIS` | Alíquota do Imposto Seletivo (por valor) |
| 6 | `uTrib` | `uTrib` | Unidade Tributável |
| 7 | `qTrib` | `qTrib` | Quantidade Tributável - alterado para aceitar de 0 a 4 casas decimais e 11 inteiros |
| 8 | `vIS` | `vIS` | Valor do Imposto Seletivo calculado |

## UB12 — NFe/infNFe/det/imposto/IBSCBS

```text
UB12|CST|cClassTrib|
```

Segmento no arquivo: `UB12`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CST` | `CST` | Código de situação tributária do IBS e da CBS. |
| 2 | `cClassTrib` | `cClassTrib` | Código de classificação tributária do IBS/CBS. |

## UB15 — NFe/infNFe/det/imposto/IBSCBS/gIBSCBS

```text
UB15|vBC|vIBS|
```

Segmento no arquivo: `UB15`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gIBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBC` | `vBC` | Valor da BC do ICMS |
| 2 | `vIBS` | `vIBS` | Valor total do IBS |

## UB15A — NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gRedBC

```text
UB15A|vRedBCIBS|vRedBCCBS|
```

Segmento no arquivo: `UB15A`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gRedBC`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vRedBCIBS` | `vRedBCIBS` | Valor da Redução da base de cálculo do IBS |
| 2 | `vRedBCCBS` | `vRedBCCBS` | Valor da Redução da base de cálculo da CBS |

## UB17 — NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gIBSUF

```text
UB17|pIBSUF|pDif|vDif|pDevTrib|vDevTrib|pRedAliq|pAliqEfet|vIBSUF|
```

Segmento no arquivo: `UB17`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gIBSUF`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `pIBSUF` | `pIBSUF` | Aliquota do IBS de competência das UF (em percentual) |
| 2 | `pDif` | `gDif/pDif` | Percentual de diferimento do tributo no subgrupo indicado. |
| 3 | `vDif` | `gDif/vDif` | Valor do diferimento do tributo no subgrupo indicado. |
| 4 | `pDevTrib` | `gDevTrib/pDevTrib` | Percentual de devolução do tributo no subgrupo indicado. |
| 5 | `vDevTrib` | `gDevTrib/vDevTrib` | Total de devoluções de tributos |
| 6 | `pRedAliq` | `gRed/pRedAliq` | Percentual de redução de aliquota do cClassTrib |
| 7 | `pAliqEfet` | `gRed/pAliqEfet` | Aliquota Efetiva que será aplicada a Base de Calculo (em percentual) |
| 8 | `vIBSUF` | `vIBSUF` | Valor total do IBS Estadual |

## UB17_8 — NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gIBSUF

```text
UB17|pIBSUF|pDif|vDif|vDevTrib|pRedAliq|pAliqEfet|vIBSUF|
```

Segmento no arquivo: `UB17`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gIBSUF`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `pIBSUF` | `pIBSUF` | Aliquota do IBS de competência das UF (em percentual) |
| 2 | `pDif` | `gDif/pDif` | Percentual de diferimento do tributo no subgrupo indicado. |
| 3 | `vDif` | `gDif/vDif` | Valor do diferimento do tributo no subgrupo indicado. |
| 4 | `vDevTrib` | `gDevTrib/vDevTrib` | Total de devoluções de tributos |
| 5 | `pRedAliq` | `gRed/pRedAliq` | Percentual de redução de aliquota do cClassTrib |
| 6 | `pAliqEfet` | `gRed/pAliqEfet` | Aliquota Efetiva que será aplicada a Base de Calculo (em percentual) |
| 7 | `vIBSUF` | `vIBSUF` | Valor total do IBS Estadual |

## UB36 — NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gIBSMun

```text
UB36|pIBSMun|pDif|vDif|pDevTrib|vDevTrib|pRedAliq|pAliqEfet|vIBSMun|
```

Segmento no arquivo: `UB36`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gIBSMun`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `pIBSMun` | `pIBSMun` | Aliquota do IBS Municipal (em percentual) |
| 2 | `pDif` | `gDif/pDif` | Percentual de diferimento do tributo no subgrupo indicado. |
| 3 | `vDif` | `gDif/vDif` | Valor do diferimento do tributo no subgrupo indicado. |
| 4 | `pDevTrib` | `gDevTrib/pDevTrib` | Percentual de devolução do tributo no subgrupo indicado. |
| 5 | `vDevTrib` | `gDevTrib/vDevTrib` | Total de devoluções de tributos |
| 6 | `pRedAliq` | `gRed/pRedAliq` | Percentual de redução de aliquota do cClassTrib |
| 7 | `pAliqEfet` | `gRed/pAliqEfet` | Aliquota Efetiva que será aplicada a Base de Calculo (em percentual) |
| 8 | `vIBSMun` | `vIBSMun` | Valor total do IBS Municipal |

## UB36_8 — NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gIBSMun

```text
UB36|pIBSMun|pDif|vDif|vDevTrib|pRedAliq|pAliqEfet|vIBSMun|
```

Segmento no arquivo: `UB36`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gIBSMun`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `pIBSMun` | `pIBSMun` | Aliquota do IBS Municipal (em percentual) |
| 2 | `pDif` | `gDif/pDif` | Percentual de diferimento do tributo no subgrupo indicado. |
| 3 | `vDif` | `gDif/vDif` | Valor do diferimento do tributo no subgrupo indicado. |
| 4 | `vDevTrib` | `gDevTrib/vDevTrib` | Total de devoluções de tributos |
| 5 | `pRedAliq` | `gRed/pRedAliq` | Percentual de redução de aliquota do cClassTrib |
| 6 | `pAliqEfet` | `gRed/pAliqEfet` | Aliquota Efetiva que será aplicada a Base de Calculo (em percentual) |
| 7 | `vIBSMun` | `vIBSMun` | Valor total do IBS Municipal |

## UB55 — NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gCBS

```text
UB55|pCBS|pDif|vDif|pDevTrib|vDevTrib|pRedAliq|pAliqEfet|vCBS|
```

Segmento no arquivo: `UB55`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `pCBS` | `pCBS` | Aliquota da CBS (em percentual) |
| 2 | `pDif` | `gDif/pDif` | Percentual de diferimento do tributo no subgrupo indicado. |
| 3 | `vDif` | `gDif/vDif` | Valor do diferimento do tributo no subgrupo indicado. |
| 4 | `pDevTrib` | `gDevTrib/pDevTrib` | Percentual de devolução do tributo no subgrupo indicado. |
| 5 | `vDevTrib` | `gDevTrib/vDevTrib` | Total de devoluções de tributos |
| 6 | `pRedAliq` | `gRed/pRedAliq` | Percentual de redução de aliquota do cClassTrib |
| 7 | `pAliqEfet` | `gRed/pAliqEfet` | Aliquota Efetiva que será aplicada a Base de Calculo (em percentual) |
| 8 | `vCBS` | `vCBS` | Valor total da CBS |

## UB55A — NFe/infNFe/det/imposto/IBSCBS

```text
UB55A|indTransicao408|
```

Segmento no arquivo: `UB55A`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `indTransicao408` | `indTransicao408` | Indicador de que o fornecimento se enquadra na situação do Artigo 408 da LC 214/25 (fornecimento tributado pelo PIS e COFINS) |

## UB55_8 — NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gCBS

```text
UB55|pCBS|pDif|vDif|vDevTrib|pRedAliq|pAliqEfet|vCBS|
```

Segmento no arquivo: `UB55`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `pCBS` | `pCBS` | Aliquota da CBS (em percentual) |
| 2 | `pDif` | `gDif/pDif` | Percentual de diferimento do tributo no subgrupo indicado. |
| 3 | `vDif` | `gDif/vDif` | Valor do diferimento do tributo no subgrupo indicado. |
| 4 | `vDevTrib` | `gDevTrib/vDevTrib` | Total de devoluções de tributos |
| 5 | `pRedAliq` | `gRed/pRedAliq` | Percentual de redução de aliquota do cClassTrib |
| 6 | `pAliqEfet` | `gRed/pAliqEfet` | Aliquota Efetiva que será aplicada a Base de Calculo (em percentual) |
| 7 | `vCBS` | `vCBS` | Valor total da CBS |

## UB66A — NFe/infNFe/det/imposto/IBSCBS

```text
UB66a|tpALCZFMCBS|nProcSuframa|pAliqEfetRegCBS|vTribRegCBS|
```

Segmento no arquivo: `UB66a`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `tpALCZFMCBS` | `tpALCZFMCBS` | Tipo de aplicação da alíquota zero da CBS. |
| 2 | `nProcSuframa` | `nProcSuframa` | Número do processo na Suframa para o item comercializado. |
| 3 | `pAliqEfetRegCBS` | `pAliqEfetRegCBS` | Alíquota da CBS |
| 4 | `vTribRegCBS` | `vTribRegCBS` | Valor da CBS |

## UB68 — NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gTribRegular

```text
UB68|CSTReg|cClassTribReg|pAliqEfetRegIBSUF|vTribRegIBSUF|pAliqEfetRegIBSMun|vTribRegIBSMun|pAliqEfetRegCBS|vTribRegCBS|
```

Segmento no arquivo: `UB68`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gTribRegular`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CSTReg` | `CSTReg` | Código da Situação Tributária do IBS e CBS |
| 2 | `cClassTribReg` | `cClassTribReg` | Informar qual seria o cClassTrib caso não cumprida a condição resolutória/suspensiva |
| 3 | `pAliqEfetRegIBSUF` | `pAliqEfetRegIBSUF` | Alíquota do IBS da UF |
| 4 | `vTribRegIBSUF` | `vTribRegIBSUF` | Valor do IBS da UF |
| 5 | `pAliqEfetRegIBSMun` | `pAliqEfetRegIBSMun` | Alíquota do IBS do Município |
| 6 | `vTribRegIBSMun` | `vTribRegIBSMun` | Valor do IBS do Município |
| 7 | `pAliqEfetRegCBS` | `pAliqEfetRegCBS` | Alíquota da CBS |
| 8 | `vTribRegCBS` | `vTribRegCBS` | Valor da CBS |

## UB82 — NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gTribCompraGov

```text
UB82|pAliqIBSUF|vTribIBSUF|pAliqIBSMun|vTribIBSMun|pAliqCBS|vTribCBS|
```

Segmento no arquivo: `UB82`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gIBSCBS/gTribCompraGov`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `pAliqIBSUF` | `pAliqIBSUF` | Alíquota do IBS da unidade federada. |
| 2 | `vTribIBSUF` | `vTribIBSUF` | Valor que seria devido a UF, sem aplicação do Art. |
| 3 | `pAliqIBSMun` | `pAliqIBSMun` | Alíquota do IBS do município. |
| 4 | `vTribIBSMun` | `vTribIBSMun` | Valor que seria devido ao município, sem aplicação do Art. |
| 5 | `pAliqCBS` | `pAliqCBS` | Alíquota da CBS. |
| 6 | `vTribCBS` | `vTribCBS` | Valor que seria devido a CBS, sem aplicação do Art. |

## UB84 — NFe/infNFe/det/imposto/IBSCBS/gIBSCBSMono

```text
UB84|vTotIBSMonoItem|vTotCBSMonoItem|
```

Segmento no arquivo: `UB84`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gIBSCBSMono`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vTotIBSMonoItem` | `vTotIBSMonoItem` | Total de IBS Monofásico. |
| 2 | `vTotCBSMonoItem` | `vTotCBSMonoItem` | Total da CBS Monofásica. |

## UB85 — NFe/infNFe/det/imposto/IBSCBS/gIBSCBSMono/gMonoPadrao

```text
UB85|qBCMono|adRemIBS|adRemCBS|vIBSMono|vCBSMono|
```

Segmento no arquivo: `UB85`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gIBSCBSMono/gMonoPadrao`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qBCMono` | `qBCMono` | Quantidade tributada. |
| 2 | `adRemIBS` | `adRemIBS` | Alíquota ad rem do IBS |
| 3 | `adRemCBS` | `adRemCBS` | Alíquota ad rem da CBS |
| 4 | `vIBSMono` | `vIBSMono` | Valor total do IBS monofásico |
| 5 | `vCBSMono` | `vCBSMono` | Valor total da CBS monofásica |

## UB91 — NFe/infNFe/det/imposto/IBSCBS/gIBSCBSMono/gMonoReten

```text
UB91|qBCMonoReten|adRemIBSReten|vIBSMonoReten|adRemCBSReten|vCBSMonoReten|
```

Segmento no arquivo: `UB91`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gIBSCBSMono/gMonoReten`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qBCMonoReten` | `qBCMonoReten` | Quantidade tributada sujeita a retenção. |
| 2 | `adRemIBSReten` | `adRemIBSReten` | Alíquota ad rem do IBS sujeito à retenção |
| 3 | `vIBSMonoReten` | `vIBSMonoReten` | Valor total do IBS monofásico sujeito a retenção |
| 4 | `adRemCBSReten` | `adRemCBSReten` | Alíquota ad rem da CBS sujeita à retenção |
| 5 | `vCBSMonoReten` | `vCBSMonoReten` | Valor total da CBS monofásica sujeita a retenção |

## UB95 — NFe/infNFe/det/imposto/IBSCBS/gIBSCBSMono/gMonoRet

```text
UB95|qBCMonoRet|adRemIBSRet|vIBSMonoRet|adRemCBSRet|vCBSMonoRet|
```

Segmento no arquivo: `UB95`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gIBSCBSMono/gMonoRet`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qBCMonoRet` | `qBCMonoRet` | Quantidade tributada retida anteriormente |
| 2 | `adRemIBSRet` | `adRemIBSRet` | Alíquota ad rem do IBS retido anteriormente. |
| 3 | `vIBSMonoRet` | `vIBSMonoRet` | Valor do IBS monofásico retido anteriormente |
| 4 | `adRemCBSRet` | `adRemCBSRet` | Alíquota ad rem da CBS retida anteriormente. |
| 5 | `vCBSMonoRet` | `vCBSMonoRet` | Valor da CBS monofásica retida anteriormente |

## UB100 — NFe/infNFe/det/imposto/IBSCBS/gIBSCBSMono/gMonoDif

```text
UB100|pDifIBS|vIBSMonoDif|pDifCBS|vCBSMonoDif|
```

Segmento no arquivo: `UB100`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gIBSCBSMono/gMonoDif`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `pDifIBS` | `pDifIBS` | Percentual de diferimento do IBS. |
| 2 | `vIBSMonoDif` | `vIBSMonoDif` | Valor do diferimento do IBS monofásico. |
| 3 | `pDifCBS` | `pDifCBS` | Percentual de diferimento da CBS. |
| 4 | `vCBSMonoDif` | `vCBSMonoDif` | Valor do diferimento da CBS monofásica. |

## UB85IAR — NFe/infNFe/det/imposto/IBSCBS

```text
UB85IAR|qBCMono|adRemIBS|vIBSMono|
```

Segmento no arquivo: `UB85IAR`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qBCMono` | `qBCMono` | Quantidade tributada. |
| 2 | `adRemIBS` | `adRemIBS` | Alíquota ad rem do IBS |
| 3 | `vIBSMono` | `vIBSMono` | Valor total do IBS monofásico |

## UB91IAR — NFe/infNFe/det/imposto/IBSCBS

```text
UB91IAR|qBCMonoReten|adRemIBSReten|vIBSMonoReten|
```

Segmento no arquivo: `UB91IAR`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qBCMonoReten` | `qBCMonoReten` | Quantidade tributada sujeita a retenção. |
| 2 | `adRemIBSReten` | `adRemIBSReten` | Alíquota ad rem do IBS sujeito à retenção |
| 3 | `vIBSMonoReten` | `vIBSMonoReten` | Valor total do IBS monofásico sujeito a retenção |

## UB95IAR — NFe/infNFe/det/imposto/IBSCBS

```text
UB95IAR|vIBSMonoRet|
```

Segmento no arquivo: `UB95IAR`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vIBSMonoRet` | `vIBSMonoRet` | Valor do IBS monofásico retido anteriormente |

## UB100IAR — NFe/infNFe/det/imposto/IBSCBS

```text
UB100IAR|qBCBioComb|vIBSDiferenca|
```

Segmento no arquivo: `UB100IAR`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qBCBioComb` | `qBCBioComb` | Quantidade de Biocombustível (EAC) a recolher ou a ressarcir |
| 2 | `vIBSDiferenca` | `vIBSDiferenca` | Valor do IBS correspondente a diferença em relação ao pBioObrigatorio |

## UB85IAV — NFe/infNFe/det/imposto/IBSCBS

```text
UB85IAV|vBCMono|pAliqMonoUF|vIBSMonoUF|pAliqMonoMun|vIBSMonoMun|vIBSMono|
```

Segmento no arquivo: `UB85IAV`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBCMono` | `vBCMono` | Valor tributado na monofasia |
| 2 | `pAliqMonoUF` | `pAliqMonoUF` | Alíquota ad valorem do IBS Estadual |
| 3 | `vIBSMonoUF` | `vIBSMonoUF` | Valor do IBS monofásico Estadual |
| 4 | `pAliqMonoMun` | `pAliqMonoMun` | Alíquota ad valorem do IBS Municipal |
| 5 | `vIBSMonoMun` | `vIBSMonoMun` | Valor do IBS monofásico do Municipal |
| 6 | `vIBSMono` | `vIBSMono` | Valor total do IBS monofásico |

## UB91IAV — NFe/infNFe/det/imposto/IBSCBS

```text
UB91IAV|vBCMonoReten|pAliqMonoReten|vIBSMonoReten|
```

Segmento no arquivo: `UB91IAV`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBCMonoReten` | `vBCMonoReten` | Valor tributado sujeito à retenção na monofasia |
| 2 | `pAliqMonoReten` | `pAliqMonoReten` | Alíquota ad valorem do IBS sujeito à retenção |
| 3 | `vIBSMonoReten` | `vIBSMonoReten` | Valor total do IBS monofásico sujeito a retenção |

## UB95IAV — NFe/infNFe/det/imposto/IBSCBS

```text
UB95IAV|vIBSMonoRet|
```

Segmento no arquivo: `UB95IAV`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vIBSMonoRet` | `vIBSMonoRet` | Valor do IBS monofásico retido anteriormente |

## UB100IAV — NFe/infNFe/det/imposto/IBSCBS

```text
UB100IAV|qBCBioComb|vIBSDiferenca|
```

Segmento no arquivo: `UB100IAV`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qBCBioComb` | `qBCBioComb` | Quantidade de Biocombustível (EAC) a recolher ou a ressarcir |
| 2 | `vIBSDiferenca` | `vIBSDiferenca` | Valor do IBS correspondente a diferença em relação ao pBioObrigatorio |

## UB85CAR — NFe/infNFe/det/imposto/IBSCBS

```text
UB85CAR|qBCMono|adRemCBS|vCBSMono|
```

Segmento no arquivo: `UB85CAR`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qBCMono` | `qBCMono` | Quantidade tributada. |
| 2 | `adRemCBS` | `adRemCBS` | Alíquota ad rem da CBS |
| 3 | `vCBSMono` | `vCBSMono` | Valor total da CBS monofásica |

## UB91CAR — NFe/infNFe/det/imposto/IBSCBS

```text
UB91CAR|qBCMonoReten|adRemCBSReten|vCBSMonoReten|
```

Segmento no arquivo: `UB91CAR`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qBCMonoReten` | `qBCMonoReten` | Quantidade tributada sujeita a retenção. |
| 2 | `adRemCBSReten` | `adRemCBSReten` | Alíquota ad rem da CBS sujeita à retenção |
| 3 | `vCBSMonoReten` | `vCBSMonoReten` | Valor total da CBS monofásica sujeita a retenção |

## UB95CAR — NFe/infNFe/det/imposto/IBSCBS

```text
UB95CAR|vCBSMonoRet|
```

Segmento no arquivo: `UB95CAR`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vCBSMonoRet` | `vCBSMonoRet` | Valor da CBS monofásica retida anteriormente |

## UB100CAR — NFe/infNFe/det/imposto/IBSCBS

```text
UB100CAR|qBCBioComb|vCBSDiferenca|
```

Segmento no arquivo: `UB100CAR`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qBCBioComb` | `qBCBioComb` | Quantidade de Biocombustível (EAC) a recolher ou a ressarcir |
| 2 | `vCBSDiferenca` | `vCBSDiferenca` | Valor da CBS correspondente a diferença em relação ao pBioObrigatorio |

## UB85CAV — NFe/infNFe/det/imposto/IBSCBS

```text
UB85CAV|vBCMono|pAliqMonoCBS|vCBSMono|
```

Segmento no arquivo: `UB85CAV`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBCMono` | `vBCMono` | Valor tributado na monofasia |
| 2 | `pAliqMonoCBS` | `pAliqMonoCBS` | Alíquota ad valorem da CBS |
| 3 | `vCBSMono` | `vCBSMono` | Valor total da CBS monofásica |

## UB91CAV — NFe/infNFe/det/imposto/IBSCBS

```text
UB91CAV|vBCMonoReten|pAliqMonoReten|vCBSMonoReten|
```

Segmento no arquivo: `UB91CAV`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBCMonoReten` | `vBCMonoReten` | Valor tributado sujeito à retenção na monofasia |
| 2 | `pAliqMonoReten` | `pAliqMonoReten` | Alíquota ad valorem do IBS sujeito à retenção |
| 3 | `vCBSMonoReten` | `vCBSMonoReten` | Valor total da CBS monofásica sujeita a retenção |

## UB95CAV — NFe/infNFe/det/imposto/IBSCBS

```text
UB95CAV|vCBSMonoRet|
```

Segmento no arquivo: `UB95CAV`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vCBSMonoRet` | `vCBSMonoRet` | Valor da CBS monofásica retida anteriormente |

## UB100CAV — NFe/infNFe/det/imposto/IBSCBS

```text
UB100CAV|qBCBioComb|vCBSDiferenca|
```

Segmento no arquivo: `UB100CAV`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `qBCBioComb` | `qBCBioComb` | Quantidade de Biocombustível (EAC) a recolher ou a ressarcir |
| 2 | `vCBSDiferenca` | `vCBSDiferenca` | Valor da CBS correspondente a diferença em relação ao pBioObrigatorio |

## UB106 — NFe/infNFe/det/imposto/IBSCBS/gTransfCred

```text
UB106|vIBS|vCBS|competApur|
```

Segmento no arquivo: `UB106`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gTransfCred`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vIBS` | `vIBS` | Valor total do IBS |
| 2 | `vCBS` | `vCBS` | Valor total da CBS |
| 3 | `competApur` | `competApur` | Ano e mês referência do período de apuração (AAAA-MM) |

## UB14A — NFe/infNFe/det/imposto/IBSCBS

```text
UB14a|indDoacao|
```

Segmento no arquivo: `UB14a`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `indDoacao` | `indDoacao` | Indica se a operação é de doação |

## UB112 — NFe/infNFe/det/imposto/IBSCBS

```text
UB112|competApur|vIBS|vCBS|
```

Segmento no arquivo: `UB112`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `competApur` | `competApur` | Ano e mês referência do período de apuração (AAAA-MM) |
| 2 | `vIBS` | `vIBS` | Valor total do IBS |
| 3 | `vCBS` | `vCBS` | Valor total da CBS |

## UB116 — NFe/infNFe/det/imposto/IBSCBS

```text
UB116|vIBSEstCred|vCBSEstCred|
```

Segmento no arquivo: `UB116`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vIBSEstCred` | `vIBSEstCred` | Valor total do IBS estornado |
| 2 | `vCBSEstCred` | `vCBSEstCred` | Valor total da CBS estornada |

## UB116A — NFe/infNFe/det/imposto/IBSCBS

```text
UB116A|dPerda|
```

Segmento no arquivo: `UB116A`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `dPerda` | `dPerda` | Data (atual ou retroativa) da ocorrência do perecimento, perda, roubo ou furto (AAAA-MM-DD) |

## UB120 — NFe/infNFe/det/imposto/IBSCBS/gCredPresOper

```text
UB120|vBCCredPres|cCredPres|
```

Segmento no arquivo: `UB120`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gCredPresOper`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBCCredPres` | `vBCCredPres` | Valor da Base de Cálculo do Crédito Presumido da Operação |
| 2 | `cCredPres` | `cCredPres` | Código de Classificação do Crédito Presumido do IBS e da CBS |

## UB120A — NFe/infNFe/det/imposto/IBSCBS/gCredPresOper

```text
UB120A|xDecPag|
```

Segmento no arquivo: `UB120A`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gCredPresOper`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `xDecPag` | `xDecPag` | Seletor TXT para o texto da declaração de pagamento ao fornecedor. Após `UB120`, use `0` para o texto com acentuação ou `1` para a versão sem acentuação. A tag recebe o texto da declaração. |

## UB123 — NFe/infNFe/det/imposto/IBSCBS/gCredPresOper/gIBSCredPres

```text
UB123|pCredPres|vCredPres|vCredPresCondSus|
```

Segmento no arquivo: `UB123`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gCredPresOper/gIBSCredPres`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `pCredPres` | `pCredPres` | Percentual do Crédito Presumido |
| 2 | `vCredPres` | `vCredPres` | Total do Crédito Presumido |
| 3 | `vCredPresCondSus` | `vCredPresCondSus` | Total do Crédito Presumido Condição Suspensiva |

## UB127 — NFe/infNFe/det/imposto/IBSCBS/gCredPresOper/gCBSCredPres

```text
UB127|pCredPres|vCredPres|vCredPresCondSus|
```

Segmento no arquivo: `UB127`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gCredPresOper/gCBSCredPres`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `pCredPres` | `pCredPres` | Percentual do Crédito Presumido |
| 2 | `vCredPres` | `vCredPres` | Total do Crédito Presumido |
| 3 | `vCredPresCondSus` | `vCredPresCondSus` | Total do Crédito Presumido Condição Suspensiva |

## UB131 — NFe/infNFe/det/imposto/IBSCBS

```text
UB131|competApur|tpCredPresIBSZFM|vCredPresIBSZFM|
```

Segmento no arquivo: `UB131`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `competApur` | `competApur` | Ano e mês referência do período de apuração (AAAA-MM) |
| 2 | `tpCredPresIBSZFM` | `tpCredPresIBSZFM` | Classificação para subapuração do IBS na ZFM |
| 3 | `vCredPresIBSZFM` | `vCredPresIBSZFM` | Valor do crédito presumido calculado sobre o saldo devedor apurado |

## UB132 — NFe/infNFe/det/imposto/IBSCBS/gTribSN

```text
UB132|pIBSSN|vIBSSN|pCBSSN|vCBSSN|
```

Segmento no arquivo: `UB132`. Grupo XML relacionado: `NFe/infNFe/det/imposto/IBSCBS/gTribSN`.

Informe `UB12` no mesmo item para gerar `gTribSN`. Os dois campos de cada tributo devem ser preenchidos juntos ou ficar ambos vazios.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `pIBSSN` | `gIBSSN/pIBSSN` | Alíquota efetiva do IBS do item para optante do Simples Nacional. |
| 2 | `vIBSSN` | `gIBSSN/vIBSSN` | Valor do IBS do item para optante do Simples Nacional. |
| 3 | `pCBSSN` | `gCBSSN/pCBSSN` | Alíquota efetiva da CBS do item para optante do Simples Nacional. |
| 4 | `vCBSSN` | `gCBSSN/vCBSSN` | Valor da CBS do item para optante do Simples Nacional. |

## VA02 — NFe/infNFe/det/obsItem

```text
VA02|XCampo|XTexto|
```

Segmento no arquivo: `VA02`. Grupo XML relacionado: `NFe/infNFe/det/obsItem`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `XCampo` | `XCampo` | Nome do campo de observação do contribuinte ou do fisco. |
| 2 | `XTexto` | `XTexto` | Texto da observação do contribuinte ou do fisco. |

## VA05 — NFe/infNFe/det/obsItem

```text
VA05|XCampo|XTexto|
```

Segmento no arquivo: `VA05`. Grupo XML relacionado: `NFe/infNFe/det/obsItem`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `XCampo` | `XCampo` | Nome do campo de observação do contribuinte ou do fisco. |
| 2 | `XTexto` | `XTexto` | Texto da observação do contribuinte ou do fisco. |

## VB01 — NFe/infNFe/det

```text
VB01|vItem|
```

Segmento no arquivo: `VB01`. Grupo XML relacionado: `NFe/infNFe/det`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vItem` | `vItem` | Valor total do item. Um campo vazio omite a tag. O zero explícito gera `0.00`. |

## VC01 — NFe/infNFe/det/DFeReferenciado

```text
VC01|chaveAcesso|nItem|
```

Segmento no arquivo: `VC01`. Grupo XML relacionado: `NFe/infNFe/det/DFeReferenciado`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `chaveAcesso` | `chaveAcesso` | Chave de Acesso do DFe referenciado |
| 2 | `nItem` | `nItem` | Número do item do documento referenciado. |

## VC02 — NFe/infNFe/det/DFeReferenciado

```text
VC02|indRefPerda|
```

Segmento no arquivo: `VC02`. Grupo XML relacionado: `NFe/infNFe/det/DFeReferenciado`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `indRefPerda` | `indRefPerda` | Indicador do tributo a ser estornado do DF-e referenciado: 1=IBS/CBS; 2=ICMS; 3=IBS/CBS e ICMS |

## VC03 — NFe/infNFe/det/gPagAntecipado/gRefNFe

```text
VC03|refNFe|
```

Segmento no arquivo: `VC03`. Grupo XML relacionado: `NFe/infNFe/det/gPagAntecipado/gRefNFe`.

Cada linha acrescenta uma referência ao pagamento antecipado do item corrente, até 99 por item. Para referências no grupo de identificação da nota, use `BC01`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `refNFe` | `refNFe` | Chave de acesso da NF-e de pagamento antecipado, com 44 dígitos. |
