# Atualização do CT-e 4.00 — NT 2026.004 e NT 2026.005

Este guia acompanha os XMLs de exemplo do CT-e 4.00 e mostra como preencher a data de referência do pagamento no modal dutoviário, o regime de apuração do IBS e da CBS no emitente e os eventos de crédito presumido. Também explica a mudança na validação dos endereços de e-mail.

## Modelos XML

| Arquivo | Cenário |
| --- | --- |
| [CTe_ModalDutoviario_DataReferenciaPagamento_RegimeIBSCBS-cte.xml](CTe_ModalDutoviario_DataReferenciaPagamento_RegimeIBSCBS-cte.xml) | CT-e normal, modelo 57, em homologação. Demonstra o modal 05 com `dRefPgto`, emitente com `CRT=1` e `tpRegimeIBSCBS=1`, além de e-mails válidos no remetente, no destinatário e no responsável técnico. |
| [eventoCTe_211110-ped-eve.xml](eventoCTe_211110-ped-eve.xml) | Apropriação de crédito presumido pelo tomador. Mostra base, código de crédito, grupos de IBS e CBS e a declaração de pagamento exigida no cenário escolhido. |
| [eventoCTe_211111-ped-eve.xml](eventoCTe_211111-ped-eve.xml) | Estorno parcial de IBS. Referencia a chave e a sequência do exemplo 211110 e mantém o valor de CBS explícito como `0.00`. |

Os modelos usam `tpAmb=2` e dados sintéticos. Os dois eventos formam um par didático com uma chave fictícia de CT-e elegível para crédito presumido. O exemplo de emissão dutoviária usa outra chave e outro cenário tributário. Para um teste de autorização, gere a chave e o dígito verificador com os dados da operação de homologação, use o cadastro e o certificado correspondentes e substitua os protocolos pelos retornos efetivos do autorizador.

## Notas técnicas e downloads oficiais

- **NT 2026.004 v1.02 — Valor Líquido.** Consulte as seções 7, 10 e 11 para a data do dutoviário e os eventos de apropriação e estorno. As seções 3 a 5 tratam dos valores da prestação, do total do documento e do valor a receber. [Baixar PDF no Portal Nacional do CT-e](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=FFpcPHMUmas%3D)
- **NT 2026.005 v1.01 — Simples Nacional.** Consulte as seções 2 a 5 para o domínio de `tpRegimeIBSCBS`, a relação com o `CRT` e os grupos de tributação. [Baixar PDF no Portal Nacional do CT-e](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=U8zlPsEGk4o%3D)
- **Pacotes XSD.** Na seção **Schemas**, localize **Schemas NT 2026.004 RTC v1.02** e **Schemas NT 2026.005 SN 1.01**. O portal identifica as correções que reincluíram `tpRegimeIBSCBS` no emitente e tornaram `xDecPag` opcional no XSD da apropriação. [Baixar os pacotes no Portal CT-e da SVRS](https://dfe-portal.svrs.rs.gov.br/CTe/Documentos)
- **Tabela de códigos de crédito presumido.** Consulte a vigência, os modelos de DF-e admitidos, a apropriação por evento e os indicadores de IBS, CBS e declaração de pagamento. [Consultar a tabela oficial da SVRS](https://dfe-portal.svrs.rs.gov.br/CFF/TabelaCreditoPresumido)

A SVRS comunicou a atualização da homologação em **04/12/2026**. A implantação em produção prevista no comunicado e nas versões citadas é **14/12/2026**. A vigência de cada código de crédito deve ser conferida na tabela específica. [Avisos oficiais do CT-e](https://dfe-portal.svrs.rs.gov.br/Cte/Avisos)

## Data de referência do pagamento no modal dutoviário

O campo `dRefPgto` foi incluído em `CTe/infCte/infCTeNorm/infModal/duto` pelo XSD `cteModalDutoviario_v4.00.xsd`. O grupo `duto` corresponde a `ide/modal=05`. O campo tem ocorrência `0–1` e deve aparecer depois de `dFim` e antes de `classDuto`, quando este último estiver presente.

~~~xml
<duto>
    <dIni>2026-12-14</dIni>
    <dFim>2026-12-15</dFim>
    <dRefPgto>2026-12-20</dRefPgto>
    <classDuto>1</classDuto>
</duto>
~~~

- Obtenha a data de referência nos dados de pagamento da prestação. `dIni` e `dFim` continuam descrevendo o período do serviço e são preenchidas separadamente.
- Envie apenas a data no formato `AAAA-MM-DD`, com ano, mês e dia completos. Quando a referência estiver ausente, omita o elemento inteiro.
- Na DLL, atribua a data a `Duto.DRefPgto`. A propriedade é `DateTimeOffset` no .NET e `DateTime` em INTEROP. `DRefPgtoField` é o membro de serialização responsável pelo formato XML.
- Valide o XML completo com `cte_v4.00.xsd` e o elemento `duto` com `cteModalDutoviario_v4.00.xsd`. O schema principal usa um ponto de extensão para o leiaute do modal, por isso a segunda validação confirma a existência, a ordem e o formato da nova tag. [NT 2026.004 v1.02, seção 7](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=FFpcPHMUmas%3D#page=11)

### Valores da prestação no modelo

O CT-e dutoviário também mostra `vTPrestLiq` dentro de `vPrest`, entre `vTPrest` e `vRec`. Esse campo registra o valor da prestação sem tributos. No CT-e Simplificado, a NT define `det/vPrestLiq` por viagem e `total/vTPrestLiq` para o somatório. `vTPrest`, `vRec` e `imp/vTotDFe` têm funções próprias e devem ser calculados a partir da operação. O exemplo tem data de emissão em dezembro de 2026 e ilustra a exceção da NT para o total do DF-e em 2026. Para gerações de 2027 em diante, confira a composição vigente de IBS e CBS no `vTotDFe` e a regra de limite do `vRec`. [NT 2026.004 v1.02, seções 3 a 5](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=FFpcPHMUmas%3D#page=6)

## Regime de apuração do IBS e da CBS no emitente

`tpRegimeIBSCBS` voltou ao XSD `cteTiposBasico_v4.00.xsd` nos grupos `CTe/infCte/emit`, `CTeOS/infCte/emit` e `CTeSimp/infCte/emit`. Ocorre uma vez quando aplicável, após `CRT` e após `ISUFEmit` quando este for informado.

| Código | `CRT` emitido | Quando usar |
| --- | --- | --- |
| `1` | `1` ou `2` | Emitente do Simples Nacional que optou pelo regime regular de IBS/CBS. |
| `2` | `3` | Emitente do regime normal com opção pendente pelo Simples Nacional no `CRT=1`, sem regime regular de IBS/CBS para a opção pretendida. |
| `3` | `3` | Emitente do regime normal com opção pendente pelo `CRT=2`, por excesso de sublimite, sem regime regular de IBS/CBS para a opção pretendida. |
| `4` | `3` | Emitente do regime normal com opção pendente pelo Simples Nacional no `CRT=1` ou `CRT=2`, com opção pelo regime regular de IBS/CBS. |

A NT descreve os casos de opção pendente como pedidos indeferidos que seguem em discussão administrativa ou judicial. Nos demais cenários, inclusive para MEI com `CRT=4`, omita a tag. O domínio do XML aceita os códigos `1` a `4`. A compatibilidade entre o valor, o CRT e a situação do contribuinte é regra de negócio, verificada pelo autorizador. [NT 2026.005 v1.01, seções 2.1, 3 e 4](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=U8zlPsEGk4o%3D#page=4)

### Reflexo nos grupos de tributação

| Cenário | `gIBSCBS` | `gTribSN` |
| --- | --- | --- |
| `CRT=1` ou `2` com regime `1`, ou `CRT=3` com regime `4` | Informe `gIBSUF`, `gIBSMun` e `gCBS` quando o CST exigir o grupo. | Omita. |
| `CRT=1` sem a tag | Omita. | Informe `gIBSSN` e `gCBSSN`. |
| `CRT=2` sem a tag | Siga a regra de IBS da operação e a alíquota de CBS aplicável ao cenário descrito na NT. | Informe `gCBSSN`. |
| `CRT=3` com regime `2` | Informe o grupo conforme o CST. | Informe `gIBSSN` e `gCBSSN`. |
| `CRT=3` com regime `3` | Informe o grupo conforme o CST. | Informe `gCBSSN`. |

Aplique o `cClassTrib` e as alíquotas da operação. No exemplo dutoviário, `CRT=1` com `tpRegimeIBSCBS=1` usa os grupos do regime regular e omite `gTribSN`. Na DLL, use `Emit.TpRegimeIBSCBS`, do tipo `TipoRegimeIBSCBS`. Para omitir a tag, deixe a propriedade sem valor no .NET e conserve o padrão de ausência `-1` em INTEROP. Esse valor pertence à API e fica fora do XML. Ao reaproveitar um objeto de emissão, limpe o campo se ele tiver sido preenchido para uma operação anterior com outro regime. [NT 2026.005 v1.01, seções 2.2 e 5](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=U8zlPsEGk4o%3D#page=4)

## E-mails aceitos pelo XSD

O tipo `TEmail` de `cteTiposBasico_v4.00.xsd` passou a usar o padrão abaixo e mantém o limite de 1 a 60 caracteres. A mudança vale para os campos que referenciam esse tipo, conforme o leiaute de cada documento. Entre eles estão os e-mails do tomador, remetente, expedidor, recebedor, destinatário e responsável técnico. O mesmo schema básico também fornece o tipo para campos da GTV-e.

~~~text
[^\s@]+@[^\s@]+\.[^\s@]{2,}
~~~

| Valor de exemplo | Resultado |
| --- | --- |
| `suporte+cte@fiscal.example.com` | Aceito pelo padrão. |
| `suporte fiscal@example.com` | Rejeitado por conter espaço. |
| `suporte@@example.com` | Rejeitado por conter um segundo arroba. |
| `suporte@example.c` | Rejeitado porque o trecho após o ponto tem um único caractere. |
| `email1` | Rejeitado por faltar o domínio no formato esperado. |

Ao importar e-mails do cadastro, retire espaços acidentais nas extremidades e valide o valor resultante antes de gerar o XML. Se o endereço estiver ausente e o elemento for opcional no grupo, omita `email`. Se o grupo exigir o campo, corrija o cadastro. A DLL continua tratando o endereço como texto e o XSD valida o formato.

## Eventos de crédito presumido

Os eventos 211110 e 211111 são vinculados a um CT-e autorizado de **modelo 57** e têm como autor o tomador do serviço nas hipóteses descritas na NT para TAC ou MEI. A NT prevê autorização dos dois eventos pela SVRS. Use o mesmo ambiente do CT-e original e o CPF ou CNPJ do tomador, conforme quem figure como autor. [NT 2026.004 v1.02, seções 10 e 11](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=FFpcPHMUmas%3D#page=16)

### 211110 — Apropriação

Preencha `evApropriaCredPres` em `detEvento` conforme `evApropriaCredPres_v4.00.xsd`. O evento do exemplo usa o código `02`, uma base sintética de `1500.00` e valores demonstrativos de crédito de IBS e CBS. A tabela oficial informa início de vigência de IBS e CBS em **01/01/2027** para esse código, por isso os dois modelos de evento usam datas de janeiro de 2027. Calcule cada valor a partir da base e do percentual da operação, dividindo o percentual por 100. Na operação real, consulte a vigência, os indicadores e a alíquota aplicável para cada tributo. [Tabela oficial de crédito presumido](https://dfe-portal.svrs.rs.gov.br/CFF/TabelaCreditoPresumido)

| Campo | Como preencher |
| --- | --- |
| `descEvento` | Use um literal aceito pelo XSD. O modelo usa `Apropriacao Credito Presumido`. |
| `vBCCredPres` | Base de cálculo do crédito presumido da operação, com duas casas decimais. |
| `cCredPres` | Código de dois caracteres da tabela, preservando o zero à esquerda. Confira se o código admite CT-e e apropriação por evento. |
| `gIBSCredPres` e `gCBSCredPres` | Preencha os grupos conforme os indicadores da tabela. Cada grupo informado exige `pCredPres` e `vCredPres`. |
| `xDecPag` | O XSD permite a ausência. Quando a tabela exigir a declaração, informe o literal exato previsto no schema e confirme o pagamento efetivo antes de declarar. Quando o indicador vedar, omita a tag inteira. |

O modelo inclui `xDecPag` porque o código `02` exige a declaração. A NT relaciona a ausência indevida à rejeição `1070` e a presença indevida à `1071`. Na DLL, use `DetEventoApropriacaoCreditoPresumido.XDecPag` com o literal representado pelo enum `DeclaracaoPagamentoCreditoPresumidoCTe`. Quando a declaração estiver fora do cenário, mantenha o valor padrão de ausência. [NT 2026.004 v1.02, seção 10](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=FFpcPHMUmas%3D#page=16)

### 211111 — Estorno da apropriação

Preencha `evEstornoApropCredPres` em `detEvento` conforme `evEstornoApropCredPres_v4.00.xsd`. Use um novo evento para cada estorno e mantenha o histórico de valores estornados por apropriação. Segundo a NT, os estornos são cumulativos e cada evento tem sua própria sequência. O modelo estorna `5.00` de um crédito de IBS de `18.00` e mantém o crédito de CBS fora desse movimento com `vCredPresCBS=0.00`. [NT 2026.004 v1.02, seção 11](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=FFpcPHMUmas%3D#page=18)

| Ordem | Campo | Como preencher |
| --- | --- | --- |
| 1 | `descEvento` | `Estorno da Apropriação do Crédito Presumido` ou `Estorno da Apropriacao do Credito Presumido`. |
| 2 | `nProt` | Protocolo de autorização do CT-e, com 15 dígitos. |
| 3 | `nProtApropCredPres` | Protocolo de autorização do evento 211110 a estornar, com 15 dígitos. Extraia do retorno efetivo da apropriação. |
| 4 | `idEvento` | Chave do CT-e de 44 caracteres, seguida de `211110` e dos três dígitos da sequência da apropriação. O campo totaliza 53 caracteres. |
| 5 | `vCredPresIBS` | Valor de IBS estornado neste pedido, com duas casas decimais. Use `0.00` quando o estorno se aplicar somente à CBS. |
| 6 | `vCredPresCBS` | Valor de CBS estornado neste pedido, com duas casas decimais. Use `0.00` quando o estorno se aplicar somente ao IBS. |

Os seis elementos são obrigatórios no XSD. Preserve os protocolos, a chave e o identificador como texto. Nos valores, use ponto decimal e duas casas.

O atributo `infEvento/@Id` do **estorno** é formado por `ID`, `211111`, a chave do CT-e e a sequência do próprio estorno em três dígitos. O `idEvento` dentro de `evEstornoApropCredPres` referencia a **apropriação**, com tipo `211110` e a sequência do evento original. Para a sequência 1, escreva `1` em `nSeqEvento` e `001` na composição do identificador.

Na DLL, selecione `TipoEventoCTe.EstornoApropriacaoCreditoPresumido` e preencha `DetEventoEstornoApropriacaoCreditoPresumido`. `VCredPresIBS` e `VCredPresCBS` são os valores usados para produzir os campos decimais do XML. Use o enum `DescricaoEstornoCreditoPresumidoCTe` para escolher o literal com ou sem acentuação.

### Conferências para o processamento dos eventos

1. Registre a apropriação e aguarde o retorno do autorizador. A NT prevê `cStat=135` para apropriação e estorno homologados. Grave a chave, o tipo, a sequência e o protocolo retornado para correlacionar os pedidos seguintes.
2. Antes de gerar o estorno, confira que o protocolo do CT-e pertence à chave informada e que o protocolo da apropriação corresponde ao evento 211110 da mesma chave.
3. Se houver rejeição `1086`, confira a chave dentro de `idEvento`. Na `1087`, confira o tipo `211110` nessa mesma referência. Na `1088`, confira se a apropriação foi registrada e se a sequência e o ambiente estão corretos. Para `222` ou `1002`, confira os protocolos do documento e da apropriação, respectivamente.
4. Concilie valores e sequências com os retornos armazenados. Após falha de comunicação ou retorno pendente, confirme a situação do pedido anterior antes de gerar uma nova sequência que possa somar outro estorno.
5. Valide o evento completo com `eventoCTe_v4.00.xsd` e valide o elemento dentro de `detEvento` com o XSD específico. Os schemas comprovam a estrutura. O autorizador aplica as regras fiscais, confere a assinatura e localiza o documento e a apropriação na sua base. [NT 2026.004 v1.02, seções 10 e 11](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=FFpcPHMUmas%3D#page=16)

## Integração por arquivos com o UniNFe

Use o sufixo `-cte.xml` para o documento de emissão e `-ped-eve.xml` para os eventos. Os nomes `eventoCTe_211110-ped-eve.xml` e `eventoCTe_211111-ped-eve.xml` identificam os modelos. No ERP, use um prefixo que identifique cada pedido, por exemplo a chave, o tipo e a sequência. [Autorização síncrona do CT-e](../../docs/servicos/cte/autorizacao-sincrona.md) · [Eventos do CT-e](../../docs/servicos/cte/eventos.md)

Os exemplos seguem a convenção de entrada do UniNFe e são XMLs sem assinatura. Na pasta de envio configurada para a empresa, o UniNFe assina o pedido com o certificado cadastrado antes da transmissão. Para os eventos, acompanhe o retorno `-eve.xml` e trate `-eve.err` como erro de processamento quando gerado. Use o retorno do evento para decidir se a apropriação foi registrada e se já há dados para montar o estorno. [Fluxo de envio e retorno de eventos](../../docs/servicos/cte/eventos.md)
