# Exemplos de Apuração Assistida da CBS (AACBS)

Os XMLs ilustram quatro ciclos completos e duas aberturas adicionais de DARF parcial. Os pedidos ficam na raiz e cada resposta correspondente fica em `Retornos`. Use os valores sintéticos somente em testes offline.

Antes de integrar, habilite a aba **AACBS** no cadastro de qualquer tipo de empresa do UniNFe. Configure o CNPJ da matriz autorizada, o `ClientID`, o `ClientSecret` e o ambiente **Produção Beta**. Use as pastas de envio e retorno já configuradas para a empresa. O UniNFe realiza e reutiliza a autenticação internamente. O ERP troca somente os XML de negócio.

| Família | Abertura (etapa `0001`) | `tipoConsulta` no download |
|---|---|---|
| Débitos | [`debitos-0001-ped-aacbs-consultar-debitos.xml`](debitos-0001-ped-aacbs-consultar-debitos.xml) | `DEBITOS` |
| Créditos | [`creditos-0001-ped-aacbs-consultar-creditos.xml`](creditos-0001-ped-aacbs-consultar-creditos.xml) | `CREDITOS` |
| DARF do adquirente (RAD) | [`rad-0001-ped-aacbs-gerar-darf-adquirente.xml`](rad-0001-ped-aacbs-gerar-darf-adquirente.xml) | `DARF_ADQUIRENTE` |
| DARF do contribuinte (PCONT) | [`pcont-0001-ped-aacbs-gerar-darf-contribuinte.xml`](pcont-0001-ped-aacbs-gerar-darf-contribuinte.xml) | `DARF_CONTRIBUINTE` |

As quatro aberturas e as três operações comuns de situação, link e download compõem os sete serviços por XML.

1. Na abertura, use em `cnpj` a base de oito dígitos do CNPJ da matriz, com zeros à esquerda. Guarde `tiqueteSolicitacao`, família, base, ambiente e contexto de acesso. Nos exemplos RAD e PCONT de `0001`, `opcaoPagamento` é `PAGAMENTO_TOTAL`. O recibo confirma a abertura.
2. No modelo `0002`, use o tíquete da abertura. O ERP decide quando consultar a situação. Se o resultado for `CONCLUIDA`, passe ao pedido de link.
3. No modelo `0003`, use o mesmo tíquete para obter `urlAssinada` e a expiração quando informada.
4. No modelo `0004`, mantenha a família original, a mesma base de CNPJ e o mesmo tíquete. Preserve a URL assinada inteira, incluindo escapes e parâmetros. Ao gravar o XML, represente `&` como `&amp;`. Copie `urlAssinadaExpiraEm` quando o link devolvê-la.
5. Leia o XML final. O exemplo de débitos tem apuração vazia e o de créditos tem itens. Nos exemplos RAD e PCONT, leia `cdRetorno` e confira os grupos presentes dentro do ramo da família.

As aberturas de `PAGAMENTO_PARCIAL` têm identificadores próprios e recibos correspondentes. No [exemplo RAD parcial](rad-parcial-0001-ped-aacbs-gerar-darf-adquirente.xml), há um valor por chave, na mesma ordem. No [exemplo PCONT parcial](pcont-parcial-0001-ped-aacbs-gerar-darf-contribuinte.xml), há um valor no elemento `valorDarfParcial`.

Envie um pedido por vez, conforme o resultado da etapa anterior. O UniNFe executa uma operação por arquivo e o fluxo termina na entrega do XML final ao ERP. Dê a cada pedido um identificador do ERP sem dados fiscais ou credenciais e preserve o sufixo publicado.

[Guia da integração AACBS no UniNFe](../../docs/servicos/aacbs/consulta-debitos-creditos.md)
