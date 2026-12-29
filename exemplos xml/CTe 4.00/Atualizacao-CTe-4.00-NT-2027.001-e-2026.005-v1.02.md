# CT-e 4.00 — Valor final da prestação e evento de tributação do Simples Nacional

A atualização de `cteTiposBasico_v4.00.xsd` acrescenta campos monetários no CT-e, no CT-e OS e no CT-e Simplificado. A atualização de `evTributacaoSN_v1.00.xsd` troca o nome do elemento de detalhe do evento **412140** para `evTribSN`. Os documentos e o envelope do evento continuam na versão **4.00**.

## Modelos XML

| Arquivo | O que demonstra | XSD principal |
| --- | --- | --- |
| [CT-e rodoviário com valor final](CTe_ModalRodoviario_ValorFinalIBSCBS-cte.xml) | Modelo 57 com os três níveis de preço, dois componentes de frete e IBS e CBS discriminados | `cte_v4.00.xsd` |
| [CT-e OS com valor final](CTeOS/CTeOS_ValorFinalIBSCBS-cte.xml) | Modelo 67, fretamento de passageiros com valores de prestação, recebimento e componente | `cteOS_v4.00.xsd` |
| [CT-e Simplificado com valor final](CTeSimp/CTeSimp_ValorFinalIBSCBS-cte.xml) | Modelo 57 com duas viagens, IBS e CBS por detalhe e soma dos valores no grupo `total` | `cteSimp_v4.00.xsd` |
| [Evento 412140 — Tributação do Simples Nacional](eventoCTe_412140-ped-eve.xml) | Um item de tributação, os totais do evento e o elemento `evTribSN` | `eventoCTe_v4.00.xsd` e `evTributacaoSN_v1.00.xsd` |

Os três modelos de autorização usam dados fictícios, `tpAmb=2`, regime normal e data de emissão de 15/03/2027 para ilustrar o preenchimento após a implantação prevista. Os arquivos estão no formato de entrada do UniNFe, sem assinatura. A estrutura foi conferida com assinatura de teste em memória, incluindo o XSD do modal rodoviário de cada modalidade. Para um teste de transmissão em homologação, gere um documento com os dados cadastrais da empresa, a chave correspondente, documentos referenciados válidos e o certificado configurado no UniNFe.

## Notas técnicas e downloads oficiais

| Referência | Onde consultar |
| --- | --- |
| **NT 2027.001 v1.00 — Valor Final do Serviço** | Seções 2 a 4 para composição do preço, regimes, campos e totalização. Seções 5 a 7 para complemento, total do DF-e e compras governamentais. [Baixar PDF][nt-preco] |
| **NT 2026.005 v1.02 — Simples Nacional** | Seções 2 a 7 para regime e apuração. Seções 8 e 9 para os eventos 412140 e 412141. [Baixar PDF][nt-sn] |
| **NT 2026.004 v1.02 — Valor Líquido** | Seções 3 a 5 para os valores líquidos que já existiam e a composição dos valores da prestação e do recebimento. [Baixar PDF][nt-liquido] |
| **Pacote de schemas CT-e 4.00** | **Schemas XML CT-e - NT 2027.001 - RTC - v.1.00**. [Baixar ZIP oficial][zip] · [Portal Nacional do CT-e][schemas] · [Portal CT-e da SVRS][svrs] |

A NT 2027.001 prevê os campos de valor final e a regra de complemento em **08/02/2027** no ambiente de testes e em **01/03/2027** em produção. A NT 2026.005 v1.02 ajusta para **01/03/2027** a entrada em produção das regras de validação do Simples Nacional indicadas na revisão. O cronograma do evento 412140 aparece como implantação futura. Confira a revisão publicada antes de liberar a funcionalidade por ambiente. [Cronograma da NT 2027.001][nt-preco] · [Cronograma da NT 2026.005 v1.02][nt-sn]

## Valor líquido, bruto e final

Mantenha separados o valor sem tributos, o valor bruto já informado no CT-e e o valor final acrescido do IBS e da CBS atribuíveis à operação. A diferença entre líquido e bruto corresponde aos tributos incorporados ao preço, como o ICMS no cenário ilustrado. A diferença entre bruto e final corresponde às parcelas de IBS e CBS que devem ser acrescentadas conforme o regime. Preserve as bases de cálculo e os valores brutos já gravados pelo ERP. [NT 2027.001, seções 2 e 3][nt-preco]

### Campos acrescentados

| Campo novo | Como preencher |
| --- | --- |
| `vTPrestFinal` | Parta do bruto informado na prestação e some as parcelas de IBS e CBS que compõem seu valor final. No Simplificado, existe um campo por viagem e outro para a soma do documento. |
| `vRecLiq` | Informe o valor a receber sem tributos. No Simplificado, informe o valor de cada viagem em `det` e o somatório em `total`. |
| `vRecFinal` | Parta do valor bruto a receber e some o IBS e a CBS atribuíveis a esse recebimento. Calcule a partir dos valores da operação quando o recebimento for diferente da prestação. |
| `vCompLiq` | Informe o valor sem tributos de cada componente em `Comp`. A identificação e o valor bruto continuam em `xNome` e `vComp`. |
| `vCompFinal` | Informe o bruto do componente acrescido apenas do IBS e da CBS atribuídos a ele. Quando houver rateio, faça o fechamento dos centavos no conjunto dos componentes. |

Esses campos usam `TDec_1302` e têm ocorrência `0–1` por grupo pai. Use até 13 dígitos inteiros e, para valores com fração, duas casas decimais com ponto e sem separador de milhar. Escreva `0.00` quando a operação tiver valor conhecido igual a zero. Omita a tag quando a informação não se aplicar. O total do Simplificado pode ser exigido pela regra fiscal mesmo quando o XSD admite sua ausência.

### Caminhos e ordem no XML

| Modalidade e grupo | Sequência dos campos no XSD |
| --- | --- |
| `CTe/infCte/vPrest` e `CTeOS/infCte/vPrest` | `vTPrest` → `vTPrestLiq` → `vTPrestFinal` → `vRec` → `vRecLiq` → `vRecFinal` → `Comp` |
| `CTeSimp/infCte/det` | No bloco dos valores, `vPrest` → `vPrestLiq` → `vTPrestFinal` → `vRec` → `vRecLiq` → `vRecFinal` → `Comp` → `IBSCBS` |
| `CTeSimp/infCte/total` | `vTPrest` → `vTPrestLiq` → `vTPrestFinal` → `vTRec` → `vRecLiq` → `vRecFinal` → `IBSCBSTot` → `vTotDFe` |
| `Comp`, sob `vPrest` ou `det` | `xNome` → `vComp` → `vCompLiq` → `vCompFinal` |

**Grafia no CT-e Simplificado.** A tabela da NT menciona `det/vPrestFinal` e `total/vTRecLiq` e `total/vTRecFinal`. Para gerar o XML do pacote atualizado, use a grafia do XSD `det/vTPrestFinal`, `total/vRecLiq` e `total/vRecFinal`. O campo bruto `total/vTRec` conserva o `T`. [NT 2027.001, seção 4][nt-preco]

### Exemplo numérico e conferências

No modelo rodoviário, a prestação bruta vale **1.000,00** e o ICMS usado no exemplo é **120,00**, resultando em **880,00** de valor líquido. As parcelas de IBS e CBS somam **92,40** e o final é **1.092,40**. O rateio dos dois componentes fecha o mesmo valor final com **873,92** de frete peso e **218,48** de frete valor. No exemplo de CT-e OS, o bruto é **2.500,00**, o líquido é **2.050,00** e o final é **2.715,26**. Os cálculos e as alíquotas desses modelos são didáticos.

No CT-e Simplificado, some os valores monetários já representados nas viagens. O modelo tem dois detalhes com valores finais de **1.092,40** e **546,20**, que somam **1.638,60**. Os valores líquidos a receber são **880,00** e **440,00**, que somam **1.320,00**. Aplique a mesma conferência ao total final a receber.

| Campo em `det` | Campo em `total` | Rejeição por falta do total | Rejeição por divergência da soma |
| --- | --- | --- | --- |
| `vTPrestFinal` | `vTPrestFinal` | `1113` | `1114` |
| `vRecLiq` | `vRecLiq` | `1115` | `1116` |
| `vRecFinal` | `vRecFinal` | `1117` | `1118` |

Se uma viagem traz um desses campos, forneça o total correspondente. Some os valores gravados no XML em vez de recalcular cada total a partir de uma base ou alíquota agregada. [NT 2027.001, seção 4][nt-preco]

### Regime de apuração e total do documento

| `CRT` e `tpRegimeIBSCBS` | Parcelas a acrescentar ao valor final |
| --- | --- |
| `CRT=1`, campo de regime ausente | IBS e CBS do Simples já compõem o preço. Evite contar essas parcelas novamente. |
| `CRT=2`, campo de regime ausente | Acrescente o IBS do regime regular. A CBS do Simples já integra o preço. |
| `CRT=1` ou `2`, com `tpRegimeIBSCBS=1` | Considere IBS e CBS apurados no regime regular e atribuíveis à operação. |
| `CRT=3`, campo de regime ausente ou `tpRegimeIBSCBS=2`, `3` ou `4` | Considere as parcelas do regime regular aplicáveis à operação. |
| `CRT=4` | Para MEI, inexiste acréscimo separado de IBS ou CBS nesse preenchimento. |

Para as combinações de `CRT` e `tpRegimeIBSCBS`, use a tabela oficial. Ela também determina quando preencher `gTribSN` e `gIBSCBS`. No CT-e Simplificado, `gTribSN` do item fica sob `det/IBSCBS` e a totalização, quando aplicável, fica em `total/IBSCBSTot/gTribSN`. [NT 2027.001, seção 3][nt-preco] · [NT 2026.005 v1.02, seções 2 e 7][nt-sn]

`vTotDFe` fica em `imp` no CT-e e no CT-e OS, e em `total` no Simplificado. Trate-o com a regra própria de totalização, associada à rejeição `365`. Durante a transição até **28/02/2027 às 23h59**, a NT mantém o total do DF-e sem o acréscimo de IBS e CBS. A partir do marco previsto para março, a regra geral incorpora os valores aplicáveis. Em documentos como os exemplos, os números coincidem com `vTPrestFinal` pelo cálculo adotado. Preserve as duas informações com suas funções próprias no ERP. [NT 2027.001, cronograma e seção 6][nt-preco]

## CT-e complementar

Para `tpCTe=1` no CT-e e no CT-e OS, a NT 2027.001 prevê **um único documento referenciado** por complemento, com rejeição `1119` se houver mais de um. O XSD local ainda permite até dez grupos `infCteComp`. Por isso, o integrador precisa conferir a quantidade antes do envio, mesmo após a validação estrutural. Quando houver vários documentos a complementar, trate cada chave em seu próprio documento complementar. A NT revoga a regra `909` do Simples Nacional e torna obsoleta a `907`, ambas associadas a múltiplas referências. [NT 2027.001, seção 5][nt-preco]

A mesma NT altera a data da regra `347` para compras governamentais. Se a operação usa `ide/gCompraGov`, confira a tabela de alíquotas por ente e período da seção 7. Essa regra e a de complemento fazem parte da autorização. Os exemplos representam prestações normais, fora desses cenários. [NT 2027.001, seção 7][nt-preco]

## Evento 412140 — Tributação do Simples Nacional

O detalhe do evento passa a usar `eventoCTe/infEvento/detEvento/evTribSN`. O arquivo de schema continua denominado `evTributacaoSN_v1.00.xsd`. A Administração Tributária é a autora do evento. O exemplo serve para testar leitura e validação local do conteúdo recebido. O ERP deve identificar o evento pelo código `412140` e usar `evTribSN` para ler os dados fiscais. [NT 2026.005 v1.02, seção 8][nt-sn]

| Campo ou grupo | Como interpretar no ERP |
| --- | --- |
| `descEvento` | Descrição da tributação do Simples Nacional. |
| `nProt` | Protocolo de autorização do documento fiscal, com 15 dígitos. Vincule também a chave e o tipo de evento do envelope. |
| `gTribItemSN/@nItem` | Identifica o item tributado. O XSD permite de 1 a 990 grupos. A NT prevê um item para CT-e e CT-e OS e a quantidade de viagens tributadas para o Simplificado. |
| `vRBSNItem` e `tpRBSN` | Valor e classificação da receita bruta atribuída ao item. O domínio de `tpRBSN` no XSD é `0`, `1`, `2`, `3`, `4`, `5` e `9`. Trate os códigos de acordo com a tabela da NT e mantenha-os separados do CST e do `cClassTrib`. |
| `pIBSSN`, `vIBSSN`, `pCBSSN`, `vCBSSN` | Alíquotas e valores do IBS e da CBS do item, quando informados. Os campos de alíquota aceitam de duas a quatro casas decimais. |
| `vIBSPendSusp` e `vCBSPendSusp` | Parcelas com exigibilidade pendente ou suspensa. Preserve-as em campos próprios. |
| `gTotalSN` | Inclui `vRBSNTot` e, quando informados, `vIBSSNTot`, `vIBSSNtotPendSusp`, `vCBSSNTot` e `vCBSSNtotPendSusp`. Preserve a grafia do XSD, inclusive as maiúsculas. |

Atualize seletores XPath e mapeamentos que buscavam o nome anterior. A versão atual da DLL rejeita `evTributacaoSN` como elemento do detalhe. Preserve XMLs históricos assinados em sua forma original, pois renomear um elemento da parte assinada invalida a assinatura. O cancelamento do evento usa o código **412141** e o detalhe `evCancTribSN`, com `nProtEvTribSN` para identificar o protocolo do evento cancelado. [NT 2026.005 v1.02, seção 9][nt-sn]

## Roteiro de implementação e validação

1. **Persista valores separados.** Use um tipo decimal para cálculos e persistência monetária no ERP. Separe prestação, recebimento e componentes. Aplique os critérios de arredondamento da operação e feche os centavos antes de serializar.
2. **Preencha o modelo correto.** Na Unimake.DFe, use `VTPrestFinal`, `VRecLiq` e `VRecFinal` em `VPrest` para CT-e e CT-e OS, ou em `Det` e `Total` para o Simplificado. Use `VCompLiq` e `VCompFinal` em `Comp`. Em código .NET, a ausência é representada por `null`. Em INTEROP, deixe o padrão `-1` para omitir a tag. Atribua zero quando houver valor igual a zero.
3. **Selecione o schema da modalidade.** Valide o documento com o XSD principal e o conteúdo de `infModal` com o do modal. No Simplificado, selecione o XSD corrente `cteSimp_v4.00.xsd` para os campos novos. Para o evento, valide o envelope com `eventoCTe_v4.00.xsd` e extraia `evTribSN` para validar com `evTributacaoSN_v1.00.xsd`.
4. **Finalize os dados antes de assinar.** Gere a chave a partir dos dados de emissão e confira sua consistência com `infCte/@Id` e `ide/cDV`. Depois da assinatura, preserve integralmente o conteúdo assinado.
5. **Teste a integração por arquivo.** Use o sufixo `-cte.xml` na autorização. Para envio e retorno, siga o procedimento da modalidade. [CT-e](../../docs/servicos/cte/autorizacao-sincrona.md) · [CT-e OS](../../docs/servicos/cte/autorizacao-cte-os.md) · [CT-e Simplificado](../../docs/servicos/cte/autorizacao-cte-simplificado.md)
6. **Separe validação estrutural de autorização.** Cubra em teste a presença e omissão das tags, o uso de `0.00`, a ordem, o fechamento por componente e por viagem e a rejeição do nome antigo do evento. Em homologação, confira separadamente as regras fiscais, os documentos referenciados e o retorno do autorizador.

Para as mudanças anteriores de valor líquido, regime de apuração, e-mail, modal dutoviário e crédito presumido, consulte o [guia das NTs 2026.004 e 2026.005](Atualizacao-CTe-4.00-NT-2026.004-e-2026.005.md).

[nt-preco]: https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=wZKoBZaKXMI%3D
[nt-sn]: https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=JOswKWsOtaE%3D
[nt-liquido]: https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=FFpcPHMUmas%3D
[zip]: https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=t6b%2BDZY%2FtbA%3D
[schemas]: https://www.cte.fazenda.gov.br/portal/listaConteudo.aspx?tipoConteudo=0xlG1bdBass%3D
[svrs]: https://dfe-portal.svrs.rs.gov.br/CTe/Documentos
