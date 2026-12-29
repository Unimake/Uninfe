# BP-e — preço final com IBS e CBS na NT 2027.001

A NT 2027.001 v1.00 acrescentou ao BP-e rodoviário, ao BP-e Transporte Aéreo e ao BP-e Transporte Metropolitano campos para demonstrar o preço da prestação com IBS e CBS. O leiaute XML continua na versão `1.00`, com o namespace `http://www.portalfiscal.inf.br/bpe`. Os campos foram incluídos em `bpeTiposBasico_v1.00.xsd` e são consumidos pelos schemas de cada modalidade. [NT 2027.001 v1.00, seções 1, 2 e 4 (PDF)](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=hjXACMnI7DQ%3D)

## XMLs de exemplo

| Arquivo | Cenário | Schema raiz |
| --- | --- | --- |
| [35270312345678000195630010000000241123456781-bpe.xml](35270312345678000195630010000000241123456781-bpe.xml) | Rodoviário, com desconto comercial e dois componentes. Mostra os valores líquidos e finais do desconto e de cada componente. | `bpe_v1.00.xsd` |
| [35270312345678000195630010000000251123456789-bpe-ta.xml](35270312345678000195630010000000251123456789-bpe-ta.xml) | Aéreo, com um componente e desconto igual a zero. Mostra o preenchimento explícito de `0.00` nos dois novos campos de desconto. | `bpeTA_v1.00.xsd` |
| [35270312345678000195630010000000261123456786-bpe-tm.xml](35270312345678000195630010000000261123456786-bpe-tm.xml) | Metropolitano, com duas viagens e o somatório dos valores finais no grupo `total`. | `bpeTM_v1.00.xsd` |

Os arquivos usam dados demonstrativos, `tpAmb=2` e emissão de exemplo em 02/03/2027. São modelos sem assinatura para a entrada do UniNFe. Para reproduzir o fluxo em homologação, use os dados de uma empresa habilitada, seu certificado e o autorizador correspondente. Gere a chave, o dígito verificador, o `Id`, o nome do arquivo e o QR Code, quando aplicável, com os dados efetivos da emissão. [Autorização de BP-e](../../docs/servicos/bpe/autorizacao-sincrona.md) · [Autorização de BP-e TA](../../docs/servicos/bpe/autorizacao-sincrona-bpe-ta.md) · [Autorização de BP-e TM](../../docs/servicos/bpe/autorizacao-sincrona-bpe-tm.md)

## Formação do preço

| Nível | Bilhete | Componente em BP-e e BP-e TA | Desconto em BP-e e BP-e TA |
| --- | --- | --- | --- |
| Líquido, sem tributos | `vBPLiq` | `vCompLiq` | `vDescontoLiq` |
| Bruto, com os tributos que já compõem o preço, como ICMS, e sem IBS e CBS calculados por fora | `vBP` | `vComp` | `vDesconto` |
| Final, com as parcelas de IBS e CBS atribuíveis à prestação | `vBPFinal` | `vCompFinal` | `vDescontoFinal` |

A apuração fiscal continua fornecendo as bases de cálculo e os valores destacados no grupo `IBSCBS`. Use as parcelas correspondentes a cada componente e ao desconto ao preencher os valores finais. Somar o IBS e a CBS do bilhete inteiro a cada ocorrência de `Comp` duplicaria os tributos. Para operações com mais de um componente, preserve a distribuição calculada pelo ERP e reconcilie os centavos com o total antes de gerar o XML. [NT 2027.001 v1.00, seções 1 a 4 (PDF)](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=hjXACMnI7DQ%3D)

## Campos novos no XML

Cada nova tag admite zero ou uma ocorrência no seu grupo. O tipo `TDec_1302` admite até 13 dígitos na parte inteira. Quando a fração é escrita, são duas casas decimais. Para o ERP, use duas casas, ponto decimal e nenhuma separação de milhar. Omita a tag quando o valor estiver ausente. Use `0.00` para informar zero calculado, inclusive em um desconto efetivamente zerado. A opcionalidade no XSD e as condições fiscais de preenchimento são verificações distintas. [Schemas da NT 2027.001 (ZIP)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=PL_BPE_100b_NT2027.001%20Pre%C3%A7o%20final.zip&sistema=BPE&tipoArquivo=2)

### BP-e e BP-e TA

Os caminhos abaixo começam em `infBPe`, sob a raiz `BPe` ou `BPeTA`. Em um BP-e TA com alternativa de leiaute que não contém `infValorBPe`, siga a escolha do XSD para esse tipo de bilhete.

| Caminho | Posição na sequência | Como preencher |
| --- | --- | --- |
| `infValorBPe/vBPFinal` | Depois de `vBPLiq`, antes de `vDesconto` | Valor bruto do bilhete com as parcelas de IBS e CBS que compõem o preço final. Mantenha `vBP` com o valor bruto do leiaute. |
| `infValorBPe/vDescontoLiq` | Depois de `vDesconto` | Parcela líquida do desconto, sem tributos. Preserve `vDesconto` como o valor bruto do desconto. |
| `infValorBPe/vDescontoFinal` | Depois de `vDescontoLiq`, antes de `vPgto` | Desconto final, incluindo o IBS e a CBS atribuídos ao desconto, conforme o regime e a apuração da operação. |
| `infValorBPe/Comp/vCompLiq` | Depois de `vComp` | Parcela líquida sem tributos no componente identificado pelo `tpComp` da mesma ocorrência de `Comp`. |
| `infValorBPe/Comp/vCompFinal` | Depois de `vCompLiq` | Valor bruto desse componente acrescido do IBS e da CBS que lhe correspondem. |

A sequência preserva a posição relativa das tags mesmo quando um elemento opcional é omitido. `Comp` é a lista de componentes, com inicial maiúscula. O grupo `infBPe/comp`, em minúsculas, é o comprador. Use os códigos de `tpComp` e `tpDesconto` definidos para a modalidade e confirme se a versão da DLL usada pelo ERP os reconhece. [Schemas da NT 2027.001 (ZIP)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=PL_BPE_100b_NT2027.001%20Pre%C3%A7o%20final.zip&sistema=BPE&tipoArquivo=2)

#### Valor pago e rejeição 403

Quando `vBPFinal` e `vDescontoFinal` estão presentes, a regra 403 compara `vPgto` com a diferença entre esses dois campos. Na ausência de um deles, a fórmula usa `vBP` e `vDesconto`. Um `vDescontoFinal` de `0.00` conta como informado. [NT 2027.001 v1.00, seção 4 (PDF)](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=hjXACMnI7DQ%3D#page=5)

```text
Com os dois campos finais presentes  vPgto = vBPFinal - vDescontoFinal
Nos demais casos                     vPgto = vBP - vDesconto
```

- No rodoviário, `250.00` é o bruto, `200.00` é o líquido e `271.00` é o final antes do desconto. O desconto tem `50.00` bruto, `40.00` líquido e `54.20` final. O pagamento fica em `271.00 - 54.20 = 216.80`. A tarifa soma `243.90` e a taxa de embarque `27.10` no nível final.
- No aéreo, `vBPFinal=221.00` e `vDescontoFinal=0.00` resultam em `vPgto=221.00`. A única ocorrência de `Comp` informa `200.00` no valor bruto e no líquido, e `221.00` no valor final.
- Nos dois arquivos, há uma ocorrência de `pag` e seu `vPag` é igual ao pagamento do exemplo. Para operações com outras formas de pagamento e troco, aplique as regras dos grupos de pagamento do leiaute. [Portal do BP-e e MOC](https://dfe-portal.svrs.rs.gov.br/Bpe/Documentos)

### BP-e TM

| Caminho a partir de `BPeTM` | Posição | Como preencher |
| --- | --- | --- |
| `infBPe/detBPeTM/det/vBPFinal` | Depois de `vBPLiq`, antes de `imp` | Valor final do bilhete no detalhe daquela viagem. |
| `infBPe/total/vBPFinal` | Depois de `vBPLiq`, antes de `ICMSTot` | Soma dos valores finais informados nas viagens do documento. |

A regra 1113 exige `total/vBPFinal` quando ao menos uma viagem informa `det/vBPFinal`. A regra 1114 confere se o total é igual ao somatório dos detalhes. No XML de exemplo, `54.20 + 108.40 = 162.60`. Os valores monetários já correspondem a cada detalhe, portanto a soma usa diretamente as tags de valor final. O grupo `Comp` de um detalhe metropolitano continua usando seus próprios campos, como `xNome` e `qComp`. [NT 2027.001 v1.00, seção 4 (PDF)](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=hjXACMnI7DQ%3D#page=6) · [Schemas da NT 2027.001 (ZIP)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=PL_BPE_100b_NT2027.001%20Pre%C3%A7o%20final.zip&sistema=BPE&tipoArquivo=2)

## Regime tributário do emitente

Determine a composição dos valores finais a partir de `CRT` e, quando aplicável, `tpRegimeIBSCBS`. Nos exemplos, `CRT=3` representa o regime normal, com IBS e CBS destacados para ilustrar a composição. [NT 2027.001 v1.00, seção 3 (PDF)](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=hjXACMnI7DQ%3D#page=4) · [NT 2026.005 v1.02, Simples Nacional (PDF)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=BPe_Nota_Tecnica_2026_005_SN_v1.02.pdf&sistema=BPE&tipoArquivo=3)

| Enquadramento descrito na NT | Parcela a acrescentar aos valores finais |
| --- | --- |
| `CRT=1` sem `tpRegimeIBSCBS` | O IBS e a CBS apurados pelo Simples já integram a formação do preço. |
| `CRT=2` sem `tpRegimeIBSCBS` | Acrescente o IBS do regime regular. A CBS apurada pelo Simples integra o preço. |
| `CRT=1` ou `CRT=2` com `tpRegimeIBSCBS=1` | Acrescente as parcelas de IBS e CBS devidas no regime regular. |
| `CRT=3`, inclusive nas situações de opção pendente descritas na NT | Aplique o regime regular e inclua as parcelas devidas que compõem a operação. |
| MEI, `CRT=4` nas modalidades e versões que o admitam | A NT prevê o cenário sem grupo `IBSCBS`, portanto sem parcelas separadas de IBS e CBS a acrescentar. |

## Cronograma e demais regras da NT

- O cronograma publicado indica **08/02/2027 em homologação** e **01/03/2027 em produção** para os novos campos e o ajuste do prazo de emissão. Confira avisos posteriores e a disponibilidade no autorizador antes da ativação. [NT 2027.001 v1.00, cronograma (PDF)](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=hjXACMnI7DQ%3D#page=3) · [Avisos do Portal do BP-e](https://dfe-portal.svrs.rs.gov.br/Bpe/Avisos)
- A transição descrita para produção até **28/02/2027 às 23h59** mantém a regra de `vTotDFe` de 2026. Nesse período, a nota prevê alíquotas alternativas de 2026 e 2027 para validar os sistemas e orienta que os valores de teste de IBS e CBS fiquem fora da cobrança ao comprador. Trate o cronograma como configuração da integração e mantenha os cenários históricos reproduzíveis em testes. [NT 2027.001 v1.00, cronograma e seção 6 (PDF)](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=hjXACMnI7DQ%3D#page=3)
- A regra 365 da fase que soma IBS e CBS usa o bruto do bilhete. Para rodoviário e aéreo, use `infValorBPe/vBP - infValorBPe/vDesconto + vIBS + vCBS`. Para metropolitano, use `total/vBP + IBSCBSTot/gIBS/vIBS + IBSCBSTot/gCBS/vCBS`. No evento de excesso de bagagem, a seção 6 usa `vTotBag + vIBS + vCBS`. Preserve o cálculo próprio de `vTotDFe` e confira sua regra de vigência separadamente da regra de `vPgto`. [NT 2027.001 v1.00, seção 6 (PDF)](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=hjXACMnI7DQ%3D#page=7)
- No BP-e TM, a regra 228 passa a usar **120 horas** como limite indicado para o atraso em emissão normal. A nota prevê tratamento a critério da UF, inclusive para contingência off-line, e descreve o retorno `cStat=150` para autorização fora do prazo. Mantenha a transmissão normal online e trate o retorno efetivo do autorizador. [NT 2027.001 v1.00, seção 5 (PDF)](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=hjXACMnI7DQ%3D#page=6)
- A regra 347 trata das alíquotas da compra governamental. Quando `gCompraGov` é informado e o tipo do ente exige a regra, a seção 7 indica a aplicação a partir de **01/03/2027**. A matriz distingue o IBS estadual e municipal do ente contratante. A partir de 2033, também prevê CBS igual a zero para compra estadual, distrital ou municipal nos casos descritos. Use a matriz por ente e data da nota. [NT 2027.001 v1.00, seção 7 (PDF)](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=hjXACMnI7DQ%3D#page=7)

## Implementação no ERP e no UniNFe

1. **Apure e guarde os valores no ERP.** Use decimal para cálculo monetário. Mantenha o valor ausente separado do valor zero e faça a distribuição de tributos antes de calcular os valores finais de cada componente ou desconto.
2. **Carregue a versão da DLL que reconhece as novas tags.** Em .NET, a serialização da Unimake.DFe expõe `VBPFinal`, `VDescontoLiq`, `VDescontoFinal`, `VCompLiq` e `VCompFinal` nos grupos correspondentes. Para BP-e TM, preencha `VBPFinal` no detalhe e no total. Converta os valores finais calculados para o tipo aceito pelo modelo ao preencher as propriedades. A geração do XML apenas representa os valores informados pelo ERP.
3. **Valide a integração COM pelo contrato que o consumidor usa.** Os valores têm propriedades textuais `...Field`. Se o consumidor usa ligação antecipada ou armazena identificadores `DispID`, compare a biblioteca de tipos da versão anterior com a DLL que será instalada e teste os membros existentes usados pelo ERP. A ordem no XML e o contrato COM exigem verificações próprias.
4. **Gere o XML na ordem do schema, assine depois de terminar o conteúdo e envie conforme a modalidade.** O padrão dos arquivos é `<chave>-bpe.xml`, `<chave>-bpe-ta.xml` ou `<chave>-bpe-tm.xml`. Preserve as tags ao regravar um XML recebido e ao montar a distribuição com protocolo. [Integração por autorização síncrona](../../docs/servicos/bpe/README.md)
5. **Separe a checagem do XSD das regras de negócio.** Teste ausência, zero e valor positivo no round-trip. No BP-e e no BP-e TA, cubra as duas fórmulas de `vPgto` e um pagamento divergente. No BP-e TM, teste o total ausente com valor em uma viagem e o total divergente por um centavo. Valide `vTotDFe` nos cenários de transição e da fase que soma IBS e CBS. Confirme os retornos de negócio em homologação quando o autorizador habilitar as regras. [NT 2027.001 v1.00, seções 4 e 6 (PDF)](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=hjXACMnI7DQ%3D)

## Downloads e referências oficiais

| Referência | Para consultar |
| --- | --- |
| [NT BP-e 2027.001 v1.00 — Preço Final (PDF)](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=hjXACMnI7DQ%3D) | Definição das tags, cronograma, regras 403, 1113 e 1114 e mudanças de validação. |
| [Pacote de schemas BP-e da NT 2027.001 (ZIP)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=PL_BPE_100b_NT2027.001%20Pre%C3%A7o%20final.zip&sistema=BPE&tipoArquivo=2) | XSDs das três modalidades e o arquivo comum `bpeTiposBasico_v1.00.xsd`. |
| [NT BP-e 2026.004 v1.02 — RTC e valor líquido (PDF)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=BPe_Nota_Tecnica_2026_004_v1.02.pdf&sistema=BPE&tipoArquivo=3) | Origem de `vBPLiq`, composição do bruto e contexto das regras anteriores. [Exemplos e guia da NT 2026.004](Atualizacao-BPe-NT-2026-004.md) |
| [NT BP-e 2026.005 v1.02 — Simples Nacional (PDF)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=BPe_Nota_Tecnica_2026_005_SN_v1.02.pdf&sistema=BPE&tipoArquivo=3) | Campos e regras para enquadramento no Simples Nacional e tributação de IBS e CBS. |
| [NT BP-e 2025.001 v1.14a — RTC (PDF)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=BPe_Nota_Tecnica_2025_001_RTC_v1.14a.pdf&sistema=BPE&tipoArquivo=3) | Contexto dos grupos de IBS e CBS e das regras anteriores de totais. |
| [Documentos do Portal do BP-e](https://dfe-portal.svrs.rs.gov.br/Bpe/Documentos) | MOC, notas técnicas, pacotes de schemas e versões publicadas. |
