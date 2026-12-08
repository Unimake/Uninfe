# Identificação, partes e locais — referência do TXT de NF-e/NFC-e

Identificação da nota, documentos referenciados, emitente, destinatário, retirada e entrega.

A ordem dos campos é a ordem dos pipes. Um pipe final encerra o último campo. Uma linha vazia entre dois pipes significa campo não informado; `0` ou `0.00` é valor informado e pode produzir tag zero. A presença de um campo no catálogo não dispensa as regras de obrigatoriedade, exclusividade, precisão e validação do XML.

As descrições dos campos acompanham o XSD incorporado à DLL; em nomes repetidos, interprete-as no contexto do grupo XML indicado. Alguns campos do TXT são auxiliares ou variantes históricas e não correspondem literalmente a uma tag: confirme o XML resultante ao integrar.

Consulte também o [guia de uso](../conversao-txt-para-xml.md), o [índice dos blocos](./README.md) e o [leiaute oficial da NF-e/NFC-e](https://moc.sped.fazenda.pr.gov.br/NFe_NFCe/Leiaute.html).

## A — NFe/infNFe (atributos)

```text
A|versao|Id|
```

Segmento no arquivo: `A`. Grupo XML relacionado: `NFe/infNFe (atributos)`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `versao` | `versao` | Versão do leiaute XML, normalmente 4.00. |
| 2 | `Id` | `Id` | Identificador da NF-e: chave de acesso precedida por NFe. |

## B_23 — NFe/infNFe/ide

```text
B|cUF|cNF|NatOp|mod|serie|nNF|dhEmi|dhSaiEnt|tpNF|idDest|cMunFG|TpImp|TpEmis|cDV|TpAmb|FinNFe|indFinal|indPres|ProcEmi|VerProc|dhCont|xJust|
```

Segmento no arquivo: `B`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cUF` | `cUF` | Código da UF do emitente do Documento Fiscal. |
| 2 | `cNF` | `cNF` | Código numérico que compõe a Chave de Acesso. |
| 3 | `NatOp` | `natOp` | Descrição da Natureza da Operação |
| 4 | `mod` | `mod` | Código do modelo do Documento Fiscal. |
| 5 | `serie` | `serie` | Série do Documento Fiscal |
| 6 | `nNF` | `nNF` | Número do Documento Fiscal |
| 7 | `dhEmi` | `dhEmi` | Data e Hora de emissão do Documento Fiscal (AAAA-MM-DDThh:mm:ssTZD) ex.: 2012-09-01T13:00:00-03:00 |
| 8 | `dhSaiEnt` | `dhSaiEnt` | Data e Hora da saída ou de entrada da mercadoria / produto (AAAA-MM-DDTHH:mm:ssTZD) |
| 9 | `tpNF` | `tpNF` | Tipo do Documento Fiscal (0 - entrada; 1 - saída) |
| 10 | `idDest` | `idDest` | Identificador de Local de destino da operação (1-Interna;2-Interestadual;3-Exterior) |
| 11 | `cMunFG` | `cMunFG` | Código do Município de Ocorrência do Fato Gerador (utilizar a tabela do IBGE) |
| 12 | `TpImp` | `tpImp` | Formato de impressão do DANFE: 0 - Sem DANFE; 1 - DANFE Retrato; 2 - DANFE Paisagem; 3 - DANFE Simplificado; 4 - DANFE NFC-e; 5 - DANFE NFC-e em mensagem eletrônica; 6 - DANFE Simplificado Tipo 2 (nas condições do Ajuste SINIEF 13/26). |
| 13 | `TpEmis` | `tpEmis` | Forma de emissão da NF-e: 1 - Normal; 2 - Contingência FS; 3 - Regime Especial NFF (NT 2021.002); 4 - Contingência DPEC; 5 - Contingência FSDA; 6 - Contingência SVC - AN; 7 - Contingência SVC - RS; 9 - Contingência off-line da NFC-e e da… |
| 14 | `cDV` | `cDV` | Digito Verificador da Chave de Acesso da NF-e |
| 15 | `TpAmb` | `tpAmb` | Identificação do Ambiente: 1 - Produção 2 - Homologação |
| 16 | `FinNFe` | `finNFe` | Finalidade da emissão da NF-e: 1 - NFe normal 2 - NFe complementar 3 - NFe de ajuste 4 - Devolução/Retorno 5 - Nota de crédito 6 - Nota de débito |
| 17 | `indFinal` | `indFinal` | Indica operação com consumidor final (0-Não;1-Consumidor Final) |
| 18 | `indPres` | `indPres` | Indicador de presença do comprador no estabelecimento comercial no momento da oepração: 0 - Não se aplica (ex.: Nota Fiscal complementar ou de ajuste); 1 - Operação presencial; 2 - Operação não presencial, internet; 3 - Operação não pres… |
| 19 | `ProcEmi` | `procEmi` | Processo de emissão utilizado com a seguinte codificação: 0 - emissão de NF-e com aplicativo do contribuinte; 1 - emissão de NF-e avulsa pelo Fisco; 2 - emissão de NF-e avulsa, pelo contribuinte com seu certificado digital, através do si… |
| 20 | `VerProc` | `verProc` | versão do aplicativo utilizado no processo de emissão |
| 21 | `dhCont` | `dhCont` | Informar a data e hora de entrada em contingência contingência no formato (AAAA-MM-DDThh:mm:ssTZD) ex.: 2012-09-01T13:00:00-03:00. |
| 22 | `xJust` | `xJust` | Informar a Justificativa da entrada |

## B_24 — NFe/infNFe/ide

```text
B|cUF|cNF|NatOp|mod|serie|nNF|dhEmi|dhSaiEnt|tpNF|idDest|cMunFG|TpImp|TpEmis|cDV|TpAmb|FinNFe|indFinal|indPres|indIntermed|ProcEmi|VerProc|dhCont|xJust|
```

Segmento no arquivo: `B`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cUF` | `cUF` | Código da UF do emitente do Documento Fiscal. |
| 2 | `cNF` | `cNF` | Código numérico que compõe a Chave de Acesso. |
| 3 | `NatOp` | `natOp` | Descrição da Natureza da Operação |
| 4 | `mod` | `mod` | Código do modelo do Documento Fiscal. |
| 5 | `serie` | `serie` | Série do Documento Fiscal |
| 6 | `nNF` | `nNF` | Número do Documento Fiscal |
| 7 | `dhEmi` | `dhEmi` | Data e Hora de emissão do Documento Fiscal (AAAA-MM-DDThh:mm:ssTZD) ex.: 2012-09-01T13:00:00-03:00 |
| 8 | `dhSaiEnt` | `dhSaiEnt` | Data e Hora da saída ou de entrada da mercadoria / produto (AAAA-MM-DDTHH:mm:ssTZD) |
| 9 | `tpNF` | `tpNF` | Tipo do Documento Fiscal (0 - entrada; 1 - saída) |
| 10 | `idDest` | `idDest` | Identificador de Local de destino da operação (1-Interna;2-Interestadual;3-Exterior) |
| 11 | `cMunFG` | `cMunFG` | Código do Município de Ocorrência do Fato Gerador (utilizar a tabela do IBGE) |
| 12 | `TpImp` | `tpImp` | Formato de impressão do DANFE: 0 - Sem DANFE; 1 - DANFE Retrato; 2 - DANFE Paisagem; 3 - DANFE Simplificado; 4 - DANFE NFC-e; 5 - DANFE NFC-e em mensagem eletrônica; 6 - DANFE Simplificado Tipo 2 (nas condições do Ajuste SINIEF 13/26). |
| 13 | `TpEmis` | `tpEmis` | Forma de emissão da NF-e: 1 - Normal; 2 - Contingência FS; 3 - Regime Especial NFF (NT 2021.002); 4 - Contingência DPEC; 5 - Contingência FSDA; 6 - Contingência SVC - AN; 7 - Contingência SVC - RS; 9 - Contingência off-line da NFC-e e da… |
| 14 | `cDV` | `cDV` | Digito Verificador da Chave de Acesso da NF-e |
| 15 | `TpAmb` | `tpAmb` | Identificação do Ambiente: 1 - Produção 2 - Homologação |
| 16 | `FinNFe` | `finNFe` | Finalidade da emissão da NF-e: 1 - NFe normal 2 - NFe complementar 3 - NFe de ajuste 4 - Devolução/Retorno 5 - Nota de crédito 6 - Nota de débito |
| 17 | `indFinal` | `indFinal` | Indica operação com consumidor final (0-Não;1-Consumidor Final) |
| 18 | `indPres` | `indPres` | Indicador de presença do comprador no estabelecimento comercial no momento da oepração: 0 - Não se aplica (ex.: Nota Fiscal complementar ou de ajuste); 1 - Operação presencial; 2 - Operação não presencial, internet; 3 - Operação não pres… |
| 19 | `indIntermed` | `indIntermed` | Indicador de intermediador/marketplace 0=Operação sem intermediador (em site ou plataforma própria) 1=Operação em site ou plataforma de terceiros (intermediadores/marketplace) |
| 20 | `ProcEmi` | `procEmi` | Processo de emissão utilizado com a seguinte codificação: 0 - emissão de NF-e com aplicativo do contribuinte; 1 - emissão de NF-e avulsa pelo Fisco; 2 - emissão de NF-e avulsa, pelo contribuinte com seu certificado digital, através do si… |
| 21 | `VerProc` | `verProc` | versão do aplicativo utilizado no processo de emissão |
| 22 | `dhCont` | `dhCont` | Informar a data e hora de entrada em contingência contingência no formato (AAAA-MM-DDThh:mm:ssTZD) ex.: 2012-09-01T13:00:00-03:00. |
| 23 | `xJust` | `xJust` | Informar a Justificativa da entrada |

## B_26 — NFe/infNFe/ide

```text
B|cUF|cNF|NatOp|mod|serie|nNF|dhEmi|dhSaiEnt|tpNF|idDest|cMunFG|TpImp|TpEmis|cDV|TpAmb|FinNFe|tpNFDebito|tpNFCredito|indFinal|indPres|indIntermed|ProcEmi|VerProc|dhCont|xJust|
```

Segmento no arquivo: `B`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cUF` | `cUF` | Código da UF do emitente do Documento Fiscal. |
| 2 | `cNF` | `cNF` | Código numérico que compõe a Chave de Acesso. |
| 3 | `NatOp` | `natOp` | Descrição da Natureza da Operação |
| 4 | `mod` | `mod` | Código do modelo do Documento Fiscal. |
| 5 | `serie` | `serie` | Série do Documento Fiscal |
| 6 | `nNF` | `nNF` | Número do Documento Fiscal |
| 7 | `dhEmi` | `dhEmi` | Data e Hora de emissão do Documento Fiscal (AAAA-MM-DDThh:mm:ssTZD) ex.: 2012-09-01T13:00:00-03:00 |
| 8 | `dhSaiEnt` | `dhSaiEnt` | Data e Hora da saída ou de entrada da mercadoria / produto (AAAA-MM-DDTHH:mm:ssTZD) |
| 9 | `tpNF` | `tpNF` | Tipo do Documento Fiscal (0 - entrada; 1 - saída) |
| 10 | `idDest` | `idDest` | Identificador de Local de destino da operação (1-Interna;2-Interestadual;3-Exterior) |
| 11 | `cMunFG` | `cMunFG` | Código do Município de Ocorrência do Fato Gerador (utilizar a tabela do IBGE) |
| 12 | `TpImp` | `tpImp` | Formato de impressão do DANFE: 0 - Sem DANFE; 1 - DANFE Retrato; 2 - DANFE Paisagem; 3 - DANFE Simplificado; 4 - DANFE NFC-e; 5 - DANFE NFC-e em mensagem eletrônica; 6 - DANFE Simplificado Tipo 2 (nas condições do Ajuste SINIEF 13/26). |
| 13 | `TpEmis` | `tpEmis` | Forma de emissão da NF-e: 1 - Normal; 2 - Contingência FS; 3 - Regime Especial NFF (NT 2021.002); 4 - Contingência DPEC; 5 - Contingência FSDA; 6 - Contingência SVC - AN; 7 - Contingência SVC - RS; 9 - Contingência off-line da NFC-e e da… |
| 14 | `cDV` | `cDV` | Digito Verificador da Chave de Acesso da NF-e |
| 15 | `TpAmb` | `tpAmb` | Identificação do Ambiente: 1 - Produção 2 - Homologação |
| 16 | `FinNFe` | `finNFe` | Finalidade da emissão da NF-e: 1 - NFe normal 2 - NFe complementar 3 - NFe de ajuste 4 - Devolução/Retorno 5 - Nota de crédito 6 - Nota de débito |
| 17 | `tpNFDebito` | `tpNFDebito` | Tipo de Nota de Débito |
| 18 | `tpNFCredito` | `tpNFCredito` | Tipo de Nota de Crédito |
| 19 | `indFinal` | `indFinal` | Indica operação com consumidor final (0-Não;1-Consumidor Final) |
| 20 | `indPres` | `indPres` | Indicador de presença do comprador no estabelecimento comercial no momento da oepração: 0 - Não se aplica (ex.: Nota Fiscal complementar ou de ajuste); 1 - Operação presencial; 2 - Operação não presencial, internet; 3 - Operação não pres… |
| 21 | `indIntermed` | `indIntermed` | Indicador de intermediador/marketplace 0=Operação sem intermediador (em site ou plataforma própria) 1=Operação em site ou plataforma de terceiros (intermediadores/marketplace) |
| 22 | `ProcEmi` | `procEmi` | Processo de emissão utilizado com a seguinte codificação: 0 - emissão de NF-e com aplicativo do contribuinte; 1 - emissão de NF-e avulsa pelo Fisco; 2 - emissão de NF-e avulsa, pelo contribuinte com seu certificado digital, através do si… |
| 23 | `VerProc` | `verProc` | versão do aplicativo utilizado no processo de emissão |
| 24 | `dhCont` | `dhCont` | Informar a data e hora de entrada em contingência contingência no formato (AAAA-MM-DDThh:mm:ssTZD) ex.: 2012-09-01T13:00:00-03:00. |
| 25 | `xJust` | `xJust` | Informar a Justificativa da entrada |

## B_27 — NFe/infNFe/ide

```text
B|cUF|cNF|NatOp|mod|serie|nNF|dhEmi|dhSaiEnt|tpNF|idDest|cMunFG|cMunFGIBS|TpImp|TpEmis|cDV|TpAmb|FinNFe|tpNFDebito|tpNFCredito|indFinal|indPres|indIntermed|ProcEmi|VerProc|dhCont|xJust|
```

Segmento no arquivo: `B`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cUF` | `cUF` | Código da UF do emitente do Documento Fiscal. |
| 2 | `cNF` | `cNF` | Código numérico que compõe a Chave de Acesso. |
| 3 | `NatOp` | `natOp` | Descrição da Natureza da Operação |
| 4 | `mod` | `mod` | Código do modelo do Documento Fiscal. |
| 5 | `serie` | `serie` | Série do Documento Fiscal |
| 6 | `nNF` | `nNF` | Número do Documento Fiscal |
| 7 | `dhEmi` | `dhEmi` | Data e Hora de emissão do Documento Fiscal (AAAA-MM-DDThh:mm:ssTZD) ex.: 2012-09-01T13:00:00-03:00 |
| 8 | `dhSaiEnt` | `dhSaiEnt` | Data e Hora da saída ou de entrada da mercadoria / produto (AAAA-MM-DDTHH:mm:ssTZD) |
| 9 | `tpNF` | `tpNF` | Tipo do Documento Fiscal (0 - entrada; 1 - saída) |
| 10 | `idDest` | `idDest` | Identificador de Local de destino da operação (1-Interna;2-Interestadual;3-Exterior) |
| 11 | `cMunFG` | `cMunFG` | Código do Município de Ocorrência do Fato Gerador (utilizar a tabela do IBGE) |
| 12 | `cMunFGIBS` | `cMunFGIBS` | Informar o município de ocorrência do fato gerador do fato gerador do IBS / CBS. |
| 13 | `TpImp` | `tpImp` | Formato de impressão do DANFE: 0 - Sem DANFE; 1 - DANFE Retrato; 2 - DANFE Paisagem; 3 - DANFE Simplificado; 4 - DANFE NFC-e; 5 - DANFE NFC-e em mensagem eletrônica; 6 - DANFE Simplificado Tipo 2 (nas condições do Ajuste SINIEF 13/26). |
| 14 | `TpEmis` | `tpEmis` | Forma de emissão da NF-e: 1 - Normal; 2 - Contingência FS; 3 - Regime Especial NFF (NT 2021.002); 4 - Contingência DPEC; 5 - Contingência FSDA; 6 - Contingência SVC - AN; 7 - Contingência SVC - RS; 9 - Contingência off-line da NFC-e e da… |
| 15 | `cDV` | `cDV` | Digito Verificador da Chave de Acesso da NF-e |
| 16 | `TpAmb` | `tpAmb` | Identificação do Ambiente: 1 - Produção 2 - Homologação |
| 17 | `FinNFe` | `finNFe` | Finalidade da emissão da NF-e: 1 - NFe normal 2 - NFe complementar 3 - NFe de ajuste 4 - Devolução/Retorno 5 - Nota de crédito 6 - Nota de débito |
| 18 | `tpNFDebito` | `tpNFDebito` | Tipo de Nota de Débito |
| 19 | `tpNFCredito` | `tpNFCredito` | Tipo de Nota de Crédito |
| 20 | `indFinal` | `indFinal` | Indica operação com consumidor final (0-Não;1-Consumidor Final) |
| 21 | `indPres` | `indPres` | Indicador de presença do comprador no estabelecimento comercial no momento da oepração: 0 - Não se aplica (ex.: Nota Fiscal complementar ou de ajuste); 1 - Operação presencial; 2 - Operação não presencial, internet; 3 - Operação não pres… |
| 22 | `indIntermed` | `indIntermed` | Indicador de intermediador/marketplace 0=Operação sem intermediador (em site ou plataforma própria) 1=Operação em site ou plataforma de terceiros (intermediadores/marketplace) |
| 23 | `ProcEmi` | `procEmi` | Processo de emissão utilizado com a seguinte codificação: 0 - emissão de NF-e com aplicativo do contribuinte; 1 - emissão de NF-e avulsa pelo Fisco; 2 - emissão de NF-e avulsa, pelo contribuinte com seu certificado digital, através do si… |
| 24 | `VerProc` | `verProc` | versão do aplicativo utilizado no processo de emissão |
| 25 | `dhCont` | `dhCont` | Informar a data e hora de entrada em contingência contingência no formato (AAAA-MM-DDThh:mm:ssTZD) ex.: 2012-09-01T13:00:00-03:00. |
| 26 | `xJust` | `xJust` | Informar a Justificativa da entrada |

## B_28 — NFe/infNFe/ide

```text
B|cUF|cNF|NatOp|mod|serie|nNF|dhEmi|dhSaiEnt|dPrevEntrega|tpNF|idDest|cMunFG|cMunFGIBS|TpImp|TpEmis|cDV|TpAmb|FinNFe|tpNFDebito|tpNFCredito|indFinal|indPres|indIntermed|ProcEmi|VerProc|dhCont|xJust|
```

Segmento no arquivo: `B`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cUF` | `cUF` | Código da UF do emitente do Documento Fiscal. |
| 2 | `cNF` | `cNF` | Código numérico que compõe a Chave de Acesso. |
| 3 | `NatOp` | `natOp` | Descrição da Natureza da Operação |
| 4 | `mod` | `mod` | Código do modelo do Documento Fiscal. |
| 5 | `serie` | `serie` | Série do Documento Fiscal |
| 6 | `nNF` | `nNF` | Número do Documento Fiscal |
| 7 | `dhEmi` | `dhEmi` | Data e Hora de emissão do Documento Fiscal (AAAA-MM-DDThh:mm:ssTZD) ex.: 2012-09-01T13:00:00-03:00 |
| 8 | `dhSaiEnt` | `dhSaiEnt` | Data e Hora da saída ou de entrada da mercadoria / produto (AAAA-MM-DDTHH:mm:ssTZD) |
| 9 | `dPrevEntrega` | `dPrevEntrega` | Data da previsão de entrega ou disponibilização do bem (AAAA-MM-DD) |
| 10 | `tpNF` | `tpNF` | Tipo do Documento Fiscal (0 - entrada; 1 - saída) |
| 11 | `idDest` | `idDest` | Identificador de Local de destino da operação (1-Interna;2-Interestadual;3-Exterior) |
| 12 | `cMunFG` | `cMunFG` | Código do Município de Ocorrência do Fato Gerador (utilizar a tabela do IBGE) |
| 13 | `cMunFGIBS` | `cMunFGIBS` | Informar o município de ocorrência do fato gerador do fato gerador do IBS / CBS. |
| 14 | `TpImp` | `tpImp` | Formato de impressão do DANFE: 0 - Sem DANFE; 1 - DANFE Retrato; 2 - DANFE Paisagem; 3 - DANFE Simplificado; 4 - DANFE NFC-e; 5 - DANFE NFC-e em mensagem eletrônica; 6 - DANFE Simplificado Tipo 2 (nas condições do Ajuste SINIEF 13/26). |
| 15 | `TpEmis` | `tpEmis` | Forma de emissão da NF-e: 1 - Normal; 2 - Contingência FS; 3 - Regime Especial NFF (NT 2021.002); 4 - Contingência DPEC; 5 - Contingência FSDA; 6 - Contingência SVC - AN; 7 - Contingência SVC - RS; 9 - Contingência off-line da NFC-e e da… |
| 16 | `cDV` | `cDV` | Digito Verificador da Chave de Acesso da NF-e |
| 17 | `TpAmb` | `tpAmb` | Identificação do Ambiente: 1 - Produção 2 - Homologação |
| 18 | `FinNFe` | `finNFe` | Finalidade da emissão da NF-e: 1 - NFe normal 2 - NFe complementar 3 - NFe de ajuste 4 - Devolução/Retorno 5 - Nota de crédito 6 - Nota de débito |
| 19 | `tpNFDebito` | `tpNFDebito` | Tipo de Nota de Débito |
| 20 | `tpNFCredito` | `tpNFCredito` | Tipo de Nota de Crédito |
| 21 | `indFinal` | `indFinal` | Indica operação com consumidor final (0-Não;1-Consumidor Final) |
| 22 | `indPres` | `indPres` | Indicador de presença do comprador no estabelecimento comercial no momento da oepração: 0 - Não se aplica (ex.: Nota Fiscal complementar ou de ajuste); 1 - Operação presencial; 2 - Operação não presencial, internet; 3 - Operação não pres… |
| 23 | `indIntermed` | `indIntermed` | Indicador de intermediador/marketplace 0=Operação sem intermediador (em site ou plataforma própria) 1=Operação em site ou plataforma de terceiros (intermediadores/marketplace) |
| 24 | `ProcEmi` | `procEmi` | Processo de emissão utilizado com a seguinte codificação: 0 - emissão de NF-e com aplicativo do contribuinte; 1 - emissão de NF-e avulsa pelo Fisco; 2 - emissão de NF-e avulsa, pelo contribuinte com seu certificado digital, através do si… |
| 25 | `VerProc` | `verProc` | versão do aplicativo utilizado no processo de emissão |
| 26 | `dhCont` | `dhCont` | Informar a data e hora de entrada em contingência contingência no formato (AAAA-MM-DDThh:mm:ssTZD) ex.: 2012-09-01T13:00:00-03:00. |
| 27 | `xJust` | `xJust` | Informar a Justificativa da entrada |

## B25D — NFe/infNFe/ide

```text
B25d|cIndOp|
```

Segmento no arquivo: `B25d`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cIndOp` | `cIndOp` | Código indicador do local da operação de fornecimento |

## B13 — NFe/infNFe/ide

```text
B13|refNFe|
```

Segmento no arquivo: `B13`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `refNFe` | `refNFe` | Chave de acesso das NF-e referenciadas. |

## BA02 — NFe/infNFe/ide

```text
BA02|refNFe|
```

Segmento no arquivo: `BA02`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `refNFe` | `refNFe` | Chave de acesso das NF-e referenciadas. |

## BA03 — NFe/infNFe/ide

```text
BA03|cUF|AAMM|CNPJ|mod|serie|nNF|
```

Segmento no arquivo: `BA03`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cUF` | `cUF` | Código da UF do emitente do Documento Fiscal. |
| 2 | `AAMM` | `AAMM` | AAMM da emissão |
| 3 | `CNPJ` | `CNPJ` | CNPJ do emitente do documento fiscal referenciado |
| 4 | `mod` | `mod` | Código do modelo do Documento Fiscal. |
| 5 | `serie` | `serie` | Série do Documento Fiscal |
| 6 | `nNF` | `nNF` | Número do Documento Fiscal |

## BA10 — NFe/infNFe/ide

```text
BA10|cUF|AAMM|IE|mod|serie|nNF|refCTe|
```

Segmento no arquivo: `BA10`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cUF` | `cUF` | Código da UF do emitente do Documento Fiscal. |
| 2 | `AAMM` | `AAMM` | AAMM da emissão |
| 3 | `IE` | `IE` | IE do emitente da NF de Produtor |
| 4 | `mod` | `mod` | Código do modelo do Documento Fiscal. |
| 5 | `serie` | `serie` | Série do Documento Fiscal |
| 6 | `nNF` | `nNF` | Número do Documento Fiscal |
| 7 | `refCTe` | `refCTe` | Utilizar esta TAG para referenciar um CT-e emitido anteriormente, vinculada a NF-e atual |

## B20A — NFe/infNFe/ide

```text
B20a|cUF|AAMM|IE|mod|serie|nNF|
```

Segmento no arquivo: `B20a`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cUF` | `cUF` | Código da UF do emitente do Documento Fiscal. |
| 2 | `AAMM` | `AAMM` | AAMM da emissão |
| 3 | `IE` | `IE` | IE do emitente da NF de Produtor |
| 4 | `mod` | `mod` | Código do modelo do Documento Fiscal. |
| 5 | `serie` | `serie` | Série do Documento Fiscal |
| 6 | `nNF` | `nNF` | Número do Documento Fiscal |

## B20D — NFe/infNFe/ide

```text
B20d|CNPJ|
```

Segmento no arquivo: `B20d`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CNPJ` | `CNPJ` | CNPJ do emitente do documento fiscal referenciado |

## BA13 — NFe/infNFe/ide

```text
BA13|CNPJ|
```

Segmento no arquivo: `BA13`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CNPJ` | `CNPJ` | CNPJ do emitente do documento fiscal referenciado |

## B20E — NFe/infNFe/ide

```text
B20e|CPF|
```

Segmento no arquivo: `B20e`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CPF` | `CPF` | CPF do emitente da NF de produtor |

## BA14 — NFe/infNFe/ide

```text
BA14|CPF|
```

Segmento no arquivo: `BA14`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CPF` | `CPF` | CPF do emitente da NF de produtor |

## B20I — NFe/infNFe/ide

```text
B20i|refCTe|
```

Segmento no arquivo: `B20i`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `refCTe` | `refCTe` | Utilizar esta TAG para referenciar um CT-e emitido anteriormente, vinculada a NF-e atual |

## BA19 — NFe/infNFe/ide

```text
BA19|refCTe|
```

Segmento no arquivo: `BA19`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `refCTe` | `refCTe` | Utilizar esta TAG para referenciar um CT-e emitido anteriormente, vinculada a NF-e atual |

## B20J — NFe/infNFe/ide

```text
B20j|mod|nECF|nCOO|
```

Segmento no arquivo: `B20j`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `mod` | `mod` | Código do modelo do Documento Fiscal. |
| 2 | `nECF` | `nECF` | Informar o número de ordem seqüencial do ECF que emitiu o Cupom Fiscal vinculado à NF-e |
| 3 | `nCOO` | `nCOO` | Informar o Número do Contador de Ordem de Operação - COO vinculado à NF-e |

## BA20 — NFe/infNFe/ide

```text
BA20|mod|nECF|nCOO|
```

Segmento no arquivo: `BA20`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `mod` | `mod` | Código do modelo do Documento Fiscal. |
| 2 | `nECF` | `nECF` | Informar o número de ordem seqüencial do ECF que emitiu o Cupom Fiscal vinculado à NF-e |
| 3 | `nCOO` | `nCOO` | Informar o Número do Contador de Ordem de Operação - COO vinculado à NF-e |

## BB01 — NFe/infNFe/ide

```text
BB01|tpEnteGov|pRedutor|tpOperGov|refDFeAnt|
```

Segmento no arquivo: `BB01`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `tpEnteGov` | `tpEnteGov` | Para administração pública direta e suas autarquias e fundações: 1=União 2=Estados 3=Distrito Federal 4=Municípios 5=Consórcio Público 6=Comitê Gestor do IBS |
| 2 | `pRedutor` | `pRedutor` | Percentual de redução de aliquota em compra governamental |
| 3 | `tpOperGov` | `tpOperGov` | Tipo da operação com ente governamental: 1 – Fornecimento com pagamento posterior; 2 - Recebimento do pagamento com fornecimento já realizado; 3 – Fornecimento com pagamento já realizado; 4 – Recebimento do pagamento com fornecimento pos… |
| 4 | `refDFeAnt` | `refDFeAnt` | Chave de acesso do documento fiscal anterior. |

## BB05 — NFe/infNFe/ide

```text
BB05|refDFeAnt|
```

Segmento no arquivo: `BB05`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `refDFeAnt` | `refDFeAnt` | Chave de acesso do documento fiscal anterior. |

## BC01 — NFe/infNFe/ide

```text
BC01|refNFe|
```

Segmento no arquivo: `BC01`. Grupo XML relacionado: `NFe/infNFe/ide`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `refNFe` | `refNFe` | Chave de acesso das NF-e referenciadas. |

## C — NFe/infNFe/emit

```text
C|xNome|xFant|IE|IEST|IM|CNAE|CRT|ISUFEmit|
```

Segmento no arquivo: `C`. Grupo XML relacionado: `NFe/infNFe/emit`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `xNome` | `xNome` | Razão Social ou Nome do emitente |
| 2 | `xFant` | `xFant` | Nome fantasia |
| 3 | `IE` | `IE` | IE do emitente da NF de Produtor |
| 4 | `IEST` | `IEST` | Inscricao Estadual do Substituto Tributário |
| 5 | `IM` | `IM` | Inscrição Municipal |
| 6 | `CNAE` | `CNAE` | CNAE Fiscal |
| 7 | `CRT` | `CRT` | Código de Regime Tributário. |
| 8 | `ISUFEmit` | `ISUFEmit` | Inscrição do emitente na Suframa |

## C02 — NFe/infNFe/emit

```text
C02|CNPJ|
```

Segmento no arquivo: `C02`. Grupo XML relacionado: `NFe/infNFe/emit`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CNPJ` | `CNPJ` | CNPJ do emitente do documento fiscal referenciado |

## C02A — NFe/infNFe/emit

```text
C02a|CPF|
```

Segmento no arquivo: `C02a`. Grupo XML relacionado: `NFe/infNFe/emit`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CPF` | `CPF` | CPF do emitente da NF de produtor |

## C05 — NFe/infNFe/emit

```text
C05|xLgr|nro|xCpl|xBairro|cMun|xMun|UF|CEP|cPais|xPais|fone|
```

Segmento no arquivo: `C05`. Grupo XML relacionado: `NFe/infNFe/emit`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `xLgr` | `xLgr` | Logradouro |
| 2 | `nro` | `nro` | Número |
| 3 | `xCpl` | `xCpl` | Complemento |
| 4 | `xBairro` | `xBairro` | Bairro |
| 5 | `cMun` | `cMun` | Código do Município de Incidência do Imposto |
| 6 | `xMun` | `xMun` | Nome do munícipio |
| 7 | `UF` | `UF` | Sigla da Unidade da Federação |
| 8 | `CEP` | `CEP` | CEP |
| 9 | `cPais` | `cPais` | Código de Pais |
| 10 | `xPais` | `xPais` | Nome do país |
| 11 | `fone` | `fone` | Telefone |

## C21 — NFe/infNFe/emit

```text
C21|tpRegimeIBSCBS|
```

Segmento no arquivo: `C21`. Grupo XML relacionado: `NFe/infNFe/emit`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `tpRegimeIBSCBS` | `tpRegimeIBSCBS` | Tipo de Regime de Apuração do IBS e da CBS: 1 - Contribuinte do Simples Nacional (CRT=1 ou 2) com opção pelo regime regular do IBS e da CBS; 2 - Contribuinte do Regime Normal (CRT=3) com opção pendente pelo CRT="1-Simples Nacional" sem r… |

## C22 — NFe/infNFe/emit

```text
C22|CPFAdicional|CNPJAdicional|
```

Segmento no arquivo: `C22`. Grupo XML relacionado: `NFe/infNFe/emit`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CPFAdicional` | `CPFAdicional` | CPF adicional informado para o participante, quando aplicável. |
| 2 | `CNPJAdicional` | `CNPJAdicional` | CNPJ adicional informado para o participante, quando aplicável. |

## C23 — NFe/infNFe/emit

```text
C23|cIndOpCN|
```

Segmento no arquivo: `C23`. Grupo XML relacionado: `NFe/infNFe/emit`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cIndOpCN` | `cIndOpCN` | Código do tipo de operação da contranota de produtor rural |

## D — NFe/infNFe/avulsa

```text
D|CNPJ|xOrgao|matr|xAgente|fone|UF|nDAR|dEmi|vDAR|repEmi|dPag|
```

Segmento no arquivo: `D`. Grupo XML relacionado: `NFe/infNFe/avulsa`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CNPJ` | `CNPJ` | CNPJ do emitente do documento fiscal referenciado |
| 2 | `xOrgao` | `xOrgao` | Órgão emitente |
| 3 | `matr` | `matr` | Matrícula do agente |
| 4 | `xAgente` | `xAgente` | Nome do agente |
| 5 | `fone` | `fone` | Telefone |
| 6 | `UF` | `UF` | Sigla da Unidade da Federação |
| 7 | `nDAR` | `nDAR` | Número do Documento de Arrecadação de Receita |
| 8 | `dEmi` | `dEmi` | Data de emissão do DAR (AAAA-MM-DD) |
| 9 | `vDAR` | `vDAR` | Valor Total constante no DAR |
| 10 | `repEmi` | `repEmi` | Repartição Fiscal emitente |
| 11 | `dPag` | `dPag` | Data de pagamento do DAR (AAAA-MM-DD) |

## E_400 — NFe/infNFe/dest

```text
E|xNome|indIEDest|IE|ISUF|IM|email|
```

Segmento no arquivo: `E`. Grupo XML relacionado: `NFe/infNFe/dest`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `xNome` | `xNome` | Razão Social ou Nome do emitente |
| 2 | `indIEDest` | `indIEDest` | Indicador da IE do destinatário: 1 – Contribuinte ICMSpagamento à vista; 2 – Contribuinte isento de inscrição; 9 – Não Contribuinte |
| 3 | `IE` | `IE` | IE do emitente da NF de Produtor |
| 4 | `ISUF` | `ISUF` | Inscrição na SUFRAMA (Obrigatório nas operações com as áreas com benefícios de incentivos fiscais sob controle da SUFRAMA) PL_005d - 11/08/09 - alterado para aceitar 8 ou 9 dígitos |
| 5 | `IM` | `IM` | Inscrição Municipal |
| 6 | `email` | `email` | Informar o e-mail do destinatário. |

## E02 — NFe/infNFe/dest

```text
E02|CNPJ|
```

Segmento no arquivo: `E02`. Grupo XML relacionado: `NFe/infNFe/dest`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CNPJ` | `CNPJ` | CNPJ do emitente do documento fiscal referenciado |

## E03 — NFe/infNFe/dest

```text
E03|CPF|
```

Segmento no arquivo: `E03`. Grupo XML relacionado: `NFe/infNFe/dest`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CPF` | `CPF` | CPF do emitente da NF de produtor |

## E03A — NFe/infNFe/dest

```text
E03a|idEstrangeiro|
```

Segmento no arquivo: `E03a`. Grupo XML relacionado: `NFe/infNFe/dest`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `idEstrangeiro` | `idEstrangeiro` | Identificador do destinatário, em caso de comprador estrangeiro |

## E05 — NFe/infNFe/dest

```text
E05|xLgr|nro|xCpl|xBairro|cMun|xMun|UF|CEP|cPais|xPais|fone|
```

Segmento no arquivo: `E05`. Grupo XML relacionado: `NFe/infNFe/dest`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `xLgr` | `xLgr` | Logradouro |
| 2 | `nro` | `nro` | Número |
| 3 | `xCpl` | `xCpl` | Complemento |
| 4 | `xBairro` | `xBairro` | Bairro |
| 5 | `cMun` | `cMun` | Código do Município de Incidência do Imposto |
| 6 | `xMun` | `xMun` | Nome do munícipio |
| 7 | `UF` | `UF` | Sigla da Unidade da Federação |
| 8 | `CEP` | `CEP` | CEP |
| 9 | `cPais` | `cPais` | Código de Pais |
| 10 | `xPais` | `xPais` | Nome do país |
| 11 | `fone` | `fone` | Telefone |

## E06 — NFe/infNFe/dest

```text
E06|cCIBObra|
```

Segmento no arquivo: `E06`. Grupo XML relacionado: `NFe/infNFe/dest`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `cCIBObra` | `cCIBObra` | Código do CIB-Obras -Cadastro Imobiliário Brasileiro para Obras (Sinter), ou número do CNO - Cadastro Nacional de Obras |

## E07 — NFe/infNFe/dest

```text
E07|CPFAdicional|CNPJAdicional|
```

Segmento no arquivo: `E07`. Grupo XML relacionado: `NFe/infNFe/dest`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CPFAdicional` | `CPFAdicional` | CPF adicional informado para o participante, quando aplicável. |
| 2 | `CNPJAdicional` | `CNPJAdicional` | CNPJ adicional informado para o participante, quando aplicável. |

## F — NFe/infNFe/retirada

```text
F|xLgr|nro|xCpl|xBairro|cMun|xMun|UF|
```

Segmento no arquivo: `F`. Grupo XML relacionado: `NFe/infNFe/retirada`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `xLgr` | `xLgr` | Logradouro |
| 2 | `nro` | `nro` | Número |
| 3 | `xCpl` | `xCpl` | Complemento |
| 4 | `xBairro` | `xBairro` | Bairro |
| 5 | `cMun` | `cMun` | Código do Município de Incidência do Imposto |
| 6 | `xMun` | `xMun` | Nome do munícipio |
| 7 | `UF` | `UF` | Sigla da Unidade da Federação |

## F_16 — NFe/infNFe/retirada

```text
F|CNPJ_CPF|xNome|xLgr|nro|xCpl|xBairro|cMun|xMun|UF|CEP|cPais|xPais|fone|email|IE|
```

Segmento no arquivo: `F`. Grupo XML relacionado: `NFe/infNFe/retirada`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CNPJ_CPF` | `CNPJ ou CPF` | Documento do participante: preencher CNPJ ou CPF, conforme o caso. |
| 2 | `xNome` | `xNome` | Razão Social ou Nome do emitente |
| 3 | `xLgr` | `xLgr` | Logradouro |
| 4 | `nro` | `nro` | Número |
| 5 | `xCpl` | `xCpl` | Complemento |
| 6 | `xBairro` | `xBairro` | Bairro |
| 7 | `cMun` | `cMun` | Código do Município de Incidência do Imposto |
| 8 | `xMun` | `xMun` | Nome do munícipio |
| 9 | `UF` | `UF` | Sigla da Unidade da Federação |
| 10 | `CEP` | `CEP` | CEP |
| 11 | `cPais` | `cPais` | Código de Pais |
| 12 | `xPais` | `xPais` | Nome do país |
| 13 | `fone` | `fone` | Telefone |
| 14 | `email` | `email` | Informar o e-mail do destinatário. |
| 15 | `IE` | `IE` | IE do emitente da NF de Produtor |

## F02 — NFe/infNFe/retirada

```text
F02|CNPJ|
```

Segmento no arquivo: `F02`. Grupo XML relacionado: `NFe/infNFe/retirada`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CNPJ` | `CNPJ` | CNPJ do emitente do documento fiscal referenciado |

## F02A — NFe/infNFe/retirada

```text
F02a|CPF|
```

Segmento no arquivo: `F02a`. Grupo XML relacionado: `NFe/infNFe/retirada`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CPF` | `CPF` | CPF do emitente da NF de produtor |

## G — NFe/infNFe/entrega

```text
G|xLgr|nro|xCpl|xBairro|cMun|xMun|UF|
```

Segmento no arquivo: `G`. Grupo XML relacionado: `NFe/infNFe/entrega`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `xLgr` | `xLgr` | Logradouro |
| 2 | `nro` | `nro` | Número |
| 3 | `xCpl` | `xCpl` | Complemento |
| 4 | `xBairro` | `xBairro` | Bairro |
| 5 | `cMun` | `cMun` | Código do Município de Incidência do Imposto |
| 6 | `xMun` | `xMun` | Nome do munícipio |
| 7 | `UF` | `UF` | Sigla da Unidade da Federação |

## G_16 — NFe/infNFe/entrega

```text
G|CNPJ_CPF|xNome|xLgr|nro|xCpl|xBairro|cMun|xMun|UF|CEP|cPais|xPais|fone|email|IE|
```

Segmento no arquivo: `G`. Grupo XML relacionado: `NFe/infNFe/entrega`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CNPJ_CPF` | `CNPJ ou CPF` | Documento do participante: preencher CNPJ ou CPF, conforme o caso. |
| 2 | `xNome` | `xNome` | Razão Social ou Nome do emitente |
| 3 | `xLgr` | `xLgr` | Logradouro |
| 4 | `nro` | `nro` | Número |
| 5 | `xCpl` | `xCpl` | Complemento |
| 6 | `xBairro` | `xBairro` | Bairro |
| 7 | `cMun` | `cMun` | Código do Município de Incidência do Imposto |
| 8 | `xMun` | `xMun` | Nome do munícipio |
| 9 | `UF` | `UF` | Sigla da Unidade da Federação |
| 10 | `CEP` | `CEP` | CEP |
| 11 | `cPais` | `cPais` | Código de Pais |
| 12 | `xPais` | `xPais` | Nome do país |
| 13 | `fone` | `fone` | Telefone |
| 14 | `email` | `email` | Informar o e-mail do destinatário. |
| 15 | `IE` | `IE` | IE do emitente da NF de Produtor |

## G02 — NFe/infNFe/entrega

```text
G02|CNPJ|
```

Segmento no arquivo: `G02`. Grupo XML relacionado: `NFe/infNFe/entrega`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CNPJ` | `CNPJ` | CNPJ do emitente do documento fiscal referenciado |

## G02A — NFe/infNFe/entrega

```text
G02a|CPF|
```

Segmento no arquivo: `G02a`. Grupo XML relacionado: `NFe/infNFe/entrega`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CPF` | `CPF` | CPF do emitente da NF de produtor |

## G51 — NFe/infNFe/autXML

```text
G51|CNPJ|
```

Segmento no arquivo: `G51`. Grupo XML relacionado: `NFe/infNFe/autXML`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CNPJ` | `CNPJ` | CNPJ do emitente do documento fiscal referenciado |

## GA02 — NFe/infNFe/autXML

```text
GA02|CNPJ|
```

Segmento no arquivo: `GA02`. Grupo XML relacionado: `NFe/infNFe/autXML`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CNPJ` | `CNPJ` | CNPJ do emitente do documento fiscal referenciado |

## G52 — NFe/infNFe/autXML

```text
G52|CPF|
```

Segmento no arquivo: `G52`. Grupo XML relacionado: `NFe/infNFe/autXML`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CPF` | `CPF` | CPF do emitente da NF de produtor |

## GA03 — NFe/infNFe/autXML

```text
GA03|CPF|
```

Segmento no arquivo: `GA03`. Grupo XML relacionado: `NFe/infNFe/autXML`.

| Posição | Campo do TXT | Tag/campo XML | Finalidade |
|---:|---|---|---|
| 1 | `CPF` | `CPF` | CPF do emitente da NF de produtor |
