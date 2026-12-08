# NF-e e NFC-e na RTC — NT 2025.002 v1.60 e NT 2026.011 v1.00

Este guia cobre as mudanças de leiaute da NF-e 4.00 e dos eventos RTC 1.00 incluídas no pacote 010i, além das alterações no conversor TXT do UniNFe. Os modelos usam NF-e modelo 55 e dados sintéticos. Use-os para montar o XML e validar a estrutura. Para testar a autorização em homologação, use contribuintes e documentos válidos nesse ambiente, aplique as regras fiscais da operação e gere a assinatura com o certificado autorizado.

## Notas técnicas, schemas e cronograma

| Documento | Quando consultar | Download |
| --- | --- | --- |
| NT 2025.002 v1.60 | Leiaute, regras de validação e totalização da NF-e/NFC-e. Consulte o histórico por etapa, as tabelas de campos e as regras identificadas neste guia. | [PDF da SVRS](https://dfe-portal.svrs.rs.gov.br/NFE/DownloadArquivoEstatico/?nomeArquivo=NT_2025.002_v1.60_RTC_NF-e_IBS_CBS_IS.pdf&sistema=NFE&tipoArquivo=3) · [Pacote oficial do CGIBS com o PDF](https://www.cgibs.gov.br/upload/arquivos/202612/05073729-acesse-as-nts-do-ato-tecnico-conjunto-14-2026-cgibs.zip) |
| NT 2026.011 v1.00 | Eventos RTC, autor, autorizador, leiaute, cancelamentos e regras específicas. As seções 2.13, 2.17 e 2.30 a 2.32 cobrem os novos modelos e o cancelamento. | [Pacote oficial do CGIBS com o PDF](https://www.cgibs.gov.br/upload/arquivos/202612/05073729-acesse-as-nts-do-ato-tecnico-conjunto-14-2026-cgibs.zip) |
| Pacote de schemas NF-e/NFC-e 010i v1.02 | Tipos compartilhados, `nfe_v4.00.xsd`, envelope de eventos e XSDs específicos por evento. Baixe o pacote completo para manter os `include` e `import` da mesma revisão. | [Download na seção Pacotes de schemas da SVRS](https://dfe-portal.svrs.rs.gov.br/NFe/Documentos) |
| IT 2025.002 e tabelas de IBS/CBS | CST, `cClassTrib`, `cCredPres`, permissões dos grupos e indicadores como `indDecPag`. Consulte a versão vigente na data da operação. | [Tabelas para download no Portal Nacional da NF-e](https://www.nfe.fazenda.gov.br/portal/listaConteudo.aspx?tipoConteudo=%2FNJarYc9nus%3D) |

| Etapa | Homologação prevista | Produção prevista |
| --- | --- | --- |
| NT 2025.002 v1.60 — schema e regras iniciais | Até 07/12/2026 | 14/12/2026 |
| NT 2025.002 v1.60 — regras da segunda etapa | 22/02/2027 | 22/03/2027 |
| NT 2025.002 v1.60 — regras complementares e totalização | 29/03/2027 | 26/04/2027 |
| NT 2026.011 v1.00 — os quatro eventos novos deste guia | 11/01/2027 | 18/01/2027 |
| NT 2026.011 v1.00 — demais eventos e revisões previstos na NT | 08/03/2027 | 05/04/2027 |

Controle no ERP a disponibilidade do schema e a vigência de cada regra no autorizador. Os exemplos usam datas posteriores às etapas acima para ilustrar o leiaute. Consulte os avisos oficiais e as exceções por modelo antes de habilitar os campos no seu ambiente. A NT 2025.002 também prevê regras com implementação futura. [Notas Técnicas vigentes e prazos no UniNFe](../../../../docs/referencias/notas-tecnicas-vigentes.md)

## Modelos de NF-e

| Modelo | Alterações demonstradas |
| --- | --- |
| [Venda e revenda de bens de capital usados](CST_000_CLASSTRIB_000001_VendaRevendaBensCapitalUsados_RTC160-nfe.xml) | `indBemMovelUsado=2/3`, `identProd` e redução de base de IBS e CBS em `gRedBC`. |
| [Contranota de produtor rural](CST_410_CLASSTRIB_410014_ContranotaProdutorRural_RTC160-nfe.xml) | Identificação adicional do emitente e do destinatário, `gContranotaPR` e referência à nota do produtor. |
| [Fornecimento para obra](CST_000_CLASSTRIB_000001_FornecimentoParaObra_RTC160-nfe.xml) | Identificador da obra em `dest/cCIBObra`. |
| [Fornecimento governamental no art. 408](CST_000_CLASSTRIB_000001_FornecimentoCompraGovernamental_Art408_RTC160-nfe.xml) | `gIBSCBS/gCBS/indTransicao408` e CBS zerada no exemplo. |
| [Venda para área incentivada com DPI](CST_200_CLASSTRIB_200022_VendaAreaIncentivada_ComDPI_RTC160-nfe.xml) | `prod/nDPI` e a chave usada pelos modelos de desembaraço fiscal. |
| [Nota de débito por recusa parcial](CST_000_CLASSTRIB_000001_NotaDebitoRecusaParcial_Tipo09_RTC160-nfe.xml) | `finNFe=6`, `tpNFDebito=09` e vínculo da nota com o evento `211134`. |
| [Perda em estoque e estorno](CST_410_CLASSTRIB_410030_NotaDebitoPerdaEstoque_EstornoMultiplasReferencias_RTC160-nfe.xml) | `dPerda`, múltiplos `DFeReferenciado`, `indRefPerda` e estorno nos totais. |
| [Fornecimento com pagamento antecipado](CST_000_CLASSTRIB_000001_Fornecimento_PagamentoAntecipadoPorItem_RTC160-nfe.xml) | `det/gPagAntecipado` e duas chaves em `gRefNFe`. |
| [Transferência de crédito com competência](CST_800_CLASSTRIB_800001_NotaDebitoTransferenciaCredito_Competencia_RTC160-nfe.xml) | `gTransfCred/competApur` antes de `vIBS` e `vCBS`. |
| [Remessa de amostra grátis](CST_410_CLASSTRIB_410001_RemessaAmostraGratis_RTC160-nfe.xml) | Aplicação de `indDoacao=1` ao caso de amostra grátis. |
| [Compra de bem usado com crédito em condição suspensiva](CST_410_CLASSTRIB_410999_CompraBemUsado_DeclaracaoPagamento_CreditoCondicaoSuspensiva_RTC160-nfe.xml) | `xDecPag`, `indBemMovelUsado=1`, `cCredPres=04` e `vCredPresCondSus`. |

### Identificação adicional, obra e contranota

- `emit/gIdentificacaoAdicional` e `dest/gIdentificacaoAdicional` são independentes. Use `CPFAdicional` (11 dígitos) quando a parte estiver identificada primariamente por CNPJ, ou `CNPJAdicional` (14 posições) quando a identificação principal for CPF. Grave apenas um filho por grupo. A identificação principal continua nas tags `CPF` ou `CNPJ` da própria parte. Preserve zeros à esquerda e valide os identificadores pela regra aplicável. Consulte C24/C25 e E22/E23.
- `dest/cCIBObra` recebe o CIB-Obras do Sinter ou o número do Cadastro Nacional de Obras (CNO). O XSD exige exatamente 12 caracteres quando o campo está presente. Trate-o como texto e grave a identificação da obra vinculada à operação. No XML, ele vem antes de `dest/gIdentificacaoAdicional`.
- `emit/gContranotaPR/cIndOpCN` identifica a operação com produtor rural. Use o grupo na NF-e de entrada e confira as regras C26/C27 para finalidade e referência. No modelo de contranota simples, `ide/NFref/refNFe` referencia a NF-e do produtor. O grupo fica no emitente da contranota.

| `cIndOpCN` | Como escolher |
| --- | --- |
| `1` | Contranota de fixação. Informe quantidades e valores definitivos apurados no recebimento. |
| `2` | Contranota simples. Reproduza as quantidades e os valores da nota do produtor referenciada. |
| `3` | Complemento de entrada. Informe somente as diferenças e referencie o documento complementado. |
| `4` | NF-e de entrada quando o produtor rural não emitiu nota. |
| `5` | NF-e de entrada anterior à nota do produtor. A nota emitida posteriormente pelo produtor referencia a NF-e de entrada. |

### DPI, bens usados e identificação do produto

- `det/prod/nDPI` identifica o Demonstrativo de Produto Internado. Informe-o antes de `CFOP`, com 15 dígitos no formato `AAAANNNNNNNNNND`, sendo `D` o dígito verificador. Preserve zeros à esquerda e valide o módulo 11 conforme I07-20. Consulte as demais regras I07 para modelo e uso do número. O exemplo de DPI usa destino no Amazonas e se conecta aos dois XMLs de desembaraço pelo `chNFe`.
- `indBemMovelUsado=1` continua representando aquisição ou revenda nas hipóteses do art. 171 da LC 214/2025. O código `2` identifica a venda de bem de capital usado (art. 406) e o `3`, a revenda de bem de capital (art. 407). Modele o campo como código enumerado por item. A escolha depende da origem do bem e da operação, inclusive do histórico de aquisição.
- `prod/identProd` usa `tpIdentProd` para classificar o identificador, `cIdentProd` para o valor (2 a 50 caracteres) e `indAutomotor` para distinguir `0` e `1`. Preserve zeros à esquerda de códigos como RENAVAM e IMEI. O grupo integra a escolha final de grupos específicos do produto no XSD. Verifique a alternativa aplicável ao item antes de montar o XML.

| `tpIdentProd` | Tipo de identificação |
| --- | --- |
| `01` | RENAVAM |
| `02` | TIE ou PRPM (embarcações) |
| `03` | RAB (aeronaves) |
| `04` | IMEI |
| `05` | Número de série |
| `90` | Identificação ou rastreamento de fabricante, órgão público ou entidade reconhecida |
| `91` | Outra forma de comprovação |
| `99` | Sem controle de identificação |

### Redução de base, transição da CBS e amostra grátis

- `det/imposto/IBSCBS/gIBSCBS/gRedBC` vem depois de `vBC`. Dentro do grupo, informe `vRedBCIBS` e/ou `vRedBCCBS`, como **valores monetários** com duas casas. Calcule a redução aplicável a cada tributo segundo os arts. 406 e 407 e mantenha a nota de aquisição para rastrear o cálculo. O grupo está vinculado a `indBemMovelUsado=2` ou `3`. Verifique se cada redução cabe na base e veja UB16a/UB16b/UB16c. O grupo `gRed`, quando cabível, continua tratando a redução da alíquota.
- `det/imposto/IBSCBS/gIBSCBS/gCBS/indTransicao408` é informado após `pCBS`. Use o valor `1` quando a operação se enquadrar no art. 408 da LC 214/2025. A situação alcança fornecimentos governamentais sujeitos a PIS/Cofins na transição. Consulte UB56-10/20 e UB56a-10/20 para a CBS e os modelos e finalidades permitidos. Avalie o enquadramento antes de gerar o indicador para uma compra governamental.
- `det/imposto/IBSCBS/indDoacao=1` agora também identifica **amostra grátis**. Continue escolhendo CST, `cClassTrib` e CFOP de acordo com a operação. O XSD ampliou o significado do indicador existente.

### Transferência de crédito, perda de estoque e totais

- `gTransfCred/competApur` é obrigatório dentro do grupo no schema atualizado. Informe o período efetivo da apuração em `AAAA-MM`, atual ou retroativo conforme a NT. A sequência no XML é `competApur`, `vIBS`, `vCBS`. No exemplo de sucessão, a nota de débito tipo `05` usa `CST=800` e `cClassTrib=800001`. Grave a competência separadamente da data de emissão.
- Na nota de débito tipo `07`, `det/imposto/IBSCBS/gEstornoCred/dPerda` vai depois de `vIBSEstCred` e `vCBSEstCred`. Informe a data da ocorrência em `AAAA-MM-DD`, sem hora, usando a data real da perda, perecimento, roubo ou furto. As regras UB118a-10/20/30/40 tratam de exigência, uso indevido, limite inferior em `2027-01-01` e data futura.
- Em `det/DFeReferenciado`, o XSD aceita até 99 referências por item. Cada grupo tem a própria `chaveAcesso`, o `nItem` referenciado quando aplicável e o `indRefPerda` conforme as regras VC01 a VC04. O indicador identifica os tributos da **referência**: `1` para IBS/CBS, `2` para ICMS e `3` para ambos. Mantenha uma coleção por item e preserve a associação entre chave, número do item de origem e tributo a estornar. `det/@nItem` identifica o item da nota atual.
- Some `vIBSEstCred` e `vCBSEstCred` dos itens para formar `total/IBSCBSTot/gEstornoCred`. O grupo dos totais tem esses dois valores. Use a data de perda no grupo do item, pois ela pertence à ocorrência informada em cada item. O modelo exibe os dois níveis no mesmo XML.
- A NT removeu a regra W35-10 e descreve `vBCIBSCBS` como facultativo no leiaute. O `TIBSCBSMonoTot` usado pelo XSD de referência destes exemplos ainda exige a tag quando `IBSCBSTot` está presente. Por compatibilidade, os modelos enviam o campo. Use o XSD efetivamente instalado ao avaliar a omissão. A NT também revisa as comparações de pagamento e troco com `vNFTot` quando informado. Confira o cronograma de YA03-10/20 e YA09-10 antes de alterar as comparações do ERP.

### Nota de débito 09, antecipação e crédito presumido

- A recusa parcial do destinatário passa a ter nota de débito própria: `ide/finNFe=6` e `ide/tpNFDebito=09`. O destinatário da operação original emite essa nota. Trate o sentido de entrada e os CFOPs da recusa conforme B25/I08. Referencie a origem e limite quantidades e valores à parte recusada. Quando a operação exigir o `211134`, o fornecedor, agora destinatário da nota de débito, registra o aceite ou o não aceite. Use o código `09` com dois dígitos.
- Migre antecipações para `det/gPagAntecipado/gRefNFe/refNFe`. Cada item pode ter até 99 referências de NF-e de antecipação. Vincule cada chave aos itens efetivamente abrangidos pelo pagamento. Para a transição, o grupo anterior permanece em `ide/gPagAntecipado` no XSD. A coexistência no mesmo documento é tratada pela VD01-20 e a vedação do grupo de cabeçalho pela BC01-10 em etapa posterior. Os novos modelos usam apenas o grupo por item.
- `det/imposto/IBSCBS/gCredPresOper/xDecPag` vem depois de `cCredPres`. Informe somente na ocorrência permitida ou exigida pelo indicador `indDecPag` da tabela e com o pagamento integral efetivamente realizado. Use integralmente uma das duas declarações aceitas pelo XSD, com ou sem acentos. O modelo de compra de bem usado traz o literal com acentos. Preserve redação, pontuação e espaços ao gerar a tag. As regras UB122a-05/10/20 tratam de texto inválido, presença indevida e ausência.
- Em `gIBSCredPres` ou `gCBSCredPres`, o XSD oferece a escolha entre `vCredPres` e `vCredPresCondSus` após `pCredPres`. A anotação atual orienta `vCredPresCondSus` para `cCredPres=04` em entrada (`tpNF=0`). Confira a tabela vigente e se a apropriação se dá via NF-e ou evento. Para o produtor rural `410014`, a revisão da tabela retirou a apropriação no grupo da NF-e. Por isso, a contranota e a compra com declaração ficaram em modelos distintos. [Tabelas oficiais de classificação e crédito presumido](https://www.nfe.fazenda.gov.br/portal/listaConteudo.aspx?tipoConteudo=%2FNJarYc9nus%3D)

## Eventos RTC

Use `envEvento` com namespace `http://www.portalfiscal.inf.br/nfe`, versão `1.00`, `idLote` e o `evento` com `infEvento` e `detEvento`. Informe a versão `1.00` no atributo de `detEvento` e em `verEvento`. Monte `infEvento/@Id` como `ID` + código do evento com seis dígitos + chave de acesso com 44 posições + sequência com dois dígitos. No campo `nSeqEvento`, a primeira sequência aparece como `1`. Preserve caracteres alfanuméricos da chave quando aplicáveis. Em integração, use o documento autorizado, o CPF/CNPJ do autor habilitado, o ambiente correspondente e o certificado para assinar `infEvento`. `cOrgaoAutor` identifica a UF do autor. A NT 2026.011 define o autorizador de cada fluxo.

| Modelo | Autor e vínculo | Como preencher e processar |
| --- | --- | --- |
| [Evento 211122](../../Eventos/Evento_211122-ped-eve.xml) | Fornecedor. `tpAutor=1` se a NF-e da devolução foi emitida na entrada pelo fornecedor, ou `2` se a NF-e da devolução foi emitida na saída pelo adquirente. Autorização no Ambiente Nacional. | Para devoluções recebidas a partir de janeiro de 2027 de vendas anteriores a 2027. Em cada `gCreditoCBS`, informe `nItem` da NF-e referenciada e `vCredCBS` com duas casas. O crédito corresponde ao PIS/Cofins da operação de origem, conforme a NT. Até 990 grupos, sem repetir o item e limitados aos itens da NF-e. O evento é cancelável e só pode haver um ativo por documento. |
| [Evento 211134](../../Eventos/Evento_211134-ped-eve.xml) | Fornecedor destinatário da NF-e de débito `09`, `tpAutor=2`. O exemplo usa a chave da nota de recusa parcial desta pasta. | Informe `indAceitacao=1` para aceitar os valores creditados na apuração assistida, ou `0` para não aceitar. O evento é substitutivo. Para alterar a manifestação, siga as regras de sequência da NT. O `110001` não se aplica ao `211134`. |
| [Evento 412150](../../Eventos/Evento_412150-ped-eve.xml) | Fisco da UF de destino, `tpAutor=5`. A NT habilita AC, AM, AP, RO e RR. | Registra a apresentação para desembaraço e a entrada em área incentivada. `xObs` é opcional, de 1 a 255 caracteres quando preenchido. A UF do autor deve corresponder à UF de destino e o certificado precisa estar habilitado para ela. |
| [Evento 412154](../../Eventos/Evento_412154-ped-eve.xml) | Fisco da UF de destino, `tpAutor=5`, com as mesmas UFs habilitadas. | Registra a conclusão do desembaraço. A chave é a do documento fiscal da operação. Pode usar `xObs` nas mesmas condições do `412150`. Ambos são eventos do Fisco e cada tipo admite somente uma ocorrência, mesmo após cancelamento. |

Os eventos `211134`, `412150` e `412154` são autorizados pela SVRS conforme a NT. Para os dois eventos de desembaraço, o ERP do contribuinte deve consumir e vincular o evento recebido à NF-e. Em produção de integração, use o `cStat` do evento individual e guarde o protocolo da autorização junto ao XML e à chave da NF-e. O resultado do lote e o resultado de cada evento são campos diferentes.

### Modelos existentes atualizados

| Evento | Como tratar o leiaute revisado |
| --- | --- |
| [110001 — cancelamento](../../Eventos/Evento_110001-ped-eve.xml) | Informe em `tpEventoAut` o código do evento original cancelável, `nProtEvento` com o protocolo efetivo e `nSeqEvento` com a sequência do evento alvo. O modelo usa `412150`. A enumeração do XSD revisado contém `112120`, `112124`, `112130`, `112140`, `112160`, `211122`, `211124`, `211130`, `211158`, `211170`, `211190`, `412150` e `412154`. Habilite o cancelamento conforme as etapas e condições da NT. Para o literal de `descEvento`, o XSD utilizado aqui exige `Cancelamento de Evento`. |
| [112110 — quitação integral](../../Eventos/Evento_112110-ped-eve.xml) | O detalhe passa a aceitar `tpAutor=2` além de `1`. Use o papel efetivo do autor na operação e mantenha `indQuitacao=1` para confirmar pagamento integral, como no exemplo. |
| [112130 — perda no transporte contratado pelo fornecedor](../../Eventos/Evento_112130-ped-eve.xml) | `gPerecimento/vIBS` e `vCBS` são os valores da nota de fornecimento ligadas à quantidade perdida. Em `gControleEstoque`, `qPerecimento` e `uPerecimento` descrevem a quantidade e a unidade, e o par interno `vIBS`/`vCBS` representa o crédito das aquisições a estornar. Preserve os dois contextos e associe cada grupo ao `nItem` da nota. |
| [211110 — apropriação de crédito presumido](../../Eventos/Evento_211110-ped-eve.xml) | Use `gCredPresOper` por item, com `vBCCredPres` e um `cCredPres` de dois dígitos antes das parcelas opcionais `gIBSCredPres` e `gCBSCredPres`. Cada parcela tem `pCredPres` e `vCredPres`. Atualize leitores do formato antigo, que usava `gCredPres/vBC` e `cCredPres` dentro de cada tributo. Para a declaração prevista pela NT no fluxo por evento, use o schema e o cronograma da revisão efetivamente publicada para o autorizador. O XSD local destes modelos aceita `xDecPag` no XML da nota, sem esse elemento no leiaute local do `211110`. |
| [212110](../../Eventos/Evento_212110-ped-eve.xml), [212120](../../Eventos/Evento_212120-ped-eve.xml), [412120](../../Eventos/Evento_412120-ped-eve.xml) e [412130](../../Eventos/Evento_412130-ped-eve.xml) | Atualize os literais de `descEvento` para a redação com **Operações de Sucessão**. Use o literal do XSD para o tributo e o autor. A empresa sucessora manifesta aceite com `tpAutor=8`. O Fisco usa `tpAutor=5` para informar o deferimento. |
| [112120](../../Eventos/Evento_112120-ped-eve.xml), [112140](../../Eventos/Evento_112140-ped-eve.xml), [112150](../../Eventos/Evento_112150-ped-eve.xml), [211124](../../Eventos/Evento_211124-ped-eve.xml), [211128](../../Eventos/Evento_211128-ped-eve.xml), [211130](../../Eventos/Evento_211130-ped-eve.xml), [211140](../../Eventos/Evento_211140-ped-eve.xml) e [211150](../../Eventos/Evento_211150-ped-eve.xml) | Preserve os campos da operação e confira `detEvento/@versao="1.00"`, obrigatório nos XSDs revisados. Aplique a redação, as restrições e as validações de cada evento. Nos grupos por item, mantenha o vínculo com o `det/@nItem` da NF-e de referência. |

## Alterações na conversão de TXT para XML

Os trechos abaixo são exemplos para inserir em um **TXT completo**; não substituem os demais segmentos obrigatórios da nota. Use exatamente a ordem dos campos, preserve as posições vazias com `||` e termine cada linha com `|`. Esses segmentos são implementados no conversor da DLL; use uma versão do UniNFe que consuma essa DLL. O conversor legado não recebeu os campos novos. Consulte o [layout TXT completo da DLL](https://github.com/Unimake/DFe/blob/main/LAYOUT-TXT-NFE-NFCE.md) para as demais posições.

| Segmento | Onde aparece no XML | Campos na ordem do TXT |
| --- | --- | --- |
| `C22` | `emit/gIdentificacaoAdicional` | `CPFAdicional`, `CNPJAdicional` |
| `C23` | `emit/gContranotaPR` | `cIndOpCN` |
| `E06` | `dest/cCIBObra` | `cCIBObra` |
| `E07` | `dest/gIdentificacaoAdicional` | `CPFAdicional`, `CNPJAdicional` |
| `I11B` | `det/prod/nDPI` | `nDPI` |
| `I17B` | `det/prod/identProd` | `tpIdentProd`, `cIdentProd`, `indAutomotor` |
| `UB15A` | `det/imposto/IBSCBS/gIBSCBS/gRedBC` | `vRedBCIBS`, `vRedBCCBS` |
| `UB55A` | `det/imposto/IBSCBS/gIBSCBS/gCBS/indTransicao408` | `indTransicao408` |
| `UB106` | `det/imposto/IBSCBS/gTransfCred` | `vIBS`, `vCBS`, `competApur` |
| `UB116A` | `det/imposto/IBSCBS/gEstornoCred/dPerda` | `dPerda` |
| `UB120A` | `det/imposto/IBSCBS/gCredPresOper/xDecPag` | `xDecPag` |
| `VC02` | Último `det/DFeReferenciado/indRefPerda` | `indRefPerda` |
| `VC03` | `det/gPagAntecipado/gRefNFe/refNFe` | `refNFe` |

`C22`, `C23`, `E06` e `E07` pertencem à nota; os segmentos `I`, `UB` e `VC` desta tabela pertencem ao **item atual** (`H|nItem|...`). A ordem física dos segmentos auxiliares no TXT não altera a ordem das tags no XML: o modelo oficial as serializa na posição do XSD. Há, porém, dependências entre segmentos indicadas abaixo.

### Emitente e destinatário — C22, C23, E06 e E07

`C22` e `E07` exigem **exatamente um** documento adicional: CPF com 11 dígitos ou CNPJ com 14 dígitos. Deixe a outra posição vazia. A identificação principal da parte continua em `C02`/`C02a` ou `E02`/`E03`; o documento adicional não a substitui. `C23` aceita `cIndOpCN` de `1` a `5`. `E06` exige 12 caracteres para o CIB-Obras ou CNO.

```text
C22|00000000191||
C23|2|
E06|123456789012|
E07||00000000000191|
```

Neste exemplo, o emitente tem `CPFAdicional`, o destinatário tem `CNPJAdicional` e a contranota usa `cIndOpCN=2`. Use documentos e enquadramento fiscal reais na nota efetiva.

### Produto — I11B, I17 e I17B

`I11B` gera `nDPI` com 15 dígitos, começando por `20`; preserve zeros à esquerda. O `I17` existente recebe `indBemMovelUsado`, inclusive os códigos `2` e `3` para os novos cenários de bens de capital usados. `I17B` gera o grupo `identProd`: `tpIdentProd` aceita `01` a `05`, `90`, `91` ou `99`; `cIdentProd` tem de 2 a 50 caracteres; `indAutomotor` aceita `0` ou `1`. Informe ao menos um campo de `I17B`.

```text
I11B|202600000000001|
I17|2|
I17B|01|00123456789|0|
```

### Redução da base e transição da CBS — UB15A e UB55A

Use `UB15A` no item com `UB12` e `UB15` quando houver `gIBSCBS` e redução da base. As duas posições são independentes: campo vazio omite a respectiva tag; `0.00` informado a gera. O XSD relaciona esse grupo a `indBemMovelUsado=2` ou `3`. `UB55A` acrescenta `indTransicao408=1` ao grupo CBS criado por `UB55`; informe `UB55` antes de `UB55A`. Não calcule a redução automaticamente no conversor: os valores vêm do ERP.

```text
UB15A|0.00|1.25|
UB55A|1|
```

### UB106 — competência da transferência de crédito

O campo `competApur` entra na terceira posição, depois de `vIBS` e `vCBS`. Por exemplo, valores de IBS de `12.34` e de CBS de `45.67` para abril de 2027. [Baixar trecho UB106](CST_800_CLASSTRIB_800001_TransferenciaCredito_UB106-rtc-trecho.txt)

```text
UB106|12.34|45.67|2027-04|
```

```xml
<gTransfCred>
  <competApur>2027-04</competApur>
  <vIBS>12.34</vIBS>
  <vCBS>45.67</vCBS>
</gTransfCred>
```

Preencha `competApur` em cada `UB106`. O conversor novo critica competência ausente ou fora do formato `AAAA-MM`, pois o XSD a exige. `gTransfCred` é uma alternativa de tributação do item: não combine `UB106` com os segmentos que formam `gIBSCBS` no mesmo item. Os valores informados pelo ERP não são recalculados.

### Estorno e declaração — UB116A e UB120A

Informe `UB116` com os valores de estorno antes de `UB116A`. A data `dPerda` usa `AAAA-MM-DD` e pertence ao **item**, não ao total. `UB120` recebe `vBCCredPres` e `cCredPres` com **dois dígitos**, preservando o zero à esquerda. Depois dele, `UB120A|0|` seleciona o texto oficial da declaração **com acentuação**; `UB120A|1|`, o texto oficial **sem acentuação**. O código `0`/`1` é apenas a forma abreviada no TXT: no XML será emitida a declaração integral prevista no XSD, não o número. Use a declaração somente quando cabível à operação.

```text
UB116|1.23|4.56|
UB116A|2027-04-15|
UB120|10.00|04|
UB120A|0|
```

### Referências do item — VC01, VC02 e VC03

Repita `VC01|chaveAcesso|nItem|` para cada documento/item referenciado, dentro do mesmo item da nota atual. Cada linha cria um `DFeReferenciado`. `VC02|indRefPerda|` atribui o indicador **ao último `VC01` daquele item**: `1` = IBS/CBS, `2` = ICMS, `3` = ambos. Se a situação permitir omitir o número do item de origem, mantenha a posição vazia com `VC01|chaveAcesso||`. [Baixar trecho VC01](CST_410_CLASSTRIB_410030_MultiplasReferencias_VC01-rtc-trecho.txt)

```text
VC01|41270400000000000191550010000260031500260038|1|
VC02|1|
VC01|41270400000000000191550010000260041500260043|2|
VC02|3|
```

Para antecipação **por item**, repita `VC03` com uma chave de NF-e de 44 dígitos por linha, até 99 referências no mesmo item. Ele gera `det/gPagAntecipado/gRefNFe/refNFe`. Não confunda com o `BC01` já existente, que gera o grupo de antecipação em `ide`.

```text
VC03|41270400000000000191550010000260031500260038|
VC03|41270400000000000191550010000260041500260043|
```

O `tpNFDebito` já tem posição própria no segmento `B`: informe `09` com dois dígitos para o novo tipo de débito. O `UB14a` existente continua recebendo `indDoacao`. Essas duas informações não ganharam segmentos novos. Confira sempre o XML final no XSD vigente antes de assinar e enviar; o conversor não substitui as regras fiscais do ERP ou do autorizador.

## Conferência antes de integrar

1. Atualize o pacote de schemas, a DLL e as tabelas de classificação de forma coordenada. Mantenha a validação do XSD antes de encaminhar o documento para autorização.
2. Exercite no ERP as alternativas que mudam cardinalidade ou valores: nenhuma, uma e duas referências; competência atual e retroativa; estorno por item e soma nos totais; ausência e presença de grupos opcionais.
3. Compare o XML do TXT com o XML gerado diretamente. Se complementar campos no XML, recalcule os totais pertinentes e só assine depois da última alteração.
4. Valide em homologação o cenário fiscal completo com data, autorização da nota referenciada e identidade de autor coerentes. Para eventos, verifique o protocolo e a regra de cancelamento ou substituição específica de cada código. [Autorização de NF-e por arquivo no UniNFe](../../../../docs/servicos/nfe/autorizacao.md)
