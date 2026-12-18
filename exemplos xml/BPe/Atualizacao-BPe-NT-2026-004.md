# BP-e — atualização de leiaute e evento de Fornecimento Não Realizado

Os modelos usam o leiaute XML `1.00` do BP-e, modelo 63, com dados fictícios e `tpAmb=2`. As versões 1.02 e 1.01 indicam as revisões das notas técnicas. Os atributos `versao` e `versaoEvento` dos exemplos continuam com `1.00`.

Os documentos e o pedido de evento seguem o padrão de entrada do UniNFe e foram salvos sem assinatura. Para um teste integrado, gere novos XMLs com dados da empresa de homologação, datas vigentes, certificado habilitado e endereços oficiais de serviço e QR Code. O protocolo do exemplo de evento é ilustrativo. Substitua-o pelo protocolo de autorização retornado para o bilhete efetivamente autorizado no mesmo ambiente.

## Modelos desta atualização

| Arquivo | O que observar |
| --- | --- |
| [35261212345678000195630010000000211123456787-bpe.xml](35261212345678000195630010000000211123456787-bpe.xml) | BP-e rodoviário com e-mails do emitente, do comprador, da agência, do passageiro e do responsável técnico. |
| [35261212345678000195630010000000221123456784-bpe-ta.xml](35261212345678000195630010000000221123456784-bpe-ta.xml) | BP-e aéreo com os mesmos cinco pontos de e-mail. É o bilhete de referência do modelo de evento, com IBS de `0.10` e CBS de `0.90`. |
| [35261212345678000195630010000000231123456781-bpe-tm.xml](35261212345678000195630010000000231123456781-bpe-tm.xml) | BP-e metropolitano com e-mails do emitente e do responsável técnico. O grupo `ide` segue o leiaute atual, com `indFornecimento` e `gMultaJuros` ausentes. |
| [eventoBPe-112140-ped-eve.xml](eventoBPe-112140-ped-eve.xml) | Pedido de registro do evento 112140 para o BP-e TA. A chave, o CNPJ, o ambiente e os valores de IBS e CBS correspondem aos do bilhete aéreo de exemplo. |

## BP-e metropolitano e XMLs históricos

O XSD atual removeu o elemento opcional `BPeTM/infBPe/ide/indFornecimento`. A remoção alcança também o bilhete contido em `bpeTMProc/BPeTM/infBPe/ide`. O leiaute atual também exclui `gMultaJuros` desse grupo do BP-e TM. Para BP-e e BP-e TA, `ide/gMultaJuros/chBPeRef` continua disponível para o cenário fiscal próprio de multas e juros documentado na NT. [NT 2026.004 v1.02, seções 2 e 6 (PDF)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=BPe_Nota_Tecnica_2026_004_v1.02.pdf&sistema=BPE&tipoArquivo=3)

- Retire a geração de `indFornecimento` do ERP, do mapeador e dos roteiros de teste do BP-e TM. Se o gerador escrever XML diretamente, remova o elemento inteiro, inclusive quando o valor estiver vazio ou igual a zero.
- Na Unimake.DFe, `Unimake.Business.DFe.Xml.BPeTM.Ide.IndFornecimento` continua disponível para ler arquivos legados. `GerarXML()` omite a tag. Conserve o arquivo fiscal assinado original no armazenamento histórico, pois desserializar e gerar novamente aplica o leiaute atual.
- O evento 112140 tem finalidade própria e o autorizador o rejeita para BP-e TM. Preserve eventual informação histórica do indicador no cadastro ou no acervo, conforme o fluxo da aplicação.

## E-mails no leiaute atual

O tipo `TEmail` de `bpeTiposBasico_v1.00.xsd` continua sendo textual, com 1 a 60 caracteres. A expressão mudou de `[^@]+@[^\.]+\..+` para `[^\s@]+@[^\s@]+\.[^\s@]{2,}`. A expressão atual rejeita espaços em branco, rejeita um segundo `@` e exige ao menos dois caracteres no trecho após o ponto exigido pela expressão. [Pacote oficial de schemas da NT 2026.004 v1.02 (ZIP)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=PL_BPe_100b_NT2026.004%20RTC%201.02.zip&sistema=BPE&tipoArquivo=2)

| Caminho a partir de `infBPe` | BP-e | BP-e TA | BP-e TM |
| --- | :---: | :---: | :---: |
| `emit/enderEmit/email` | Sim | Sim | Sim |
| `comp/enderComp/email` | Sim | Sim | |
| `agencia/enderAgencia/email` | Sim | Sim | |
| `infPassagem/infPassageiro/email` | Sim | Sim | |
| `infRespTec/email` | Sim | Sim | Sim |

- Envie um endereço por elemento. Para validar o cadastro, use `passageiro@example.com.br` como caso válido e teste `nome sobrenome@example.com`, `nome@@example.com` e `nome@example.c` como casos rejeitados.
- Se o e-mail for opcional e estiver ausente, omita a tag. Dentro de `infRespTec`, o e-mail é obrigatório. Se o UniNFe completar esse grupo a partir da configuração da empresa, revise também o e-mail cadastrado para o responsável técnico.
- O grupo `enderComp` pode ser omitido no BP-e TA. Preencha o e-mail do comprador dentro do endereço somente quando gerar esse grupo. Quando houver endereço, vale a validação de município e UF da seção 5 da NT. [NT 2026.004 v1.02, seção 5 (PDF)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=BPe_Nota_Tecnica_2026_004_v1.02.pdf&sistema=BPE&tipoArquivo=3)

## Evento 112140 — Fornecimento Não Realizado

Use o evento quando houve pagamento antecipado e o serviço correspondente deixou de ser fornecido. O autor é o emitente do bilhete e a assinatura deve usar certificado com o CNPJ-base desse emitente. O BP-e usa o autorizador do documento. Para BP-e TA, o evento é autorizado na SVRS. O exemplo aéreo informa `cOrgao=43` e mantém na chave do bilhete a UF do emitente. [NT 2026.004 v1.02, seções 6 e 7 (PDF)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=BPe_Nota_Tecnica_2026_004_v1.02.pdf&sistema=BPE&tipoArquivo=3)

### Como montar a mensagem

1. Use a raiz `eventoBPe` e o namespace `http://www.portalfiscal.inf.br/bpe`. Preencha `infEvento` com o órgão receptor, o ambiente, o CNPJ do emitente, a chave do bilhete de 44 posições e a data e hora do evento com fuso.
2. Envie `tpEvento=112140` e `nSeqEvento=1`. O `Id` do exemplo usa `ID` + `112140` + chave do BP-e + `01`. A classe `InfEventoBPe` calcula esse identificador com base no tipo, na chave e no sequencial. Use o identificador de `infEvento` como referência da assinatura.
3. Em `detEvento versaoEvento="1.00"`, coloque `evFornNaoRealizBPe`. O nome do arquivo XSD publicado é `evFornecNaoRealizBPe_v1.00.xsd`. O nome da tag é mais curto e o PDF menciona um nome provisório para o arquivo. Valide o envelope com `eventoBPe_v1.00.xsd` e o detalhe com o schema específico.

| Campo do detalhe | Preenchimento |
| --- | --- |
| `descEvento` | Obrigatório. O schema aceita `Fornecimento Não Realizado` e `Fornecimento Nao Realizado`. A classe usa a segunda grafia por padrão. |
| `nProt` | Obrigatório. Protocolo de autorização do bilhete referenciado, com 15 dígitos. Trate como texto para preservar zeros à esquerda. O retorno do evento, quando registrado, terá protocolo próprio. |
| `vIBS` | Obrigatório. Valor do IBS correspondente ao serviço que deixou de ser fornecido. |
| `vCBS` | Obrigatório. Valor da CBS correspondente ao serviço que deixou de ser fornecido. |

Os valores usam o tipo `TDec1302RTC`, com até 13 dígitos inteiros e duas casas decimais quando a fração é escrita. Use ponto decimal, sem separador de milhar. A DLL gera duas casas, inclusive `0.00` quando o valor fiscal calculado for zero. Apure os valores a partir do serviço que ficou sem fornecimento. Os dois números do exemplo correspondem ao caso ilustrativo de fornecimento integralmente não realizado. [Schema oficial do evento no pacote da NT 2026.004 v1.02 (ZIP)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=PL_BPe_100b_NT2026.004%20RTC%201.02.zip&sistema=BPE&tipoArquivo=2)

### Integração com Unimake.DFe e UniNFe

- Para montar o objeto, use `EventoBPe.InfEvento`, o enum `TipoEventoBPe.FornecimentoNaoRealizado` e a propriedade `DetEventoBPe.EvFornNaoRealizBPe`. Preencha `NProt`, `VIBS` e `VCBS`. `VIBSField` e `VCBSField` são auxiliares da serialização.
- Na integração por arquivo do UniNFe, entregue o XML `eventoBPe-112140-ped-eve.xml` à pasta de envio da empresa de homologação depois de substituir os dados fictícios. A tarefa `TaskBPeEventos` lê o arquivo e usa `Unimake.Business.DFe.Servicos.BPe.RecepcaoEvento`. Confirme que a versão instalada da DLL reconhece o enum e mapeia o XSD específico do evento.
- Preencha ambiente e órgão antes de gerar ou assinar o XML. A DLL lê `tpAmb` e `cOrgao` do envelope para carregar a configuração de recepção. Confira a seleção do autorizador na configuração instalada ao testar BP-e TA. [Relação de serviços da SVRS](https://dfe-portal.svrs.rs.gov.br/BPe/Servicos)
- Informe ao emissor o `cStat` e o `xMotivo` retornados. A NT prevê `cStat=135` para o registro desse evento. Guarde o XML assinado e o retorno vinculado à chave, ao tipo e ao sequencial. Se o resultado do envio ficar incerto, consulte a situação do bilhete antes de repetir a solicitação. Preserve `nSeqEvento=1`.

### Regras fiscais para testar no autorizador

| Código | Situação | Tratamento |
| --- | --- | --- |
| 636 | Sequencial acima do permitido | Use `nSeqEvento=1`. |
| 203 | Emitente sem habilitação | Confirme o credenciamento da empresa no autorizador. |
| 218 ou 224 | Bilhete cancelado ou substituído | Confira a situação do bilhete antes de criar o pedido. |
| 222 | Protocolo informado difere do protocolo de autorização | Recupere o protocolo original da chave no mesmo ambiente. |
| 1083 | Evento direcionado a um BP-e TM | Limite esse evento a BP-e ou BP-e TA. |
| 1084 | Bilhete já tem evento de Não Embarque | Identifique o evento já registrado antes de escolher o fluxo fiscal. |
| 1085, 1086 ou 1087 | Tentativa posterior de substituição, cancelamento ou Não Embarque | Consulte os eventos vinculados ao bilhete. O registro anterior do 112140 impede essas operações. |

A tabela resume as regras das seções 6 e 7. Use também o texto do retorno para identificar o contexto. Por exemplo, a mesma revisão da NT usa `1083` em uma regra de multas e juros. [NT 2026.004 v1.02, seções 2, 6 e 7 (PDF)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=BPe_Nota_Tecnica_2026_004_v1.02.pdf&sistema=BPE&tipoArquivo=3)

## Valor líquido e modelos anteriores

Os três bilhetes incluem `vBPLiq` para mostrar sua posição no leiaute. O campo representa o valor da prestação sem tributos. No BP-e e no BP-e TA, ele acompanha `infValorBPe/vBP`. No BP-e TM, pode aparecer no detalhe de cada viagem e no total. Quando informado, o total de `vBPLiq` deve corresponder à soma do detalhamento, conforme a regra 1054. Em `vTotDFe`, confira a fórmula e as exceções da seção 4 para o ano de emissão. Em particular, o exemplo aéreo de 2026 informa IBS e CBS no grupo de tributos e usa a regra de 2026 no total do documento. [NT 2026.004 v1.02, seções 2 e 4 (PDF)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=BPe_Nota_Tecnica_2026_004_v1.02.pdf&sistema=BPE&tipoArquivo=3)

Os arquivos [412140_tributacao_simples_nacional-ped-eve.xml](412140_tributacao_simples_nacional-ped-eve.xml) e [eventoBPe-412141-ped-eve.xml](eventoBPe-412141-ped-eve.xml) exemplificam a tributação do Simples Nacional e seu cancelamento. São eventos da administração tributária. Para integrar o 112140, use o modelo próprio e a nota de Valor Líquido. [NT 2026.005 v1.01, Simples Nacional (PDF)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=BPe_Nota_Tecnica_2026_005_SN_v1.01.pdf&sistema=BPE&tipoArquivo=3)

## Cronograma e downloads oficiais

Em 4 de dezembro de 2026, a SVRS comunicou que sua homologação já estava atualizada para a NT 2026.004 v1.02 e a NT 2026.005 v1.01. A implantação em produção estava prevista para **14 de dezembro de 2026**, ressalvadas datas específicas das notas. Acompanhe o calendário do autorizador usado pela empresa. [Aviso da SVRS](https://dfe-portal.svrs.rs.gov.br/Bpe/Avisos/3008) · [Ato Técnico Conjunto nº 13/2026 (PDF)](https://www.cte.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=oWvdEv5Xjjk%3D)

- BP-e, Valor Líquido e evento 112140. [NT 2026.004 v1.02 (PDF)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=BPe_Nota_Tecnica_2026_004_v1.02.pdf&sistema=BPE&tipoArquivo=3) · [Pacote de schemas (ZIP)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=PL_BPe_100b_NT2026.004%20RTC%201.02.zip&sistema=BPE&tipoArquivo=2)
- BP-e Transporte Aéreo, especificação dos serviços e contexto original do evento. Use a NT 2026.004 v1.02 para o escopo vigente do 112140. [NT 2025.002 v2.00 (PDF)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=BPe_Nota_Tecnica_2025_002_BPeTA_v2.00.pdf&sistema=BPE&tipoArquivo=3)
- Simples Nacional, grupos tributários e eventos 412140 e 412141. [NT 2026.005 v1.01 (PDF)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=BPe_Nota_Tecnica_2026_005_SN_v1.01.pdf&sistema=BPE&tipoArquivo=3) · [Pacote de schemas (ZIP)](https://dfe-portal.svrs.rs.gov.br/BPE/DownloadArquivoEstatico/?nomeArquivo=PL_BPe_100b_NT2026.005%20RTC%20SN_1.01.zip&sistema=BPE&tipoArquivo=2)

A conferência dos exemplos foi feita localmente contra os XSDs da Unimake.DFe. Para validar as raízes que exigem assinatura, foram assinadas cópias temporárias com certificado de teste. A aceitação fiscal depende de um bilhete autorizado e das regras do ambiente receptor.
