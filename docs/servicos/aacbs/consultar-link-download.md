# Consultar link de download do AACBS

Use esta operação para obter o link assinado de uma solicitação de débitos, créditos, pagamentos, recolhimentos, DARF do adquirente (RAD) ou DARF do contribuinte (PCONT). Envie o pedido depois que a consulta de situação devolver `CONCLUIDA`. Mantenha a empresa, a credencial, o ambiente e o tíquete da abertura. [Consultar situação](consultar-situacao-solicitacao.md) · [Guia de integração AACBS](consulta-debitos-creditos.md)

## Arquivos da operação

Use as pastas configuradas para a empresa. O UniNFe preserva o identificador do pedido no retorno.

| Pasta | Sufixo do arquivo | Conteúdo |
|---|---|---|
| Envio | `-ped-aacbs-consultar-link-download.xml` | Pedido com o tíquete da solicitação concluída. |
| Retorno | `-ret-ped-aacbs-consultar-link-download.xml` | URL assinada e a expiração, quando fornecida, ou o erro da operação informado pela Receita. |
| Retorno | `-ret-ped-aacbs-consultar-link-download.err` | Falha no processamento do pedido pelo UniNFe. |

## Pedido XML

Grave o XML em UTF-8 com a raiz `consultarLinkDownload`, o namespace AACBS e a versão `1.00`. O único campo do pedido é `tiqueteSolicitacao`. Use o mesmo valor enviado na consulta de situação, com o ambiente e a credencial originais. [Retomada por ambiente e tíquete](consulta-debitos-creditos.md#retomada-por-ambiente-e-tiquete)

O exemplo sintético usa o arquivo `creditos-0003-ped-aacbs-consultar-link-download.xml`.

```xml
<?xml version="1.0" encoding="utf-8"?>
<consultarLinkDownload xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <tiqueteSolicitacao>TÍQUETE-SINTÉTICO-CREDITOS-01</tiqueteSolicitacao>
</consultarLinkDownload>
```

## Retorno XML

O exemplo sintético corresponde ao arquivo `creditos-0003-ret-ped-aacbs-consultar-link-download.xml`.

```xml
<?xml version="1.0" encoding="utf-8"?>
<retConsultarLinkDownload xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <urlAssinada>https://example.com/a%2Fb/creditos?teste=a%2Bb&amp;v=2</urlAssinada>
  <urlAssinadaExpiraEm>2028-03-02T12:00:00-03:00</urlAssinadaExpiraEm>
</retConsultarLinkDownload>
```

| Campo | Como usar |
|---|---|
| `urlAssinada` | URL HTTPS do arquivo. Preserve o valor integral, inclusive quando ultrapassar 255 caracteres, com os parâmetros e escapes percentuais. Ao gravar o XML do download, represente `&` como `&amp;`. |
| `urlAssinadaExpiraEm` | Data e hora de expiração, quando informadas pela Receita, com o fuso horário. Respeite a validade e copie o valor recebido para o pedido de download. |

O UniNFe registra a URL assinada devolvida para o tíquete e seu contexto. Use uma URL registrada nesse fluxo no pedido de download. No ERP, associe também a URL e a expiração ao tíquete e à família. Para RAD e PCONT, este é o link do arquivo de resultado. O eventual `linkDarfPDF` aparece dentro do XML final de DARF. A URL assinada dá acesso temporário ao arquivo fiscal. Restrinja o acesso ao XML de retorno e mantenha a URL fora de logs e mensagens. Se a URL expirar, use o mesmo tíquete para solicitar outro link à Receita. [Baixar o arquivo de retorno](baixar-arquivo-retorno.md)

## Erros

Se a Receita devolver um erro da operação no XML, trate `codigoErro` e `mensagemErro` antes de prosseguir. Se houver um `.err`, leia a mensagem do UniNFe. Em falhas de autenticação, examine `HttpStatusCode` e `CodigoOAuth` quando presentes. [Erros e retomada no guia AACBS](consulta-debitos-creditos.md#erros-e-retomada)
