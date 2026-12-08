# Exemplos de Apuração Assistida da CBS (AACBS)

Os oito pedidos e seus oito retornos ilustram dois ciclos completos, um de débitos e um de créditos. Use os dados sintéticos somente em testes offline e os XML da pasta `Retornos` como referência. Gere os pedidos enviados à Receita com dados válidos para a sua empresa.

Antes de integrar, habilite a aba **AACBS** no cadastro de qualquer tipo de empresa do UniNFe. Configure o CNPJ da matriz autorizada, o `ClientID`, o `ClientSecret` e o ambiente **Produção Beta**. Use as pastas de envio e retorno já configuradas para a empresa. O UniNFe realiza e reutiliza a autenticação internamente. O ERP troca somente os XML de negócio.

1. Use `debitos-0001` ou `creditos-0001` como modelo de abertura. Preencha `cnpj` com a base de oito dígitos do CNPJ da matriz, incluindo zeros à esquerda. Guarde o `tiqueteSolicitacao` recebido.
2. Use o modelo `0002` da mesma família. Substitua o tíquete sintético pelo tíquete recebido na abertura. Consulte a situação quando o ERP decidir retomar a solicitação.
3. Após `CONCLUIDA`, use o modelo `0003` com o mesmo tíquete para obter o link assinado.
4. Use o modelo `0004` com a família original, a mesma base de CNPJ, o mesmo tíquete e a URL assinada recebida. Preserve a URL inteira, incluindo escapes e parâmetros. Ao gravar o XML, represente `&` como `&amp;`. O retorno contém o XML fiscal. O exemplo de débitos tem apuração vazia e o de créditos tem itens.

Envie um pedido por vez, conforme o resultado da etapa anterior. O UniNFe executa uma operação por arquivo. Dê a cada pedido um identificador único do ERP e preserve o sufixo publicado.

[Guia da integração AACBS no UniNFe](../../docs/servicos/aacbs/consulta-debitos-creditos.md)
