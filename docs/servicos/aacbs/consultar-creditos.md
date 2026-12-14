# Consultar créditos da CBS

Use a operação Consultar Créditos para solicitar à Receita Federal a preparação dos dados de créditos da CBS. Habilite a integração na aba AACBS da empresa antes de gravar o pedido. [Configuração e fluxo da AACBS](consulta-debitos-creditos.md)

## Arquivo de envio

Grave o XML na pasta de envio da empresa com o sufixo `-ped-aacbs-consultar-creditos.xml`. Use um identificador único do ERP, como em `creditos-0001-ped-aacbs-consultar-creditos.xml`.

| Campo | Como preencher |
|---|---|
| `cnpj` | Informe os oito dígitos iniciais do CNPJ da matriz configurada na aba AACBS, sem máscara e com os zeros à esquerda. |
| `urlRetorno` | Campo opcional para indicar uma URL HTTPS que receba o aviso de conclusão. Omita o campo ao acompanhar a solicitação pela consulta de situação. |

O pedido abaixo usa uma base de CNPJ sintética.

```xml
<?xml version="1.0" encoding="utf-8"?>
<consultarCreditos xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <cnpj>00000001</cnpj>
</consultarCreditos>
```

## Retorno

Quando a Receita aceita a abertura, o UniNFe grava `creditos-0001-ret-ped-aacbs-consultar-creditos.xml` na pasta Retorno. O XML contém o tíquete da solicitação e a estimativa de atendimento em segundos. O valor `-1` de `tEASegundos` indica que a estimativa está indisponível. Confirme o andamento pela consulta de situação.

```xml
<?xml version="1.0" encoding="utf-8"?>
<retConsultarCreditos xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <tiqueteSolicitacao>TÍQUETE-SINTÉTICO-CREDITOS-01</tiqueteSolicitacao>
  <tEASegundos>75</tEASegundos>
</retConsultarCreditos>
```

Se a Receita devolver uma rejeição da abertura, trate `codigoErro` e `mensagemErro` no XML de retorno. Em caso de falha de arquivo, configuração, autenticação, comunicação ou validação do retorno, consulte `creditos-0001-ret-ped-aacbs-consultar-creditos.err`. Se o `.err` indicar `ResultadoIndeterminado`, verifique o desfecho da abertura antes de gerar outro pedido. [Erros e retomada](consulta-debitos-creditos.md#erros-e-retomada)

## Próxima etapa

Guarde o `tiqueteSolicitacao` associado à empresa, à credencial e ao ambiente usados na abertura. Use o mesmo tíquete para consultar o andamento. [Consultar situação da solicitação](consultar-situacao-solicitacao.md)

No arquivo final, interprete `origem` pelo domínio de créditos e preserve o código recebido. O contrato atualizado admite `0`, `20`, `23`, `32` e `52`. [Códigos de origem e documento no download](baixar-arquivo-retorno.md#dominios-de-origem-e-documento)
