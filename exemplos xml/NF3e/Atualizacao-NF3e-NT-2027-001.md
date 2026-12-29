# NF3e 1.00 — Valor final com IBS e CBS na NT 2027.001

A NF3e passa a demonstrar o valor do item com IBS e CBS em dois campos de produto e um totalizador. O XML do modelo 66 usa `versao="1.00"` com o pacote de schemas atualizado para geração e validação. [NT 2027.001, p. 3–5][nt-final] · [Baixar o pacote XSD][schemas]

O [XML de exemplo](nota_energia_rtc_preco_final-nf3e.xml) usa dois itens da mesma unidade consumidora para mostrar o cálculo unitário, o cálculo por item e o somatório. TE é a tarifa de energia e TUSD é a tarifa de uso do sistema de distribuição. Os valores, alíquotas e dados cadastrais são didáticos. Use o arquivo como referência de desenvolvimento e gere os dados da própria operação antes de qualquer transmissão. [Tabela oficial de cClass da NF3e][cclass]

## As três tags novas

Os caminhos abaixo partem de `NF3e/infNF3e`, no namespace `http://www.portalfiscal.inf.br/nf3e`. [NT 2027.001, p. 4–5][nt-final] · [Schemas oficiais][schemas]

| Caminho | Como preencher | Ocorrência |
| --- | --- | --- |
| `NFdet/det/detItem/prod/vItemFinal` | Valor bruto unitário do item acrescido das parcelas de IBS e CBS atribuídas àquele produto ou serviço. | Obrigatório dentro do par final do item, quando o par for informado. |
| `NFdet/det/detItem/prod/vProdFinal` | Valor final da linha. Deve corresponder a `vItemFinal × qFaturada`, observada a regra de validação do item. | Obrigatório no mesmo par, logo após `vItemFinal`. |
| `total/vProdFinal` | Soma dos valores finais informados nos itens, com o tratamento de sinal previsto para a totalização. | `0–1` no XSD. A NT exige o total quando algum item contém `vProdFinal`. |

No produto, o par final fica depois de `vProd` e do par líquido `vItemLiq` / `vProdLiq`, quando este existir. Antes dele vêm os valores já existentes. Depois dele vêm `indDevolucao`, `indPrecoACL` e `gPagAntecipado`, conforme aplicáveis. No total, `vProdFinal` fica após `vProdLiq`, quando informado, e imediatamente antes de `ICMSTot`. Os dois pares são sequências opcionais distintas no XSD. Para cada par enviado, escreva os dois elementos na ordem indicada. [Schemas oficiais][schemas]

O par final pertence a `detItem/prod`. Em notas que referenciam itens anteriores, mantenha `detItemAnt` com a estrutura própria desse grupo. O schema da NF3e processada também incorpora o leiaute da NF3e que ele envolve. Assim, um `nf3eProc` pode conter as novas tags dentro do seu elemento `NF3e`. [Schemas oficiais][schemas]

### Formato numérico e presença

O XSD usa `TDec_1302_1310` nas três tags. Esse tipo admite de 1 a 13 dígitos na parte inteira e, quando escrita, uma parte decimal de 2 a 10 dígitos. Use ponto decimal e evite separador de milhares, espaço, sinal e notação científica. A tabela da NT especifica **2 a 10 casas** para os valores do item e **2 casas** para o total `vProdFinal`. Formate o total do documento com duas casas, como `159.96`, mesmo que o tipo usado pelo XSD aceite mais. [NT 2027.001, p. 4–5][nt-final] · [Schemas oficiais][schemas]

Trate ausência e zero como estados distintos. Omita o elemento quando ele estiver ausente. Quando um valor zero for efetivamente informado e admitido para a operação, escreva `0.00`. Todo elemento presente deve conter um valor numérico. Quando o par final for aplicável, escreva os seus dois membros. [Schemas oficiais][schemas]

## Cálculo dos itens e do total

Mantenha os três níveis de valor no ERP. O líquido registra o preço sem tributos. O bruto mantém a composição de `vItem` e `vProd` conforme o leiaute, como o ICMS incluído no preço neste cenário. O final acrescenta ao bruto o IBS e a CBS da própria prestação atribuídos à linha. Preserve o significado dos campos preexistentes e as bases de cálculo e valores dos grupos tributários. [NT 2026.004 v1.02][nt-liquido] · [NT 2027.001, p. 4][nt-final]

Para uma linha como as do exemplo, determine os valores de IBS e CBS que compõem o seu valor final. Some essas parcelas ao bruto total e mantenha o unitário coerente com a quantidade faturada. Se o ERP apura o unitário a partir do total e a quantidade é positiva, use precisão decimal suficiente para que a multiplicação do unitário gravado pela quantidade reproduza o total da linha. Preencha `qFaturada`, que é obrigatória no produto. Para quantidade zero, consulte a regra fiscal da operação antes de aplicar uma divisão. O exemplo usa bases e alíquotas didáticas para tornar a conta reproduzível. [NT 2027.001, p. 4][nt-final]

| Item | `cClass` | Quantidade | Unitário líquido | Unitário bruto | IBS do item | CBS do item | Unitário final | Total final |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 1 — TE | `0601001` | 100 kWh | R$ 0,82 | R$ 1,00 | R$ 0,08 | R$ 6,56 | R$ 1,0664 | R$ 106,64 |
| 2 — TUSD | `0601002` | 100 kWh | R$ 0,41 | R$ 0,50 | R$ 0,04 | R$ 3,28 | R$ 0,5332 | R$ 53,32 |

As duas linhas usam os mesmos 100 kWh medidos para calcular componentes tarifários distintos. No item 1, `vProdFinal = 100.00 + 0.08 + 6.56 = 106.64` e `1.0664 × 100.0000 = 106.64`. No item 2, `50.00 + 0.04 + 3.28 = 53.32` e `0.5332 × 100.0000 = 53.32`. No XML, as alíquotas ilustrativas de IBS UF e IBS municipal são de 0,0500% cada, e a CBS é de 8,0000%. [XML de exemplo](nota_energia_rtc_preco_final-nf3e.xml)

Some os valores efetivamente gravados em cada grupo de itens. O bruto `total/vProd` fecha em `150.00`, o líquido `total/vProdLiq` em `123.00` e o final `total/vProdFinal` em `159.96`. O IBS total é `0.12` e a CBS total é `9.84`. Use aritmética decimal e faça o arredondamento na escala prevista para cada campo. Assim, a soma das parcelas declaradas nos itens permanece rastreável. [NT 2027.001, p. 4–6][nt-final]

### Regras que precisam de conferência além do XSD

| cStat | O que conferir no ERP |
| --- | --- |
| `1115` | Com o par preenchido, compare `vProdFinal` com `vItemFinal × qFaturada`. A NT indica tolerância de R$ 0,10 para mais ou para menos nessa conferência. Use o `nItem` indicado na rejeição para localizar a linha. |
| `1113` | Quando pelo menos um item informa `prod/vProdFinal`, gere `total/vProdFinal`, mesmo que o XSD permita omiti-lo. |
| `1114` | Confira o `total/vProdFinal` contra o somatório dos valores finais declarados nos itens, considerando o sinal da regra. Use a tolerância de R$ 0,10 na conferência da regra `1115`. |
| `365` | Calcule `vTotDFe` conforme a fase de implantação e considere eventual neutralização do item de ajuste técnico. |

A validação estrutural verifica presença, formato e ordem. Confira as condições entre itens e total no ERP e acompanhe o retorno do autorizador na homologação. [NT 2027.001, p. 4–6 e 9][nt-final]

## Devoluções, deduções e ajuste técnico

- **Itens de dedução ou devolução.** A NT orienta omitir `vItemFinal` e `vProdFinal` de itens com `cClass` de dedução ou indicador de devolução. Para os somatórios a que se aplica, use o sinal de dedução uma vez, sem combinar dois sinais negativos quando a linha já foi classificada como dedução. Preserve a magnitude que o XSD admite no valor individual. A tabela de `cClass` identifica os códigos com natureza dedutiva. [NT 2027.001, p. 4–7][nt-final] · [Tabela de cClass][cclass]
- **Compensações financeiras.** Nos itens destinados somente a liquidar ou ajustar o saldo devido, como crédito de pagamento em duplicidade sem mudança de preço, omita o par líquido conforme a NT. Aplique as regras específicas da operação antes de decidir quais montantes fiscais participam da fatura. [NT 2027.001, §5.1][nt-final] · [NT 2026.004 v1.02][nt-liquido]
- **Resíduo negativo de arredondamento.** Nos somatórios a que a seção 5.4 se refere, use as parcelas originalmente calculadas. Se a diferença negativa for de até R$ 0,01 por arredondamento, informe `0.00` no totalizador correspondente. Um saldo credor maior requer o tratamento próprio da operação. [NT 2027.001, §5.4–5.5][nt-final]

O ajuste técnico é um item da nota-fatura previsto para uma situação específica. Calcule `S`, o somatório com sinal de `vProd` dos outros itens, e `T`, o IBS mais a CBS efetivamente integrantes de `vTotDFe`. O ajuste `A = -S` é admissível somente quando `S < 0`, `T > 0` e `A ≤ T`, com resultado da fatura não negativo conforme as retenções aplicáveis. Use no máximo uma linha, com `cClass=9000101`, `indSemCST=1`, `CST=410`, `cClassTrib=410999` e quantidade faturada 1. Omita `indDevolucao` e o par líquido nessa linha. Inclua o ajuste positivamente no `total/vProd` para zerar esse somatório e subtraia-o no cálculo de `vTotDFe`. A rejeição `1093` trata o ajuste inválido. [NT 2027.001, §5.2–5.3.1][nt-final] · [IT 2027.001 — cClass de ajuste][it-ajuste]

Quando o crédito superar a compensação admitida, limite a dedução e preserve o saldo para o tratamento posterior permitido. A NT também prevê tratamento transitório para totalizadores negativos enquanto determinadas regras estiverem desativadas no autorizador. Confirme a regra aplicável à data e à UF antes de usar esse tratamento. [NT 2027.001, §4–5][nt-final]

## Vigência e `vTotDFe`

| Etapa publicada na NT 2027.001 | Homologação | Produção |
| --- | --- | --- |
| Adequação da totalização da nota-fatura | Até 11/01/2027 | Até 18/01/2027 |
| Novos campos de valor final | 08/02/2027 | 01/03/2027 |

Até **28/02/2027 às 23h59**, a transição mantém `vTotDFe = total/vNF`. A partir de **01/03/2027**, a regra apresentada na NT considera `total/vNF + IBSCBSTot/gIBS/vIBS + IBSCBSTot/gCBS/vCBS`, subtraindo o `vProd` do item de ajuste técnico quando aplicável. Preserve o cálculo de `vNF` e os componentes e retenções que lhe cabem. No exemplo de março, `vNF = 150.00` e `vTotDFe = 150.00 + 0.12 + 9.84 = 159.96`. Esse número coincide com `total/vProdFinal` neste caso porque os dois itens compõem integralmente os valores do exemplo. Cada totalizador tem sua própria regra. [NT 2027.001, p. 3 e §5.3.1][nt-final]

A NT prevê a aceitação transitória de alíquotas de 2026 e de 2027 nos cenários de validação antes do marco de março. Parametrize a emissão pela operação, competência, UF e ambiente. Nas compras governamentais em que `gCompraGov` é aplicável, confira a matriz de alíquotas da regra `347`, com o marco de **01/03/2027** e as condições específicas a partir de 2033. A amostra é de consumo fora desse regime. [NT 2027.001, p. 3 e §6][nt-final] · [Avisos do Portal NF3e][avisos]

## Implementação no ERP e no UniNFe

1. **Calcule e armazene o preço de cada linha em decimal.** Preserve os valores unitários, os totais, os tributos e a elegibilidade de cada par. Gere os totais a partir das linhas declaradas antes de produzir o XML. [NT 2027.001, §2–4][nt-final]
2. **No XML, use a raiz `NF3e` e siga o XSD 1.00 atualizado.** Ao usar a biblioteca Unimake.DFe, preencha `Prod.VItemFinal`, `Prod.VProdFinal` e `Total.VProdFinal` na versão do pacote que inclui o leiaute. As propriedades numéricas em .NET aceitam `null` para ausência. Na interface COM dessa implementação, o valor inicial `-1` indica ausência e fica fora do XML. Escreva valores fiscais válidos por meio das propriedades numéricas. Os membros `...Field` são usados pela serialização. [Pacote oficial de schemas][schemas]
3. **Teste o seu integrador com a DLL efetivamente instalada.** No executável, confira que a versão do pacote usada na leitura, serialização e validação reconhece as três tags. Inclua cenários de omissão, zero, múltiplos itens, quantidade fracionária, total ausente ou divergente e casos elegíveis de dedução. [Schemas oficiais][schemas] · [NT 2027.001, p. 4–6][nt-final]
4. **Na integração por arquivos, mantenha o sufixo `-nf3e.xml`.** O exemplo segue o mesmo formato do arquivo `nota_energia-nf3e.xml` e representa a entrada para a autorização síncrona. A amostra fica sem assinatura, assim como o exemplo anterior. A conferência estrutural utilizou uma cópia com assinatura local de teste. Para transmitir um documento próprio, gere sua chave e QR Code, configure a empresa e o certificado corretos e acompanhe o retorno `-ret-nf3e.xml` e o XML autorizado `-procNF3e.xml`. [Autorização síncrona no UniNFe][uninfe] · [MOC — QR Code da NF3e][moc-qr]

Em C# com o modelo .NET da DLL, `nota` representa a NF3e com os dois itens já preenchidos.

```csharp
var itens = nota.InfNF3e.NFdet[0].Det;
itens[0].DetItem.Prod.VItemFinal = 1.0664m;
itens[0].DetItem.Prod.VProdFinal = 106.64m;
itens[1].DetItem.Prod.VItemFinal = 0.5332m;
itens[1].DetItem.Prod.VProdFinal = 53.32m;
nota.InfNF3e.Total.VProdFinal = 159.96m;
var xml = nota.GerarXML();
```

Alimente essas propriedades com os valores apurados no ERP para o documento que está sendo emitido. [NT 2027.001, §3][nt-final]

## Downloads oficiais

| Documento | Onde aprofundar |
| --- | --- |
| **NT NF3e 2027.001 v1.00 — Preço Final** | Campos e rejeições nas p. 4–6, tratamento de deduções e ajuste nas p. 7–10. [Baixar PDF][nt-final] |
| **Schemas NF3e 1.00a — NT 2027.001** | Pacote com `nf3e_v1.00.xsd`, `nf3eTiposBasico_v1.00.xsd` e as dependências. [Baixar ZIP][schemas] |
| **NT NF3e 2026.004 v1.02** | Valores líquidos e contexto de composição e totalização antes do preço final. [Baixar PDF][nt-liquido] |
| **IT DF-e 2027.001 v1.00** | Código de classificação do item de ajuste técnico. [Baixar PDF][it-ajuste] |
| **MOC e tabela de itens** | [MOC Online da NF3e][moc] · [Tabela de cClass][cclass] · [Documentos do Portal NF3e/SVRS][portal] |

[nt-final]: https://dfe-portal.svrs.rs.gov.br/NF3E/DownloadArquivoEstatico/?nomeArquivo=NF3e_Nota_Tecnica_2027_Pre%C3%A7o%20Final_001_v1.00.pdf&sistema=NF3E&tipoArquivo=3
[schemas]: https://dfe-portal.svrs.rs.gov.br/NF3E/DownloadArquivoEstatico/?nomeArquivo=PL_NF3E_1.00a_NT2027.001%20Pre%C3%A7o%20Final_1.00.zip&sistema=NF3E&tipoArquivo=3
[nt-liquido]: https://dfe-portal.svrs.rs.gov.br/NF3E/DownloadArquivoEstatico/?nomeArquivo=NF3e_Nota_Tecnica_2026_004_v1.02.pdf&sistema=NF3E&tipoArquivo=3
[it-ajuste]: https://dfe-portal.svrs.rs.gov.br/NF3E/DownloadArquivoEstatico/?nomeArquivo=IT%20DFe%202027.001%20v.1.00%20-%20cClass%20de%20Ajuste%20Tecnico.pdf&sistema=NF3E&tipoArquivo=16
[portal]: https://dfe-portal.svrs.rs.gov.br/NF3e/Documentos
[avisos]: https://dfe-portal.svrs.rs.gov.br/NF3e/Avisos
[cclass]: https://dfe-portal.svrs.rs.gov.br/Nf3e/TabelaCclass
[moc]: https://moc.sped.fazenda.pr.gov.br/NF3e/VisaoGeral.html
[moc-qr]: https://moc.sped.fazenda.pr.gov.br/NF3e/QRCodeConsultaPublica.html
[uninfe]: ../../docs/servicos/nf3e/autorizacao-sincrona.md
