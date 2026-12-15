# Exemplos de Apuração Assistida da CBS (AACBS)

Os XMLs ilustram seis ciclos completos e duas aberturas adicionais de DARF parcial. Os pedidos ficam na raiz e cada resposta correspondente fica em `Retornos`. Use os valores sintéticos somente em testes offline.

Antes de integrar, habilite a aba **AACBS** no cadastro de qualquer tipo de empresa do UniNFe. Configure o CNPJ da matriz autorizada, o `ClientID`, o `ClientSecret` e o **Ambiente** associado ao par de credenciais. Use as pastas de envio e retorno já configuradas para a empresa. O UniNFe realiza e reutiliza a autenticação internamente. O ERP troca os XMLs de negócio na versão `1.00`.

| Opção na aba AACBS | Campo salvo no cadastro |
|---|---|
| **Produção** | `<AACBSAmbiente>1</AACBSAmbiente>` |
| **Produção Restrita (Piloto)** | `<AACBSAmbiente>2</AACBSAmbiente>` |

Selecione e salve a opção na aba **AACBS**. O campo da tabela pertence ao cadastro da empresa. Os pedidos abaixo usam o ambiente que estiver salvo para AACBS, de forma independente do ambiente de NF-e/NFC-e e da edição do UniNFe.

| Família | Abertura (etapa `0001`) | `tipoConsulta` no download |
|---|---|---|
| Débitos | [`debitos-0001-ped-aacbs-consultar-debitos.xml`](debitos-0001-ped-aacbs-consultar-debitos.xml) | `DEBITOS` |
| Créditos | [`creditos-0001-ped-aacbs-consultar-creditos.xml`](creditos-0001-ped-aacbs-consultar-creditos.xml) | `CREDITOS` |
| Pagamentos | [`pagamentos-0001-ped-aacbs-consultar-pagamentos.xml`](pagamentos-0001-ped-aacbs-consultar-pagamentos.xml) | `PAGAMENTOS` |
| Recolhimentos | [`recolhimentos-0001-ped-aacbs-consultar-recolhimentos.xml`](recolhimentos-0001-ped-aacbs-consultar-recolhimentos.xml) | `RECOLHIMENTOS` |
| DARF do adquirente (RAD) | [`rad-0001-ped-aacbs-gerar-darf-adquirente.xml`](rad-0001-ped-aacbs-gerar-darf-adquirente.xml) | `DARF_ADQUIRENTE` |
| DARF do contribuinte (PCONT) | [`pcont-0001-ped-aacbs-gerar-darf-contribuinte.xml`](pcont-0001-ped-aacbs-gerar-darf-contribuinte.xml) | `DARF_CONTRIBUINTE` |

As seis aberturas e as três operações comuns de situação, link e download compõem os nove serviços por XML. O arquivo em `Retornos` conserva o identificador e o sufixo da operação, com `-ret-ped-` no lugar de `-ped-`. Para falhas no processamento, o UniNFe usa o mesmo nome de retorno com extensão `.err`.

1. Na abertura, use em `cnpj` a base de oito dígitos do CNPJ da matriz, com zeros à esquerda. Guarde `tiqueteSolicitacao`, família, base, ambiente e contexto de acesso. Nos exemplos RAD e PCONT de `0001`, `opcaoPagamento` é `PAGAMENTO_TOTAL`. O recibo confirma a abertura.
2. No modelo `0002`, use o tíquete da abertura. O ERP decide quando consultar a situação. Se o resultado for `CONCLUIDA`, passe ao pedido de link.
3. No modelo `0003`, use o mesmo tíquete para obter `urlAssinada` e a expiração quando informada.
4. No modelo `0004`, mantenha a família original, a mesma base de CNPJ, o mesmo ambiente e o mesmo tíquete. Use uma URL assinada registrada para o tíquete na etapa de link. Preserve a URL inteira, incluindo escapes e parâmetros. Ao gravar o XML, represente `&` como `&amp;`. Copie `urlAssinadaExpiraEm` quando o link devolvê-la.
5. Leia o XML final. Débitos tem apuração vazia e créditos tem itens por período. Nos ciclos de pagamentos e recolhimentos, os itens estão em `apuracao/item/pagamentos/item`, agrupados por `dataArrecadacao`. Nos exemplos RAD e PCONT, leia `cdRetorno` e confira os grupos presentes dentro do ramo da família.

Nas consultas de pagamentos e recolhimentos, `ni` no arquivo final pode vir com oito ou 14 dígitos. Os exemplos mostram 14 dígitos com zeros iniciais. Preserve o texto completo como recebido. Na abertura e no download, informe em `cnpj` a base de oito dígitos. Essas consultas recuperam dados que a Receita já registrou.

As aberturas de `PAGAMENTO_PARCIAL` têm identificadores próprios e recibos correspondentes. No [exemplo RAD parcial](rad-parcial-0001-ped-aacbs-gerar-darf-adquirente.xml), há um valor por chave, na mesma ordem. No [exemplo PCONT parcial](pcont-parcial-0001-ped-aacbs-gerar-darf-contribuinte.xml), há um valor no elemento `valorDarfParcial`.

Envie um pedido por vez, conforme o resultado da etapa anterior. O UniNFe executa uma operação por arquivo e o fluxo termina na entrega do XML final ao ERP. Dê a cada pedido um identificador do ERP sem dados fiscais ou credenciais e preserve o sufixo publicado.

## Exemplo de retomada no Piloto

Em um teste com respostas simuladas, selecione **Produção Restrita (Piloto)** e processe a [abertura de créditos](creditos-0001-ped-aacbs-consultar-creditos.xml). Use o tíquete do [recibo de abertura](Retornos/creditos-0001-ret-ped-aacbs-consultar-creditos.xml) nos pedidos seguintes.

1. Reinicie o UniNFe e consulte a [situação do tíquete](creditos-0002-ped-aacbs-consultar-situacao-solicitacao.xml) com a configuração original. Ao receber `CONCLUIDA`, envie o [pedido de link](creditos-0003-ped-aacbs-consultar-link-download.xml).
2. Copie o endereço do [retorno de link](Retornos/creditos-0003-ret-ped-aacbs-consultar-link-download.xml) no [pedido de download](creditos-0004-ped-aacbs-baixar-arquivo.xml). Se o link expirar, solicite outro com o mesmo tíquete.
3. Para simular uma troca de ambiente, salve **Produção** antes de enviar um novo pedido de uma etapa com esse tíquete. O UniNFe devolve um `.err` com `Categoria|Contexto` antes de fazer uma chamada. Restaure **Produção Restrita (Piloto)** e o par original, salve e envie a etapa pendente com um novo identificador de arquivo e o mesmo tíquete.

Um tíquete avulso, ou anterior à atualização, sem contexto registrado fica bloqueado para chamadas e deve ser encaminhado para conciliação.

## Ciclo de pagamentos

| Etapa | Pedido | Retorno |
|---|---|---|
| Abertura | [pagamentos-0001-ped-aacbs-consultar-pagamentos.xml](pagamentos-0001-ped-aacbs-consultar-pagamentos.xml) | [pagamentos-0001-ret-ped-aacbs-consultar-pagamentos.xml](Retornos/pagamentos-0001-ret-ped-aacbs-consultar-pagamentos.xml) |
| Situação | [pagamentos-0002-ped-aacbs-consultar-situacao-solicitacao.xml](pagamentos-0002-ped-aacbs-consultar-situacao-solicitacao.xml) | [pagamentos-0002-ret-ped-aacbs-consultar-situacao-solicitacao.xml](Retornos/pagamentos-0002-ret-ped-aacbs-consultar-situacao-solicitacao.xml) |
| Link | [pagamentos-0003-ped-aacbs-consultar-link-download.xml](pagamentos-0003-ped-aacbs-consultar-link-download.xml) | [pagamentos-0003-ret-ped-aacbs-consultar-link-download.xml](Retornos/pagamentos-0003-ret-ped-aacbs-consultar-link-download.xml) |
| Download | [pagamentos-0004-ped-aacbs-baixar-arquivo.xml](pagamentos-0004-ped-aacbs-baixar-arquivo.xml) | [pagamentos-0004-ret-ped-aacbs-baixar-arquivo.xml](Retornos/pagamentos-0004-ret-ped-aacbs-baixar-arquivo.xml) |

## Ciclo de recolhimentos

| Etapa | Pedido | Retorno |
|---|---|---|
| Abertura | [recolhimentos-0001-ped-aacbs-consultar-recolhimentos.xml](recolhimentos-0001-ped-aacbs-consultar-recolhimentos.xml) | [recolhimentos-0001-ret-ped-aacbs-consultar-recolhimentos.xml](Retornos/recolhimentos-0001-ret-ped-aacbs-consultar-recolhimentos.xml) |
| Situação | [recolhimentos-0002-ped-aacbs-consultar-situacao-solicitacao.xml](recolhimentos-0002-ped-aacbs-consultar-situacao-solicitacao.xml) | [recolhimentos-0002-ret-ped-aacbs-consultar-situacao-solicitacao.xml](Retornos/recolhimentos-0002-ret-ped-aacbs-consultar-situacao-solicitacao.xml) |
| Link | [recolhimentos-0003-ped-aacbs-consultar-link-download.xml](recolhimentos-0003-ped-aacbs-consultar-link-download.xml) | [recolhimentos-0003-ret-ped-aacbs-consultar-link-download.xml](Retornos/recolhimentos-0003-ret-ped-aacbs-consultar-link-download.xml) |
| Download | [recolhimentos-0004-ped-aacbs-baixar-arquivo.xml](recolhimentos-0004-ped-aacbs-baixar-arquivo.xml) | [recolhimentos-0004-ret-ped-aacbs-baixar-arquivo.xml](Retornos/recolhimentos-0004-ret-ped-aacbs-baixar-arquivo.xml) |

[Guia da integração AACBS no UniNFe](../../docs/servicos/aacbs/consulta-debitos-creditos.md)
