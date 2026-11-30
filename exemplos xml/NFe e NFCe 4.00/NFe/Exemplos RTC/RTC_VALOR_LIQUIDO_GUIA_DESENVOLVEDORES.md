# Cálculo dos valores líquidos da NF-e e NFC-e

Referência: NT 2026.008 v1.01. Escopo: `vUnComLiq`, `vProdLiq` e `vProdLiqTot`.

Este documento explica o cálculo sem depender de nomes de campos, tabelas ou classes de um ERP. Cada software deve mapear os conceitos descritos para seus próprios dados comerciais e fiscais.

A NT define as tags, suas precisões e as validações, mas não apresenta uma fórmula completa para separar cada tributo em todos os softwares. As decisões específicas deste projeto estão identificadas no texto e não devem ser apresentadas como exigências universais da NT.

## 1. Fórmulas principais

Para cada item:

```text
Valor comercial após descontos
    = Valor comercial antes dos descontos
    − Descontos comerciais ainda não abatidos

Tributos incluídos no produto
    = Soma das parcelas tributárias incorporadas ao valor comercial

vProdLiq
    = Arredondar(
          Valor comercial após descontos
          − Tributos incluídos no produto,
          2 casas decimais
      )

vUnComLiq
    = Arredondar(
          vProdLiq ÷ Quantidade comercial,
          até 10 casas decimais
      )
```

Para a nota:

```text
vProdLiqTot
    = Soma dos valores de vProdLiq efetivamente gerados nos itens
```

O princípio geral é retirar cada parcela tributária uma única vez e somente quando ela estiver incluída no valor de partida. Para reproduzir este projeto, observar também a decisão específica sobre PIS e COFINS da seção 5.

### 1.1. Fórmula geral expandida por item

A fórmula abaixo abre a soma dos tributos para facilitar a implementação em outros softwares. Cada nome representa um **valor monetário a descontar**, identificado conforme a tabela seguinte; não representa alíquota, base de cálculo nem a simples cópia de toda tag tributária do XML.

```text
vProdLiq = Arredondar(
      Valor do produto após descontos e normalização
    − ICMS próprio a descontar
    − PIS a descontar
    − COFINS a descontar
    − IPI a descontar
    − FCP próprio a descontar
    − DIFAL a descontar
    − FCP do DIFAL a descontar
    − ICMS-ST a descontar
    − FCP-ST a descontar
    − ISS a descontar
    − CIDE a descontar
    − Outros tributos identificados a descontar,
    2 casas decimais
)

vUnComLiq = Arredondar(vProdLiq ÷ Quantidade comercial, até 10 casas decimais)

vProdLiqTot = Soma do vProdLiq de todos os itens, já arredondados
```

**Não subtrair todos esses valores indiscriminadamente.** Uma parcela não aplicável ou comprovadamente por fora vale zero na fórmula. A relação reúne situações alternativas de produtos e serviços; não pressupõe que todos os impostos incidam simultaneamente no mesmo item.

| Parcela da fórmula | Valor que deve entrar na subtração |
| --- | --- |
| ICMS próprio | Imposto efetivo incluído no produto, excluindo a parcela das despesas. Não somar imposto bruto, diferido e efetivo. |
| PIS | Valor efetivo integral informado no item, inclusive sua parcela sobre despesas, pela decisão específica deste projeto. |
| COFINS | Valor efetivo integral informado no item, inclusive sua parcela sobre despesas, pela mesma decisão. |
| IPI | Somente o valor incorporado ao produto. IPI acrescentado por fora corresponde a zero nesta subtração. |
| FCP próprio | Parcela efetiva do produto, depois do diferimento, quando houver, sem o FCP das despesas. |
| DIFAL | Somente a parcela incorporada ao produto, informada explicitamente em memória. Padrão zero. Não repetir parcela já deduzida como ICMS próprio. |
| FCP do DIFAL | Somente a parcela incorporada ao produto, informada explicitamente em memória. Padrão zero. Não repetir parcela já deduzida como FCP próprio. |
| ICMS-ST e FCP-ST | Zero quando cobrados por fora. Em software que os incorpore ao valor de partida, identificar a parcela incorporada antes de deduzi-la, sem usar retenções de operações anteriores. |
| ISS | Imposto efetivo incluído no preço do serviço. Se retido, não descontar novamente a retenção. |
| CIDE | Parcela efetiva identificada e incluída no produto. |
| Outros tributos identificados | Somente parcelas efetivas cuja inclusão no valor de partida esteja comprovada e cujo tratamento tenha sido definido para a operação. Não usar estimativa de carga tributária, créditos, DAS estimado ou retenções financeiras. |

O termo “outros tributos” não autoriza dedução automática nem representa suporte já implementado para qualquer imposto. Ao adaptar outro software, identificar cada parcela e documentar sua composição antes de incluí-la na soma. Valores já considerados em uma linha não podem reaparecer em outra.

### 1.2. Onde entram IBS, CBS e IS

Na base de referência descrita neste guia, IBS, CBS e IS já estão fora do valor do produto. Por isso, não aparecem como uma segunda subtração na fórmula de `vProdLiq`.

Se o software partir de um preço interno que contenha esses valores, normalizar primeiro:

```text
Valor do produto após descontos e normalização
    = Valor interno do produto
    − Desconto comercial ainda não abatido
    − IBS incorporado a esse valor interno
    − CBS incorporada a esse valor interno
    − IS incorporado a esse valor interno
```

Se o valor disponível já estiver após o desconto e sem IBS, CBS e IS, todas essas subtrações serão zero. Frete, seguro e outras despesas devem estar separados antes de usar esse valor como produto. Não retirar IBS, CBS ou IS novamente na fórmula da seção 1.1.

### 1.3. Exemplo de aplicação da fórmula expandida

Exemplo aritmético com os valores finais já apurados, sem despesas, sobreposição de impostos ou IBS/CBS/IS no preço de partida:

```text
Valor do produto após desconto: 1.000,00
Quantidade comercial:                10
ICMS próprio incluído:           120,00
PIS do item:                      16,50
COFINS do item:                   76,00
FCP próprio incluído:             20,00
IPI cobrado por fora:             50,00 → parcela a descontar = 0,00
DIFAL por fora:                   60,00 → parcela a descontar = 0,00
FCP do DIFAL por fora:             10,00 → parcela a descontar = 0,00
Demais parcelas a descontar:       0,00

vProdLiq  = 1.000,00 − 120,00 − 16,50 − 76,00 − 20,00 = 767,50
vUnComLiq = 767,50 ÷ 10 = 76,75

Se a nota tiver somente esse item:
vProdLiqTot = 767,50
```

Se os mesmos 50,00 de IPI, 60,00 de DIFAL e 10,00 de FCP do DIFAL forem acrescentados ao valor de partida, ele passará a 1.120,00. Com essa incorporação identificada, descontar também essas três parcelas: `1.120,00 − 120,00 − 16,50 − 76,00 − 20,00 − 50,00 − 60,00 − 10,00 = 767,50`. O exemplo mantém os impostos já apurados apenas para demonstrar a composição; não define suas bases ou alíquotas.

## 2. Identificação do valor de partida em cada software

Antes de implementar, verificar:

- Se o preço disponível está antes ou depois do desconto.
- Quais tributos estão incorporados ao preço e quais são acrescentados separadamente.
- Se frete, seguro e outras despesas estão separados ou misturados ao valor disponível.
- Se existem tributos agrupados em um total e também informados separadamente.
- Se a quantidade comercial é diferente da quantidade de estoque.

O valor de partida deve representar somente o produto ou serviço, após os descontos comerciais, mantendo inicialmente os tributos embutidos nesse preço.

Não utilizar diretamente o total da nota, o valor financeiro a receber ou o total dos pagamentos. Esses valores podem conter despesas, tributos cobrados separadamente e retenções.

Se o software só disponibilizar um valor agregado, reconstruir a parcela comercial do produto usando a composição conhecida. Não presumir que todas as parcelas do documento estão dentro desse valor.

## 3. Descontos: abater uma única vez

A regra adotada é calcular depois do desconto comercial, sem descontá-lo novamente quando já estiver abatido.

Exemplo com desconto ainda não aplicado:

```text
Produto antes do desconto:       100,00
Desconto comercial:              10,00
Tributos incluídos no produto:   20,00
Quantidade comercial:                2

Valor após desconto = 100,00 − 10,00 = 90,00
vProdLiq            = 90,00 − 20,00  = 70,00
vUnComLiq           = 70,00 ÷ 2      = 35,00
```

Se o software já entregar o produto por 90,00, o resultado deve continuar sendo:

```text
Desconto ainda não abatido = 0,00
vProdLiq = 90,00 − 20,00 = 70,00
```

Não retirar novamente os 10,00 apenas porque o desconto também está disponível em outro campo.

Usar os valores finais dos tributos calculados pelo motor fiscal, considerando os efeitos do desconto conforme a operação. A rotina de valor líquido não deve recalcular impostos pela aplicação de alíquotas nominais sobre o preço.

Desconto comercial, desoneração apresentada como desconto e retenção que reduz o pagamento não são automaticamente a mesma coisa. Identificar a natureza de cada parcela antes de ajustar o valor de partida.

## 4. Tratamento dos tributos

A regra geral de composição é:

```text
Parcela a descontar de um tributo
    = Valor efetivo desse tributo incorporado ao preço do produto
```

A presença de um imposto no documento, isoladamente, não comprova que ele esteja dentro do preço usado na fórmula.

| Tributo ou situação | Tratamento |
| --- | --- |
| ICMS próprio | Descontar o valor efetivo incluído no produto, após os efeitos de redução e diferimento. Não recalcular pela alíquota nominal. |
| PIS e COFINS | Neste projeto, usar os valores efetivos informados no item, conforme a seção 5. |
| IPI | Descontar somente a parcela incorporada ao produto. Se cobrado por fora, não descontar. |
| FCP próprio | Descontar a parcela efetiva incorporada ao produto, separando a parcela das despesas. |
| DIFAL | Se estiver fora do valor comercial utilizado, não descontar. Se estiver incluído, descontar somente a parcela do produto, sem repetir valores já considerados no ICMS. Destaque ou recolhimento separado não comprova exclusão do preço. |
| FCP do DIFAL | Se estiver fora do valor comercial utilizado, não descontar. Se estiver incluído, descontar somente a parcela do produto, uma única vez. Não confundir com FCP próprio nem presumir que ambos representam parcelas diferentes. |
| ICMS-ST e FCP-ST | Quando acrescentados por fora, não descontar do produto. Se o software os incorporar ao preço de partida, identificar e tratar essa composição uma única vez. |
| ISS | Descontar o imposto efetivo incluído no preço do serviço. A retenção do mesmo ISS não autoriza uma segunda subtração. |
| CIDE e outros tributos | Descontar somente quando houver valor efetivo identificado e incorporado ao produto. |
| IBS, CBS e IS | A referência de `vProd` da NT v1.01 exclui esses tributos. Não subtraí-los novamente dessa base. Se o preço interno os incluir, normalizar primeiro a composição. |
| Créditos tributários | Não tratar como imposto cobrado no item. Crédito de ICMS não é uma parcela tributária a retirar automaticamente do preço. |
| Retenções financeiras | Não atribuir automaticamente ao produto. Reduzir o pagamento não significa necessariamente reduzir o preço comercial. |

Se um valor tributário estiver incluído em um total e também estiver disponível separadamente, eliminar a sobreposição antes da soma. Cada parcela entra uma única vez.

## 5. Decisão do projeto para PIS e COFINS

Foi adotada a seguinte regra:

```text
PIS a descontar    = Valor efetivo de PIS informado no item
COFINS a descontar = Valor efetivo de COFINS informado no item
```

Usar esses valores integralmente, inclusive quando sua composição envolver despesas.

Essa é uma decisão funcional do projeto, não uma fórmula de rateio determinada pela NT. Outros softwares que desejem reproduzir este comportamento devem adotar explicitamente essa mesma convenção. Uma implementação que separe exclusivamente a parcela do produto poderá produzir resultado diferente e precisa de definição funcional própria.

Para aplicar a decisão deste projeto:

- Não estimar PIS ou COFINS pela classificação tributária.
- Não criar imposto quando o valor efetivo for zero.
- Não acrescentar novamente uma parcela das despesas já incluída no imposto do item.
- Não substituir o imposto calculado por retenções financeiras.

## 6. IPI por fora e IPI incorporado

Exemplo com IPI por fora:

```text
Valor do produto:                    100,00
Outros tributos incluídos:            20,00
IPI acrescentado separadamente:       10,00

vProdLiq = 100,00 − 20,00 = 80,00
```

O IPI não é subtraído porque não estava nos 100,00.

Exemplo equivalente com IPI incorporado ao valor de partida:

```text
Valor do produto contendo o IPI:      110,00
Outros tributos incluídos:             20,00
IPI incorporado:                      10,00

vProdLiq = 110,00 − 20,00 − 10,00 = 80,00
```

A presença de IPI não impede a geração das tags. É necessário conhecer a parcela efetivamente incorporada.

Não presumir incorporação apenas porque o preço aumentou. Usar a composição conhecida pelo software. Quando houver incorporação parcial, descontar somente essa parte.

## 7. Tributos sobre frete, seguro e outras despesas

Despesas cobradas separadamente não devem ser acrescentadas ao valor líquido do produto.

Quando o imposto informado reunir produto e despesas:

```text
Tributo do produto
    = Tributo total informado
    − Parcela desse tributo correspondente às despesas
```

Essa subtração só é válida quando a parcela das despesas estiver realmente incluída no tributo total informado. Se o software já guardar o imposto do produto separado, usar esse valor diretamente.

Exemplo de FCP:

```text
Valor do produto:                100,00
Frete cobrado separadamente:      10,00
FCP total informado:              2,20
FCP correspondente ao frete:       0,20

FCP do produto = 2,20 − 0,20 = 2,00
```

Descontar 2,00 do produto. O frete de 10,00 e seu FCP de 0,20 estão por fora.

Se houver diferimento de FCP, usar o valor efetivo devido. Quando estiverem disponíveis os valores bruto, diferido e efetivo, não somá-los:

```text
FCP efetivo = FCP bruto − FCP diferido
```

Se o valor efetivo já estiver calculado, utilizá-lo diretamente e não retirar o diferimento outra vez.

A separação entre produto e despesas também se aplica ao ICMS. Para o DIFAL e o FCP do DIFAL, primeiro verificar se estão incluídos no valor de partida: somente nessa situação a parcela do produto poderá ser subtraída. Se estiverem totalmente por fora, não haverá parcela a descontar, mesmo que seus valores tenham sido calculados sobre o produto. PIS e COFINS seguem a decisão específica da seção 5.

Quando faltarem dados, recuperar a composição do cálculo fiscal ou definir expressamente o critério. Não inventar um rateio proporcional e apresentá-lo como exigência da NT.

## 8. DIFAL e FCP do DIFAL

### 8.1. O que significa estar por fora

Para esta fórmula, estar por fora significa que o tributo não está contido no valor comercial usado como ponto de partida. Nessa situação, não descontar DIFAL nem FCP do DIFAL: retirar uma parcela que não está no valor inicial reduziria indevidamente o líquido.

É necessário distinguir três situações:

- **Destaque separado:** o XML ou a tela apresenta o tributo em informação própria. Isso não demonstra que ele esteja fora do preço.
- **Recolhimento separado:** o imposto é pago em guia própria. Isso também não demonstra que ele esteja fora do preço.
- **Valor efetivamente fora do preço de partida:** a composição comercial e fiscal confirma que aquele valor não contém o tributo. Nesse caso, não há subtração.

Não é correto classificar genericamente DIFAL e seu FCP como sempre por fora. Nas vendas interestaduais a consumidor final não contribuinte, o Convênio ICMS 236/21 trata o DIFAL como diferença entre o ICMS do destino e o da origem, usa base única vinculada ao valor da operação e considera o adicional do FCP no cálculo. O recolhimento pode ocorrer separadamente. Fonte: [Convênio ICMS 236/21, cláusulas segunda e quinta](https://www.confaz.fazenda.gov.br/legislacao/convenios/2021/CV236_21).

Também não confundir a inclusão do imposto em sua própria base fiscal com uma prova de que o mesmo valor esteja no preço comercial armazenado. A composição e a modalidade da operação precisam ser conhecidas. A apuração de DIFAL pelo adquirente em uma entrada não deve ser tratada automaticamente como a composição de uma venda a não contribuinte.

### 8.2. Cenário informado: DIFAL e FCP fora do valor do produto

Exemplo exclusivamente aritmético, sem outros tributos ou despesas:

```text
Valor do produto após descontos:          100,00
ICMS próprio incluído nesse valor:         12,00
DIFAL fora desse valor:                     6,00
FCP do DIFAL fora desse valor:              2,00
Quantidade comercial:                          2

DIFAL a descontar do produto       = 0,00
FCP do DIFAL a descontar do produto = 0,00

vProdLiq  = 100,00 − 12,00 = 88,00
vUnComLiq = 88,00 ÷ 2     = 44,00
```

Se esse for o único item, `vProdLiqTot = 88,00`.

Nesse cenário, calcular `100,00 − 12,00 − 6,00 − 2,00 = 80,00` seria incorreto, pois os 8,00 não estavam nos 100,00. A presença dos dois tributos não impede a geração das três tags.

O exemplo pressupõe que a exclusão dos 8,00 do valor de partida foi confirmada. Ele não determina uma forma de calcular ou cobrar DIFAL, nem autoriza tratar toda venda interestadual dessa maneira.

### 8.3. Cenário em que os tributos estão incluídos

Quando os valores efetivos estiverem incluídos no preço do produto, a subtração será necessária para obter o valor sem esses tributos. Exemplo aritmético alternativo:

```text
Valor do produto após descontos: 100,00
ICMS próprio incluído:            12,00
DIFAL incluído:                    6,00
FCP do DIFAL incluído:              2,00
Quantidade comercial:                 2

vProdLiq = 100,00 − 12,00 − 6,00 − 2,00 = 80,00
vUnComLiq = 80,00 ÷ 2 = 40,00
```

Os dois exemplos têm premissas diferentes. Não escolher o resultado pela simples existência das tags tributárias.

### 8.4. Regra para os desenvolvedores

```text
DIFAL a descontar
    = Parcela efetiva de DIFAL incluída no valor do produto

FCP do DIFAL a descontar
    = Parcela efetiva de FCP do DIFAL incluída no valor do produto

Se a parcela estiver fora do valor do produto:
    Parcela a descontar = 0
```

Usar o resultado do motor fiscal e a composição do preço para identificar essas parcelas. Não criar uma opção arbitrária de incluir ou excluir imposto para ajustar o resultado desejado.

Se houver incorporação parcial, descontar somente a parte incluída. Separar as despesas apenas depois de identificar quais valores estão dentro do preço de partida. Não descontar bases de cálculo, não recalcular o tributo pela alíquota e não repetir parcelas já consideradas no ICMS ou em outra representação de FCP.

Se a composição for desconhecida, não presumir que o imposto esteja por fora nem descontá-lo automaticamente. Aplicar a política de composição não resolvida da seção 11.

### 8.5. Contrato adotado nesta implementação

Após a análise dos fontes, foi aprovada a indicação explícita em memória, por item, de duas parcelas independentes:

- Valor de DIFAL incorporado ao produto.
- Valor de FCP do DIFAL incorporado ao produto.

O padrão das duas parcelas é zero. Nesse contrato, zero determina que o tributo não será descontado do produto. O fluxo que efetivamente incorporar esses tributos ao preço deve informar as respectivas parcelas antes do cálculo das tags. Não existe detecção automática pela base tributária, pelo tipo de cálculo, pela classificação tributária ou pela simples presença do imposto no XML.

```text
vProdLiq
    = Valor comercial após descontos
    − Demais tributos dedutíveis do produto
    − DIFAL informado como incorporado ao produto
    − FCP do DIFAL informado como incorporado ao produto
```

Aplicar o arredondamento para duas casas ao resultado, conforme a seção 1.

As indicações são zeradas antes da configuração de cada item. Um item anterior com incorporação não pode contaminar o seguinte. Não são criados campos de banco nem novas tags tributárias.

Exemplo com produto de 100,00, ICMS próprio de 12,00, DIFAL de 6,00 e FCP do destino de 2,00, sem outros tributos:

| DIFAL informado como incorporado | FCP do DIFAL informado como incorporado | `vProdLiq` |
| --- | --- | --- |
| 0,00 | 0,00 | 88,00 |
| 6,00 | 0,00 | 82,00 |
| 0,00 | 2,00 | 86,00 |
| 6,00 | 2,00 | 80,00 |
| 3,00 | 1,00 | 84,00 |

Os valores informados devem ser numéricos, não negativos, com até duas casas decimais, limitados aos impostos efetivos e às parcelas comprovadas do produto. As parcelas das despesas não podem ser declaradas como incorporação ao produto. Quando ambos os valores forem zero, não se exige rateio de base de DIFAL para realizar uma dedução inexistente; permanece a conferência dos valores tributários entre documento e XML.

As três tags continuam presentes no caso por fora, desde que os demais dados do documento sejam válidos. Indicação inválida mantém a proteção da nota inteira, sem total parcial.

O padrão zero é uma decisão funcional deste projeto. Não constitui uma afirmação de que todo DIFAL esteja juridicamente por fora. Para outros softwares, a composição real precisa alimentar esse contrato; informação desconhecida não deve ser convertida silenciosamente em uma conclusão fiscal.

## 9. Simples Nacional e impostos zerados

Decisões adotadas neste projeto:

- Utilizar somente impostos efetivos identificados no item.
- Não estimar DAS.
- Não transformar crédito de ICMS em imposto a descontar.
- Não estimar tributos de etapas anteriores a partir de valores informativos.
- Não impedir o cálculo apenas pela classificação tributária.
- Gerar as tags mesmo quando um, vários ou todos os impostos forem zero.

Exemplo sem impostos:

```text
Valor após descontos:   100,00
Tributos:                  0,00
Quantidade comercial:          4

vProdLiq  = 100,00
vUnComLiq = 25,00
```

Se o desconto reduzir o produto a zero, com quantidade positiva e composição válida, o resultado pode ser:

```text
vProdLiq  = 0,00
vUnComLiq = 0
```

Zero é um resultado válido. Não confundir valor zero com informação ausente ou composição desconhecida. O serializador deve preservar as tags também nos resultados iguais a zero.

## 10. Quantidade comercial e arredondamento

Usar a quantidade comercial efetivamente enviada no XML, já convertida para a unidade comercial. Não usar a quantidade de estoque se ela estiver em outra unidade.

Calcular o líquido do item primeiro e depois dividir:

```text
vProdLiq = 100,00
Quantidade comercial = 3

vUnComLiq = 33,3333333333
```

Precisões:

| Informação | Precisão |
| --- | --- |
| `vProdLiq` | Duas casas decimais |
| `vUnComLiq` | Até dez casas decimais |
| `vProdLiqTot` | Duas casas decimais |

Preferir aritmética decimal ou valores monetários em centavos. Usar os valores finais dos tributos, na precisão em que foram apurados, sem recriá-los a partir de bases e alíquotas.

Para notas normais, a regra I11c-20 da NT verifica:

```text
|vProdLiq − (vUnComLiq × quantidade comercial)| ≤ 0,01
```

Não limitar o unitário a duas casas decimais, pois isso pode impedir o fechamento de determinados itens.

Na serialização XML, utilizar ponto como separador decimal, sem separador de milhares e sem notação científica. As vírgulas dos exemplos deste documento servem somente à leitura em português.

## 11. Quantidade zero e composição não resolvida

Com quantidade zero, não é possível obter o unitário pela divisão.

A decisão deste projeto é omitir `vUnComLiq`, `vProdLiq` e `vProdLiqTot` em toda a nota quando algum item tiver quantidade zero ou uma composição não resolvida. Isso evita emitir um total líquido parcial.

Essa é uma política da implementação atual, não uma regra universal da NT para calcular o unitário. Ela deve ser reavaliada quando houver mudança na obrigatoriedade dos campos ou nova definição funcional.

Não fabricar quantidade, transformar automaticamente um líquido negativo em zero ou substituir informação desconhecida por imposto zero. Identificar o item e a causa da inconsistência para correção.

## 12. Totalização

Somar os líquidos dos itens já arredondados para duas casas:

```text
Item 1: vProdLiq = 70,00
Item 2: vProdLiq = 80,00
Item 3: vProdLiq = 100,00

vProdLiqTot = 70,00 + 80,00 + 100,00 = 250,00
```

Não calcular o total líquido subtraindo impostos do total da nota. Essa alternativa pode misturar despesas e composições diferentes.

A regra W01a-10 exige `vProdLiqTot` quando algum item informar `vProdLiq`. A regra W01a-20 exige que o total corresponda à soma dos valores líquidos dos itens.

Somar os valores efetivamente serializados, sem filtros adicionais que eliminem parcelas dessa soma. Não aproveitar a tolerância da multiplicação unitária para justificar diferença no total.

## 13. Sequência de implementação

1. Finalizar o cálculo comercial e fiscal dos itens.
2. Identificar o valor comercial após descontos.
3. Identificar os impostos efetivos e as parcelas incorporadas ao produto.
4. Separar despesas e eliminar sobreposições entre os tributos.
5. Aplicar as decisões funcionais, incluindo a convenção de PIS e COFINS.
6. Calcular `vProdLiq` com duas casas decimais.
7. Dividir pela quantidade comercial para obter `vUnComLiq`.
8. Validar quantidade, limites do leiaute, valores negativos, precisão e fechamento.
9. Conferir todos os itens antes de decidir pela geração das tags.
10. Somar os valores finais de `vProdLiq` para obter `vProdLiqTot`.
11. Serializar os valores conferidos e validar o XML contra os schemas compatíveis.

`vUnComLiq` e `vProdLiq` devem ser geradas juntas no item, conforme a sequência do leiaute. Não gerar apenas uma delas.

Quando existirem diferentes emissores, bibliotecas ou motores de XML, todos devem consumir o mesmo resultado calculado. Não manter fórmulas fiscais independentes em cada emissor.

Não é necessário persistir esses três valores para calculá-los. Eles podem ser obtidos em memória durante a geração, desde que os dados comerciais e fiscais utilizados sejam os mesmos do documento.

## 14. Casos mínimos de conferência

- Desconto ainda não aplicado e desconto já abatido: mesmo resultado final.
- Impostos totalmente zerados: tags presentes com o valor comercial líquido.
- Desconto integral com quantidade positiva: tags presentes com zero.
- IPI por fora: sem subtração do produto.
- IPI incorporado, integral ou parcialmente: subtração somente da parcela incorporada.
- ICMS e FCP com parcelas sobre despesas: separação sem dupla subtração.
- FCP diferido: utilização do efetivo, uma única vez.
- DIFAL e seu FCP comprovadamente fora do preço: nenhuma subtração e tags geradas normalmente.
- DIFAL e seu FCP incluídos no preço: subtração da parcela do produto, separação das despesas e eliminação de duplicidades.
- DIFAL e seu FCP destacados ou recolhidos separadamente: não inferir exclusão do preço somente por esse motivo.
- PIS e COFINS: aplicação explícita da convenção de valores integrais do item.
- ISS retido: imposto descontado uma única vez.
- Simples Nacional com crédito informado: crédito não tratado como imposto cobrado.
- Conversão de unidade comercial: uso da quantidade enviada no XML.
- Quantidade que produz dízima no unitário: precisão suficiente para fechamento.
- Quantidade zero ou composição desconhecida: aplicação da política para toda a nota.
- Vários itens com arredondamento: total igual à soma dos líquidos serializados.
- Emissores distintos: mesmos três valores para os mesmos dados de entrada.

## 15. Referências e limites

- NT 2026.008 v1.01, páginas 4 a 8: conceitos, leiaute e regras de validação das tags.
- [Portal oficial de documentos da NF-e — SVRS](https://dfe-portal.svrs.rs.gov.br/NFe/Documentos): publicação da NT 2026.008 v1.01.
- Arquivo de referência utilizado neste projeto: `C:\temp\NFe_NT_2026.008_v1.01_RTC_ValorLiquido.pdf`.
- [Convênio ICMS 236/21](https://www.confaz.fazenda.gov.br/legislacao/convenios/2021/CV236_21): contexto fiscal para distinguir a apuração e o recolhimento do DIFAL/FCP da composição do valor usado na fórmula; não é uma fórmula específica das três tags líquidas.

Este guia descreve a versão v1.01 e as decisões funcionais adotadas no projeto. Não substitui a definição fiscal da operação nem estende automaticamente essas decisões a outros sistemas. Ao adaptar o cálculo, documentar a composição real dos preços e qualquer regra diferente adotada pelo software.
