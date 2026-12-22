# Totais, transporte, cobrança e informações adicionais — referência do TXT de NF-e/NFC-e

Totais da nota, transporte, cobrança/pagamento e informações complementares.

A ordem dos campos é a ordem dos pipes. Um pipe final encerra o último campo. Uma posição vazia entre dois pipes indica um campo não informado; `0` ou `0.00` é valor informado e pode produzir tag zero. A presença de um campo no catálogo não dispensa as regras de obrigatoriedade, exclusividade, precisão e validação do XML.

As descrições dos campos acompanham o XSD incorporado à DLL; quando a coluna Tag/campo XML inclui um subgrupo, leia o caminho a partir do grupo da seção. Alguns campos do TXT são auxiliares ou variantes históricas e não correspondem literalmente a uma tag: confirme o XML resultante ao integrar.

Consulte também o [guia de uso](../conversao-txt-para-xml.md), o [índice dos blocos](./README.md) e o [leiaute oficial da NF-e/NFC-e](https://moc.sped.fazenda.pr.gov.br/NFe_NFCe/Leiaute.html).

## W01A — NFe/infNFe/total

```text
W01A|vProdLiqTot|
```

Segmento no arquivo: `W01A`. Grupo XML relacionado: `NFe/infNFe/total`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vProdLiqTot` | `vProdLiqTot` | Valor Total Líquido dos Produtos ou Serviços (sem tributos) |

## W02_400_17 — NFe/infNFe/total

```text
W02|vBC|vICMS|vICMSDeson|vBCST|vST|vProd|vFrete|vSeg|vDesc|vII|vIPI|vPIS|vCOFINS|vOutro|vNF|vTotTrib|
```

Segmento no arquivo: `W02`. Grupo XML relacionado: `NFe/infNFe/total`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBC` | `vBC` | Valor da BC do ICMS |
| 2 | `vICMS` | `vICMS` | Valor do ICMS |
| 3 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 4 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 5 | `vST` | `vST` | Valor Total do ICMS ST |
| 6 | `vProd` | `vProd` | Valor bruto do produto ou serviço. |
| 7 | `vFrete` | `vFrete` | Valor Total do Frete |
| 8 | `vSeg` | `vSeg` | Valor Total do Seguro |
| 9 | `vDesc` | `vDesc` | Valor do Desconto |
| 10 | `vII` | `vII` | Valor do Imposto de Importação |
| 11 | `vIPI` | `vIPI` | Valor Total do IPI |
| 12 | `vPIS` | `vPIS` | Valor do PIS |
| 13 | `vCOFINS` | `vCOFINS` | Valor do COFINS |
| 14 | `vOutro` | `vOutro` | Outras despesas acessórias |
| 15 | `vNF` | `vNF` | Valor Total da NF-e |
| 16 | `vTotTrib` | `vTotTrib` | Valor estimado total de impostos federais, estaduais e municipais |

## W02_400_20 — NFe/infNFe/total

```text
W02|vBC|vICMS|vICMSDeson|vFCPUFDest|vICMSUFDest|vICMSUFRemet|vBCST|vST|vProd|vFrete|vSeg|vDesc|vII|vIPI|vPIS|vCOFINS|vOutro|vNF|vTotTrib|
```

Segmento no arquivo: `W02`. Grupo XML relacionado: `NFe/infNFe/total`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBC` | `vBC` | Valor da BC do ICMS |
| 2 | `vICMS` | `vICMS` | Valor do ICMS |
| 3 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 4 | `vFCPUFDest` | `vFCPUFDest` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP) da UF de destino. |
| 5 | `vICMSUFDest` | `vICMSUFDest` | Valor do ICMS de partilha para a UF do destinatário. |
| 6 | `vICMSUFRemet` | `vICMSUFRemet` | Valor do ICMS de partilha para a UF do remetente. |
| 7 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 8 | `vST` | `vST` | Valor Total do ICMS ST |
| 9 | `vProd` | `vProd` | Valor bruto do produto ou serviço. |
| 10 | `vFrete` | `vFrete` | Valor Total do Frete |
| 11 | `vSeg` | `vSeg` | Valor Total do Seguro |
| 12 | `vDesc` | `vDesc` | Valor do Desconto |
| 13 | `vII` | `vII` | Valor do Imposto de Importação |
| 14 | `vIPI` | `vIPI` | Valor Total do IPI |
| 15 | `vPIS` | `vPIS` | Valor do PIS |
| 16 | `vCOFINS` | `vCOFINS` | Valor do COFINS |
| 17 | `vOutro` | `vOutro` | Outras despesas acessórias |
| 18 | `vNF` | `vNF` | Valor Total da NF-e |
| 19 | `vTotTrib` | `vTotTrib` | Valor estimado total de impostos federais, estaduais e municipais |

## W02_400_21 — NFe/infNFe/total

```text
W02|vBC|vICMS|vICMSDeson|vFCPUFDest|vICMSUFDest|vICMSUFRemet||vBCST|vST|vProd|vFrete|vSeg|vDesc|vII|vIPI|vPIS|vCOFINS|vOutro|vNF|vTotTrib|
```

Segmento no arquivo: `W02`. Grupo XML relacionado: `NFe/infNFe/total`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBC` | `vBC` | Valor da BC do ICMS |
| 2 | `vICMS` | `vICMS` | Valor do ICMS |
| 3 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 4 | `vFCPUFDest` | `vFCPUFDest` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP) da UF de destino. |
| 5 | `vICMSUFDest` | `vICMSUFDest` | Valor do ICMS de partilha para a UF do destinatário. |
| 6 | `vICMSUFRemet` | `vICMSUFRemet` | Valor do ICMS de partilha para a UF do remetente. |
| 7 | `(vazio)` | `—` | Posição vazia reservada no layout desta variante; mantenha o separador. Não gera uma tag própria. |
| 8 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 9 | `vST` | `vST` | Valor Total do ICMS ST |
| 10 | `vProd` | `vProd` | Valor bruto do produto ou serviço. |
| 11 | `vFrete` | `vFrete` | Valor Total do Frete |
| 12 | `vSeg` | `vSeg` | Valor Total do Seguro |
| 13 | `vDesc` | `vDesc` | Valor do Desconto |
| 14 | `vII` | `vII` | Valor do Imposto de Importação |
| 15 | `vIPI` | `vIPI` | Valor Total do IPI |
| 16 | `vPIS` | `vPIS` | Valor do PIS |
| 17 | `vCOFINS` | `vCOFINS` | Valor do COFINS |
| 18 | `vOutro` | `vOutro` | Outras despesas acessórias |
| 19 | `vNF` | `vNF` | Valor Total da NF-e |
| 20 | `vTotTrib` | `vTotTrib` | Valor estimado total de impostos federais, estaduais e municipais |

## W02_400_24 — NFe/infNFe/total

```text
W02|vBC|vICMS|vICMSDeson|vFCP|vFCPUFDest|vICMSUFDest|vICMSUFRemet|vBCST|vST|vFCPST|vFCPSTRet|vProd|vFrete|vSeg|vDesc|vII|vIPI|vIPIDevol|vPIS|vCOFINS|vOutro|vNF|vTotTrib|
```

Segmento no arquivo: `W02`. Grupo XML relacionado: `NFe/infNFe/total`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBC` | `vBC` | Valor da BC do ICMS |
| 2 | `vICMS` | `vICMS` | Valor do ICMS |
| 3 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 4 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 5 | `vFCPUFDest` | `vFCPUFDest` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP) da UF de destino. |
| 6 | `vICMSUFDest` | `vICMSUFDest` | Valor do ICMS de partilha para a UF do destinatário. |
| 7 | `vICMSUFRemet` | `vICMSUFRemet` | Valor do ICMS de partilha para a UF do remetente. |
| 8 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 9 | `vST` | `vST` | Valor Total do ICMS ST |
| 10 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |
| 11 | `vFCPSTRet` | `vFCPSTRet` | Valor do FCP retido por substituição tributária. |
| 12 | `vProd` | `vProd` | Valor bruto do produto ou serviço. |
| 13 | `vFrete` | `vFrete` | Valor Total do Frete |
| 14 | `vSeg` | `vSeg` | Valor Total do Seguro |
| 15 | `vDesc` | `vDesc` | Valor do Desconto |
| 16 | `vII` | `vII` | Valor do Imposto de Importação |
| 17 | `vIPI` | `vIPI` | Valor Total do IPI |
| 18 | `vIPIDevol` | `vIPIDevol` | Valor do IPI devolvido |
| 19 | `vPIS` | `vPIS` | Valor do PIS |
| 20 | `vCOFINS` | `vCOFINS` | Valor do COFINS |
| 21 | `vOutro` | `vOutro` | Outras despesas acessórias |
| 22 | `vNF` | `vNF` | Valor Total da NF-e |
| 23 | `vTotTrib` | `vTotTrib` | Valor estimado total de impostos federais, estaduais e municipais |

## W02_400_30 — NFe/infNFe/total

```text
W02|vBC|vICMS|vICMSDeson|vFCP|vFCPUFDest|vICMSUFDest|vICMSUFRemet|vBCST|vST|vFCPST|vFCPSTRet|qBCMono|vICMSMono|qBCMonoReten|vICMSMonoReten|qBCMonoRet|vICMSMonoRet|vProd|vFrete|vSeg|vDesc|vII|vIPI|vIPIDevol|vPIS|vCOFINS|vOutro|vNF|vTotTrib|
```

Segmento no arquivo: `W02`. Grupo XML relacionado: `NFe/infNFe/total`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBC` | `vBC` | Valor da BC do ICMS |
| 2 | `vICMS` | `vICMS` | Valor do ICMS |
| 3 | `vICMSDeson` | `vICMSDeson` | Valor do ICMS de desoneração |
| 4 | `vFCP` | `vFCP` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP). |
| 5 | `vFCPUFDest` | `vFCPUFDest` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP) da UF de destino. |
| 6 | `vICMSUFDest` | `vICMSUFDest` | Valor do ICMS de partilha para a UF do destinatário. |
| 7 | `vICMSUFRemet` | `vICMSUFRemet` | Valor do ICMS de partilha para a UF do remetente. |
| 8 | `vBCST` | `vBCST` | Valor da BC do ICMS ST |
| 9 | `vST` | `vST` | Valor Total do ICMS ST |
| 10 | `vFCPST` | `vFCPST` | Valor do FCP retido por substituição tributária. |
| 11 | `vFCPSTRet` | `vFCPSTRet` | Valor do FCP retido por substituição tributária. |
| 12 | `qBCMono` | `qBCMono` | Quantidade tributada. |
| 13 | `vICMSMono` | `vICMSMono` | Valor do ICMS própri |
| 14 | `qBCMonoReten` | `qBCMonoReten` | Quantidade tributada sujeita a retenção. |
| 15 | `vICMSMonoReten` | `vICMSMonoReten` | Valor do ICMS com retenção |
| 16 | `qBCMonoRet` | `qBCMonoRet` | Quantidade tributada retida anteriormente |
| 17 | `vICMSMonoRet` | `vICMSMonoRet` | Valor do ICMS retido anteriormente |
| 18 | `vProd` | `vProd` | Valor bruto do produto ou serviço. |
| 19 | `vFrete` | `vFrete` | Valor Total do Frete |
| 20 | `vSeg` | `vSeg` | Valor Total do Seguro |
| 21 | `vDesc` | `vDesc` | Valor do Desconto |
| 22 | `vII` | `vII` | Valor do Imposto de Importação |
| 23 | `vIPI` | `vIPI` | Valor Total do IPI |
| 24 | `vIPIDevol` | `vIPIDevol` | Valor do IPI devolvido |
| 25 | `vPIS` | `vPIS` | Valor do PIS |
| 26 | `vCOFINS` | `vCOFINS` | Valor do COFINS |
| 27 | `vOutro` | `vOutro` | Outras despesas acessórias |
| 28 | `vNF` | `vNF` | Valor Total da NF-e |
| 29 | `vTotTrib` | `vTotTrib` | Valor estimado total de impostos federais, estaduais e municipais |

## W04 — NFe/infNFe/total

```text
W04|vICMSUFDest|vICMSUFRemet|vFCPUFDest|
```

Segmento no arquivo: `W04`. Grupo XML relacionado: `NFe/infNFe/total`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vICMSUFDest` | `vICMSUFDest` | Valor do ICMS de partilha para a UF do destinatário. |
| 2 | `vICMSUFRemet` | `vICMSUFRemet` | Valor do ICMS de partilha para a UF do remetente. |
| 3 | `vFCPUFDest` | `vFCPUFDest` | Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP) da UF de destino. |

## W17_400 — NFe/infNFe/total

```text
W17|VServ|VBC|VISS|VPIS|VCOFINS|dCompet|vDeducao|vOutro|vDescIncond|vDescCond|vISSRet|cRegTrib|
```

Segmento no arquivo: `W17`. Grupo XML relacionado: `NFe/infNFe/total`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `VServ` | `vServ` | Valor Total dos Serviços sob não-incidência ou não tributados pelo ICMS |
| 2 | `VBC` | `vBC` | Valor da BC do ICMS |
| 3 | `VISS` | `vISS` | Valor Total do ISS |
| 4 | `VPIS` | `vPIS` | Valor do PIS |
| 5 | `VCOFINS` | `vCOFINS` | Valor do COFINS |
| 6 | `dCompet` | `dCompet` | Data da prestação do serviço (AAAA-MM-DD) |
| 7 | `vDeducao` | `vDeducao` | Valor dedução para redução da base de cálculo |
| 8 | `vOutro` | `vOutro` | Outras despesas acessórias |
| 9 | `vDescIncond` | `vDescIncond` | Valor desconto incondicionado |
| 10 | `vDescCond` | `vDescCond` | Valor desconto condicionado |
| 11 | `vISSRet` | `vISSRet` | Valor Retenção ISS |
| 12 | `cRegTrib` | `cRegTrib` | Código do regime especial de tributação |

## W23 — NFe/infNFe/total

```text
W23|VRetPIS|VRetCOFINS|VRetCSLL|VBCIRRF|VIRRF|VBCRetPrev|VRetPrev|
```

Segmento no arquivo: `W23`. Grupo XML relacionado: `NFe/infNFe/total`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `VRetPIS` | `vRetPIS` | Valor Retido de PIS |
| 2 | `VRetCOFINS` | `vRetCOFINS` | Valor Retido de COFINS |
| 3 | `VRetCSLL` | `vRetCSLL` | Valor Retido de CSLL |
| 4 | `VBCIRRF` | `vBCIRRF` | Base de Cálculo do IRRF |
| 5 | `VIRRF` | `vIRRF` | Valor Retido de IRRF |
| 6 | `VBCRetPrev` | `vBCRetPrev` | Base de Cálculo da Retenção da Previdêncica Social |
| 7 | `VRetPrev` | `vRetPrev` | Valor da Retenção da Previdêncica Social |

## W31 — NFe/infNFe/total/ISTot

```text
W31|vIS|
```

Segmento no arquivo: `W31`. Grupo XML relacionado: `NFe/infNFe/total/ISTot`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vIS` | `vIS` | Valor do Imposto Seletivo calculado |

## W34 — NFe/infNFe/total/IBSCBSTot

```text
W34|vBCIBSCBS|
```

Segmento no arquivo: `W34`. Grupo XML relacionado: `NFe/infNFe/total/IBSCBSTot`.

No leiaute atual, omita `W34` ou use `W34||` para que o XML omita `vBCIBSCBS`. Use `W34|0.00|` para gravar uma base zerada. Quando o XML contém os totais de IBS/CBS e usa o leiaute legado de monofasia, a DLL grava `0.00` se a base estiver ausente.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vBCIBSCBS` | `vBCIBSCBS` | Valor total da base de cálculo do IBS e da CBS. |

## W36 — NFe/infNFe/total/IBSCBSTot/gIBS

```text
W36|vIBS|vCredPres|vCredPresCondSus|
```

Segmento no arquivo: `W36`. Grupo XML relacionado: `NFe/infNFe/total/IBSCBSTot/gIBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vIBS` | `vIBS` | Valor total do IBS |
| 2 | `vCredPres` | `vCredPres` | Total do Crédito Presumido |
| 3 | `vCredPresCondSus` | `vCredPresCondSus` | Total do Crédito Presumido Condição Suspensiva |

## W37 — NFe/infNFe/total/IBSCBSTot/gIBS/gIBSUF

```text
W37|vDif|vDevTrib|vIBSUF|
```

Segmento no arquivo: `W37`. Grupo XML relacionado: `NFe/infNFe/total/IBSCBSTot/gIBS/gIBSUF`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vDif` | `vDif` | Total do Diferimento |
| 2 | `vDevTrib` | `vDevTrib` | Total de devoluções de tributos |
| 3 | `vIBSUF` | `vIBSUF` | Valor total do IBS Estadual |

## W42 — NFe/infNFe/total/IBSCBSTot/gIBS/gIBSMun

```text
W42|vDif|vDevTrib|vIBSMun|
```

Segmento no arquivo: `W42`. Grupo XML relacionado: `NFe/infNFe/total/IBSCBSTot/gIBS/gIBSMun`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vDif` | `vDif` | Total do Diferimento |
| 2 | `vDevTrib` | `vDevTrib` | Total de devoluções de tributos |
| 3 | `vIBSMun` | `vIBSMun` | Valor total do IBS Municipal |

## W50 — NFe/infNFe/total/IBSCBSTot/gCBS

```text
W50|vDif|vDevTrib|vCBS|vCredPres|vCredPresCondSus|
```

Segmento no arquivo: `W50`. Grupo XML relacionado: `NFe/infNFe/total/IBSCBSTot/gCBS`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vDif` | `vDif` | Total do Diferimento |
| 2 | `vDevTrib` | `vDevTrib` | Total de devoluções de tributos |
| 3 | `vCBS` | `vCBS` | Valor total da CBS |
| 4 | `vCredPres` | `vCredPres` | Total do Crédito Presumido |
| 5 | `vCredPresCondSus` | `vCredPresCondSus` | Total do Crédito Presumido Condição Suspensiva |

## W57 — NFe/infNFe/total/IBSCBSTot/gMono

```text
W57|vIBSMono|vCBSMono|vIBSMonoReten|vCBSMonoReten|vIBSMonoRet|vCBSMonoRet|
```

Segmento no arquivo: `W57`. Grupo XML relacionado: `NFe/infNFe/total/IBSCBSTot/gMono`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vIBSMono` | `vIBSMono` | Valor total do IBS monofásico |
| 2 | `vCBSMono` | `vCBSMono` | Valor total da CBS monofásica |
| 3 | `vIBSMonoReten` | `vIBSMonoReten` | Valor total do IBS monofásico sujeito a retenção |
| 4 | `vCBSMonoReten` | `vCBSMonoReten` | Valor total da CBS monofásica sujeita a retenção |
| 5 | `vIBSMonoRet` | `vIBSMonoRet` | Valor do IBS monofásico retido anteriormente |
| 6 | `vCBSMonoRet` | `vCBSMonoRet` | Valor da CBS monofásica retida anteriormente |

## W59E — NFe/infNFe/total

```text
W59e|vIBSEstCred|vCBSEstCred|
```

Segmento no arquivo: `W59e`. Grupo XML relacionado: `NFe/infNFe/total`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vIBSEstCred` | `vIBSEstCred` | Valor total do IBS estornado |
| 2 | `vCBSEstCred` | `vCBSEstCred` | Valor total da CBS estornada |

## W59F — NFe/infNFe/total/IBSCBSTot/gTribSN

```text
W59F|vIBSSN|vCBSSN|
```

Segmento no arquivo: `W59F`. Grupo XML relacionado: `NFe/infNFe/total/IBSCBSTot/gTribSN`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vIBSSN` | `vIBSSN` | Valor total do IBS do Simples Nacional na nota. |
| 2 | `vCBSSN` | `vCBSSN` | Valor total da CBS do Simples Nacional na nota. |

## W60 — NFe/infNFe/total

```text
W60|vNFTot|
```

Segmento no arquivo: `W60`. Grupo XML relacionado: `NFe/infNFe/total`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vNFTot` | `vNFTot` | Valor Total da NF considerando os impostos por fora IBS, CBS e IS |

## X — NFe/infNFe/transp

```text
X|modFrete|
```

Segmento no arquivo: `X`. Grupo XML relacionado: `NFe/infNFe/transp`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `modFrete` | `modFrete` | Modalidade do frete 0- Contratação do Frete por conta do Remetente (CIF); 1- Contratação do Frete por conta do destinatário/remetente (FOB); 2- Contratação do Frete por conta de terceiros; 3- Transporte próprio por conta do remetente; 4-… |

## X03 — NFe/infNFe/transp

```text
X03|xNome|IE|xEnder|xMun|UF|
```

Segmento no arquivo: `X03`. Grupo XML relacionado: `NFe/infNFe/transp`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `xNome` | `xNome` | Razão Social ou Nome do emitente |
| 2 | `IE` | `IE` | IE do emitente da NF de Produtor |
| 3 | `xEnder` | `xEnder` | Endereço completo |
| 4 | `xMun` | `xMun` | Nome do munícipio |
| 5 | `UF` | `UF` | Sigla da Unidade da Federação |

## X04 — NFe/infNFe/transp

```text
X04|CNPJ|
```

Segmento no arquivo: `X04`. Grupo XML relacionado: `NFe/infNFe/transp`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CNPJ` | `CNPJ` | CNPJ do transportador. |

## X05 — NFe/infNFe/transp

```text
X05|CPF|
```

Segmento no arquivo: `X05`. Grupo XML relacionado: `NFe/infNFe/transp`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CPF` | `CPF` | CPF do transportador. |

## X11 — NFe/infNFe/transp

```text
X11|VServ|VBCRet|PICMSRet|VICMSRet|CFOP|CMunFG|
```

Segmento no arquivo: `X11`. Grupo XML relacionado: `NFe/infNFe/transp`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `VServ` | `vServ` | Valor Total dos Serviços sob não-incidência ou não tributados pelo ICMS |
| 2 | `VBCRet` | `vBCRet` | BC da Retenção do ICMS |
| 3 | `PICMSRet` | `pICMSRet` | Alíquota da Retenção |
| 4 | `VICMSRet` | `vICMSRet` | Valor do ICMS Retido |
| 5 | `CFOP` | `CFOP` | Cfop |
| 6 | `CMunFG` | `cMunFG` | Código do Município de Ocorrência do Fato Gerador (utilizar a tabela do IBGE) |

## X18 — NFe/infNFe/transp

```text
X18|Placa|UF|RNTC|
```

Segmento no arquivo: `X18`. Grupo XML relacionado: `NFe/infNFe/transp`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `Placa` | `placa` | Placa do veículo (NT2011/004) |
| 2 | `UF` | `UF` | Sigla da Unidade da Federação |
| 3 | `RNTC` | `RNTC` | Registro Nacional de Transportador de Carga (ANTT) |

## X22_400 — NFe/infNFe/transp

```text
X22|Placa|UF|RNTC|vagao|balsa|
```

Segmento no arquivo: `X22`. Grupo XML relacionado: `NFe/infNFe/transp`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `Placa` | `placa` | Placa do veículo (NT2011/004) |
| 2 | `UF` | `UF` | Sigla da Unidade da Federação |
| 3 | `RNTC` | `RNTC` | Registro Nacional de Transportador de Carga (ANTT) |
| 4 | `vagao` | `vagao` | Identificação do vagão (v2.0) |
| 5 | `balsa` | `balsa` | Identificação da balsa (v2.0) |

## X26 — NFe/infNFe/transp

```text
X26|QVol|Esp|Marca|NVol|PesoL|PesoB|
```

Segmento no arquivo: `X26`. Grupo XML relacionado: `NFe/infNFe/transp`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `QVol` | `qVol` | Quantidade de volumes transportados |
| 2 | `Esp` | `esp` | Espécie dos volumes transportados |
| 3 | `Marca` | `marca` | Marca dos volumes transportados |
| 4 | `NVol` | `nVol` | Numeração dos volumes transportados |
| 5 | `PesoL` | `pesoL` | Peso líquido |
| 6 | `PesoB` | `pesoB` | Peso bruto |

## X33 — NFe/infNFe/transp

```text
X33|NLacre|
```

Segmento no arquivo: `X33`. Grupo XML relacionado: `NFe/infNFe/transp`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `NLacre` | `nLacre` | Número dos Lacres |

## Y02 — NFe/infNFe/cobr

```text
Y02|NFat|VOrig|VDesc|VLiq|
```

Segmento no arquivo: `Y02`. Grupo XML relacionado: `NFe/infNFe/cobr`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `NFat` | `nFat` | Número da fatura |
| 2 | `VOrig` | `vOrig` | Valor original da fatura |
| 3 | `VDesc` | `vDesc` | Valor do Desconto |
| 4 | `VLiq` | `vLiq` | Valor líquido da fatura |

## Y07 — NFe/infNFe/cobr

```text
Y07|NDup|DVenc|VDup|
```

Segmento no arquivo: `Y07`. Grupo XML relacionado: `NFe/infNFe/cobr`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `NDup` | `nDup` | Número da duplicata |
| 2 | `DVenc` | `dVenc` | Data de vencimento da duplicata (AAAA-MM-DD) |
| 3 | `VDup` | `vDup` | Valor da duplicata |

## YA_9 — NFe/infNFe/pag

```text
YA|indPag|tPag|xPag|vPag|CNPJ|tBand|cAut|tpIntegra|
```

Segmento no arquivo: `YA`. Grupo XML relacionado: `NFe/infNFe/pag`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `indPag` | `indPag` | Indicador da Forma de Pagamento:0-Pagamento à Vista;1-Pagamento à Prazo; |
| 2 | `tPag` | `tPag` | Forma de Pagamento: |
| 3 | `xPag` | `xPag` | Descrição do Meio de Pagamento |
| 4 | `vPag` | `vPag` | Valor do Pagamento. |
| 5 | `CNPJ` | `card/CNPJ` | CNPJ da credenciadora da operação de pagamento. |
| 6 | `tBand` | `tBand` | Bandeira da operadora de cartão |
| 7 | `cAut` | `cAut` | Número de autorização da operação com cartões, PIX, boletos e outros pagamentos eletrônicos |
| 8 | `tpIntegra` | `tpIntegra` | Tipo de Integração do processo de pagamento com o sistema de automação da empresa: 1 - Pagamento integrado com o sistema de automação da empresa (Ex.: equipamento TEF, Comércio Eletrônico, POS Integrado); 2 - Pagamento não integrado com… |

## YA_14 — NFe/infNFe/pag

```text
YA|indPag|tPag|xPag|vPag|dPag|CNPJPag|UFPag|CNPJ|tBand|cAut|tpIntegra|CNPJReceb|idTermPag|
```

Segmento no arquivo: `YA`. Grupo XML relacionado: `NFe/infNFe/pag`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `indPag` | `indPag` | Indicador da Forma de Pagamento:0-Pagamento à Vista;1-Pagamento à Prazo; |
| 2 | `tPag` | `tPag` | Forma de Pagamento: |
| 3 | `xPag` | `xPag` | Descrição do Meio de Pagamento |
| 4 | `vPag` | `vPag` | Valor do Pagamento. |
| 5 | `dPag` | `dPag` | Data de pagamento do DAR (AAAA-MM-DD) |
| 6 | `CNPJPag` | `CNPJPag` | CNPJ transacional do pagamento - Preencher informando o CNPJ do estabelecimento onde o pagamento foi processado/transacionado/recebido quando a emissão do documento fiscal ocorrer em estabelecimento distinto |
| 7 | `UFPag` | `UFPag` | UF do CNPJ do estabelecimento onde o pagamento foi processado/transacionado/recebido. |
| 8 | `CNPJ` | `card/CNPJ` | CNPJ da credenciadora da operação de pagamento. |
| 9 | `tBand` | `tBand` | Bandeira da operadora de cartão |
| 10 | `cAut` | `cAut` | Número de autorização da operação com cartões, PIX, boletos e outros pagamentos eletrônicos |
| 11 | `tpIntegra` | `tpIntegra` | Tipo de Integração do processo de pagamento com o sistema de automação da empresa: 1 - Pagamento integrado com o sistema de automação da empresa (Ex.: equipamento TEF, Comércio Eletrônico, POS Integrado); 2 - Pagamento não integrado com… |
| 12 | `CNPJReceb` | `CNPJReceb` | CNPJ do beneficiário do pagamento |
| 13 | `idTermPag` | `idTermPag` | Identificador do terminal de pagamento |

## YA04 — NFe/infNFe/pag

```text
YA04|tpIntegra|
```

Segmento no arquivo: `YA04`. Grupo XML relacionado: `NFe/infNFe/pag`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `tpIntegra` | `tpIntegra` | Tipo de Integração do processo de pagamento com o sistema de automação da empresa: 1 - Pagamento integrado com o sistema de automação da empresa (Ex.: equipamento TEF, Comércio Eletrônico, POS Integrado); 2 - Pagamento não integrado com… |

## YA04A — NFe/infNFe/pag

```text
YA04a|tpIntegra|
```

Segmento no arquivo: `YA04a`. Grupo XML relacionado: `NFe/infNFe/pag`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `tpIntegra` | `tpIntegra` | Tipo de Integração do processo de pagamento com o sistema de automação da empresa: 1 - Pagamento integrado com o sistema de automação da empresa (Ex.: equipamento TEF, Comércio Eletrônico, POS Integrado); 2 - Pagamento não integrado com… |

## YA09 — NFe/infNFe/pag

```text
YA09|vTroco|
```

Segmento no arquivo: `YA09`. Grupo XML relacionado: `NFe/infNFe/pag`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `vTroco` | `vTroco` | Valor do Troco. |

## YB — NFe/infNFe/infIntermed

```text
YB|CNPJ|idCadIntTran|
```

Segmento no arquivo: `YB`. Grupo XML relacionado: `NFe/infNFe/infIntermed`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CNPJ` | `CNPJ` | CNPJ do intermediador da transação. |
| 2 | `idCadIntTran` | `idCadIntTran` | Identificador cadastrado no intermediador |

## YV01 — NFe/infNFe/gPgtoVinc/gPgto

```text
YV01|nPag|idTransacao|tpMeioPgto|CNPJReceb|CNPJBasePSP|
```

Segmento no arquivo: `YV01`. Grupo XML relacionado: `NFe/infNFe/gPgtoVinc/gPgto`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `nPag` | `nPag` | Número sequencial do pagamento |
| 2 | `idTransacao` | `idTransacao` | Identificador da transação financeira, de acordo com a transação de pagamento |
| 3 | `tpMeioPgto` | `tpMeioPgto` | Código do meio de pagamento (ver IT DFe 2026.001) |
| 4 | `CNPJReceb` | `CNPJReceb` | CNPJ do beneficiário do pagamento |
| 5 | `CNPJBasePSP` | `CNPJBasePSP` | CNPJ base da instituição financeira ou de pagamento |

## Z — NFe/infNFe/infAdic

```text
Z|InfAdFisco|InfCpl|
```

Segmento no arquivo: `Z`. Grupo XML relacionado: `NFe/infNFe/infAdic`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `InfAdFisco` | `infAdFisco` | Informações adicionais de interesse do Fisco (v2.0) |
| 2 | `InfCpl` | `infCpl` | Informações complementares de interesse do Contribuinte |

## Z04 — NFe/infNFe/infAdic

```text
Z04|XCampo|XTexto|
```

Segmento no arquivo: `Z04`. Grupo XML relacionado: `NFe/infNFe/infAdic`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `XCampo` | `XCampo` | Nome do campo de observação do contribuinte ou do fisco. |
| 2 | `XTexto` | `XTexto` | Texto da observação do contribuinte ou do fisco. |

## Z07 — NFe/infNFe/infAdic

```text
Z07|XCampo|XTexto|
```

Segmento no arquivo: `Z07`. Grupo XML relacionado: `NFe/infNFe/infAdic`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `XCampo` | `XCampo` | Nome do campo de observação do contribuinte ou do fisco. |
| 2 | `XTexto` | `XTexto` | Texto da observação do contribuinte ou do fisco. |

## Z10 — NFe/infNFe/infAdic

```text
Z10|NProc|IndProc|
```

Segmento no arquivo: `Z10`. Grupo XML relacionado: `NFe/infNFe/infAdic`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `NProc` | `nProc` | Indentificador do processo ou ato concessório |
| 2 | `IndProc` | `indProc` | Origem do processo, informar com: 0 - SEFAZ; 1 - Justiça Federal; 2 - Justiça Estadual; 3 - Secex/RFB; 4 - CONFAZ; 9 - Outros. |

## Z10_4 — NFe/infNFe/infAdic

```text
Z10|NProc|IndProc|tpAto|
```

Segmento no arquivo: `Z10`. Grupo XML relacionado: `NFe/infNFe/infAdic`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `NProc` | `nProc` | Indentificador do processo ou ato concessório |
| 2 | `IndProc` | `indProc` | Origem do processo, informar com: 0 - SEFAZ; 1 - Justiça Federal; 2 - Justiça Estadual; 3 - Secex/RFB; 4 - CONFAZ; 9 - Outros. |
| 3 | `tpAto` | `tpAto` | Tipo do ato concessório Para origem do Processo na SEFAZ (indProc=0), informar o tipo de ato concessório: 08 - Termo de Acordo; 10 - Regime Especial; 12 - Autorização específica; 14 - Ajuste SINIEF; 15 - Convênio ICMS. |

## ZA_400 — NFe/infNFe/exporta

```text
ZA|UFSaidaPais|xLocExporta|xLocDespacho|
```

Segmento no arquivo: `ZA`. Grupo XML relacionado: `NFe/infNFe/exporta`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `UFSaidaPais` | `UFSaidaPais` | Sigla da UF de Embarque ou de transposição de fronteira |
| 2 | `xLocExporta` | `xLocExporta` | Local de Embarque ou de transposição de fronteira |
| 3 | `xLocDespacho` | `xLocDespacho` | Descrição do local de despacho |

## ZA01_400 — NFe/infNFe/exporta

```text
ZA01|UFSaidaPais|xLocExporta|xLocDespacho|
```

Segmento no arquivo: `ZA01`. Grupo XML relacionado: `NFe/infNFe/exporta`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `UFSaidaPais` | `UFSaidaPais` | Sigla da UF de Embarque ou de transposição de fronteira |
| 2 | `xLocExporta` | `xLocExporta` | Local de Embarque ou de transposição de fronteira |
| 3 | `xLocDespacho` | `xLocDespacho` | Descrição do local de despacho |

## ZB — NFe/infNFe/compra

```text
ZB|XNEmp|XPed|XCont|
```

Segmento no arquivo: `ZB`. Grupo XML relacionado: `NFe/infNFe/compra`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `XNEmp` | `xNEmp` | Informação da Nota de Empenho de compras públicas (NT2011/004) |
| 2 | `XPed` | `xPed` | pedido de compra - Informação de interesse do emissor para controle do B2B. |
| 3 | `XCont` | `xCont` | Informação do contrato |

## ZC — NFe/infNFe/cana

```text
ZC|safra|ref|qTotMes|qTotAnt|qTotGer|vFor|vTotDed|vLiqFor|
```

Segmento no arquivo: `ZC`. Grupo XML relacionado: `NFe/infNFe/cana`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `safra` | `safra` | Identificação da safra |
| 2 | `ref` | `ref` | Mês e Ano de Referência, formato: MM/AAAA |
| 3 | `qTotMes` | `qTotMes` | Total do mês |
| 4 | `qTotAnt` | `qTotAnt` | Total Anterior |
| 5 | `qTotGer` | `qTotGer` | Total Geral |
| 6 | `vFor` | `vFor` | Valor dos fornecimentos |
| 7 | `vTotDed` | `vTotDed` | Valor Total das Deduções |
| 8 | `vLiqFor` | `vLiqFor` | Valor Líquido dos fornecimentos |

## ZC01 — NFe/infNFe/cana

```text
ZC01|safra|ref|qTotMes|qTotAnt|qTotGer|vFor|vTotDed|vLiqFor|
```

Segmento no arquivo: `ZC01`. Grupo XML relacionado: `NFe/infNFe/cana`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `safra` | `safra` | Identificação da safra |
| 2 | `ref` | `ref` | Mês e Ano de Referência, formato: MM/AAAA |
| 3 | `qTotMes` | `qTotMes` | Total do mês |
| 4 | `qTotAnt` | `qTotAnt` | Total Anterior |
| 5 | `qTotGer` | `qTotGer` | Total Geral |
| 6 | `vFor` | `vFor` | Valor dos fornecimentos |
| 7 | `vTotDed` | `vTotDed` | Valor Total das Deduções |
| 8 | `vLiqFor` | `vLiqFor` | Valor Líquido dos fornecimentos |

## ZC04 — NFe/infNFe/cana

```text
ZC04|dia|qtde|
```

Segmento no arquivo: `ZC04`. Grupo XML relacionado: `NFe/infNFe/cana`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `dia` | `dia` | Número do dia |
| 2 | `qtde` | `qtde` | Quantidade em quilogramas - peso líquido |

## ZC10 — NFe/infNFe/cana

```text
ZC10|xDed|vDed|
```

Segmento no arquivo: `ZC10`. Grupo XML relacionado: `NFe/infNFe/cana`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `xDed` | `xDed` | Descrição da Dedução |
| 2 | `vDed` | `vDed` | valor da dedução |

## ZD — NFe/infNFe/infRespTec

```text
ZD|CNPJ|xContato|email|fone|idCSRT|hashCSRT|
```

Segmento no arquivo: `ZD`. Grupo XML relacionado: `NFe/infNFe/infRespTec`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CNPJ` | `CNPJ` | CNPJ do responsável técnico. |
| 2 | `xContato` | `xContato` | Informar o nome da pessoa a ser contatada na empresa desenvolvedora do sistema utilizado na emissão do documento fiscal eletrônico. |
| 3 | `email` | `email` | Informar o e-mail do destinatário. |
| 4 | `fone` | `fone` | Telefone |
| 5 | `idCSRT` | `idCSRT` | Identificador do CSRT utilizado para montar o hash do CSRT |
| 6 | `hashCSRT` | `hashCSRT` | O hashCSRT é o resultado da função hash (SHA-1 – Base64) do CSRT fornecido pelo fisco mais a Chave de Acesso da NFe. |

## ZF02 — NFe/infNFe/agropecuario/defensivo

```text
ZF02|nReceituario|CPFRespTec|
```

Segmento no arquivo: `ZF02`. Grupo XML relacionado: `NFe/infNFe/agropecuario/defensivo`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `nReceituario` | `nReceituario` | Número do Receituário ou Receita do Defensivo / Agrotóxico |
| 2 | `CPFRespTec` | `CPFRespTec` | CPF do Responsável Técnico pelo receituário |

## ZF04 — NFe/infNFe/agropecuario/guiaTransito

```text
ZF04|tpGuia|UFGuia|serieGuia|nGuia|
```

Segmento no arquivo: `ZF04`. Grupo XML relacionado: `NFe/infNFe/agropecuario/guiaTransito`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `tpGuia` | `tpGuia` | Tipo da Guia: 1 - GTA; 2 - TTA; 3 - DTA; 4 - ATV; 5 - PTV; 6 - GTV; 7 - Guia Florestal (DOF, SisFlora - PA e MT, SIAM - MG) |
| 2 | `UFGuia` | `UFGuia` | UF de emissão da guia. |
| 3 | `serieGuia` | `serieGuia` | Série da Guia |
| 4 | `nGuia` | `nGuia` | Número da Guia |
